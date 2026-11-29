# Dotnet Serialization and Lock-Leak Incidents (2026-11-29)

## Incident 1: Orphaned Baseline Broad Filter
- On 2026-11-29, the coordinator ran a broad baseline test command (`flock /tmp/dotnet.lock dotnet test ... --filter "FullyQualifiedName~Leash"`) on `agy/base` (`ab1886865d`).
- After compiling `CCP.Avalonia.Tests.dll`, `vstest`/`testhost` hung during execution and the harness timed out the background command at 10 minutes (exit `-1`), leaving the child process tree (`PID 5255`, `5287`, `12565`, `12592`, `12787`) alive and still holding `/tmp/dotnet.lock`.
- Coordinator terminated those PIDs to unblock the worker queue.

## Incident 2: VBCSCompiler Inheriting `/tmp/dotnet.lock`
- On 2026-11-29, worker `s12-leash-ask-snap-photo` (`5ba29090c70ff4ce980464e6eb211a6c`) diagnosed why `/tmp/dotnet.lock` stayed blocked after `s12-leash-drawer-owner`'s first build finished: plain `flock /tmp/dotnet.lock dotnet ...` keeps the lock file descriptor open across `exec`, so Roslyn's persistent build server `VBCSCompiler` (PID `16599`) inherited the fd and held `/tmp/dotnet.lock` for its idle lifetime (~10 minutes) after `dotnet` exited.
- Coordinator killed idle `VBCSCompiler` and instructed all workers and future verifier runs to use:
  `flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false`
- Why both flags:
  - `flock -o` (`--close`) closes the lock fd in the child process before `exec`, while the parent `flock` process holds the lock strictly until the child exits.
  - `-p:UseSharedCompilation=false` avoids spawning a persistent `VBCSCompiler` daemon on this 2-CPU / 8 GB machine.
- Also always filter `dotnet test` to a single test class (never broad `FullyQualifiedName~Leash`).
