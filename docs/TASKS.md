# TASKS

**Next delivery is M1, fast startup with safe file handling.** The first
three assignments are P1, B2 and T1. Work from the same starting revision.
P1 measures the unchanged executable while the other workers prepare their
changes. Do not wait for a complete performance comparison to fix data loss.

## Worker assignments

| Worker | Start now | Continue in order | Owns |
|---|---|---|---|
| 1. Performance and verification | [P1](#p-speed) and V1 | V3 after B1, V2 after S3c, S4 last | Release measurements, failure reproduction and evidence |
| 2. File handling and UI | [B2](#b-protect-unsaved-work) | B1 → S2b → S3a → S3b → S3c | `NotepadForm.cs`, `Program.cs` and integration tests for these paths |
| 3. Startup logic and tests | [T1](#t-test-setup) | S1 → S2a → S3d | Test setup, launch decisions, history storage and deterministic tests |

If only one worker is available, capture the P1 baseline and V1, then take
T1, B2, B1, S1, S2a, S2b, S3a, S3b, S3c, S3d and S4 in order. Run V3 after
B1 and V2 after S3c. Keep P2 and section E for M2. Do not start tabs,
recovery, plugins or an editor rewrite in M1.

### Handoffs

- **First checkpoint.** Worker 1 records the baseline revision and fixtures.
  Worker 2 owns the form throughout M1. Worker 3 alone edits the solution
  and creates the test project. B2 can start immediately. Add its automated
  checks against T1 once the test project is available.
- **Integration.** B1 follows B2 because a failed Save As must stop a drop.
  S2b needs B1 and S2a. S3a needs S1 and S2b. S3b needs S3a and P1's
  local-file timing. S3c needs S3b. S3d can start once S3b exposes the
  completion path. S4 needs S3c, S3d, V2 and V3, plus V4 if print setup changes.
- **Review.** Each worker names the revision, task ID, files changed,
  commands run, results and remaining checks. Keep test classes in separate
  files. When reconciling shared docs, preserve other workers' task updates.
  A worker without a Windows desktop can complete the automated portion and
  hand the exact on-screen steps to Worker 1. A pending check stays open.
- **Exit.** Use the [M1 criteria](ROADMAP.md#5-milestones). No lost
  keystrokes, wrong document, silent discard or uninvestigated slowdown.
  A missing comparison or untested failure path stays marked pending.

## How to work a task

1. Read the relevant [context](CONTEXT.md) and [engineering rules](ENGINEERING.md).
2. Reproduce the issue with generated or disposable documents. Note the
   current result and the behavior the task requires.
3. Keep the change focused. Identify unrelated issues under Found while working.
4. Use the file map and recipes below. Follow [locked decisions](ROADMAP.md#2-decisions-locked).
   Ask interactively with a recommendation if a product decision is missing.
5. Add repeatable checks. Record the command and result, or exact manual
   steps when a test harness is unavailable.
6. Run the [applicable checks](ENGINEERING.md#1-setup-and-commands) and
   update current behavior, feature status and user-facing changes.
7. Move completed items to [the task archive](archive/TASKS-done.md) with
   their ID, date and evidence in the same change. Never reuse an ID.
8. Put any outstanding on-screen verification in section V. Keep expected
   results separate from observed results.

## File map

Paths below are relative to [the application project](../DamnSimple-WindowsNotepad/).

| Change | Start here |
|---|---|
| Startup and file selection | `Program.cs`, `NotepadForm.cs` constructor and `OpenFile` |
| File safety | `CheckDirty`, `FileSave`, `FileSaveAs` and `NotepadForm_DragDrop` in `NotepadForm.cs` |
| Preferences | `AppSettings.cs` and the form's `LoadSettings` and `SaveSettings` |
| Input, coloring and printing | `CustomRichTextBox.cs` and the form's editor and print events |
| Find, replace and line jumps | `FindReplaceDialog.cs`, `GoToDialog.cs` and the calling form |
| Appearance and About | `ThemeRenderer.cs`, `ApplyTheme` and `AboutDialog.cs` |

### Recipes

- **Startup or file work.** Start with the [launch table](ROADMAP.md#startup-rules).
  Test success, cancel, denied access and late completion. Keep settings
  and sample documents isolated as described in [Tools](TOOLS.md).
- **Editing or presentation.** Check keyboard focus, selection, scroll
  position, undo and dirty state before and after the operation. Repeat
  with wrapping and highlighting enabled and disabled.
- **Documentation.** Follow [documentation ownership](ENGINEERING.md#7-documentation).
  Check links and verify current claims against the active project.

## P. Speed

- [ ] **P1. Establish the baseline (F-01, F-07, F-08). Worker 1, ready now.**
  1. Record `git rev-parse HEAD` before any application edits. Build that
     revision in isolation using [Tools](TOOLS.md#1-local-tooling-and-scratch-files).
     Preserve the executable, generated samples and hashes for S4. Do not
     switch another worker's checkout or time `dotnet run`.
  2. Run V1 and the [timing procedure](TOOLS.md#2-measuring-speed). Collect
     blank launch, Ctrl+O to first edit for the small sample, log and long
     line, typing after the highlighting delay, scroll, Find, Save, idle CPU,
     memory and exit. Add a unique final line to the search copy only.
  3. Compare blank launch and small-file open on Windows Notepad and
     Notepad++ using isolated profiles or a disposable Windows account.
     Record unavailable editors and unsupported cases explicitly. Do not
     change a user's default editor, session or saved preferences.
  4. Put the setup and summary in `docs/performance/M1-baseline.md` and
     sanitized per-trial data in `docs/performance/M1-baseline.csv`. Include
     editor/version, scenario, file bytes, trial, cold/warm, elapsed ms,
     marker retained and failure reason. Keep failed trials in the data.
  5. Give Worker 2 a proposed automatic reopen deadline based on the warm
     local sample, with the measurement and rationale. Separate time spent
     selecting a file in a dialog from actual loading. If the result is too
     noisy, repeat with an automated input source before choosing a deadline.

  **Done when** another worker can regenerate the samples, reproduce the
  measurements and recompute the summary. No timings may be inferred from
  code inspection. Retain unresolved comparisons as explicit follow-ups.

- [ ] **P2. Bound highlighting work (F-06, F-07). M2, after S4.**
  Profile `ApplySyntaxHighlighting` on a log, a long line and a plain text
  control. Separate regex cost from selection, status updates and redraw.
  Limit or defer the expensive work shown by the trace. Done when typing
  survives a pending pass, stale colors cannot reach a different file and
  timings show the effect with highlighting on and off.

## T. Test setup

- [ ] **T1. Add a repeatable test command. Worker 3, ready now.**
  1. From the repository root, create a sibling `DamnSimple_WindowsNotepad.Tests`
     xUnit project with the .NET 10 SDK. Target `net10.0-windows`, reference
     the active application project and add it to the existing `.slnx`.
     Keep all test dependencies in the test project. Expose internal logic
     to the test assembly only where needed.
  2. Replace the template test with a check of the existing
     `AppSettingsData` accessors. Toggle dark mode and word wrap independently.
     Verify one flag survives changes to the other. Do not call
     `AppSettings.Save` against the real executable directory.
  3. Provide a unique temporary directory per file test. Dispose streams
     before cleanup and remove only files created by that test. Do not
     require a desktop, network drive, printer, access changes or sleeps.
  4. Run restore, Release build and
     `dotnet test .\DamnSimple_WindowsNotepad.slnx -c Release --no-build`.
     Confirm discovery by checking the named test ran. Confirm the Release
     publish still contains only application dependencies.

  **Done when** the test passes from a clean build. Give Worker 2 the project
  path and command. Update [Engineering](ENGINEERING.md#1-setup-and-commands),
  [Context](CONTEXT.md#2-current-status) and the pull request checklist to
  reflect the new test command.

## B. Protect unsaved work

- [ ] **B2. Make Save As failure safe (F-09). Worker 2, ready now.**
  1. Trace `FileSave`, `FileSaveAs`, `CheckDirty` and every caller in
     `NotepadForm.cs`. In a disposable build reproduce the
     [locked destination case](TOOLS.md#4-reproducing-a-failed-save).
     Capture the title, original path, dirty flag, contents and selection.
  2. Give Save and Save As an explicit success, cancellation or failure
     result. Write to a local candidate path. Keep the current UTF-8
     behavior for now. Both commands should use the same write operation.
  3. Only after success update the path, title, syntax mode and clean
     state. Never call `OpenFile` merely to update highlighting. Preserve
     selection and undo history. Show one write error. Keep the old path
     and dirty buffer if the destination fails.
  4. In `CheckDirty` let Yes proceed only on success. No permits discard.
     Cancel aborts. Exercise New, Open and closing with an untitled dirty
     buffer, cancelled Save As, locked existing target and successful retry.
  5. With T1, add file tests using a temporary writable target and a target
     opened for reading with read sharing only. Assert text on disk and
     outcome. Cover cancel without showing a real dialog in the test.

  **Done when** a failed Save As cannot load stale disk text, retarget a
  future Save or authorize replacement. A successful Save As immediately
  uses the new filename and syntax mode. Hand the UI cases to V3.

- [ ] **B1. Guard file drops (F-10). Worker 2, after B2.**
  1. Trace `FileOpen` and `NotepadForm_DragDrop`. Validate the drop data
     before prompting. Ignore empty lists and non-file data. Preserve the
     current one-document rule by considering only the first dropped path.
  2. Share the dirty check with Open. Prompt once only. Do not read the
     incoming file when the user cancels or a requested save fails.
  3. Read the incoming text before replacing the editor state. On a failed
     read retain the prior text, path, selection and dirty state as they
     stand after any successful save. Keep an explicit error visible.
  4. Test the clean, Save, Discard, Cancel and failed-save outcomes. Repeat
     with a missing source, two dropped paths and a file with spaces.

  **Done when** Open and drop apply identical replacement rules and V3 has
  a reproducible build to check. Update the README warning after verification.

## S. Start directly in the editor

The [startup rules](ROADMAP.md#startup-rules) are the acceptance contract.
The following division of work keeps file selection, storage and UI behavior
independently testable. S2a and S2b implement the preference. S3a–S3d
integrate and verify it.

- [ ] **S1. Test the launch decision (F-02–F-05). Worker 3, after T1.**
  1. In a new `StartupDecision.cs` inside the app project, express the
     requested path, blank preference and remembered path as inputs.
     Return an explicit request, automatic reopen or untitled target.
     Keep the origin available so a failed explicit request cannot fall
     through to a different file. Keep this logic free of forms and I/O.
  2. Give an explicit argument priority regardless of preference. With
     no argument, respect Always start blank. Otherwise use the last
     successful path if present, falling back to Untitled. Treat empty
     or whitespace-only history as absent. Avoid trimming valid path data.
  3. In `StartupDecisionTests.cs` cross both preference values with an
     explicit path present or absent and history present or absent. Test
     a path containing spaces and Unicode. Include a failing explicit
     open with usable history and a failing automatic reopen. Both must
     select Untitled on failure. Only the former needs an error notice.

  **Done when** the test command passes and Worker 2 can call the same
  decision code in production without duplicating precedence in the form.

- [ ] **S2a. Persist the startup preference and path (F-04, F-05). Worker 3, after S1.**
  1. Add a small `StartupStateStore.cs` beside `AppSettings.cs`. Keep the
     existing binary preferences unchanged. Use a per-user file under
     `%LOCALAPPDATA%\DamnSimpleNotepad` and accept a test directory. Store
     only the preference and last successful absolute path. Never store text.
  2. Read missing or malformed state as no history with reopen enabled.
     Skip any attempt to open the remembered path in blank mode. Switching
     to blank clears the path. Switching back does not resurrect it.
  3. Write a temporary file alongside the destination and replace it only
     on success. Clean up only the temporary file this operation created.
     Surface persistence failure to the caller without interrupting editing.
     Preserve the existing preferences if the update fails.
  4. Test absent, corrupt, truncated, Unicode and inaccessible state plus
     switching modes and an interrupted write. Use the injected directory.
     Verify no document content or second path is present on disk.

  **Done when** a new store instance reads the expected preference and path,
  all failure cases leave the app usable and the old `settings.bin` still
  loads unchanged. Give Worker 2 the read and write interfaces and update
  the scratch-profile instructions in [Tools](TOOLS.md).

- [ ] **S2b. Connect the preference and successful file operations (F-04, F-05). Worker 2, after B1 and S2a.**
  1. Add a checkable **Always start blank** item to the existing menus in
     `NotepadForm.cs`. Initialize it from the stored preference without
     triggering an accidental write. The first-run value is unchecked.
  2. On a change persist immediately. Clear history when enabled and stop
     recording paths until disabled. Report a failed preference write without
     taking focus or claiming the choice will persist.
  3. Record the path after a successful Open, drop, Save or Save As while
     reopen is enabled. Ignore New, Cancel, failed reads, failed writes and
     closing an unsaved note. Opening a file explicitly remains allowed
     while blank mode is on. Avoid rewriting unchanged state on launch.
  4. Check the sequence open A, save as B, fail to open C, create a new
     note, discard it, restart. The stored path should still be B. Repeat
     with blank mode on and verify there is no stored path.

  **Done when** the stored preference and path match that sequence and a
  failed history write cannot turn a successful document save into failure.

- [ ] **S3a. Wire explicit open and focus (F-02, F-03). Worker 2, after S1 and S2b.**
  1. Let `Program.Main` receive the OS-parsed arguments. Use the first
     supplied file path for this single-document milestone. Preserve quoted
     spaces and Unicode. Resolve relative input against the launch directory.
     Do not join arguments or invoke another process.
  2. Use S1 to select the launch target. Give the created editor focus on
     first display. Preserve ordinary blank launch. Handle explicit opens
     through the same successful document setup as File → Open.
  3. On missing or inaccessible explicit input keep an editable Untitled
     buffer and show a nonmodal error that does not steal focus. Never
     create the requested file silently or reopen another document.
  4. Exercise the published executable with no arguments, a quoted path,
     a relative path, a missing path and a Unicode path. Check explicit
     priority with history A and requested B in both preference modes.

  **Done when** the requested file or safe blank is active without a click.
  Check title, syntax mode, clean state before typing and dirty state after.
  File associations and registry changes are outside this task.

- [ ] **S3b. Bound automatic reopen (F-04). Worker 2, after S3a and P1.**
  1. Use the recorded P1 deadline for an automatic read. Keep path probes,
     existence checks and slow disk reads off the UI thread. Use one read
     per request. Handle a missing file, locked file, directory and
     inaccessible drive without a blocking dialog.
  2. Bind pending work to the launch request and original buffer revision.
     Invalidate it on timeout, user edit, New, another open or closing.
     On the UI thread verify the request is still current and the buffer
     unchanged before applying any result. Cancellation alone is insufficient.
  3. If automatic reopen fails or expires, leave a focused Untitled buffer.
     A delayed result may offer a separate open but must never overwrite
     typing. Apply the same stale-result protection to pending explicit
     reads. Keep an explicit failure distinguishable from silent fallback.
  4. Let tests supply a controlled read and timeout signal. Ensure completion
     after close cannot access disposed controls. Do not delay shutdown
     waiting for an unavailable drive.

  **Done when** a local remembered file reopens and a slow read can neither
  freeze the editor nor replace a user edit. Hand the completion path to S3d.

- [ ] **S3c. Reduce time to first input (F-01, F-02). Worker 2, after S3b.**
  1. On the candidate build, trace `Main` through the first accepted key
     for blank, explicit and remembered launches. Compare with P1. Separate
     form construction, settings, handle creation, disk read, control text
     assignment, highlighting and time waiting for focus.
  2. Address the largest measured avoidable delay first. If print setup
     dominates, create the shared `PrintDocument` and dialogs on first use.
     Wire each event once, preserve page settings across commands and
     dispose the resources with the form. Run V4. If syntax coloring
     dominates, allow the first paint and input before applying colors,
     checking document identity and selection on completion.
  3. Compare each change separately with the same release configuration
     and samples. Keep a change only if the improvement is repeatable
     and no keyboard, print or file handling regression appears. If the
     trace shows no meaningful avoidable delay, record the results instead
     of adding speculative changes.
  4. Verify the first typed character remains visible after deferred work.
     Move focus to the menu or Find during startup and confirm a delayed
     callback cannot steal focus. Give Worker 1 the candidate revision,
     timing comparison, deadline and any remaining concerns.

  **Done when** V2 can run against a stable build. Update current behavior,
  launch examples, privacy notes and the Unreleased entry to match verified
  results. Leave M1 open until S4.

- [ ] **S3d. Test stale completions (F-02–F-05). Worker 3, after S3b.**
  Drive the production completion logic with controlled pending reads.
  Resolve a read normally, after timeout, after typing, after typing and
  undoing, after New, after another Open and after close. Complete two reads
  in reverse order. Check buffer, title, path, dirty state, history updates
  and error outcome. Include a read exception after cancellation. Avoid
  sleeps, real network paths and a second implementation of startup rules.

  **Done when** each test is deterministic and only the current untouched
  request can apply its result. Report any remaining UI-only checks under V2.

- [ ] **S4. Verify the speed and safety result (F-01, F-08). Worker 1, after S3c, S3d, V2 and V3.**
  1. Repeat P1 on the same machine with the same fixtures, editor versions
     and measurement method. Add explicit small-file launch, last-file
     reopen, forced blank and unavailable history. Mark genuinely new
     scenarios as having no previous DSN timing.
  2. Record the raw data and report as `docs/performance/M1-candidate.csv`
     and `docs/performance/M1-candidate.md`. Include median and p95 deltas
     for matched trials, memory, CPU, shutdown, all failed inputs and
     the chosen deadline. Link the results from the roadmap.
  3. Recheck any slower case with alternating baseline and candidate runs.
     Record the likely cause, supporting trace and follow-up task if it
     persists. Never average away lost text or a wrong-file launch.

  **Done when** each M1 criterion has supporting evidence or a named blocker.
  Leave M1 open if a startup row fails, any text is lost or the slowdown
  is unexplained.

## E. Everyday editing

- [ ] **E1. Make Go To move the caret (F-16).** Consume the accepted
  `LineNumber` in `ShowGoTo`. Navigate to the logical line, scroll it into
  view and focus the editor. Check first, last and wrapped lines. Invalid
  input and Cancel must leave the selection unchanged.
- [ ] **E2. Keep Replace All literal (F-14).** Use literal replacement
  semantics with Match case on and off. Verify `$&`, `$$`, backslashes,
  empty replacement and repeated matches. Compare with Replace one.
- [ ] **E3. Test file round trips (F-23).** Generate UTF-8 with and without
  BOM, UTF-16 with BOM, CRLF, LF, CR and no-final-newline samples. Compare
  bytes before and after saving an unchanged copy. Record losses and use
  the failing cases to guide preservation of encoding and line endings.
- [ ] **E4. Handle external changes (F-33).** Track the opened file's disk
  state. Test deletion, replacement and read-only changes before saving.
  Done when the user can cancel or save elsewhere without losing edits or
  silently overwriting newer disk content.

## V. On-screen checks

Worker 1 records the candidate revision, setup, observed behavior and
pass or fail for each row. All checks below are pending. Use disposable
files A and B with distinct first lines, plus an unavailable path C. Use an
isolated profile. Never test a failed save with a user's original file.

- [ ] **V1. Current build, with P1.** Launch without a click and type `abc`.
  Check focus, exact text, dirty marker, Ctrl+S, Ctrl+O and Cancel on close.
  Toggle dark mode, wrapping and highlighting. Close and verify persisted
  preferences. Record the existing behavior even if a later task will fix it.
- [ ] **V2. Startup, after S3c.** Run each row below with a fresh process.
  Reset history to the stated value between trials. Type `x` immediately
  when the editor appears, then `y` after loading and highlighting settle.
  Verify both characters occur exactly once, in order, in the same buffer.
  Check the title, save destination and dirty marker without saving. A
  blank fallback must have no save path. Cancel any Save As dialog.
- [ ] **V3. File replacement, after B2 and B1.** Run the second table through
  both Open and drop unless the row states otherwise. Start each trial with
  A open and a unique unsaved line. Verify the path and disk contents after
  each trial. Repeat with an untitled buffer to exercise Save As.
- [ ] **V4. Print and layout.** If S3c changes print setup, run before S4.
  Preview a multi-page scratch file twice. Check page breaks, last page,
  cancelled print, zoom and readable dialog labels at different display
  scales. Launch again to check that opening the print dialogs did not
  change the startup target.

### V2 launch matrix

| Requested | Stored state | Expected active document and focus |
|---|---|---|
| None | First run or corrupt history | Untitled, ready to type |
| None | Reopen A | A with original text intact |
| None | Always start blank, stale A | Untitled, no attempt to open A |
| B | Reopen A | B, regardless of A |
| B | Always start blank | B, no history recorded |
| C | Reopen A | Untitled with a nonmodal failure notice, never A |
| None | Reopen C | Untitled with no blocking prompt |
| None | Reopen A with a simulated read beyond the deadline | Untitled keeps both keys after the late completion |
| B with spaces and Unicode | Relative path from the launch folder | The requested B with its complete filename |

Also force a late completion after New, after opening B and after closing
the window. Verify no stale data, error dialog or lingering process. Run
the simulated cases with S3d's controlled reader if a local delay cannot
be reproduced on the desktop.

### V3 replacement matrix

| Action | Expected result |
|---|---|
| Cancel the dirty prompt | A remains dirty and unchanged. |
| Choose Yes and cancel Save As | Original buffer stays dirty. No second file opens. |
| Choose Yes with a locked save destination | One error, original path and dirty text retained, destination unchanged. |
| Choose Yes and save successfully | Saved text is on disk. B opens clean. |
| Choose No and open B | B opens clean. A on disk retains its prior contents. |
| Choose No and try an unreadable file | Read fails. Original edits remain available. |
| Drop B and C together | Only B is considered. The dirty prompt appears once. |

Repeat the locked-target case from File → Save As and from the close
prompt. Release the lock and retry. Check that a successful Save does
not reopen the file or reset the selection.

## Found while working

Record new findings here with a reproduction and the affected method.
Move confirmed work into the relevant section with a fresh ID.
