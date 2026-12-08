# Retrospective: w-n29-webview (Row N29, agy19-small-hosts)

Date: 2026-12-08
Session reviewed: `w-n29-webview` (`a1a4266762d34727870e876fc4272ae3`), branch `agy/1208-webview-post-queue`, commit `a0741950e50948598552dd79845a64213baa5664` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`).
Why chosen: Longest and highest-friction worker in the lane (95 minutes wall-clock, 13 background tasks including 4 zero-byte stalls and 2 failed regression runs before landing cleanly).

## Candidates for Improvement (ordered by severity)

### 1. Tool Economy: Shared `flock` wrapper with `--disable-build-servers` and separated build/test steps (High)
- Evidence: On 2026-12-08, `w-n29-webview` stalled on `task-76` and `task-86` (0 bytes, 19:09-19:21) because an idle `VBCSCompiler` daemon inherited `/tmp/dotnet.lock` and deadlocked all workers until `w-n2-launcher` ran `dotnet build-server shutdown` (board #4). Later, `w-n29-webview` ran full `dotnet test` rebuilds inside `flock` on every edit (`task-152`, `task-206`, `task-212`), taking 3m 21s to 4m 18s per regression run on 2 CPUs, whereas `--no-build` ran the targeted 3 tests in 5 seconds (`task-230`).
- Suggested fix: Provide a small lane helper script (for example `~/bin/dotnet-locked`) that always passes `--disable-build-servers` and `--no-restore` when `obj/project.assets.json` exists, and document a two-step loop in `worker-rules.md`: build once with `/clp:ErrorsOnly`, then run targeted tests with `--no-build`.

### 2. Navigation: Document `GameWindow.Posted` spy vs wire delivery and WPF `PostNow` bypasses (High)
- Evidence: In `task-152` (2 failures in `GlassroadPictures_*`) and `task-180` (7 failures across `Arcademy`, `Breakout`, `GoonCache`, `dtrh`, and `Fyp`), queueing `GameWindow.Posted` broke existing handler unit tests that skip the `ready` handshake, and queueing all `Post()` calls broke hosts whose WPF counterparts (`GlassroadHostService.cs:185-199`, `JustDropHostService.cs:358-364`) call direct core post before `ready`. Discovering both constraints cost two extra full compile-test cycles and a stash/pop red-check cycle (`task-206`).
- Suggested fix: Add a two-line comment at `CCP.Avalonia/Views/Games/GameWindow.cs` above `Posted` and `Post`/`PostNow` stating that `Posted` is a test-bridge spy fired immediately while wire delivery (`Web.PostJsonAsync` / `RaceShell.Send`) queues until `IsReady`, and listing the WPF direct-core bypasses.

### 3. Automated Checks: Suppress or fix the 262 KB warning flood in `CCP.Avalonia.Tests` (Medium)
- Evidence: On 2026-12-08 as of `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, every build of `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` emitted ~262 KB of pre-existing `CS0618`, `xUnit1051`, `xUnit1031`, and `xUnit2031` warnings (`task-152.log`, `task-206.log`, `task-212.log`), burying compiler errors and test failures and wasting agent context tokens. `.github/workflows/build.yml` runs `CCP.Avalonia.Tests` in a sharded matrix without warning enforcement, so warning noise accumulates silently.
- Suggested fix: Either silence noisy analyzer warnings (`NoWarn` or `.editorconfig` in `Tests/CCP.Avalonia.Tests/`) or pass `-clp:ErrorsOnly` in agent build commands so real diagnostics surface immediately.

### 4. Global Steering: Keep `CLAUDE.md` lean and point to environment scripts (Low)
- Evidence: `CLAUDE.md` is 299 lines (18,546 bytes) loaded on every turn, while operational VM facts (2 CPUs, `--disable-build-servers`, `--no-build` fast path) lived only in worker briefs and were learned reactively mid-lane.
- Suggested fix: Keep lane-specific build invocations in a single short pointer file (`worker-rules.md`) updated immediately when friction occurs, as done in `dotnet-flock-gotcha.md` on 2026-12-08.

## Actions Taken in This Lane
- Recorded the `VBCSCompiler` lock FD leak in `dotnet-flock-gotcha.md` and added `--disable-build-servers` to `worker-rules.md` on 2026-12-08 (immediately prevented further deadlocks for `w-n2-launcher`, `w-n29-webview`, and `verifier`).
- Left repo-wide `CLAUDE.md` and `CCP.Avalonia.Tests.csproj` warning cleanup out of row patches to respect strict per-row scope guardrails.
