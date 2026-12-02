# Retrospective: `agy15-ci-flakes` (2026-12-02)

## Scope and Primary Sources (2026-12-02)
- Base commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Pushed lane commits on `fork`: `50e5de21c` (`agy/s20-flake-ui-timing`, 4 commits, 56 changed lines) and `7a06c2bd0` (`agy/s20-flake-chaos-timing`, 2 commits, 205 changed lines).
- Primary target session (highest friction): UI Timing Flake Worker (`c016dd6edafbf2148880a65ef1852d5e`), 17 task logs totaling 3,126,796 bytes (2.98 MB) under `/home/antigravity/.gemini/jetski/brain/c016dd6edafbf2148880a65ef1852d5e/.system_generated/tasks/`.
- Cross-worker sessions inspected: Chaos Flake Worker (`ff30a69e5a5d9a1dcac0a9265c94fb9d`, 15 task logs, 939,462 bytes), UI Timing Verifier (`77a32e42222471a2566cf6df53d3b804`, 3 task logs, 713,899 bytes), and Chaos Timing Verifier (`07d680554c6a597798668ebf5a818916`, 2 task logs, 704,171 bytes).
- Repo steering and CI files inspected as of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`: `CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`, `.github/workflows/build.yml`, `.github/scripts/core-guards.sh`, `.github/scripts/avalonia-tests-sharded.sh`, `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj`, `Tests/CCP.Avalonia.Tests/TestIsolation.cs`, `Tests/CCP.Avalonia.Tests/TestIsolationTests.cs`, `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`, `Tests/CCP.Avalonia.Tests/FlashClipPlayerTests.cs`, and `docs/agents/domain.md`.

## Ranked Environment Improvement Candidates

### 1. [P0 - Automated checks] Wire `CCP_TEST_ORDER_SEED` into CI and close `TestIsolation` singleton coverage gaps
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - `Tests/CCP.Avalonia.Tests/TestIsolation.cs` (lines 27-50) already implements `SeededOrder` driven by `CCP_TEST_ORDER_SEED`, yet neither `.github/workflows/build.yml` nor `.github/scripts/avalonia-tests-sharded.sh` sets `CCP_TEST_ORDER_SEED`. Order-dependent state leaks pass CI silently and surface only when sharding or test additions shift execution order.
  - UI Timing Worker spent three build/test cycles (`task-154.log`, `task-165.log`, `task-176.log`, ~18 minutes elapsed) isolating a pre-existing baseline failure in `TabTransitionsTests.HiddenOutgoingTabStillDrawsUntilFadeCleanup` (`Expected the outgoing magenta page, got 22161A` / `040203`), which fails deterministically whenever it runs first in a fresh testhost (`CCP_TEST_ORDER_SEED=7` or standalone).
  - Chaos Worker (`7a06c2bd0`) found two order leaks invisible to `ProcessStateSnapshot` (`TestIsolation.cs:209-213, 340-413`): `ChaosMeta.State` (private static setter, skipped by `Settable()`) and `MandatoryVideoOverlay.Floating` (instance property on the `MandatoryVideoOverlay.Instance` singleton, omitted from `OverlayMembers`).
- **Environment change**:
  - Run at least one seeded pass (`CCP_TEST_ORDER_SEED=<fixed or daily seed>`) in `.github/scripts/avalonia-tests-sharded.sh` or a scheduled CI job so order leaks go red automatically.
  - Add `MandatoryVideoOverlay.Floating` and `ChaosMeta.State` (plus a reflection check in `TestIsolationTests.cs` for writable fields on `MandatoryVideoOverlay.Instance`) to `ProcessStateSnapshot` so singleton state cannot leak across tests.

### 2. [P0 - Automated checks] Add mechanical guardrails for wall-clock test waits, fail-closed LibVLC tests, and Git identity hygiene
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - The repository has no pre-commit hook (only `.git/hooks/pre-commit.sample`), no `.editorconfig`, and no static guard against wall-clock waits in tests. As of `ab1886865d`, `Tests/CCP.Avalonia.Tests/` contains 385 `Task.Delay(` calls across 128 files, 54 `Thread.Sleep(` calls across 34 files, and 1 timed `new CancellationTokenSource(70)` call. All six fixes across `50e5de21c` and `7a06c2bd0` plus the baseline flake observed in `ChaosWaveTimerWindowTests.Video_birth_and_click_raise_the_watch_only_in_a_pinned_run` (line 85, `await Task.Delay(120)`, `ff30` `task-196.log`) stem from this mechanical pattern.
  - Unlike Vosk (`CCP_REQUIRE_VOSK=1` in `.github/workflows/build.yml:49,492` and `LockCardVoiceTests.cs:238`), LibVLC has no repo-wide fail-closed env var. `FlashClipPlayerTests.cs:112` silently calls `Assert.Skip("LibVLC unavailable: ...")` (13 of 14 LibVLC skip sites in `Tests/CCP.Avalonia.Tests/` skip unconditionally even on CI). UI Timing Worker ran a 2m29s baseline build/test pass (`task-99.log`) only to discover `NativePlayerDecodesIntoTheWindow [SKIP]`, then had to install `libvlc-dev` and `vlc-plugin-base` (`task-111.log`) and re-run (`task-116.log`).
  - VM provisioning wrote a GitHub API 403 JSON error into `~/.gitconfig` (`user.name = {`). Both workers committed 6 total commits with corrupted author/committer metadata; only the verifiers caught it, requiring history rewrites on both branches before pushing `7a06c2bd0` and `50e5de21c`.
- **Environment change**:
  - Add a ratchet test in `Tests/CCP.Avalonia.Tests/` matching the existing `IconGuardTests.cs` + `Baselines/*.count` pattern (or a guard in `.github/scripts/core-guards.sh`) that tracks `Task.Delay(`, `Thread.Sleep(`, and numeric `new CancellationTokenSource(` in `Tests/CCP.Avalonia.Tests/` so counts move monotonically toward 0.
  - Introduce `CCP_REQUIRE_LIBVLC=1` (mirroring `CCP_REQUIRE_VOSK=1`) in a shared test helper used by all 14 LibVLC tests, and enable it in `build.yml` (`avalonia-linux`) and lane setup scripts.
  - Add a lane pre-commit / bootstrap check that asserts `git config user.name` and `git config user.email` match a valid identity before any worker starts.

### 3. [P1 - Tool economy] Eliminate build warning floods, `flock` fd leaks, and 10-minute multi-seed command timeouts
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - Compiler warning spam dominated worker and verifier logs. Seven UI Timing Worker logs totaled 3.09 MB (98.9% of its 3.13 MB output), peaking at 681,919 bytes / 1,877 lines in `task-213.log` with 932 build warnings (408 `CS0618`, 164 `AVLN5001`, 116 `CS8604`, 98 `AVLN3001`, 50 `CS0105`). Both verifiers (`task-55.log` 681 KB, `task-64.log` 699 KB) and Chaos Worker (`task-27.log` 350 KB, `task-136.log` 239 KB, `task-152.log` 332 KB) ingested the same warning flood on every build. Every `dotnet test` run also emitted the `VSTEST_ARTIFACTS_DIRECTORY` warning caused by `Microsoft.NET.Test.Sdk` `17.10.0` in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` under .NET 10 SDK `10.0.115`.
  - Parallel workers sharing the 2-CPU / 8 GB VM stalled on `/tmp/dotnet.lock` because `flock` without `-o` leaked the lock file descriptor to long-lived `VBCSCompiler` build server processes. UI Timing Worker hit a 0-byte stall (`task-34.log` at 11:58, followed by a 17-minute gap before `task-99.log` finished at 12:15), a truncated run (`task-194.log`), and required `fuser` (`task-202.log`) to identify 6 processes holding `/tmp/dotnet.lock`.
  - Multi-seed loops packed into a single shell command exceeded the 10-minute command timeout repeatedly. In Chaos Worker, `ChaosRunHostTests` took 3m17s to 3m44s per seed; three consecutive multi-seed tasks timed out at the 10-minute mark (`task-164.log` at 12:55, `task-170.log` at 13:05, `task-176.log` at 13:15, wasting ~30 minutes before switching to one seed per command in `task-184.log` and `task-190.log`). In UI Timing Worker, `TabTransitionsTests` took ~1m58s per seed, cutting off `task-146.log` mid-`seed=1` after a 1m19s build.
- **Environment change**:
  - Standardize a lane helper wrapper for `dotnet build` / `dotnet test` that always uses `flock -o /tmp/dotnet.lock`, passes `-p:UseSharedCompilation=false` (stopping `VBCSCompiler` daemon lock inheritance and cross-worktree memory bloat), and passes `-clp:ErrorsOnly;Summary` during iterative test loops (saving full warning inspection for one final check).
  - Run `dotnet build` once, then run `--no-build` with at most 1-2 seeds per shell command for slow classes (`ChaosRunHostTests`, `TabTransitionsTests`) so commands stay well under the 10-minute timeout.
  - Upgrade `Microsoft.NET.Test.Sdk` from `17.10.0` in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` to stop the per-run `VSTEST_ARTIFACTS_DIRECTORY` warning, and remove duplicate `using` directives (`CS0105`, including 10 duplicates in `TestIsolation.cs:1-24`).

### 4. [P1 - Information access] Surface pre-flight VM health and command metadata in task logs
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - Four VM/environment traps had to be discovered reactively mid-lane instead of upfront: missing `libvlc-dev` / `vlc-plugin-base`, corrupted `~/.gitconfig`, single-branch `remote.origin.fetch` hiding `origin/sync/73-linux`, and GitHub REST API rate limiting on `gh`.
  - Worker sessions `c016dd6edafbf2148880a65ef1852d5e` and `ff30a69e5a5d9a1dcac0a9265c94fb9d` had no `.system_generated/logs/transcript.jsonl` files on disk; only raw `.system_generated/tasks/task-*.log` stdout/stderr captures existed, without the invoked command line, start timestamp, or exit code. Diagnosing why `task-34.log` (0 bytes) or `task-176.log` (284 bytes) terminated required correlating mtimes across two worker directories.
- **Environment change**:
  - Run a single pre-flight environment script at lane start (`env-setup`) that verifies and logs: `libvlc` presence (installing `libvlc-dev vlc-plugin-base` on Linux when absent), `git config user.name` and `user.email`, `git remote -v` + fetch refspecs, `dotnet --info`, and `gh api rate_limit` status.
  - Have the locked test wrapper print a one-line header (`cmd`, `cwd`, UTC start time, `CCP_TEST_ORDER_SEED`) and footer (`exit_code`, elapsed seconds) so every task log is self-describing.

### 5. [P2 - Navigation] Add a disclosed testing reference doc and consolidate duplicated test clock helpers
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - Root `CLAUDE.md` (299 lines, 18.5 KB) has no navigation pointer to Avalonia test infrastructure: it omits `Tests/CCP.Avalonia.Tests/`, `TestIsolation.cs`, `SeededOrder` / `CCP_TEST_ORDER_SEED`, `AvaloniaTestDispatcher`, `CompositorTime`, `SteppedTime`, and `.github/scripts/avalonia-tests-sharded.sh` (only `IconGuardTests` appears, on line 159).
  - `SteppedTime` is duplicated across 4 files in `Tests/CCP.Avalonia.Tests/` (`AnimationOnTransformTests.cs:16` as `internal`, plus private copies in `LockdownVeilTests.cs:698`, `ProgramsSessionSheenTests.cs:175`, and `TabTransitionsTests.cs:623`), forcing workers to search multiple tests to find the right clock helper.
  - `TestIsolation.cs` (lines 52, 104) cites `PLAYBOOK P02` and `PLAYBOOK P52`, which match no file in the repository (`ConditioningControlPanel/docs/JUICE-PLAYBOOK.md` is unrelated).
- **Environment change**:
  - Add a disclosed reference doc `docs/agents/avalonia-testing.md` covering sharded runs, `CCP_TEST_ORDER_SEED`, `TestIsolation` snapshot boundaries, shared test clocks, and Linux native test dependencies (`libvlc-dev`, `vlc-plugin-base`), reached via one front-loaded context pointer line in `CLAUDE.md` (triggered when editing or debugging `Tests/CCP.Avalonia.Tests/`).
  - Consolidate the 4 copies of `SteppedTime` into one shared `Tests/CCP.Avalonia.Tests/SteppedTime.cs` alongside `CompositorTime.cs` and `TestAnimationClock.cs`.
  - Replace dead `PLAYBOOK P02`/`P52` references in `TestIsolation.cs` with self-contained comments or links to live docs.

### 6. [P2 - Coding standards] Add a review-only `CODING_STANDARDS.md` for timing-seam judgement calls
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - The repository has no `CODING_STANDARDS.md`. While mechanical timing bans belong in the automated ratchet in Candidate 2, both rows (`50e5de21c` and `7a06c2bd0`) required human/verifier judgement checks that static checks cannot verify:
    - Production defaults on injected test delay seams (`PossessionStepDelay`, `CopyFeedbackDelay`, video restack kick scheduler) must match WPF parity constants (28 ms, 1500 ms, 60 ms) with zero production behavior drift.
    - Signal-based replacements for polling loops (`FlashClipPlayerTests`) must drain `Dispatcher.UIThread.RunJobs()` during teardown and restore shared statics/factories in `finally`.
    - Tests that inject `TimeProvider` or `CompositorTime` on a `MainShellWindow` (`TabTransitionsTests`) must freeze both clocks before triggering the transition (`ShowTab`), avoiding partial-freeze races.
- **Environment change**:
  - Create `CODING_STANDARDS.md` at repo root specifically for review and verification agents (keeping implementation agents' always-loaded context lean) containing these three judgement-call checks for timing and test-seam PRs.

### 7. [P3 - No-ops and `CLAUDE.md` sprawl] Prune stale `net8.0` claims, dead pointers, and disclose branch-specific porting prose
- **Evidence (2026-12-02, as of `ab1886865d`)**:
  - `CLAUDE.md` (299 lines, 18,546 bytes) and `ConditioningControlPanel/CLAUDE.md` (255 lines, 16,987 bytes) total 554 lines (35.5 KB) of always-loaded steering text.
  - Stale environment cache: `CLAUDE.md` lines 13-19, 36, 68, and 84-85 claim all projects target `net8.0` and instruct agents to `export DOTNET_ROLL_FORWARD=Major`, whereas every `.csproj` in the repository targets `net10.0` (or `net10.0-windows10.0.19041.0`) as of `ab1886865d`.
  - Dead pointer: `CLAUDE.md` line 299 points to `CONTEXT.md at the repo root and ADRs in docs/adr/`, neither of which exists as of `ab1886865d`.
  - Unbranched reference sprawl: `CLAUDE.md` lines 121-264 (~140 lines, ~8.5 KB) detail WPF-to-Avalonia view porting tables, a 183-file bucket census, and `git mv` Core-move recipes. None of those branches fire during test-flake or bug-fix work, yet every session pays their context load. Similarly, `ConditioningControlPanel/CLAUDE.md` retains retired Velopack v5.8.4 notes (lines 194, 255) that no longer change behavior.
- **Environment change**:
  - Move `CLAUDE.md` lines 121-264 into `docs/agents/avalonia-porting.md` behind one concise context pointer triggered when porting a WPF view or moving a file into `CCP.Core`.
  - Update the `net8.0` / `DOTNET_ROLL_FORWARD=Major` cache in `CLAUDE.md` to `net10.0` (or delete the redundant project list where `ConditioningControlPanel.sln` is already the single source of truth).
  - Remove the dead `CONTEXT.md` / `docs/adr/` pointer until those files are created, and delete retired Velopack troubleshooting lines from `ConditioningControlPanel/CLAUDE.md`.
