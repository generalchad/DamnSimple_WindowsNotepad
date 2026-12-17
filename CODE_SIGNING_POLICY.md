# Code signing policy

## Status

This repository has no configured signing step or designated certificate.
Treat a local build as unsigned unless you verify its signature. This page
describes checks for future distributions.

## What is signed

If signing is introduced, identify the signed executables and installers and
the expected publisher in the release notes. State which artifacts are
unsigned. Generate checksums after signing and packaging.

## Source and build provenance

Tie each download to a reviewed commit, tag and SDK version. Follow the
[release checklist](RELEASING.md). Keep a record of the final filenames,
SHA-256 values and any signing result with the release.

## Team roles and access control

The maintainer approves releases. Restrict signing credentials to authorized
release builds. Keep them out of pull request builds, developer checkouts,
source control, logs and archived build output.

## Key protection and revocation

Before enabling signing, document who controls the key and how to revoke it.
If compromise is suspected, stop signing, notify the maintainer privately,
identify affected releases and arrange revocation and replacement with the
issuer. Publish guidance for affected users.

## Verifying a download

Compare the SHA-256 value of the original download with the value in the
release notes. For a signed executable, also check the status and publisher
in PowerShell. Substitute the path to your file.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\DamnSimple_WindowsNotepad.exe
Get-AuthenticodeSignature -LiteralPath .\DamnSimple_WindowsNotepad.exe |
    Select-Object Status, SignerCertificate
```

A matching hash alone cannot identify a publisher. If a signature is
advertised, expect `Valid` and the stated publisher.

## Reporting issues

If the digest, signature or publisher differs from the release notes, leave
the file unopened and [report the discrepancy privately](SECURITY.md).
