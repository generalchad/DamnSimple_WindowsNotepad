# Contributing to Damn Simple Notepad

Bug reports, measurements, documentation and code are welcome. Please follow
the [Code of Conduct](CODE_OF_CONDUCT.md).

## First 15 minutes

1. [Build and run DSN](README.md#build-from-source) on Windows. Use a scratch
   document. Type before clicking the editor and check where the text lands.
2. Read the [file map](docs/TASKS.md#file-map). The project lives inside
   `DamnSimple-WindowsNotepad/`. The C# files beside the solution are outside
   the build.
3. Check the [worker assignments](docs/TASKS.md#worker-assignments).
   **T1** is a good first task for someone comfortable with .NET tests.
   The [roadmap](docs/ROADMAP.md) explains why startup and file safety come first.
4. Run the [checks for your change](docs/ENGINEERING.md#1-setup-and-commands)
   and record what you observed.

## Reporting bugs and asking for features

Search [existing issues](https://github.com/generalchad/DamnSimple_WindowsNotepad/issues)
first. Include the commit or About version, Windows build, exact steps, expected
behavior and what happened. For slow operations, include file size, longest
line, local or network storage, highlighting and wrap settings. A small
generated sample is often enough. Remove private text and paths.

For feature requests, describe the task you want to finish and what slows you
down. A comparison with another editor helps when it includes the keystrokes.
Use the [private reporting instructions](SECURITY.md) for vulnerabilities.

## Finding something to work on

[Tasks](docs/TASKS.md) describe individual changes. [Context](docs/CONTEXT.md)
explains today's code. [Tools](docs/TOOLS.md) gives repeatable checks for
startup and editing. A roadmap item marked **Candidate** still needs a scope
decision before implementation.

## Making a change

- Keep a pull request focused on one task. Cite its ID or the issue.
- Preserve unsaved text and keyboard focus. Exercise both success and cancel
  paths with disposable files.
- Include before and after results for work that affects speed. Describe
  anything that still needs an on-screen check.
- Update the [relevant docs](docs/ENGINEERING.md#7-documentation) alongside
  the change. Review the diff for settings, test documents and build output.

## Licensing

Contribute only work you have the right to share under the
[project license](LICENSE.txt). Identify the source and license of any
third-party material you propose to include.
