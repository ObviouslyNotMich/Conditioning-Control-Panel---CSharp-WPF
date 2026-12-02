# Swarm Report: agy6-misc-core-n2

Date: 2026-12-01
Base commit (`agy/base` on `sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s14-session-resume-fix | `agy/s14-session-resume-fix` | `8f41bb696e8e2a977d065e511870ee3ae530acbd` | done | `CCP.Core/Services/Session/SessionRunner.cs`, `Tests/CCP.Core.Tests/SessionRunnerTests.cs` (188 lines) | `SessionRunnerTests` 49/0; `SessionRunWireTests.UserStartAfterPanicResumesTheSameSession` 2/0 | Fixed `ResumeAfterEngineStart` Mind Wipe restart, deferred video/bubble-count holdback, and panic-during-resume stop-wins guard (WPF `SessionEngine.cs:651-682`). |
| s14-profile-spiral-offer | `agy/s14-profile-spiral-offer` | `3db4f8e1ec6a7f2363a3df517bf3de76df1b59b0` | done | `CCP.Core/Services/Descent/DescentAutoRestore.cs`, `CCP.Core/Services/Account/SyncPush.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileSpiral.cs`, `CCP.Avalonia/Views/Tabs/SpiralTabView.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DescentFuseShows.cs`, `Tests/CCP.Avalonia.Tests/ProfileSpiralTests.cs`, `docs/avalonia-parity.html` (284 lines) | `ProfileSpiralTests` 12/0 (23/0 with `SpiralMigrationGateTests` and `DescentFuseDirectorTests`); Core Descent tests 23/0 | Wired held live migration offer into withhold gate with atomic `_migrationGate` hold and session-version checks (WPF `MainWindow.ProfileSpiral.cs:60,131,156`; `DescentMigrationService.cs:84-100`). Passed on second verification. |
| s14-glassroad-clips | `agy/s14-glassroad-clips` | `52948efdd06c3cad829584832fdf60e2c96ace07` | done | `CCP.Core/Services/Glassroad/GlassroadPictures.cs`, `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs`, `Tests/CCP.Core.Tests/GlassroadPicturesTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.GlassroadPictures.cs`, `docs/avalonia-parity.html` (139 lines) | `GlassroadPicturesTests` 11/0; `GameWindowTests.GlassroadPictures` 4/0 | Added Scrolller video clips (`clips = true`, `GoonOnlineMedia.ForGame`, `GlassroadPictures.Feed`) on non-Linux hosts while omitting `mediaOrigin` (WPF `GlassroadRules.cs:51,62,77-91`). |
| s14-lobby-tierlock-hold | `agy/s14-lobby-tierlock-hold` | `630792170577be20d5fbf5976a9332ae38a975ba` | done | `CCP.Core/Services/Lobby/LobbyPoll.cs`, `Tests/CCP.Core.Tests/LobbyPollTests.cs`, `docs/avalonia-parity.html` (169 lines vs PR #6018) | `LobbyPollTests` 13/0 | Stacked fast-forward on PR #6018 (`57257b916`); ported 30-minute `TierLockHold` race tier-refusal cache and aligned `WatchBadge` lock/state parity (WPF `LobbyService.cs:17-43,61-69,85-149,205-215,235-252`; `LobbyPaceTests.cs:13-110`). |

## Safety Path Pre-Fix Failure Proof (Row 1: Panic)
Before the fix in `CCP.Core/Services/Session/SessionRunner.cs`, running:
```text
flock /tmp/dotnet.lock dotnet test Tests/CCP.Core.Tests/CCP.Core.Tests.csproj -c Release --filter "FullyQualifiedName~SessionRunnerTests"
```
failed 3 of 49 tests (46 passed), including the panic/stop safety test:
- `CCP.Core.Tests.SessionRunnerTests.ResumeAfterEngineStart_PanicDuringResumeWinsOverLockCardAndMindWipeRestart` (`SessionRunnerTests.cs:1323`): `Assert.False() Failure. Expected: False, Actual: True` (`LockCardScheduler.Instance.IsRunning` restarted after panic during `Resume`).
- `CCP.Core.Tests.SessionRunnerTests.ResumeAfterEngineStart_RestartsActiveSessionMindWipe_AndHoldsPendingMindWipe` (`SessionRunnerTests.cs:1230`): `Assert.Equal() Failure: Expected: "session 2 60", Actual: "stop"`.
- `CCP.Core.Tests.SessionRunnerTests.ResumeAfterEngineStart_HoldsBackDeferredVideosAndBubbleCountUntilTheirMinute` (`SessionRunnerTests.cs:1270`): `Assert.False() Failure. Expected: False, Actual: True`.

After commit `8f41bb696e8e2a977d065e511870ee3ae530acbd`, all 49 tests in `SessionRunnerTests` pass (0 failed) and `SessionRunWireTests.UserStartAfterPanicResumesTheSameSession` passes (2/2).

## Skipped Rows
None. All four assigned rows were untaken on `fork`, verified not already implemented in open PRs, implemented, verified, and pushed.

## Tests Already Failing on agy/base
None observed in the filtered test classes run for these four rows (`SessionRunnerTests`, `ProfileSpiralTests`, `SpiralMigrationGateTests`, `DescentFuseDirectorTests`, `DescentAutoRestoreTests`, `DescentStageDripTests`, `SpiralWithholdRulesTests`, `GlassroadPicturesTests`, `GameWindowTests.GlassroadPictures`, `LobbyPollTests`).
