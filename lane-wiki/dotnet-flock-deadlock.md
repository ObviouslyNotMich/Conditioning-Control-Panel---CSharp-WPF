# Recurring Problem: `flock /tmp/dotnet.lock` Deadlock via `VBCSCompiler`

Recorded 2026-11-29 during `agy/add-5892` and `agy/add-5867`.

## Root Cause
When `flock /tmp/dotnet.lock dotnet test ...` runs without `-o` (or without disabling Roslyn's shared compiler server), `dotnet` spawns `VBCSCompiler` and MSBuild persistent worker nodes which inherit the open `/tmp/dotnet.lock` file descriptor and stay alive for ~10 minutes after `dotnet test` exits. Every other worker waiting on `/tmp/dotnet.lock` stalls for 10 minutes until the compiler server idle-exits.

## Fix
Always run `dotnet` commands with:
```bash
flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false -nr:false --filter "FullyQualifiedName~<TestClass>"
```
- `-p:UseSharedCompilation=false` disables the `VBCSCompiler` daemon.
- `-nr:false` disables persistent MSBuild node reuse.
- Passing `--no-restore` on rebuilds and `--no-build` on pure test re-runs further reduces lock hold time (from minutes to ~20 s).
- Note: Do NOT use `flock -o` (which closes the lock fd before exec, releasing the lock early!). Use normal `flock /tmp/dotnet.lock` paired with `-p:UseSharedCompilation=false -nr:false`.
