# ENGINEERING

Start with [Contributing](../CONTRIBUTING.md) for setup and
[Context](CONTEXT.md) for how the application works.

## 1. Setup and commands

Run from the repository root in PowerShell on Windows with the .NET 10 SDK.

```powershell
dotnet --list-sdks
dotnet restore .\DamnSimple_WindowsNotepad.slnx
dotnet build .\DamnSimple_WindowsNotepad.slnx -c Release --no-restore
dotnet test .\DamnSimple_WindowsNotepad.slnx -c Release --no-build
git diff --check
git diff --cached --check
```

For application changes, build and exercise the affected paths with scratch
files. Record any warnings, failures and checks still pending. The sibling
`DamnSimple_WindowsNotepad.Tests` project holds automated xUnit tests; run it
with `dotnet test .\DamnSimple_WindowsNotepad.slnx -c Release --no-build`
alongside the scratch-file checks. A successful build or test run alone says
nothing about keyboard focus, preservation of edits or speed.

For documentation changes, review new files as well as the diff. Check
links, anchors, commands, task IDs and feature status against the tree.
Parse changed issue forms as YAML. Check both unstaged and staged whitespace
when applicable. An untracked file is absent from `git diff`.

## 2. Design priorities

1. **Model the decision first.** Keep the choice of document independent
   of form construction. Make success, cancellation and failure distinct.
2. **Use one path for one operation.** Open, drop and startup should share
   file handling. Apply the same protection whenever text could be replaced.
3. **Protect the user's text.** On failure, keep the buffer, selection,
   dirty state and previous save destination intact. Test with real failure
   cases in a disposable folder.
4. **Make the rules testable.** Use the compiler and tests for invariants.
   Explain constraints and trade-offs in the docs.

Speed is the first product priority. Measure launch through visible typing,
then test opening, scrolling, searching and saving. Keep optional work off
the path to the first edit. A faster window that drops a keystroke fails.

## 3. Architectural rules

- Keep WinForms control access on the UI thread. Compute expensive results
  separately where useful. Check that the document and revision still match
  before applying delayed results.
- Keep file decoding, save outcomes and startup choices testable without a
  window. Change the document's identity only after the operation succeeds.
- Treat paths, clipboard text, file contents and settings as untrusted input.
  Bound optional work. Preserve the ability to type if it fails.
- Keep native message constants and interop declarations near their callers.
  Pair native resource acquisition with cleanup even on exceptions.
- Measure a dependency's effect on startup, memory and packaging before
  adopting it. Keep the ordinary editing path usable offline.

## 4. Code style and comments

Follow the surrounding C# conventions. Use nullable annotations, descriptive
names, small event handlers and explicit ownership of timers and dialogs.
Keep generated resource changes separate from hand-written behavior.
Comments should explain a Windows constraint or a surprising choice.
Back performance claims with measurements.

## 5. Commits

Keep a task, its checks and related documentation in one logical commit.
Use an imperative subject with a type prefix and the task ID when applicable,
such as `fix: preserve unsaved edits on file drop (B1)`. Explain the risk
or reason in the body. Leave unrelated changes alone.

## 6. Gotchas

- The project folder uses a hyphen. The solution and project filenames use
  underscores. Editing a root C# file will have no effect on the application.
- `RichTextBox` selection changes trigger status updates. Measure highlighting
  with the status bar visible. Always restore redraw and selection.
- An error dialog does not tell the caller whether a save succeeded.
- Treat binary settings as a persisted format. Test old, missing, malformed
  and unwritable settings without changing a real profile.
- A wrapped display line can differ from a logical file line. Check both.

## 7. Documentation

Keep each fact in one place. Update it alongside the change and link to it
elsewhere. Leave lists of internal fields and constants in the source.

| Subject | Home |
|---|---|
| Current user experience and shortcuts | [README](../README.md) |
| Architecture, current behavior and limitations | [Context](CONTEXT.md) |
| Rules and checks | This guide |
| Diagnostics, samples and measurements | [Tools](TOOLS.md) |
| Decisions, milestones and feature status | [Roadmap](ROADMAP.md) |
| Open work and manual checks | [Tasks](TASKS.md) |
| Finished tasks and early history | [Archive](archive/README.md) |
| User-visible changes | [Changelog](../CHANGELOG.md) |
| Packaging, signing and private reports | [Releasing](../RELEASING.md), [Signing](../CODE_SIGNING_POLICY.md), [Security](../SECURITY.md) |
