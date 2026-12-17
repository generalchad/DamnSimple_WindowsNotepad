# Security policy

## Supported versions

Check the current source when reporting a problem. Include the exact commit
or build you tested. There is no published maintenance schedule for older
builds in this repository.

## Reporting a vulnerability

Please keep vulnerability details out of public issues and pull requests.

1. Use [GitHub private reporting](https://github.com/generalchad/DamnSimple_WindowsNotepad/security/advisories/new)
   if enabled. If unavailable, use a private contact listed on the
   [maintainer's profile](https://github.com/generalchad). If neither is
   available, request a private channel in an issue without disclosing the flaw.
2. Include the DSN revision, Windows build, required access, impact and the
   smallest safe reproduction. Describe the file format and size. Use generated
   text in place of private files.
3. Mention any workaround. Coordinate disclosure with the maintainer while a
   fix is being assessed.

## What to expect

Maintainers should reproduce the issue with disposable files, assess which
builds are affected and agree on a disclosure plan with the reporter. Record
the fix and any user action in the [changelog](CHANGELOG.md) when public.

## Scope

Report unexpected file access, writes outside the chosen destination,
disclosure of private text or paths, unsafe handling of untrusted files and
tampered release artifacts. Ordinary UI and performance bugs can go through
the [issue tracker](https://github.com/generalchad/DamnSimple_WindowsNotepad/issues).

## Privacy

The current application stores display preferences beside the executable.
It has no built-in telemetry or update client. A future last-file preference
would store a path. The [startup plan](docs/ROADMAP.md#2-decisions-locked)
covers how to opt out. Review screenshots, traces and dumps for document
contents, usernames and paths before sharing.
