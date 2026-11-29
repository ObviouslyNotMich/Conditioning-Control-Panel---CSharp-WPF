# `flock /tmp/dotnet.lock` & `VBCSCompiler` FD Inheritance

Discovered on 2026-11-29 during `Worker add-5887` and confirmed via `lsof /tmp/dotnet.lock` on 2026-11-29:

- Plain `flock /tmp/dotnet.lock dotnet test ...` passes the open lock file descriptor to child processes.
- MSBuild spawns a background `VBCSCompiler` server that stays alive for ~10 minutes and inherits the lock FD, blocking every other worker/verifier waiting on `/tmp/dotnet.lock`.
- Fix for all subsequent worker and verifier briefs: always pass `-o` (`--close`) to `flock` and `-p:UseSharedCompilation=false` to `dotnet`:
  ```bash
  flock -o /tmp/dotnet.lock dotnet test <csproj> -c Release -p:UseSharedCompilation=false --filter "..."
  ```
- Also worth including in `retro.md` as an environment friction lesson.
