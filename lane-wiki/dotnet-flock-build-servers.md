# Lesson: `flock /tmp/dotnet.lock` and Detached Roslyn Build Servers (2026-11-29)

- **Problem observed (2026-11-29):** Running `flock /tmp/dotnet.lock dotnet test ...` without `-o` or `--disable-build-servers` lets `dotnet` spawn a detached `VBCSCompiler` / MSBuild server that inherits the open file descriptor for `/tmp/dotnet.lock`. Even after `dotnet test` exits, `VBCSCompiler` stays alive for ~10 minutes and holds the flock, stalling queued workers and verifiers.
- **Confirmed via `lsof /tmp/dotnet.lock`:** `VBCSCompiler` (PID 44304) held FD `3r` on `/tmp/dotnet.lock` alongside `flock` and `dotnet`.
- **Fix / convention:** Always serialize dotnet invocations with:
  ```bash
  flock -o /tmp/dotnet.lock dotnet test ... -c Release --disable-build-servers --filter "..."
  ```
  (`-o` closes the lock fd before exec, and `--disable-build-servers` prevents persistent Roslyn/MSBuild server processes from outliving the command). If an earlier command omitted those flags, run `dotnet build-server shutdown` once the build finishes to release any inherited lock fd.
- **Related:** [setup.md](setup.md), [row1-lockdown-dose-pulse.md](row1-lockdown-dose-pulse.md), [index.md](index.md).
