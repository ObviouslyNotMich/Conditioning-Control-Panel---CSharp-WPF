# Decision: `s12-browser-offline-chip` (2026-11-29)

- Checked `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`):
  - `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:661-666`: blocks embedded navigation in offline mode, calls `NotifyBrowserBlockedOffline()` when `userInitiated`, and returns `false`.
  - `ConditioningControlPanel/Views/Controls/Companion/Runtime/CompanionLinkLauncher.cs:48-65`: has no `OfflineMode` check; when `NavigateToUrlInBrowser` returns `false`, it releases the media claim and falls through to `Process.Start` for HTTPS links.
- Checked `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`):
  - `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs:29-30` (added in `f979d6a55`) blocks external fallback when `OfflineMode` is true with an inaccurate comment citing `MainWindow.Browser.cs:657-667`.
  - `docs/avalonia-decisions.html` has no decision authorizing divergence from WPF here.
- Decision (2026-11-29): Implement strict WPF parity on isolated branch `agy/s12-browser-offline-chip` (remove the launcher's `OfflineMode` early return so offline HTTPS watch chips show the offline toast from embedded refusal and fall through to external fallback, matching WPF, while non-HTTPS remains blocked). Keep it isolated as its own small PR and flag in the report that the owner can merge for strict WPF parity or close if WPF is to be changed instead.
