# TASKS DONE

Move completed work here from [Tasks](../TASKS.md) in the change that
finishes it. Append the checked item with its original ID, date, outcome,
verification evidence and any remaining section V check. Keep retired IDs
unique so `git log --grep='(B1)'` can find an implementation later.

No numbered work items predate this register. See the
[progress log](ROADMAP-progress-log.md) for earlier changes.

## 2026-12-17

Baseline revision `2234504` (`2234504b9bef35386396a538982a37e2615eec93`),
version `0.0.1`. Evidence: [M1 baseline report](../performance/M1-baseline.md)
and [per-trial data](../performance/M1-baseline.csv).

- [x] **P1. Establish the baseline (F-01, F-07, F-08).** Worker 1.
  Recorded sanitized setup, fixture sizes and hashes, 120 trials and summary
  tables for DSN and Notepad++. DSN blank warm launch median 282.40 ms
  (p95 294.90 ms) versus Notepad++ 379.38 ms (p95 392.10 ms). DSN
  `sample.log` open with highlighting off median 1898.40 ms; highlighting
  on hung past 15 s in 0/2 trials. Save wrote 10,500,003 bytes for the
  10,750,000-byte CRLF input. Proposed S3b automatic reopen deadline:
  500 ms. Retained follow-ups: post-reboot cold launch, Windows Notepad in
  an isolated disposable account, and large-log highlighting in P2/M2.
- [x] **V1. Current build, with P1.** Worker 1. Verified focus on
  `RICHEDIT50W` without a click, exact `abc` text, dirty marker, Ctrl+S,
  close Cancel, Ctrl+O, and persistence of word wrap, syntax highlighting
  and dark mode after relaunch. Observed baseline Save As reloaded the file
  and reset the caret to index 0, so typing `d` afterward produced `dabc`;
  tracked in B2.
- [x] **T1. Add a repeatable test command.** Worker 3. Added the sibling
  xUnit project `DamnSimple_WindowsNotepad.Tests/DamnSimple_WindowsNotepad.Tests.csproj`
  to `DamnSimple_WindowsNotepad.slnx`, exposed internals to the test assembly
  and added `TempTestDirectory` plus `AppSettingsDataTests`. Ran
  `dotnet restore .\DamnSimple_WindowsNotepad.slnx`,
  `dotnet build .\DamnSimple_WindowsNotepad.slnx -c Release --no-restore` and
  `dotnet test .\DamnSimple_WindowsNotepad.slnx -c Release --no-build --logger "console;verbosity=detailed"`;
  four named tests were discovered and all four passed. The Release build
  succeeded with one pre-existing nullable warning in `ThemeRenderer.cs`.
  Updated Engineering, Context and the pull request checklist.
- [x] **B2. Make Save As failure safe (F-09).** Worker 2. Added
  `DocumentFileSaver.cs` with explicit saved, cancelled and failed outcomes
  and a shared dirty-prompt decision. Updated `NotepadForm.cs` so Save and
  Save As share one write path, update path, title, syntax mode and clean
  state only after success, and never reopen the file after Save As.
  Updated `CustomRichTextBox.cs` to clear stale syntax colors when the mode
  returns to None and to restore redraw and selection on exceptions. Added
  `DocumentFileSaverTests.cs` covering UTF-8 writes, locked-target failure
  and retry, cancellation, Save path selection and dirty-prompt outcomes.
  Ran restore, Release build and the detailed test command; all 16 tests
  passed, including the 12 new `DocumentFileSaverTests` cases. Files
  changed: `DamnSimple-WindowsNotepad/DocumentFileSaver.cs`,
  `DamnSimple-WindowsNotepad/NotepadForm.cs`,
  `DamnSimple-WindowsNotepad/CustomRichTextBox.cs`,
  `DamnSimple_WindowsNotepad.Tests/DocumentFileSaverTests.cs`,
  `docs/CONTEXT.md`, `docs/ROADMAP.md`, `CHANGELOG.md`, `docs/TASKS.md`,
  `docs/archive/TASKS-done.md`. Full V3 on-screen matrix remains pending
  in section V.
