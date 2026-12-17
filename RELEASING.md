# RELEASING

DSN has no automated publication workflow. This is a manual checklist for
the maintainer. [Roadmap milestones](docs/ROADMAP.md#6-release-mapping)
describe readiness. They do not assign release dates.

## Versioning

Use a single release version across the project metadata, About dialog,
changelog, download name and tag (`vX.Y.Z`). The current About text is
hard-coded in `AboutDialog.cs`. The project file has no explicit version.
Reconcile those before tagging. Reserve patch increments for fixes.

## Checklist

1. Start from a clean checkout of the reviewed commit on Windows. Record
   `git rev-parse HEAD` and `dotnet --info`. Run the
   [engineering checks](docs/ENGINEERING.md#1-setup-and-commands).
2. Review [open checks](docs/TASKS.md#v-on-screen-checks) and the
   [timing results](docs/TOOLS.md#2-measuring-speed). Resolve data-loss
   issues and record any remaining limitations.
3. Move user-visible changes from Unreleased to a dated version in
   [CHANGELOG.md](CHANGELOG.md). Confirm the build and About versions.
   Build the final commit in a fresh output directory.

```powershell
$out = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
dotnet publish .\DamnSimple-WindowsNotepad\DamnSimple_WindowsNotepad.csproj -c Release -r win-x64 --self-contained false -o $out
```

4. For this example package, test on x64 Windows with the .NET 10 Desktop
   Runtime. Include the complete publish output, [LICENSE.txt](LICENSE.txt)
   and [NOTICE](NOTICE). Keep personal settings and sample documents out.
   Make the corresponding source for this build available with the release.
5. Follow the [signing policy](CODE_SIGNING_POLICY.md). Archive the package,
   hash it, then extract a fresh copy into a writable directory. Test launch,
   first input, save, reopen, print preview and settings persistence there.
6. After maintainer approval, tag the exact commit and publish the package,
   corresponding source, checksums, signing status, prerequisites and known
   issues together. Verify the published files against the recorded hashes.

## Recovering from a bad release

Flag the affected version, describe the impact and point users to a known
good build if available. Preserve the original tag. Issue a corrected version
and explain any recovery steps. Follow [SECURITY.md](SECURITY.md) for a
suspected compromise.
