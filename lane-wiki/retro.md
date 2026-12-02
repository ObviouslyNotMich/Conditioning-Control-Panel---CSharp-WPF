# Retrospective: Lane agy6-shell-small-n2

Recorded on 2026-12-01.

## Scope and Primary Session Reviewed
- Worst-friction worker session: `57883beda36b53707b93b821eef6d787` (`Worker s14-lockdown-poss-exclude`, worktree `/home/antigravity/worktrees/s14-lockdown-poss-exclude`, commit `8668c8f8870251e400c51a41b813137cfd15dfea` on `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`).
- Elapsed time: ~99 minutes (00:09Z to 01:48Z), compared to ~34 minutes for `s14-sparkles-adopt-ledger`.
- Corroborated against `5e23e5574022aa5759e705a46ed940c3` (`Worker s14-banner-timers-dispose`, two 10-minute command timeouts) and `05a00db4be81eea02c588da65c3966b3` (`Worker s14-intro-one-account`, early 10-minute command timeouts) plus `CLAUDE.md` (299 lines as of `ab1886865`) and `.github/workflows/build.yml`.

## Findings (Ordered by Severity)

### 1. Tool Economy / Automated Environment Guardrail: Plain `flock` Deadlocks Against `VBCSCompiler`
- **What happened**: On 2026-12-01, Wave 1 workers followed the lane brief's example `flock /tmp/dotnet.lock dotnet test ...`. Without `-o` (`--close`) and `--disable-build-servers`, `dotnet` spawned a persistent Roslyn `VBCSCompiler` process that inherited the open lock FD on `/tmp/dotnet.lock` and stayed alive holding the lock while burning 99 percent CPU (observed PID 32542 via `fuser -v /tmp/dotnet.lock`). Three parallel workers and a verifier waited behind it, causing multiple 10-minute timeouts across rows 1, 3, 4, and 5.
- **Improvement**: Provide a thin repo-or-VM wrapper script (or update the lane brief and `CLAUDE.md` cloud-test pointer) that always runs `flock -o /tmp/dotnet.lock dotnet ... --disable-build-servers`. Once adopted mid-lane, filtered test runs dropped from 10-minute timeouts to 5 to 59 seconds. See [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md).

### 2. Automated Checks / Test Determinism: Wall-Clock `DateTime.Now` Flake in `LockdownTests`
- **What happened**: While verifying `s14-lockdown-poss-exclude`, `LockdownTests.PhraseTypedThroughTheRealControlsEndsALockdownUnderStrictLock` failed at `Tests/CCP.Avalonia.Tests/LockdownTests.cs:334-336` (`Assert.True(tab.TxtLockdownExit.IsVisible)` after `FiveTaps()`). Running the exact same test standalone on unmodified `agy/base` Lockdown code (`s14-sparkles-adopt-ledger` worktree) reproduced the identical failure in 22 s.
- **Root cause**: `LockdownTabView.TapTimer` checks `DateTime.Now` against a 1000 ms inter-tap window (`CCP.Avalonia/Views/Tabs/LockdownTabView.axaml.cs:413`), while `Tests/CCP.Avalonia.Tests` runs software Skia rendering (`UseHeadlessDrawing = false`) with a 33 ms `DropShadowEffect` pulse on a 2-CPU VM, so a single `Dispatcher.UIThread.RunJobs()` call between simulated taps can exceed 1000 ms and reset `_lockdownTimerClickCount`.
- **Improvement**: Inject a clock seam (or `ITimeSource` / optional `Func<DateTime>`) into `LockdownTabView.TapTimer` so `FiveTaps()` tests advance deterministic time instead of racing wall-clock software rendering on 2-CPU runners.

### 3. Navigation / WPF Runtime Parity Pointer: Attached Property Inheritance Not Obvious From XAML Alone
- **What happened**: The task brief for `s14-lockdown-poss-exclude` pointed to `LockdownTabView.xaml:455-456,552-553` and `PossessionPointer.cs:93-96`. The worker caught a subtle runtime bug only by checking WPF `ConditioningControlPanel/Services/Possession/Possession.cs:80-86` (`FrameworkPropertyMetadataOptions.Inherits`) against `CCP.Avalonia/Possession/PossessionLease.cs:136-137`, where `ExcludeProperty` was missing `inherits: true`. Without that check, template descendants (such as `TxtLockdownExit`'s inner `ScrollBar`s) would have bypassed exclusion.
- **Improvement**: Add a short navigation pointer in Possession docs or `PossessionLease.cs` noting that WPF attached properties registered with `FrameworkPropertyMetadataOptions.Inherits` must carry `inherits: true` in Avalonia `RegisterAttached`.

### 4. Tool Economy: Separate Cold `Release` Builds Per Worktree on a 2-CPU / 8 GB VM
- **What happened**: Each of the 5 git worktrees compiled `CCP.Core`, `CCP.Avalonia`, and `CCP.Avalonia.Tests` cold in `Release`, serialized through one lock, plus an extra rebuild when `--no-build` was omitted by a verifier.
- **Improvement**: Verifier briefs should default to `--no-build` whenever the worker already compiled `Release` in the same worktree (checking DLL timestamps vs edited sources first), as applied successfully on rows 3, 4, and 5.

### 5. Automated Checks: Plain-Punctuation and Parity-Ledger Hygiene
- **What happened**: Workers and verifiers manually grepped diffs for em/en dashes, exclamation marks, `.agents/`, and accidental `docs/avalonia-parity.html` edits or `"verified"` status changes.
- **Improvement**: Add a 10-line mechanical pre-commit / verifier script in the lane environment that checks `git diff origin/<START>..HEAD` for diff line count (< 300), forbidden punctuation in added lines, `.agents/` paths, and unauthorized `docs/avalonia-parity.html` changes, freeing reviewer attention for WPF behavioral parity and race conditions.
