# Row s14-billboard-link-copy (2026-12-01)

- Status: done
- Branch: `agy/s14-billboard-link-copy`
- Commit: `74e90b5be8968ccea48283dac642f517eddd8677` (based on `origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Diff stat: `4 files changed, 193 insertions(+), 12 deletions(-)`
- Worker: `d2b6dfbc116764589b5fc37a182ceb58`; Verifier: `5750aeee8d6ca963b1216fb64b87627c` (verdict PASS, 0 findings)

## WPF Spec Checked on `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
- `ConditioningControlPanel/MainWindow/MainWindow.DashboardBillboard.cs:128-130`: `BillboardActionKind.Link` calls `Helpers.BrowserLauncher.OpenUrlOrPrompt(action.Target, card.Spec.Title)`.
- `ConditioningControlPanel/Helpers/BrowserLauncher.cs:62-82`: copies URL to clipboard on failed open (swallowing clipboard lock exceptions), builds `msg_browser_no_default` (when purpose is null/empty) or `msg_browser_no_default_for(purpose)` + `msg_browser_link_copied(url)`, and shows `title_open_link_in_browser`.

## Implementation Notes
- Routed `BillboardActionKind.Link` in `MainShellWindow.DashboardBillboard.cs` through `OpenBillboardLinkAsync(action.Target, card.Spec.Title)` using existing `ExternalOpener.Allowed` / `ExternalOpener.Open` and `MessageDialog.ShowLinkCopiedAsync` seams, with `_billboardReleased` guard on closed shells.
- Made `purpose` optional (`string? purpose = null`) in `MessageDialog.ShowLinkCopiedAsync` with `msg_browser_no_default` fallback when empty.
- Existing localization keys in all 10 language files covered all strings; no new localization keys added.
- Parity ledger: updated `shell-dashboard-billboard` (line 89), kept `stub`.

## Tests
- Red before fix: `DashboardFoldBillboardTests.FailedBillboardLinkCopiesUrlAndShowsWpfPrompt` failed (`Assert.Single() Failure: The collection was empty`), 5 passed / 1 failed.
- Green after fix (verifier re-run): `DashboardFoldBillboardTests` 8 passed / 0 failed.
