# AV Project Workflow Setup Guide

A repeatable setup guide for AV systems programming projects using Git, VS Code, and Claude Code.

---

## Prerequisites

| Tool | Minimum Version | Download |
|---|---|---|
| Git | Any recent | https://git-scm.com |
| Node.js | 18+ | https://nodejs.org |
| VS Code | Any recent | https://code.visualstudio.com |

Verify installs:
```bash
git --version
node --version
```

---

## 1. Git Configuration

Set your identity (required for commits):
```bash
git config --global user.name "Your Name"
git config --global user.email "your@email.com"
```

---

## 2. Install Claude Code

```bash
npm install -g @anthropic-ai/claude-code
```

> **Windows PowerShell note:** If you get a script execution error, run this first:
> ```powershell
> Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
> ```

Install the VS Code extension: **Claude Code** by Anthropic (search in Extensions panel).

Authenticate:
```bash
claude
```
This opens a browser — log in with your Anthropic/Claude.ai account. A Claude Pro subscription is required.

---

## 3. Git Remote Options

Choose based on your context:

| Platform | Best For | URL |
|---|---|---|
| **GitHub** | Solo work, portfolio visibility | https://github.com |
| **Azure DevOps** | Corporate/employer environments | https://dev.azure.com |
| **GitLab** | Solo or small team, built-in CI/CD | https://gitlab.com |
| **Bitbucket** | Atlassian/Jira environments | https://bitbucket.org |

> Claude Code works with any Git remote — switching platforms only requires updating your remote URL.

---

## 4. Clone a Project

**GitHub/GitLab:**
```bash
git clone https://github.com/yourname/repo-name.git "Project Folder Name"
```

**Azure DevOps:**
```bash
git clone https://dev.azure.com/orgname/project/_git/repo-name "Project Folder Name"
```

> **Paths with spaces:** Always wrap in quotes.

---

## 5. Start Claude Code in a Project

Always launch from inside the project folder:

```bash
cd "C:\AV_Projects\Your Project Folder"
claude
```

Or use the integrated terminal in VS Code (`Ctrl+`` `).

On first launch in a new project, run:
```
/init
```
This generates a `CLAUDE.md` with project-specific context.

---

## 6. CLAUDE.md Template

Every project cloned from the AV template already includes a `CLAUDE.md`. For new projects, copy the template from your av-template repo and update as needed.

Key sections Claude Code reads automatically:
- Directory structure (`Audio/`, `Control/`, `Interface/`, `Configurations/`)
- Binary file types (not parsed as text)
- Commit message format (Conventional Commits)

---

## 7. Daily Workflow

```
1. Open project folder in VS Code
2. Work in native tools (SIMPL Windows, Audiarchitect, VTPro-e)
   → Save files into the appropriate repo subfolder
3. Open integrated terminal → run `claude`
4. Use Claude Code for:
   - SIMPL+ (.usp) editing and debugging
   - NetLinx (.axs) editing
   - Git commits and push
   - README and documentation updates
```

**Example commit via Claude Code:**
```
"Commit all changes — added Tesira DSP file and volume control module"
```
Claude Code will stage, write a Conventional Commits message, and push.

---

## 8. File Types Reference

| File Type | Extension | Claude Code Can Edit? |
|---|---|---|
| SIMPL+ modules | `.usp` | ✅ Yes |
| NetLinx source | `.axs` | ✅ Yes |
| Plain text configs | `.txt`, `.json`, `.md` | ✅ Yes |
| SIMPL Windows | `.smw` | ❌ Binary |
| VTPro-e / Construct | `.vtp`, `.c3p` | ❌ Binary |
| Biamp Audiarchitect | `.audioarchitect` | ❌ Binary |
| Q-SYS Designer | `.qsys` | ❌ Binary |

---

## 9. Conventional Commits Format

```
type(scope): description
```

Common types for AV projects:

| Type | Use For |
|---|---|
| `feat` | New functionality added |
| `fix` | Bug or logic fix |
| `chore` | File cleanup, archiving |
| `docs` | README, IP tables, notes |
| `refactor` | Code restructure, no behavior change |

**Examples:**
```
feat(Control): add Tesira TCP volume/mute SIMPL+ module
fix(Audio): correct instance tag in DSP attribute addressing
docs(readme): add IP assignments and credential table
chore(Archive): move v1_0_4 files to Archived/
```

---

## 10. Troubleshooting

**Claude Code not found after install:**
Close and reopen your terminal, then retry.

**PowerShell execution policy error:**
```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
```

**Path with spaces not recognized:**
Always wrap paths in quotes:
```bash
cd "C:\AA_Locations\Port of Morrow\Project Folder"
```

**Claude Code offline / API errors:**
Claude Code requires internet access to Anthropic's API. Air-gapped networks are not supported.

---

*Add this file to your av-template repo so every cloned project starts with it.*
