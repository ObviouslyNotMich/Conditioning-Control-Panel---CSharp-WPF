# Row s14-deeper-hub-stale (2026-12-01)

- Status: done
- Branch: `agy/s14-deeper-hub-stale`
- Commit: `135e614e6f068adf7aa987ce71e1f3675371a371` (based on `origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Diff stat: `3 files changed, 202 insertions(+), 17 deletions(-)`
- Worker: `7ca30f39838f5c7aa35526a0e5583f9f`; Verifier: `e02c290caa7c1d82a86540d13c487c3a` (verdict PASS, 0 findings)

## WPF Spec Checked on `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
- `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:97-118` (`OpenDeeperBundledDemo`: scans active `App.EnhancementLibrary.ScanLibrary()` by filename `welcome.ccpenh.json`; shows missing-demo dialog using `deeper_dialog_title` / `deeper_demo_missing_text`).
- `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:571-595` (`OpenDeeperEditor`: checks non-empty `filePath`, recovers from stale/throwing editor handles with `Diag.Swallowed(ex, "stale editor handle")` and removes stale key before opening a fresh window).
- `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:705-722` (`OpenDeeperFile`: always shows warning dialog on load failure).

## Implementation Notes
- `OpenDeeperEditor` ignores empty `filePath` keys, treats non-visible or null-`PlatformImpl` handles as stale, catches activation/state exceptions via `Diag.Swallowed(ex, "stale editor handle")`, and guards `Closed` removal with `ReferenceEquals(current, window)`.
- Extracted `ShowDeeperErrorDialog(string title, string message)` reusing the trunk's `DeeperEditorErrors` + `ShowDialogSafe<bool?>(this)` seam so `OpenDeeperEditor`, `OpenDeeperFile`, and `OpenDeeperBundledDemo` all surface dialogs when the shell is hidden and close on `PanicSurfaces` (`deeper-editor-error`) and `OnEngineStopped`.
- `OpenDeeperBundledDemo` guards `_deeperHubClosed`, calls `EnsureDeeperLibrary()`, and scans `_deeperLibrary.ScanLibrary()`.
- Parity ledger: updated `shell-deeper-hub` (line 93), kept `wired`.

## Safety Path & Tests
- Red before fix (Slice 1): `OpenDeeperEditorRecoversFromStaleEditorHandle` failed (`Assert.Single() Failure: The collection was empty`).
- Red before fix (Slices 2 and 3, including safety/panic path): `HiddenShellDeeperFileAndMissingDemoDialogsSurfaceAndCloseOnPanicAndStop` failed (`Assert.Single() Failure: The collection was empty` at `DeeperHubTests.cs:686`) and `OpenDeeperBundledDemoScansTheActiveLibrary` failed (`Assert.Single() Failure: The collection was empty` at `DeeperHubTests.cs:762`).
- Green after fix: `DeeperHubTests` 14 passed / 0 failed (verifier re-run); worker combined run with `DeeperFollowupTests` 17 passed / 0 failed.
