# Orphaned Testhost Holding `/tmp/dotnet.lock` (2026-12-08)

- On 2026-12-08, `verifier` timed out acquiring `/tmp/dotnet.lock` while trying to test `agy/1208-year-one-card`.
- Root cause: an earlier `dotnet test` run in `/home/antigravity/worktrees/n24-chaster-bursts` spawned a `CCP.Avalonia.Tests` testhost (PID 32670) that hung at 99% CPU for 9+ minutes and became reparented to PID 463. Because the child process inherited the open file descriptor to `/tmp/dotnet.lock`, every subsequent `flock /tmp/dotnet.lock` call blocked indefinitely (including `w-n24`'s follow-up test run PID 33643 and `verifier`).
- Mitigation applied on 2026-12-08: killed PID 32670 (`kill -9 32670`), which immediately unblocked PID 33643.
- Lesson for future commands: pass `flock -w 120 /tmp/dotnet.lock` and `--blame-hang-timeout 30s` to `dotnet test`, and if `flock` times out, inspect `fuser -v /tmp/dotnet.lock` / `lsof /tmp/dotnet.lock` for orphaned testhost processes.
