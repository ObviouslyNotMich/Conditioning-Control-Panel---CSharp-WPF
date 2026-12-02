# Row 2: s14-profile-spiral-offer

Date: 2026-12-01
Status: done (verified PASS on second pass, pushed)

## Metadata
- Branch: `agy/s14-profile-spiral-offer`
- START ref: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Initial commit (failed verification): `044e3cf54f95b81144fb8deae7e68676916f032d`
- Final commit SHA: `3db4f8e1ec6a7f2363a3df517bf3de76df1b59b0`
- Diff stat vs START: 7 files changed, 261 insertions(+), 23 deletions(-) (284 lines)

## What Changed
- `CCP.Core/Services/Descent/DescentAutoRestore.cs`: Extracted `ParseOffer`.
- `CCP.Core/Services/Account/SyncPush.cs`: Wired held live migration offer state on `SyncPush` reusing `Countdown`, `DescentReader`, `DescentAutoRestore.ApplyChoice`, `PersistMigration`, and `Reset`. Evaluated `ShouldHoldMigration(countdownRead, ceremonyAt)` atomically inside `lock (_migrationGate)` before posting `Countdown.ApplyCeremonyAt(ceremonyAt)`, ordered `Interlocked.Increment(ref _sessionVersion)` ahead of `ClearHeldMigrationOffer()`, checked `_heldMigrationSession == Volatile.Read(ref _sessionVersion)` in `HasLiveMigrationOffer` and `ReceiveMigrationOffer`, and removed the `!Loaded` guard from `ReleaseHeldMigrationOffer`.
- `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileSpiral.cs`, `CCP.Avalonia/Views/Tabs/SpiralTabView.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DescentFuseShows.cs`: Wired `Platform.AccountSeed.Sync?.HasLiveMigrationOffer(CoreSettings.Current) == true` into `ProfileSpiralWithheld` and the sibling live-offer readers.
- `Tests/CCP.Avalonia.Tests/ProfileSpiralTests.cs`: Added headless tests covering held offer withhold/release, answered-wins/kill-switch/logout, and background-thread newly armed fuse + mid-flight `Reset()`.
- `docs/avalonia-parity.html`: Updated `shell-profile-spiral` row only (status remains `wired`).

## Verification Notes
- Pass 1 (`044e3cf54`) failed verification on 5 findings: background-thread async `ApplyCeremonyAt` + `_migrationGate` check-then-lock TOCTOU, `Reset()` session-version ordering and missing session check in `HasLiveMigrationOffer`, `!Loaded` stranding `PushAfterFailedReadAsync` offers, WPF `ProfileSyncService.cs:2130-2135` comment order, and missing background-sync regression test.
- Pass 2 (`3db4f8e1e`) fixed all 5 findings and passed verification.

## WPF Spec Citations (origin/main)
- `ConditioningControlPanel/MainWindow/MainWindow.ProfileSpiral.cs:60,131,156`
- `ConditioningControlPanel/Services/Descent/DescentMigrationService.cs:66-184,209-227,329-336`
- `ConditioningControlPanel/Services/Descent/DescentShowDirector.cs:133-197,281-308,368-379,482-496`
- `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:2130-2135,5392-5413`
- `ConditioningControlPanel/Views/Tabs/SpiralTabView.xaml.cs:419`

## Tests
- Pre-fix red (pass 1): `ProfileSpiralTests` 2 failed, 9 passed (`HeldLiveMigrationOfferWithholdsBothDoorsUntilFuseReachesZero`, `HeldLiveMigrationOfferHonorsAnsweredWinsKillSwitchAndLogout`).
- Pre-fix red (pass 2 regression): `BackgroundSyncNewlyArmedFuseHoldsOfferAndResetDropsStaleSession` failed (`Expected: null, Actual: "restore"`).
- Post-fix green (worker and verifier): Avalonia `ProfileSpiralTests|SpiralMigrationGateTests|DescentFuseDirectorTests` 23 passed, 0 failed; Core `DescentAutoRestoreTests|DescentStageDripTests|SpiralWithholdRulesTests` 23 passed, 0 failed.
