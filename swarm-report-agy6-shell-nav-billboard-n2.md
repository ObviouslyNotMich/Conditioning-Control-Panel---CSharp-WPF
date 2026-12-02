# Swarm Report: agy6-shell-nav-billboard-n2

Base branch: `agy/base` (`origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`)
WPF reference checked on: `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
Date: 2026-12-01

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s14-billboard-link-copy` | `agy/s14-billboard-link-copy` | `74e90b5be8968ccea48283dac642f517eddd8677` | done | `CCP.Avalonia/Views/Windows/MainShellWindow.DashboardBillboard.cs`, `CCP.Avalonia/Views/Dialogs/MessageDialog.axaml.cs`, `Tests/CCP.Avalonia.Tests/DashboardFoldBillboardTests.cs`, `docs/avalonia-parity.html` (4 files, +193/-12) | `DashboardFoldBillboardTests` (8 passed / 0 failed) | Clipboard fallback via `MessageDialog.ShowLinkCopiedAsync` on failed billboard link open, matching WPF `MainWindow.DashboardBillboard.cs:128-130` and `BrowserLauncher.cs:62-82`. |
| `s14-deeper-hub-stale` | `agy/s14-deeper-hub-stale` | `135e614e6f068adf7aa987ce71e1f3675371a371` | done | `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs`, `Tests/CCP.Avalonia.Tests/DeeperHubTests.cs`, `docs/avalonia-parity.html` (3 files, +202/-17) | `DeeperHubTests` (14 passed / 0 failed; 17/17 with `DeeperFollowupTests`) | Stale editor handle recovery, active library scan for bundled demo, and `ShowDeeperErrorDialog` registering hidden-shell warning dialogs in `DeeperEditorErrors` for `PanicSurfaces` and `OnEngineStopped`. |
| `s14-deeper-tab-retire` | `agy/s14-deeper-tab-retire` | `391e6d6d1085d3ef348b9226d66bfabb511864bf` | done | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperTab.cs`, `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs`, `docs/avalonia-parity.html` (4 files, +54/-30) | `TabTransitionsTests` (20 passed / 0 failed; 63/63 with `DeeperFollowupTests` and `DeeperHubTests`) | Retired `HasSeenDeeperTab`, stopped `"deeper"` nav-door pulse, synced `UpdateDeeperWelcomeCardVisibility()` in live `case "deeper"`, and removed dead `BtnDeeper_Click`. |
| `s14-bark-playeyes-alias` | `agy/s14-bark-playeyes-alias` | `1d9137f8f55a03871e6d7638effb9210c81657c0` | done | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`, `Tests/CCP.Avalonia.Tests/TabNavigationTests.cs`, `docs/avalonia-parity.html` (3 files, +76/-2) | `TabNavigationTests` (1 passed / 0 failed; 3/3 with `NavigationEntryParityTests`) | Added missing `"playeyes"` -> `"lab"` alias to `MainShellWindow.BarkTabAliases` (also covers scout5 row 70), matching WPF `MainWindow.TabNavigation.cs:83-97,280,342`. |

## Safety Path Red-Before-Fix Proof (`s14-deeper-hub-stale`)

Before applying the production fix in `MainShellWindow.DeeperHub.cs`, the new safety/panic test failed on `agy/s14-deeper-hub-stale`:
- `CCP.Avalonia.Tests.DeeperHubTests.HiddenShellDeeperFileAndMissingDemoDialogsSurfaceAndCloseOnPanicAndStop` failed at `Tests/CCP.Avalonia.Tests/DeeperHubTests.cs:686` with `Assert.Single() Failure: The collection was empty` (dialogs dropped when shell was hidden and not registered in `DeeperEditorErrors` for `PanicSurfaces` / `OnEngineStopped`).
- After the fix, `DeeperHubTests` passed 14/14 (verifier re-run) and 17/17 with related `DeeperFollowupTests` (worker run).

## Skipped Rows

None. All four assigned rows were verified clear of open PR overlap (#6018, #6039, #5867, #5993) and completed.

## Tests That Already Failed on `agy/base`

- Deterministic baseline failures: none across `DashboardFoldBillboardTests` (5/5), `DeeperHubTests` (11/11), `TabTransitionsTests` (19/19), and `NavigationEntryParityTests` (2/2).
- Intermittent pre-existing timing flake observed under CPU contention: `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle` at `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs:317` (`Expected: 1, Actual: 0.009974`) failed once during worker testing and once during verifier testing, then passed on clean reruns (20/20).
