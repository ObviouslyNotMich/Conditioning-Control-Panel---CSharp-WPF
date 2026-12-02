# Row s14-bark-playeyes-alias (2026-12-01)

- Status: done
- Branch: `agy/s14-bark-playeyes-alias`
- Commit: `1d9137f8f55a03871e6d7638effb9210c81657c0` (based on `origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Diff stat: `3 files changed, 76 insertions(+), 2 deletions(-)`
- Worker: `0f07cf871ba3c339f3dca8aa6870247e`; Verifier: `9e74362eeed7c7f43bda2175f9f3e28d` (verdict PASS, 0 findings)

## WPF Spec Checked on `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
- `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:83-97`: `BarkTabAliases` defines `["play"] = "lab"` (`:90`), `["playeyes"] = "lab"` (`:93`), and `["premium"] = "exclusives"` (`:96`).
- `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:280`: `if (tab == "lab") tab = "playeyes";`.
- `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:342`: `App.Bark?.NotifyTabNavigated(BarkTabAliases.TryGetValue(tab, out var barkTab) ? barkTab : tab);` (only call site in `ConditioningControlPanel/`).

## Implementation Notes
- Added `["playeyes"] = "lab"` to `MainShellWindow.BarkTabAliases` in `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:123-132` (also covers scout5 row 70).
- Added headless test `TabNavigationTests.PlayEyesAndLabAnnounceLabBarkKeyWhileOtherTabsKeepTheirKeys` covering `"playeyes"`, `"PLAYEYES"`, `"lab"`, `"playsessions"`, and `"premium"`.
- Parity ledger: updated `shell-tab-navigation` (line 179), kept `stub`.

## Tests
- Red before fix: `TabNavigationTests` failed (`Expected: "lab", Actual: "playeyes"`), 2 passed / 1 failed (with `NavigationEntryParityTests`).
- Green after fix (verifier re-run): `TabNavigationTests` 1 passed / 0 failed (worker run with `NavigationEntryParityTests`: 3 passed / 0 failed).
