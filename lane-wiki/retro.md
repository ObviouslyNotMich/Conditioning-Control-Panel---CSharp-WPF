# Retrospective: Row 4 Worker Session (`s12-tutorial-monitor-card`, 2026-11-29)

- **Target session:** Row 4 Tutorial Monitor Card Worker (`d60c5455d0fd6de3914308cbb1090c05`), worktree `/home/antigravity/wt/s12-tutorial-monitor-card`, commit `e7a26bfae3025a6bdbcd1f63fee2f3d0a896c489` (branch `agy/s12-tutorial-monitor-card`, base `ab1886865d`).
- **Why this session:** Longest wall time of the lane (about 93 minutes, 08:28 to 10:02 local), 11 background task invocations, hit `/tmp/dotnet.lock` starvation, required coordinator intervention (`dotnet build-server shutdown`), hit an invalid MSBuild switch (`--no-dependencies` in `task-149.log`), hit a cross-thread UI test failure (`task-136.log`), and used a risky `-p:BuildProjectReferences=false` shortcut on its final green run (`task-153.log`), requiring the verifier to run a full Release rebuild.
- **Primary sources inspected:** Task logs under `/home/antigravity/.gemini/jetski/brain/d60c5455d0fd6de3914308cbb1090c05/.system_generated/tasks/` (`task-102.log`, `task-106.log`, `task-136.log`, `task-143.log`, `task-149.log`, `task-153.log`), live `lsof /tmp/dotnet.lock` capture (2026-11-29), and `.github/workflows/` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.

## Ranked Candidates for Environment Improvement

### 1. Automated tooling: lock-safe dotnet test wrapper (Severity: High)
- **What happened:** The worker brief gave `flock /tmp/dotnet.lock dotnet test ...` without `-o` or `--disable-build-servers`. When `dotnet test` ran under `flock`, detached `VBCSCompiler` processes inherited file descriptor `3r` on `/tmp/dotnet.lock` (observed on PID 44304) and held the lock for minutes after `dotnet test` exited. Both Row 2 and Row 4 stalled waiting on `/tmp/dotnet.lock`, and Row 4 had to run `dotnet build-server shutdown` (`task-143.log`) mid-session.
- **Improvement:** Put `flock -o /tmp/dotnet.lock dotnet test ... -c Release --disable-build-servers --filter "..."` as the canonical command in the lane setup and worker system prompt, or provide a 3-line wrapper script (e.g. `~/bin/dotnet-locked`) so no worker can omit `-o` or `--disable-build-servers`.

### 2. Automated checks: deterministic pre-verify guardrail script (Severity: High)
- **What happened:** Mechanical rules (diff under 300 lines, zero em/en dashes or exclamation marks in added lines, only the row's own entry edited in `docs/avalonia-parity.html`, never setting "verified", no `-p:BuildProjectReferences=false` hiding stale references) were checked manually by each worker and verifier. In `task-149.log`, the worker guessed `--no-dependencies` (`error MSB1001: Unknown switch`), then fell back to `-p:BuildProjectReferences=false` (`task-153.log`), forcing the verifier to redo a full Release rebuild to confirm `CCP.Avalonia` was rebuilt from `HEAD`.
- **Improvement:** Add a small deterministic check script run before commit and by the verifier that validates diff line count (`< 300`), banned punctuation in added lines, `docs/avalonia-parity.html` single-row/no-"verified" constraints, and runs the filtered test command without `-p:BuildProjectReferences=false`.

### 3. Tool economy: suppress pre-existing compiler warning flood during test runs (Severity: Medium)
- **What happened:** Every `dotnet test` invocation emitted 230 KB to 325 KB of pre-existing warnings (`task-102.log`: 324 KB, `task-136.log`: 325 KB, `task-153.log`: 232 KB, dominated by duplicate-using `CS0105` warnings across unrelated files). That noise buried actual failure output and increased log parsing cost.
- **Improvement:** Either clean up the pre-existing `CS0105` warnings in a dedicated chore PR or pass `-clp:ErrorsOnly` during red/green TDD loops, reserving warning checks for a single grep scoped to touched files before commit.

### 4. Navigation: one-line pointer for Avalonia headless test threading (Severity: Medium)
- **What happened:** After moving new tests into `TutorialMonitorDimTests.cs`, `task-136.log` failed 1 of 99 tests (`SmallDialogClampsCardToMonitorAndFlipsWhenClampingOverlapsTarget`) with `System.InvalidOperationException: The calling thread cannot access this object because a different thread owns it`, costing an extra 90-second rebuild-and-test cycle.
- **Improvement:** Include a short navigation pointer in the worker prompt or test directory notes naming `Tests/Shared/AvaloniaTestDispatcher.cs` so workers wrap Avalonia UI test code on the dispatcher thread on the first attempt.

### 5. Information access: coordinator pre-flight symbol and PR check before worker dispatch (Severity: Low-Medium)
- **What happened:** Two row descriptions drifted from `origin/sync/73-linux` (`ab1886865d`) and current open PRs: Row 1 referenced `ConscriptLockdownDose` (not yet merged to `sync/73-linux`, though Core `LockdownDoseRules` was already on base), and Row 3 claimed no listed PR implemented `RegisterArcademy` even though listed PR `#5770` added it and stacked PR `#5772` flipped `ArcademyExposed => true`.
- **Improvement:** Keep the coordinator's 10-second pre-flight check (`gh pr view` file lists plus `rg` on target symbols in `agy/base`) as a standard step before briefing workers so every worker starts with accurate pointers to base symbols and open PR overlaps.

## Related
- [index.md](index.md)
- [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md)
- [row4-tutorial-monitor-card.md](row4-tutorial-monitor-card.md)
