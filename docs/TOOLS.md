# TOOLS

Use the [engineering checks](ENGINEERING.md#1-setup-and-commands) for builds.
Use this guide to reproduce editing problems and collect performance evidence.

## 1. Local tooling and scratch files

Run `dotnet --info` and `dotnet --list-sdks` in PowerShell. Check for a
10.x SDK. A Desktop Runtime by itself cannot build the project. Use the
Visual Studio debugger for breakpoints and a profiler or Windows Performance
Recorder for stalls.

To isolate settings, publish a private copy into a new temporary folder.
These commands also create a short Unicode file, a log and a long line.

```powershell
$lab = Join-Path $env:TEMP ("dsn-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path $lab | Out-Null
$app = Join-Path $lab 'app'
dotnet publish .\DamnSimple-WindowsNotepad\DamnSimple_WindowsNotepad.csproj -c Release --self-contained false -o $app
if ($LASTEXITCODE -ne 0) { throw 'Publish failed' }
$utf8 = [Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText((Join-Path $lab 'sample notes.txt'), "café`n東京`n", $utf8)
$line = "2026-01-01 12:00:00 INFO sample log entry`r`n"
[IO.File]::WriteAllText((Join-Path $lab 'sample.log'), ($line * 250000), $utf8)
[IO.File]::WriteAllText((Join-Path $lab 'long.txt'), ('x' * 1048576), $utf8)
Get-ChildItem -LiteralPath $lab -File | Select-Object Name, Length
$exe = Join-Path $app 'DamnSimple_WindowsNotepad.exe'
& $exe
```

Use Ctrl+O to open the samples in the current build. Save edits to a new
scratch copy for each run. Compare unchanged copies with `Get-FileHash`.
Use a fresh publish folder for a clean profile. Keep the working folder
path private if it contains your username.

## 2. Measuring speed

### What counts

**Startup latency** runs from process start to the first visible character
entered in the intended document. Record window appearance separately.
A window that takes focus late, drops text or replaces it after a slow load
fails the run. Log the failure even if the window appeared quickly.

**Open latency** runs from confirming Open to the first accepted edit in the
loaded file. This lets the current build participate before path arguments
work. Keep that series separate from launch measurements.

### Reproducible comparison

1. Record the Git commit, Release build type, SDK/runtime, Windows build,
   CPU, RAM, drive, power mode, display refresh rate and editor versions.
   Use local disposable files. Record sizes, encoding, line lengths, wrap,
   highlighting, restore settings and whether an existing process was reused.
2. Compare DSN, Windows Notepad and Notepad++ on the same machine outside
   the debugger. Time the executable directly. Exclude build and CLI
   overhead. Close all test instances between process launches without
   disturbing other users' sessions.
3. Separate a first launch after reboot from warm relaunches. Record each
   cold run separately. For warm runs use at least 20 trials per scenario.
   Rotate editor order. Use the same timing source and input method.
4. Test blank launch, explicit small-file open, last-file reopen and a
   missing remembered file. Mark unsupported cases as unavailable. Run
   the log and long-line cases separately with highlighting on and off.
5. Use a process-start trace and timestamped UI automation or a synchronized
   screen recording. Send a unique marker to the foreground test window as
   soon as it appears, without clicking. Check again after loading and
   coloring settle. Never send keys to an unrelated foreground window.
   Report timing resolution and input delay. Manual stopwatch results are
   estimates. `WaitForInputIdle` alone cannot confirm an edit.
6. For each warm series sort successful durations. Report the median and
   nearest-rank p95 (rank `ceiling(0.95 × count)`), successful trials and
   failures. Keep raw values. Repeat before and after under matching
   conditions. Investigate slow runs and record any setup changes.

### Editing and resource checks

Measure key-to-paint latency during a burst of typing and after a pause.
Scroll through the same region, find the final occurrence of a marker,
save a copy and verify the text. Record elapsed time for each operation,
peak working set, CPU during 30 seconds idle and time from Close to process
exit. Use identical contents on each run. Never trade missing text for
a better timing.

### Result template

| Revision or editor version | Scenario and file | Cold or warm | Successes / attempts | Median ms | p95 ms | First key retained | Notes |
|---|---|---|---|---|---|---|---|
| Record per run group | Include file bytes | Separate series | Include failures | Measured | Measured | Check after load | Link raw timings and setup |

## 3. Diagnosing a stall

- **Before first input**, trace `Main`, form construction, settings load,
  print dialog creation, handle creation and the first editor change.
- **While opening**, separate read time from assigning `Text` and changing
  `CurrentSyntaxMode`. Compare the same contents as `.txt` and `.log`.
- **After typing**, pause in `ApplySyntaxHighlighting` and inspect selection
  events and redraw. Compare with syntax highlighting turned off.
- **On close**, distinguish the dirty prompt, file write, settings write
  and shutdown. Reproduce with a fresh writable directory.

## 4. Reproducing a failed save

Create a scratch destination containing recognizable old text. In a second
PowerShell window, open that file with read sharing only. Keep the handle
open during Save As so the write fails but a read can succeed.

```powershell
$target = Read-Host 'Full path to the disposable destination'
$handle = [IO.File]::Open($target, 'Open', 'Read', 'Read')
try { Read-Host 'Try Save As in DSN, then press Enter to release the file' }
finally { $handle.Dispose() }
```

Check the original document path, dirty marker and new text in DSN, then
compare the target with its old contents. See [B2](TASKS.md#b-protect-unsaved-work).
