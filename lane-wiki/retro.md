# Retrospective: w-n24 Session on Row N24 (2026-12-08)

- Session reviewed: `w-n24` (`520a46fa7675122466fbbd77a4c6d93b`), row N24 (`agy/1208-chaster-bursts`), built on `CC-Labs-it/Conditioning-Control-Panel@fc80458e67b2f28c710025826533ce9a6848c490`.
- Why selected: `w-n24` took 86 minutes (versus 60 minutes total including rework for `w-n37`), triggered a 10-minute swarm-wide `/tmp/dotnet.lock` deadlock, emitted 786 KB of build-warning noise across three early runs, and hit five aborted test runs on pre-existing headless pointer-injection hangs.
- Primary sources checked on 2026-12-08: `w-n24` task logs (`task-132.log`, `task-144.log`, `task-156.log`, `task-172.log`, `task-203.log`, `task-226.log`, `task-232.log`, `task-236.log`, `task-253.log`, `task-265.log`), `CLAUDE.md` at `fc80458e67`, `.github/workflows/build.yml` at `fc80458e67`, `.github/scripts/avalonia-tests-sharded.sh` at `fc80458e67`, and coordinator baseline test run on `agy/base` (`fc80458e67`).

## Improvement Candidates (Ranked by Severity)

### 1. Automated checks and tool economy: lock-fd leak and orphaned testhost under `flock /tmp/dotnet.lock` (High)
- Evidence: In `task-172.log` (2026-12-08 20:00Z), `w-n24` ran `flock /tmp/dotnet.lock dotnet test ...` without `--blame-hang-timeout`. When the testhost (`PID 32670`) hung at 99% CPU and the parent tool call timed out, `PID 32670` was reparented to `PID 463` while still holding the inherited open file descriptor to `/tmp/dotnet.lock`. Both `w-n24`'s next run (`PID 33643`) and `verifier`'s N37 test run blocked until the coordinator ran `lsof /tmp/dotnet.lock` and killed `PID 32670`.
- Also observed in `task-203.log` through `task-253.log`: blame hang artifacts failed to save because `/run/user/1001` does not exist and `VSTEST_ARTIFACTS_DIRECTORY` was unset.
- Recommendation: Provide a single wrapper command for serialized dotnet runs in the harness (or lane brief) that uses:
  1. `flock -w 120 /tmp/dotnet.lock` with a process-group timeout (`timeout --kill-after=10s 180s ...`) so a hung child testhost is killed with its parent and cannot hold the lock fd after exit.
  2. `--blame-hang-timeout 30s` and `VSTEST_ARTIFACTS_DIRECTORY=/tmp/vstest` so hangs abort fast and actually write stack dumps.

### 2. Information access and automated checks: pre-existing headless pointer-injection test hangs (High)
- Evidence: `w-n24` spent five aborted test runs (`task-203.log`, `task-226.log`, `task-232.log`, `task-236.log`, `task-253.log`) hitting hangs in `ChasterMenuTests.PanicStopsAnActiveRowPop`, `PerimeterCometHostTests.LauncherPointerCometMovesAndParksOnLeaveRebuildAndDeactivation`, and `ChasterHoverAndClockFxTests.StatRunPop_And_CapBloom_AnimateUnderFull_AndSkipUnderOff`. On 2026-12-08, the coordinator reproduced the hang on unmodified `agy/base` (`fc80458e67`) on `ChasterMenuTests.PanicStopsAnActiveRowPop`. Neither `CLAUDE.md` nor `.github/scripts/avalonia-tests-sharded.sh` at `fc80458e67` mentions headless pointer-injection hangs on low-CPU Linux VMs.
- Recommendation: Investigate why `w.MouseMove`/`w.MouseDown` spins at 99% CPU in the Avalonia headless runner on 2-CPU Linux VMs and fix the harness (preferred), or add a short pointer in `CLAUDE.md` under `Build` listing known environment-sensitive test patterns so workers do not spend five cycles misdiagnosing baseline hangs as regressions.

### 3. Tool economy: build warning flood without `-clp:ErrorsOnly` (Medium)
- Evidence: `task-132.log` (262,029 B), `task-144.log` (262,110 B), and `task-156.log` (261,834 B) each flooded `w-n24`'s context with pre-existing `CS0618` obsolescence warnings across unrelated test files (~786 KB total). Once `w-n24` added `--nologo -p:UseSharedCompilation=false -nr:false -clp:ErrorsOnly`, output dropped to 1.2 KB (`task-265.log`).
- Recommendation: Put `--nologo -p:UseSharedCompilation=false -nr:false -clp:ErrorsOnly` directly into the default `dotnet test` invocation in `CLAUDE.md` (`fc80458e67`) and lane worker briefs so every worker gets low-noise output from run 1.

### 4. Navigation and coding standards: WPF `LayoutTransform` vs Avalonia `RenderTransform` clobbering (Medium, secondary finding from `w-n37`)
- Evidence: On `4c75284a6b` (board #6), `w-n37` mapped WPF `HeroBox.LayoutTransform = new ScaleTransform(0.58, 0.58)` (`ConditioningControlPanel/Windows/PromoCardWindow.YearOne.cs:81`) onto `_emi.RenderTransform`, which `PlayHolidayIn()`'s `PopIn` overwrote at runtime. `verifier` caught it on review and `w-n37` switched to `LayoutTransformControl` (`4b2746ae14`).
- Recommendation: Add one concise bullet under `CLAUDE.md` ("Porting a WPF view to Avalonia") pointing out that Avalonia controls lack `LayoutTransform`: wrap in `LayoutTransformControl` whenever the child also animates `RenderTransform`.
