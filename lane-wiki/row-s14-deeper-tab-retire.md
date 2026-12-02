# Row s14-deeper-tab-retire (2026-12-01)

- Status: done
- Branch: `agy/s14-deeper-tab-retire`
- Commit: `391e6d6d1085d3ef348b9226d66bfabb511864bf` (based on `origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Diff stat: `4 files changed, 54 insertions(+), 30 deletions(-)`
- Worker: `ab21b9bfd5a87043b841a3a1c2252acd`; Verifier: `1f1202ecaeb439b0cc18a16dbdc0632e` (verdict PASS, 0 findings; first verifier `66d7cd8b` stopped on env restart)

## WPF Spec Checked on `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
- `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:39-52`: `BtnDeeper_Click` calls `ShowTab("deeper")`, retires `HasSeenDeeperTab`, calls `StopDeeperTabPulse()` and `App.Settings?.Save()`, and calls `UpdateDeeperWelcomeCardVisibility()`.
- `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:145`: `StopDeeperTabPulse()` -> `StopNavDoorHeaderPulse("deeper")`.
- `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:520-546`: `case "deeper":`.

## Implementation Notes
- Updated `case "deeper"` in `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:325-335` to run `InitializeDeeperHub()`, retire `CoreSettings.Current.HasSeenDeeperTab`, stop `"deeper"` nav-door pulse and save settings when unseen, call `UpdateDeeperWelcomeCardVisibility()`, and start `CheckDeeperSubmissionStatusesAsync()`.
- Removed dead `BtnDeeper_Click` (0 callers) from `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperTab.cs`.
- Parity ledger: updated `shell-deeper-tab` (line 95), kept `stub`.

## Tests
- Red before fix: `TabTransitionsTests.DeeperVisitRetiresFirstVisitPulseAndSyncsWelcomeCard` failed at line 154 (`Assert.True()` on `HasSeenDeeperTab`), 19 passed / 1 failed.
- Green after fix (verifier re-run): `TabTransitionsTests` + `DeeperFollowupTests` + `DeeperHubTests` 63 passed / 0 failed (20/20 `TabTransitionsTests`).
- Observed flake on `agy/base` / untouched test: `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle` at `TabTransitionsTests.cs:317` (`Expected: 1, Actual: 0.009974`) failed once intermittently under CPU load on both worker and verifier runs, and passed on clean reruns.
