using System;
using System.Text;
using Crestron.SimplSharp;
using Crestron.SimplSharp.CrestronSockets;

namespace HTTPSClientModule
{
    public class HTTPSClient
    {
        private SecureTCPClient httpsClient;
        private bool isConnected = false;
        private StringBuilder responseBuffer;
        private string currentServer = "";
        private int currentPort = 443;

        // Delegates for SIMPL+ integration
        public delegate void StatusChangeHandler(ushort status);
        public delegate void ResponseHandler(string data);
        public delegate void ErrorHandler(string error);
        public delegate void DebugHandler(string debug);

        public StatusChangeHandler OnStatusChange { get; set; }
        public ResponseHandler OnResponseReceived { get; set; }
        public ErrorHandler OnError { get; set; }
        public DebugHandler OnDebug { get; set; }

        public HTTPSClient()
        {
            responseBuffer = new StringBuilder();
            InitializeClient();
        }

        private void InitializeClient()
        {
            try
            {
                httpsClient = new SecureTCPClient();
                httpsClient.SocketStatusChange += OnSocketStatusChange;
                httpsClient.ConnectCallback += OnConnectCallback;
                httpsClient.ReceiveDataCallback += OnReceiveCallback;
                httpsClient.SendDataCallback += OnSendCallback;
                
                SendDebug("HTTPS Client initialized");
            }
            catch (Exception ex)
            {
                SendError($"Failed to initialize HTTPS client: {ex.Message}");
            }
        }

        // SIMPL+ callable methods
        public void Connect(string serverAddress, ushort port)
        {
            try
            {
                if (isConnected)
                {
                    Disconnect();
                }

                currentServer = serverAddress;
                currentPort = port;
                
                SendDebug($"Connecting to {serverAddress}:{port}");
                
                SocketErrorCodes result = httpsClient.ConnectToServerAsync(serverAddress, port);
                
                if (result != SocketErrorCodes.SOCKET_OK)
                {
                    SendError($"Connection failed: {result}");
                }
            }
            catch (Exception ex)
            {
                SendError($"Connect error: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            try
            {
                if (httpsClient != null && isConnected)
                {
                    httpsClient.DisconnectFromServer();
                    isConnected = false;
                    OnStatusChange?.Invoke(0);
                    SendDebug("Disconnected from server");
                }
            }
            catch (Exception ex)
            {
                SendError($"Disconnect error: {ex.Message}");
            }
        }

        public void SendGetRequest(string path, string apiKey, string authToken, string customHeaders)
        {
            try
            {
                if (!isConnected)
                {
                    SendError("Not connected to server");
                    return;
                }

                string request = BuildHttpRequest("GET", path, apiKey, authToken, customHeaders, "");
                SendRequest(request);
            }
            catch (Exception ex)
            {
                SendError($"GET request error: {ex.Message}");
            }
        }

        public void SendPostRequest(string path, string apiKey, string authToken, string customHeaders, string payload)
        {
            try
            {
                if (!isConnected)
                {
                    SendError("Not connected to server");
                    return;
                }

                string request = BuildHttpRequest("POST", path, apiKey, authToken, customHeaders, payload);
                SendRequest(request);
            }
            catch (Exception ex)
            {
                SendError($"POST request error: {ex.Message}");
            }
        }

        private string BuildHttpRequest(string method, string path, string apiKey, string authToken, string customHeaders, string payload)
        {
            var request = new StringBuilder();
            
            // Request line
            request.AppendLine($"{method} {path} HTTP/1.1");
            
            // Host header
            request.AppendLine($"Host: {currentServer}");
            
            // API Key header
            if (!string.IsNullOrEmpty(apiKey))
            {
                request.AppendLine($"X-Api-Key: {apiKey}");
            }
            
            // Authorization header
            if (!string.IsNullOrEmpty(authToken))
            {
                request.AppendLine($"Authorization: Bearer {authToken}");
            }
            
            // Custom headers
            if (!string.IsNullOrEmpty(customHeaders))
            {
                request.Append(customHeaders);
                if (!customHeaders.EndsWith("\r\n"))
                {
                    request.AppendLine();
                }
            }
            
            // Content for POST/PUT requests
            if (!string.IsNullOrEmpty(payload))
            {
                request.AppendLine($"Content-Length: {Encoding.UTF8.GetByteCount(payload)}");
                request.AppendLine("Content-Type: application/json");
                request.AppendLine(); // Empty line before body
                request.Append(payload);
            }
            else
            {
                request.AppendLine(); // Empty line to end headers
            }
            
            return request.ToString();
        }

        private void SendRequest(string request)
        {
            try
            {
                byte[] requestBytes = Encoding.UTF8.GetBytes(request);
                
                SendDebug($"Sending request ({requestBytes.Length} bytes)");
                
                SocketErrorCodes result = httpsClient.SendDataAsync(requestBytes, requestBytes.Length);
                
                if (result != SocketErrorCodes.SOCKET_OK)
                {
                    SendError($"Send failed: {result}");
                }
                else
                {
                    SendDebug("Request sent successfully");
                }
            }
            catch (Exception ex)
            {
                SendError($"Send request error: {ex.Message}");
            }
        }

        // Socket event handlers
        private void OnSocketStatusChange(SecureTCPClient client, SocketStatus serverSocketStatus)
        {
            try
            {
                SendDebug($"Socket status changed: {serverSocketStatus}");
                
                switch (serverSocketStatus)
                {
                    case SocketStatus.SOCKET_STATUS_CONNECTED:
                        isConnected = true;
                        OnStatusChange?.Invoke(2); // Connected
                        SendDebug("HTTPS connection established");
                        break;
                        
                    case SocketStatus.SOCKET_STATUS_WAITING:
                        OnStatusChange?.Invoke(1); // Connecting
                        break;
                        
                    case SocketStatus.SOCKET_STATUS_NO_CONNECT:
                    case SocketStatus.SOCKET_STATUS_BROKEN_REMOTELY:
                    case SocketStatus.SOCKET_STATUS_BROKEN_LOCALLY:
                        isConnected = false;
                        OnStatusChange?.Invoke(0); // Disconnected
                        break;
                }
            }
            catch (Exception ex)
            {
                SendError($"Status change error: {ex.Message}");
            }
        }

        private void OnConnectCallback(SecureTCPClient client)
        {
            try
            {
                SendDebug("Connect callback triggered");
            }
            catch (Exception ex)
            {
                SendError($"Connect callback error: {ex.Message}");
            }
        }

        private void OnReceiveCallback(SecureTCPClient client, int numberOfBytesReceived)
        {
            try
            {
                if (numberOfBytesReceived > 0)
                {
                    byte[] receivedBytes = client.IncomingDataBuffer;
                    string receivedData = Encoding.UTF8.GetString(receivedBytes, 0, numberOfBytesReceived);
                    
                    responseBuffer.Append(receivedData);
                    
                    SendDebug($"Received {numberOfBytesReceived} bytes");
                    
                    // Check if we have a complete HTTP response
                    string response = responseBuffer.ToString();
                    if (response.Contains("\r\n\r\n"))
                    {
                        ProcessHttpResponse(response);
                        responseBuffer.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                SendError($"Receive callback error: {ex.Message}");
            }
        }

        private void OnSendCallback(SecureTCPClient client, int numberOfBytesSent)
        {
            try
            {
                SendDebug($"Sent {numberOfBytesSent} bytes");
            }
            catch (Exception ex)
            {
                SendError($"Send callback error: {ex.Message}");
            }
        }

        private void ProcessHttpResponse(string response)
        {
            try
            {
                // Find the end of headers
                int headerEndIndex = response.IndexOf("\r\n\r\n");
                if (headerEndIndex >= 0)
                {
                    string headers = response.Substring(0, headerEndIndex);
                    string body = response.Substring(headerEndIndex + 4);
                    
                    // Extract status code
                    string[] lines = headers.Split(new[] { "\r\n" }, StringSplitOptions.None);
                    if (lines.Length > 0)
                    {
                        string statusLine = lines[0];
                        SendDebug($"Status: {statusLine}");
                    }
                    
                    // Send the response body
                    OnResponseReceived?.Invoke(body);
                    SendDebug($"Response processed: {body.Length} characters");
                }
            }
            catch (Exception ex)
            {
                SendError($"Process response error: {ex.Message}");
            }
        }

        // Helper methods for sending events
        private void SendDebug(string message)
        {
            OnDebug?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        private void SendError(string message)
        {
            OnError?.Invoke($"[{DateTime.Now:HH:mm:ss}] ERROR: {message}");
        }

        // Cleanup
        public void Dispose()
        {
            try
            {
                if (httpsClient != null)
                {
                    Disconnect();
                    httpsClient = null;
                }
            }
            catch (Exception ex)
            {
                SendError($"Dispose error: {ex.Message}");
            }
        }
    }
}