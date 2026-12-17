<div align="center">
  <img src="Media/DSWN-Logo.png" width="80" height="80" alt="">
  <h1>Damn Simple Notepad</h1>
  <p><strong>Open a window and start typing. A plain text editor for Windows.</strong></p>
  <p>
    <a href="LICENSE.txt"><img alt="GNU GPL v3" src="https://img.shields.io/badge/license-GPLv3-236548?style=flat-square"></a>
    <img alt="Windows" src="https://img.shields.io/badge/platform-Windows-0067b8?style=flat-square">
    <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512bd4?style=flat-square">
  </p>
  <p>
    <a href="#key-features">Features</a> ·
    <a href="#build-from-source">Build from source</a> ·
    <a href="#usage--shortcuts">Shortcuts</a> ·
    <a href="docs/ROADMAP.md">Roadmap</a> ·
    <a href="CONTRIBUTING.md">Contribute</a>
  </p>
</div>

## Key Features

Damn Simple Notepad (DSN) opens an empty **Untitled** document. Start a note,
or press **Ctrl+O** to edit a file. Each window holds one document.

- Find text, match case, replace one occurrence or replace all.
- Turn on syntax highlighting to pick out errors in logs and keys in configuration files.
- Choose a font, wrap long lines, zoom, or switch to dark mode.
- See the cursor position and zoom in the status bar. Preview pages before printing.

**Speed comes first.** Our [next milestone](docs/ROADMAP.md#5-milestones)
measures how soon the first keystroke appears. We plan to reopen the last
file by default, fall back to a blank page and offer an always-blank setting.
The current build starts blank every time.

## Installation & Quick Start

### Build from source

Use Windows with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
and Git. In PowerShell, run

```powershell
git clone https://github.com/generalchad/DamnSimple_WindowsNotepad.git
Set-Location DamnSimple_WindowsNotepad
dotnet build .\DamnSimple_WindowsNotepad.slnx -c Release
dotnet run --project .\DamnSimple-WindowsNotepad\DamnSimple_WindowsNotepad.csproj -c Release --no-build
```

Type a line, press **Ctrl+S**, and choose a filename. Close the window and
use **Ctrl+O** after restarting to reopen your file. DSN keeps display
preferences in `settings.bin` beside the executable. That folder must be
writable for settings to persist.

## Usage & Shortcuts

| To do this | Use |
|---|---|
| New document, open, save or print | Ctrl+N, Ctrl+O, Ctrl+S or Ctrl+P |
| Save a copy under a different name | File → Save As |
| Undo, cut, copy, paste or select all | Ctrl+Z, Ctrl+X, Ctrl+C, Ctrl+V or Ctrl+A |
| Find or replace | Ctrl+F or Ctrl+H |
| Append the current date and time | F5 |
| Zoom in, zoom out or reset | Ctrl+Plus, Ctrl+Minus or Ctrl+0 |
| Change font or wrap lines | Format menu |
| Toggle dark mode, highlighting or the status bar | View menu |

**Before working on an important file**, save edits before dropping another
file on the window. A drop can replace unsaved text without a prompt.
DSN writes UTF-8 and may change the original encoding or line endings.
Use a copy when those matter. See [known limitations](docs/CONTEXT.md#10-known-limitations-and-technical-debt)
for Save As and Go To issues.

## Architecture & Tech Stack

DSN uses C# and Windows Forms on .NET 10. The editor extends the Windows
RichTextBox control. The [architecture guide](docs/CONTEXT.md) explains
where files, settings and drawing are handled.

## Contributing & License

Start with [Contributing](CONTRIBUTING.md) or the [open tasks](docs/TASKS.md).
See the [changelog](CHANGELOG.md) for changes and the [security policy](SECURITY.md)
for private reports.

DSN is distributed under the [GNU General Public License v3](LICENSE.txt).
See [NOTICE](NOTICE) for attribution.
