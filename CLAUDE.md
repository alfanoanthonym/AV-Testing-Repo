# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Purpose

This is a **template repository** for AV (Audio/Visual) and control system programming projects. It provides a standardized directory structure and Git configuration for projects involving control systems, DSPs, and touch panel interfaces.

## Directory Structure

Each directory maps to a specific discipline:

- `Audio/` — DSP and audio system files (Q-SYS, Biamp Tesira, BSS, Symetrix, etc.)
- `Control/` — Control system programming files (Crestron SIMPL/SIMPL+/Construct, AMX NetLinx, Extron)
- `Interface/` — Touch panel and UI files (VTPro-e, Crestron Construct, AMX TPDesign)
- `Configurations/` — Device configuration files (switchers, 1Beyond, etc.)

Each directory contains an `Archived/` subfolder for storing previous program versions.

## Programmer Context

This repository is maintained by an AV systems programmer with expertise in:

- **Control Systems**: Crestron SIMPL Windows, SIMPL+, Crestron Construct, AMX NetLinx
- **DSP/Audio**: Biamp Tesira (attribute addressing via TCP), Q-SYS Designer
- **Touch Panels**: Crestron VTPro-e, Crestron Construct, AMX TPDesign
- **Networking**: Dante/AES67, AV-over-IP (Crestron NVX, Extron NAV), Cisco, Netgear
- **Video**: VISCA over IP PTZ camera control, HDMI matrix switching, video walls
- **Protocols**: TCP/IP, UDP, RS-232, CEC/HDMI, IR

## Editable File Types

Claude Code can meaningfully read and edit the following plain-text source files:

- **SIMPL+**: `.usp`, `.ush`, `.csp` — Crestron SIMPL+ modules and project source
- **Crestron S#**: `.cs` — C# for Crestron Construct/VC-4
- **NetLinx**: `.axs`, `.axi` — AMX NetLinx source and include files
- **Config/Data**: `.json`, `.xml`, `.csv`, `.txt`, `.md`

All editable source types use CRLF line endings (enforced by `.gitattributes`).

## Binary Files

The following manufacturer file types are binary and cannot be parsed or edited by Claude Code. Do not attempt to read or modify these as text:

- **Crestron**: `.smw`, `.umc`, `.vtp`, `.vta`, `.cuig`, `.cuip`, `.cuib`, `.cuia`, `.cuiw`, `.bpc8`, `.c3p`
- **DSP/Audio**: `.qsys`, `.tmf`, `.edc`, `.symx`, `.sym`, `.dap`, `.str`, `.audioarchitect`, `.nex`
- **AMX**: `.axw`, `.tpd`, `.tp4`, `.tp5`, `.tkn`, `.tko`
- **1Beyond**: `.1brd`

## Archived/ Folder Behavior

The `Archived/` folders use a whitelist-only `.gitignore` — everything is ignored by default, and only specific extensions per discipline are tracked:

| Folder | Tracked in Archived/ |
|---|---|
| `Audio/Archived/` | `.qsys`, `.audioarchitect`, `.tmf`, `.nex`, `.symx`, `.edc`, `.dap` |
| `Control/Archived/` | `.smw`, `.umc`, `.usp`, `.ush`, `.axs`, `.axi` |
| `Interface/Archived/` | `.vtp`, `.vta`, `.c3p`, `.cuig`, `.cuip`, `.tpd`, `.tp4`, `.tp5` |
| `Configurations/Archived/` | `.1brd`, `.json`, `.xml`, `.csv`, `.txt` |

Note that binary manufacturer archives (`.smw`, `.qsys`, etc.) are intentionally tracked in `Archived/` for version snapshots, even though they are unreadable by Claude Code.

## Files That Are Intentionally Ignored

- SIMPL Windows temp/work files: `SPlsWork/`, `*.ASV`, `*.arcv`, `*.sm2`, `*.um2`, `*.smft`, `*.sgd2`
- VTPro-e working files: `*Core3/`, `*c3prj/` (only `.c3p` archives kept)
- Crestron Construct temp: `*.cse`, `__TEMP/`
- VS Code personal settings: `.vscode/settings.json`, `.vscode/launch.json`, `*.code-workspace` (shared `.vscode/extensions.json` is tracked)
- OS and editor junk: `.DS_Store`, `Thumbs.db`, `desktop.ini`, `*.tmp`

## Commit Messages

Use [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`

| Type | Use For |
|---|---|
| `feat` | New functionality added |
| `fix` | Bug or logic fix |
| `chore` | File cleanup, archiving, housekeeping |
| `docs` | README, IP tables, notes, documentation |
| `refactor` | Code restructure with no behavior change |

**Scope** should match the discipline folder or device type. Examples:
```
feat(Control): add Tesira TCP volume/mute SIMPL+ module with ramp support
fix(Audio): correct instance tag in DSP attribute addressing
docs(readme): add IP assignments and credential table
chore(Archive): move v1_0_4 files to Archived/
refactor(Control): consolidate camera switching logic into single module
```

## README.md

The `README.md` in each project cloned from this template should be filled in with:

- **Change Log** — revision history with version numbers and dates
- **Programming Kickoff Notes** — notes from project kickoff meeting
- **Special Notes** — anything unusual about the installation or system design
- **IP Addresses** — device IP assignments table
- **Credentials** — login info for devices and control systems
- **Job/ST History** — links to job management system directory

## Versioning Convention

Program versions follow `v{major}_{minor}_{patch}` format (e.g. `v1_0_5`). Reference version numbers in commit messages and README change log entries when cutting a new release.

## SIMPL+ Module File Relationships

Each SIMPL+ module consists of paired files. Understanding these relationships prevents accidental edits to the wrong file:

| Extension | Role | Editable? |
|---|---|---|
| `.usp` | SIMPL+ source code — the logic you write | Yes |
| `.ush` | Symbol header — defines I/O pins and parameters for SIMPL Windows. **Auto-generated by SIMPL Windows; do not hand-edit.** | Read-only |
| `.umc` | Compiled binary output from SIMPL Windows | Binary |
| `.smw` | SIMPL Windows project file (contains the complete program wiring) | Binary |
| `.cs` | C# source for SimplSharp (Crestron Construct/VC-4) | Yes |
| `.lpz` / `.sig` / `.lpz.hash` | Signed compiled module package | Binary |
| `_archive.zip` / `_compiled.zip` | Manually created release distribution archives | Binary |

**There is no CLI build system.** Compilation of `.usp` → `.umc` happens exclusively inside SIMPL Windows. Similarly, `.smw` projects are compiled and pushed to processors via Crestron tooling only.

The `SPlsWork/` directory holds SIMPL+ compiler intermediate files (`.inf`, `.c`, `.h`, `.o`, `.elf`, `.spl`) — these are gitignored and regenerated on each compile.

## Biamp Tesira Protocol

Tesira communicates over Telnet (TCP port 23). The attribute addressing command format is:

```
<instance_tag> get <attribute> <index1> [index2]   → response: +OK value: <value>
<instance_tag> set <attribute> <index1> [index2] <value>  → response: +OK
<instance_tag> get mute <index1>                   → response: +OK value: true|false
```

The `BIAMP Tesira Comm Manager` module handles Telnet negotiation (IAC byte sequences `\xFF\xFD` / `\xFF\xFB`) transparently. Feed raw attribute commands into `StringToSend`; it stacks and transmits them newline-delimited on a clock oscillator.

## C# SimplSharp Integration Pattern

`.cs` modules in `Control/` bridge C# logic to SIMPL+ via delegates. The standard pattern:

```csharp
public delegate void StatusChangeHandler(ushort status);
public StatusChangeHandler OnStatusChange { get; set; }
// SIMPL+ wires these properties to output signals at runtime
```

SIMPL+ calls public methods directly (`Connect()`, `Disconnect()`, `SendGetRequest()`, etc.) and receives async callbacks through the delegate properties. The `.cs` file must reference `Crestron.SimplSharp` assemblies and is compiled as a SimplSharp project (`.csproj`) outside this repo, with the resulting `.clz`/`.dll` loaded by the `.smw` project.

## Setup Reference

`SETUP.md` in this repo documents the full toolchain setup: Git, Node.js, Claude Code install, remote platform options, and daily workflow. Consult it when onboarding to a new machine or helping set up the environment.
