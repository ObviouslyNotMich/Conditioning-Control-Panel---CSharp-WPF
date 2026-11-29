# Recurring Problem: `flock /tmp/dotnet.lock` Deadlock via `VBCSCompiler`

Dated: 2026-11-29 (discovered during `agy-s20-free` parallel worker runs for `s20-browser-fullscreen-screen` and `s20-lang-relabel`).

## Root cause
Running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`) leaves the lock file descriptor open in the child `dotnet` process. `dotnet` spawns background build servers (`VBCSCompiler` / MSBuild reuse nodes) that inherit the open fd and outlive `dotnet test`, holding an exclusive `WRITE` lock on `/tmp/dotnet.lock` indefinitely and deadlocking every subsequent `flock /tmp/dotnet.lock` caller.

## Fix
1. Always invoke `flock` with `-o` (`--close`) AND pass `--disable-build-servers` to `dotnet`:
   ```bash
   flock -o /tmp/dotnet.lock dotnet test <proj> -c Release --disable-build-servers --filter "FullyQualifiedName~<Class>"
   ```
2. If an older invocation already leaked a build server onto the lock fd, clear it with `dotnet build-server shutdown`.
