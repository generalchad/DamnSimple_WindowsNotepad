# AGENTS.md

Damn Simple Notepad (DSN) is a C# Windows Forms text editor on .NET 10.
Human contributors start with [Contributing](CONTRIBUTING.md).
The [engineering rules](docs/ENGINEERING.md) apply to everyone.

## Directive 1. Protect user work

Ask before destructive actions. Say which files, settings or history would be
lost. Never discard someone else's changes or use real documents for tests.
Use a disposable build directory for settings experiments. DSN writes
`settings.bin` beside the executable.

## Directive 2. Ask questions interactively

When a decision affects the user and the project does not settle it, use the
interactive question tool if available. Put the recommended option first and
explain why. Record the answer in the relevant document. Resolve routine
details from the code and existing decisions.

## Read first

1. [Tasks](docs/TASKS.md) gives the next work, file map and on-screen checks.
2. [Engineering](docs/ENGINEERING.md) gives the checks and design rules.
3. [Context](docs/CONTEXT.md) explains current behavior. The
   [roadmap](docs/ROADMAP.md) records decisions, priorities and feature status.
   The archive is historical.

## Non-negotiables

- Work in `DamnSimple-WindowsNotepad/` for application changes. The root
  C# files are outside the project.
- Protect time to first input. Keep the caret in the editor, preserve unsaved
  text and never let a late file read replace new typing.
- Run the applicable [checks](docs/ENGINEERING.md#1-setup-and-commands).
  Report skipped checks and failures accurately.
- Keep each task and its documentation together. When committing, use one
  logical change per commit and retire completed task IDs.
- Leave unverified visual behavior in [section V](docs/TASKS.md#v-on-screen-checks)
  with steps and expected results.

## Tooling

[Tools](docs/TOOLS.md) covers build diagnostics, disposable test files and
timing. Use Release builds outside the debugger for measurements.
