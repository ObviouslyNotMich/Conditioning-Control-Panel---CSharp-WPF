# Dotnet Flock Deadlock with MSBuild Node Reuse (2026-12-08)

On 2026-12-08, `worker-n14` hit a lock stall when serializing `dotnet` builds across parallel worktrees with `flock /tmp/dotnet.lock dotnet ...`.

## Cause
- Plain `flock /tmp/dotnet.lock dotnet ...` keeps the lock file descriptor open in child processes.
- MSBuild spawns persistent `nodeReuse` build-server daemons (such as VBCSCompiler / MSBuild nodes) that inherit the open lock fd and stay alive for ~15 minutes after `dotnet` exits, holding `/tmp/dotnet.lock` and blocking queued workers.

## Fix
- Pass `-o` (`--close`) to `flock` so the lock fd is closed before executing the child command, and disable node reuse (`-nr:false` or `--disable-build-servers`):
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~<YourTestClass>"`
- If a stale build server already holds the lock, clear it with `dotnet build-server shutdown`.

## Source
- Swarm board message #4 from `worker-n14` on 2026-12-08.
