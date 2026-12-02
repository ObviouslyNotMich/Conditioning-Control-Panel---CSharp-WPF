# Swarm Report: agy6-shell-small-n2

Base HEAD (`agy/base`, `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`
PR #5973 base (`origin/avalonia-port/agy-win-feature-intro`): `c16618b7276f5237fe5e7ef775ebf6dc7165e5cc`
WPF reference (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
Date: 2026-12-01

## Row Summary

| row id | branch | pushed commit SHA | status | files changed | test name (pass/fail) | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s14-banner-timers-dispose | agy/s14-banner-timers-dispose | `bbaf48dbff728ef99de31eca11d8f1fc3c10718e` | done | `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs`, `Tests/CCP.Avalonia.Tests/ServerBannersLifecycleTests.cs` (258 lines) | `ServerBannersLifecycleTests` (4/4 pass); `HomeMarqueeTests\|ServerAnnouncementInboxTests\|TabTransitionsTests` (57/57 pass) | Safety path (close): disposes 3 s / 5 s `ScheduleOnce` handles and guards closed shell via `_windowClosed`, matching WPF `MainWindow.Marquee.cs:702-719` and `MainWindow.WindowChrome.cs:197`. |
| s14-sparkles-adopt-ledger | agy/s14-sparkles-adopt-ledger | `0e3e76536a821f75a13a1dfe746ea355a1618736` | done | `CCP.Avalonia/Platform/SparklesHead.cs`, `Tests/CCP.Avalonia.Tests/SparklesHeadTests.cs` (58 lines) | `SparklesHeadTests` (2/2 pass); `SparkleWalletTests\|SparklesHeadTests` (8/8 pass) | Routes `SparklesHead.AdoptSp` wallet writes through `SparklesLedger.Write(s, next, SparkleSource.Place)`, matching WPF `SparklesClaimService.cs:176-188` and `SparklesLedger.cs:65-73`. |
| s14-lockdown-poss-exclude | agy/s14-lockdown-poss-exclude | `8668c8f8870251e400c51a41b813137cfd15dfea` | done | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml`, `CCP.Avalonia/Possession/PossessionLease.cs`, `Tests/CCP.Avalonia.Tests/LockdownTests.cs` (75 lines) | `LockdownTests.EmergencyExitAndSecretExitBoxAreExcludedFromPossessionAndPointerTracking` (1/1 pass); `LockdownTests` (21/22, 1 pre-existing base flake below); `PossessionPointerTests\|PossessionRuntimeTests` (10/10 pass); `PossessionShellTests\|PossessionStealCardTests\|PossessionSwapTests\|PossessionSwapRelabelTests` (81/81 pass) | Safety path (Lockdown escape): excludes `BtnEmergencyExit` and `TxtLockdownExit` with `poss:PossessionTree.Exclude="True"` and adds `inherits: true` on `ExcludeProperty` matching WPF `LockdownTabView.xaml:455-456,552-553` and `Possession.cs:80-86`. |
| s14-intro-one-account | agy/s14-intro-one-account | `2716eeebffd7ea8fffc7c4ad7a43e7be2a937511` | done | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`, `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs`, `docs/avalonia-parity.html` (117 lines vs PR #5973) | `FeatureIntroWiringTests\|FeatureIntroUpgradeTests` (52/52 pass) | Stacked fast-forward on PR #5973 (`c16618b72`): captures `MainShellWindow` before `TryClose()` and routes `one-account` CTA through `OpenPlayWebApp` while keeping panic generation guard and updating PR #5973's `win-feature-intro` ledger row (`stub`). |
| s14-intro-bullet-type | agy/s14-intro-bullet-type | `464c29d5e8f78e413393467f7ea5bfb369341408` | done | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`, `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs` (26 lines) | `FeatureIntroWiringTests` (8/8 pass) | Matches WPF `FeatureIntroPopup.xaml.cs:320-327` `BuildBullets` body typography (`FontSize = 15`, `LineHeight = 23`). |

## Safety Path Pre-Fix Red Failures

- **`s14-banner-timers-dispose`** (`ServerBannersLifecycleTests`, pre-fix: 0 passed, 4 failed):
  - `DirectServerBannerCallsOnClosedShellAreNoOps`: `Assert.Equal() Failure: Expected: 0 / Actual: 1` (`/config/marquee` fetched after `Close()`).
  - `InFlightMarqueeAndUpdateResponsesAfterCloseAreIgnored`: `Assert.Equal() Failure: Expected: "before close" / Actual: "After close line"` (in-flight response mutated `CoreSettings.Current.MarqueeMessage` after `Close()`).
  - `ClosingShellDisposesStartupBannerTimersAndSuppressesPostCloseFires`: `Assert.Single() Failure: The collection was empty` (3 s and 5 s `RunOnce` timers were untracked and undisposed on close).
  - `StartupBannerTimersFireWhileShellIsOpen`: `Assert.Single() Failure: The collection was empty`.
- **`s14-lockdown-poss-exclude`** (`LockdownTests.EmergencyExitAndSecretExitBoxAreExcludedFromPossessionAndPointerTracking`, pre-fix: 0 passed, 1 failed):
  - `Assert.True() Failure / Expected: True / Actual: False` at `Tests/CCP.Avalonia.Tests/LockdownTests.cs:658` (`Assert.True(PossessionTree.GetExclude(tab.BtnEmergencyExit));`).

## Skipped Rows

None. All 5 assigned rows were verified unclaimed (none existed on `fork` and none of the 614 open PRs on `CC-Labs-it/Conditioning-Control-Panel` already implemented them), implemented, verified, and pushed.

## Tests That Already Failed on agy/base

- `CCP.Avalonia.Tests.LockdownTests.PhraseTypedThroughTheRealControlsEndsALockdownUnderStrictLock`: fails at `Tests/CCP.Avalonia.Tests/LockdownTests.cs:334` (`Assert.True(tab.TxtLockdownExit.IsVisible)` expected `True`, actual `False`, 22 s). Confirmed independently on unmodified Lockdown and Possession code (`s14-sparkles-adopt-ledger` worktree, which only touches `SparklesHead.cs` and `SparklesHeadTests.cs`). Root cause: `LockdownTabView.TapTimer` checks wall-clock `DateTime.Now` against a 1000 ms inter-tap window (`LockdownTabView.axaml.cs:413`), and under software Skia rendering with the 33 ms `DropShadowEffect` pulse on a 2-CPU VM, `Dispatcher.UIThread.RunJobs()` between simulated taps in `FiveTaps()` exceeds 1000 ms and resets `_lockdownTimerClickCount`.
