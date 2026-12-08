# Dotnet Flock Gotcha (VBCSCompiler FD Inheritance)

Recorded 2026-12-08 during `agy19-small-hosts`.

## Problem
On 2026-12-08, `w-n2-launcher` reported (board #4) that running `flock /tmp/dotnet.lock dotnet test ...` caused an idle `VBCSCompiler` daemon to inherit the open lock file descriptor and hold `/tmp/dotnet.lock` after the command exited, blocking all other workers.

## Mitigation
- Always pass `--disable-build-servers` to `dotnet test` and `dotnet build` inside `flock /tmp/dotnet.lock`.
- If `/tmp/dotnet.lock` is ever stuck, run `dotnet build-server shutdown` to release inherited file descriptors.
