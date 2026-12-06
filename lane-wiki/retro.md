# Retrospective: worker-b Session (2026-12-05)

Target session: `worker-b` (`670386773522eb5c6f77038c8e6aa0e2`, branch `agy/s21-leaks-shell-b`, commit `0775e35e757ba861e6e9ea35bcdbd09d02a294a8` stacked on `f7e3a282d3fe80d7642e97b0bd0de76a5b7cc0d2`).

Why this session was selected: `worker-b` took ~40 minutes across 11 background test tasks (`task-62` through `task-152`), compared to `worker-a` (~32 minutes across 4 tasks) and `scout` (~13 minutes, 0 builds). Both rows passed verifier on the first attempt with zero blocking issues, but `worker-b` hit substantial test-runner friction and redundant builds.

## Findings (Ordered by Severity)

### 1. Tool Economy and Test Isolation: Broad Regression Filters Triggered Unrelated Hang and 847 MB Core Dump
- Evidence: In `worker-b` `task-113`, `task-124`, and `task-128`, running unfiltered class regressions on `ChasterBillTests` executed `ChasterBillTests.LeashCutRefreshesBalanceRunAndOpenReceipt`, which exceeded VSTest's 25 s blame-hang window, wrote an 847 MB hang dump (`/tmp/.../dotnet_38124_20261206T064217_hangdump.dmp`), aborted the testhost, and wasted ~15 minutes across 4 retries before `worker-b` narrowed the filter to the 4 exit-bill test methods (`task-139`, all 4 passed in 78 s). Separately, in `worker-a` `task-113`, running 4 broad regression classes ran 80 tests and took 7 min 9 s on 2 CPUs.
- Environment fix:
  - Document method-level regression filtering and `--no-build` in `setup-and-conventions.md` (and worker briefs): run `--filter "FullyQualifiedName~<TargetTestClass>"` for the new tests, and only targeted method filters with `--no-build` for existing `MainShellWindow` regression tests on 2-CPU hosts.
  - Set `VSTEST_ARTIFACTS_DIRECTORY=/tmp/vstest-artifacts` (avoiding the missing `/run/user/1001` fallback error) and avoid running `ChasterBillTests.LeashCutRefreshesBalanceRunAndOpenReceipt` under short blame timeouts on 2-CPU VMs.

### 2. Tool Economy: `flock` Without `-o` Allowed `VBCSCompiler` to Inherit `/tmp/dotnet.lock`
- Evidence: On 2026-12-05, `worker-a` ran `flock /tmp/dotnet.lock dotnet test ...`, and Roslyn's background `VBCSCompiler` server inherited the open lock file descriptor, risking lock contention across subsequent `dotnet` invocations until `worker-a` switched to `flock -o /tmp/dotnet.lock`.
- Environment fix: Already ingested into `~/lane-wiki/setup-and-conventions.md` on 2026-12-05; every worker and verifier brief after Row A used `flock -o /tmp/dotnet.lock` (or alternatively `-p:UseSharedCompilation=false` if lock isolation is ever needed without `-o`).

### 3. Tool Economy: Unnecessary Rebuilds Across Consecutive Test Runs and Worktrees
- Evidence: In `worker-b`, `task-91` and `task-105` both rebuilt `CCP.Avalonia.Tests` (emitting ~648 lines of pre-existing analyzer/AVLN3001 warnings each time) before `worker-b` adopted `--no-build` in `task-134` through `task-152`. In addition, each fresh git worktree starts with empty `bin/` and `obj/` folders, paying a full Release compile (~3 minutes on 2 CPUs) per worktree.
- Environment fix:
  - Pass `--no-build` on every follow-up `dotnet test` run when no source files changed since the previous build, and pass `-v minimal /clp:NoSummary;WarningsOnly=false` or `--nologo` to keep build logs compact.
  - For stacked rows (`-a` then `-b`), workers should build once for the red run, once for the green run, and use `--no-build` for all regression checks.

### 4. Automated Checks: Mechanical Leak Patterns Could Have a Static Guardrail
- Evidence: As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085`, 13 unfixed window/shell leaks across `CCP.Avalonia/Views/Windows/` stemmed from three mechanical patterns: anonymous lambdas subscribed to `panel.Closed`/`main.Closed` with no `-=`, `DispatcherTimer` fields or locals never stopped in `Closed`/`OnClosed`, and discarded `IDisposable` return values from `DispatcherTimer.RunOnce(...)` inside `Window` subclasses.
- Environment fix: A Roslyn analyzer or lightweight CI check flagging discarded `DispatcherTimer.RunOnce(...)` calls and `DispatcherTimer` fields/locals inside `Window`/`UserControl` subclasses without a matching `Stop()` or `Dispose()` in teardown would catch future regressions automatically rather than relying on periodic manual audits.

### 5. TDD Signal Quality (Positive Pattern to Keep)
- Evidence: In `worker-b` `task-62`, running the 6 new tests before applying fixes showed 5 failed and 1 passed unexpectedly (`8 passed, 5 failed`). Because `worker-b` followed `tdd/SKILL.md`, it strengthened the passing test and re-ran (`task-72`: `7 passed, 6 failed`) before editing production code, ensuring all 6 assertions genuinely guarded their leaks.
- Keep: Requiring explicit red-before counts in worker completion reports caught a weak assertion before implementation.
