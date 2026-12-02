# Retrospective: Worker Row 2 (agy/s14-profile-spiral-offer)

Date: 2026-12-01
Session reviewed: Worker Row 2 (`6151a820f2c7355304192c3baa60fe7c`), commits `044e3cf54` (failed verification) and `3db4f8e1e` (verified PASS) on `CC-Labs-it/Conditioning-Control-Panel` (`origin/sync/73-linux@ab1886865`).
Primary sources: Worker 2 task logs under `/home/antigravity/.gemini/jetski/brain/6151a820f2c7355304192c3baa60fe7c/.system_generated/tasks/` (`task-125.log` through `task-239.log`), Verifier Row 2 report (`042501924068f8997a6c07d4d1bd53f1`), and `.github/workflows/build.yml` at `ab1886865`.

## Findings (Ordered by Severity)

### 1. Tool Economy: `flock /tmp/dotnet.lock` Leaked by `VBCSCompiler`
- **Evidence**: Worker 2 stalled for 21 minutes between `task-125.log` (00:16, 0 bytes) and `task-146.log` (00:37), then spent 9 minutes each on `task-165.log` (00:52) and `task-180.log` (01:01). Process inspection (`ps -u antigravity`) showed Roslyn's `VBCSCompiler` inheriting the open `/tmp/dotnet.lock` descriptor after `dotnet test` exited, holding the lock until idle timeout. After switching to `--disable-build-servers` in Pass 2 (`task-227.log` -> `task-231.log` -> `task-239.log`), the same test runs completed in 1 to 3 minutes.
- **Improvement**: Standardize every serialized build/test invocation in lane briefs and `lane-rules.md` to pass `--disable-build-servers` (and optionally `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1`).

### 2. Coding Standards (Reviewer Checklist): Background-Thread Sync vs `CoreDispatch.Post`
- **Evidence**: Commit `044e3cf54` passed 11/11 `ProfileSpiralTests` on the UI thread with `DescentCeremonyAtUtc` pre-populated, yet failed Verifier Row 2 review on three real concurrency bugs in `CCP.Core/Services/Account/SyncPush.cs`:
  1. `SyncPush.PushCoreAsync` runs on `TaskScheduler.Default` while `Countdown.ApplyCeremonyAt` posts asynchronously via `CoreDispatch.Post`, leaving `MigrationHeld` stale during inline offer handling.
  2. Check-then-lock TOCTOU reading `MigrationHeld` outside `lock (_migrationGate)` before storing `_heldMigrationOffer`.
  3. `Reset()` calling `ClearHeldMigrationOffer()` before `Interlocked.Increment(ref _sessionVersion)` and `HasLiveMigrationOffer` omitting the session-version check.
- **Improvement**: Add a targeted reviewer standard for `SyncPush` / `CoreDispatch` changes: verify background-thread execution (`Task.Run`) with a queued `CoreDispatch.PostProvider`, atomic check-and-store inside the existing gate lock, and `Interlocked.Increment` ahead of state clear in `Reset()`.

### 3. Tool Economy: 250 to 350 KB of Pre-Existing Build Warnings Per Test Run
- **Evidence**: `task-165.log` (350 KB), `task-180.log` (255 KB), and `task-227.log` (350 KB) were dominated by pre-existing `AVLN3001` and `xUnit1051` warnings from untouched files, forcing extra log slicing and slowing failure diagnosis.
- **Improvement**: Run filtered tests with `--nologo -v minimal` (or `-clp:ErrorsOnly;Summary` on re-runs after checking changed-file warnings once) to keep test output compact.

### 4. Automated Checks: Mechanical Port-Rule Guardrails Are Currently Manual
- **Evidence**: `.github/workflows/build.yml` at `ab1886865` runs `CCP.Core.Tests` and targeted Avalonia suites, but has no mechanical pre-commit or helper script checking lane rules (diff under 300 changed lines, zero `.agents/` files, no em/en dashes or exclamation marks in added lines, and ledger row scope). Verifiers checked all of these manually on every row.
- **Improvement**: Provide a one-command shell check in the coordinator workspace (outside git branches) that runs those mechanical checks in under 1 second before committing, reserving verifier review time for WPF behavioural parity and concurrency.

### 5. Navigation: Stale Prerequisite PR Scope (`#4045` on `port/7.2`)
- **Evidence**: Row 2 was described as a follow-up to `#4045` targeting `MainShellWindow.ProfileSpiral.cs:71` on `origin/sync/73-linux`, but `#4045` was stale on `port/7.2` and its held-offer seam was absent on `sync/73-linux`. Worker 2 had to wire `SyncPush.cs`, `DescentAutoRestore.cs`, `SpiralTabView.axaml.cs`, and `MainShellWindow.DescentFuseShows.cs` in addition to `MainShellWindow.ProfileSpiral.cs`, bringing the final diff to 284 changed lines (16 lines below the 300-line cap).
- **Improvement**: When a row references an older PR on a different base branch, state in the worker brief whether that PR's seam is already on `START` or must be wired inline.
