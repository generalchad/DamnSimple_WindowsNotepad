# CONTEXT

Current behavior from source at `b10a4eb`. The [roadmap](ROADMAP.md) covers
future behavior. [Tasks](TASKS.md) tracks fixes and checks.

## 1. What DSN is

Damn Simple Notepad is a single-document plain text editor for Windows.
It uses C# and Windows Forms. Font, zoom, theme and syntax colors affect
the view. Save writes plain text.

## 2. Current status

The About dialog says 0.0.1. There are no local release tags at this baseline.
The solution contains the application project and the sibling
`DamnSimple_WindowsNotepad.Tests` xUnit test project. Startup opens an
untitled document. No startup timings have been recorded here.

## 3. Architecture

[DamnSimple_WindowsNotepad.slnx](../DamnSimple_WindowsNotepad.slnx) selects
[the WinForms project](../DamnSimple-WindowsNotepad/DamnSimple_WindowsNotepad.csproj).
All application links below point inside that project. The similarly named
C# files at the repository root are outside it.

| Component | Responsibility |
|---|---|
| [Program](../DamnSimple-WindowsNotepad/Program.cs) | Sets DPI awareness and visual styles on the STA thread, then starts the message loop. |
| [NotepadForm](../DamnSimple-WindowsNotepad/NotepadForm.cs) | Builds menus and controls, owns the document path and dirty flag, handles file operations, settings, dialogs and printing. |
| [Designer partial](../DamnSimple-WindowsNotepad/NotepadForm.Designer.cs) | Declares controls and initializes the component container. Most UI construction is in the form constructor. |
| [CustomRichTextBox](../DamnSimple-WindowsNotepad/CustomRichTextBox.cs) | Handles scrolling, syntax colors and native Rich Edit print layout. |
| [AppSettings](../DamnSimple-WindowsNotepad/AppSettings.cs) | Reads and writes display preferences in a binary file. |
| [ThemeRenderer](../DamnSimple-WindowsNotepad/ThemeRenderer.cs) | Draws dark menus. The form and dialogs also set their own colors. |
| [Find and Replace](../DamnSimple-WindowsNotepad/FindReplaceDialog.cs), [Go To](../DamnSimple-WindowsNotepad/GoToDialog.cs), [About](../DamnSimple-WindowsNotepad/AboutDialog.cs) | Implement the dialogs and their control events. |

## 4. Document model

The live text and selection belong to `txtContent`. A null `_filePath`
means Untitled. A text change sets `_isDirty` and updates the status bar.
`SetDirty` adds or removes the title's asterisk when the flag changes.
A successful open or save clears the flag.

New, Open and closing the window use `CheckDirty`. Choosing Yes attempts a
save and checks the flag again. Cancel stops the operation. The drag-and-drop
path opens the first dropped file directly.

## 5. Configuration

`AppSettings.Load` reads `settings.bin` beside the executable. The order of
the `BinaryReader` and `BinaryWriter` calls defines the format. The struct's
memory layout does not define the file. Missing or unreadable settings fall
back to defaults. Valid-looking but invalid field values may still reach
the UI. A failed settings write shows a message on close.

Settings contain window, font and view preferences. They contain no document
path, draft text or session list. A change to remember a file needs to
handle existing settings files and read-only install folders.

## 6. Windows integration

The app uses User32 for DPI setup and Rich Edit messages, and DWM for dark
title bars. `FormatRange` converts print bounds to twips. The form carries
the next character offset between pages and calls `FormatRangeDone` when
printing ends. The print and preview dialogs share a `PrintDocument`.

## 7. Runtime flow

- **Launch.** `Main()` constructs `NotepadForm` without arguments. The
  constructor creates the editor and print controls, loads preferences and
  can accept a path. The entry point never supplies one.
- **Open.** `OpenFile` reads the whole file synchronously with UTF-8 as the
  fallback, assigns text, chooses a syntax mode from the extension and
  clears the dirty flag. The encoding label is fixed.
- **Edit.** A timer delays highlighting after typing. Changing syntax mode
  or theme can trigger it immediately. The UI thread scans the whole buffer,
  changes selections to color matches, then restores the selection.
- **Save.** Save and Save As share one write operation, writing all text
  with `Encoding.UTF8`. Save As asks for a path and writes there. Only
  after a successful write do the document path, title, syntax mode and
  clean state change; the file is not reopened, so selection and undo
  history remain. Cancellation or a write error leaves the previous path,
  dirty state and buffer intact and shows one error.
- **Close.** After the dirty check succeeds, the form saves preferences.
  No document snapshot is written.

## 8. Controls

The [user guide](../README.md#usage--shortcuts) covers shortcuts. The form
creates menu bindings in its constructor. Find and Replace share a modeless
dialog. Find Next wraps and can match case. Go To is modal.

## 9. Feature parity

The [feature index](ROADMAP.md#7-feature-index) tracks DSN against the
[reference editors](ROADMAP.md#reference-editors). A menu entry alone
does not establish a working feature.

## 10. Known limitations and technical debt

| What can happen | Cause | Task |
|---|---|---|
| Dropping a file can lose unsaved edits. | The drop handler bypasses `CheckDirty`. | B1 |
| A valid Go To line closes the dialog without moving the caret. | `ShowGoTo` ignores the result and `LineNumber`. | E1 |
| Replace All can expand replacement tokens such as `$&` when Match case is off. | Only the case-insensitive branch uses regex replacement. | E2 |
| Opening and coloring large files can block input. | Reading, setting text and recoloring run on the UI thread. | P1, P2 |
| Saving can change file encoding and newline representation. | The document carries no original encoding or line-ending metadata. | E3 |

## 11. Glossary

- **Dirty** means the editor holds changes that have yet to be saved.
- **First input** means the first typed character appears in the intended
  document without a click. The [timing procedure](TOOLS.md#2-measuring-speed)
  checks that the character survives any remaining startup work.
- **Reopen** means read a named file from disk. **Recovery** means restoring
  unsaved text. They have separate privacy and storage implications.
