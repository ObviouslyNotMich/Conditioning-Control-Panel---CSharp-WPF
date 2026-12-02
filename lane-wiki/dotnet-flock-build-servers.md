# Friction: VBCSCompiler Holding /tmp/dotnet.lock

Recorded on 2026-12-01 during lane `agy6-shell-small-n2` (first observed by worker `5e23e5574022aa5759e705a46ed940c3` on `s14-banner-timers-dispose` and confirmed via `fuser -v /tmp/dotnet.lock`).

## Cause
Running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`) or `--disable-build-servers` lets `dotnet` spawn a persistent background `VBCSCompiler` (Roslyn server) that inherits the open file descriptor for `/tmp/dotnet.lock`. After `dotnet test` exits, `VBCSCompiler` stays alive for up to 10 minutes holding the exclusive lock and blocking every subsequent `flock /tmp/dotnet.lock` caller across all worktrees.

## Fix
Always invoke serialized builds and tests with both `flock -o` (sets `FD_CLOEXEC` before exec) and `--disable-build-servers`:

```bash
flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~<YourTestClass>"
```

If an orphaned build server is already holding the lock, run `dotnet build-server shutdown` to release it cleanly.
