# Row Outcomes (2026-12-05)

## Row A: `agy/s21-leaks-shell-a`
- Base: `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`)
- Pushed commit: `f7e3a282d3fe80d7642e97b0bd0de76a5b7cc0d2` on `fork` (`refs/heads/agy/s21-leaks-shell-a`) on 2026-12-05
- Diff stats vs base: `8 files changed, 267 insertions(+), 4 deletions(-)` (271 changed lines, under 300)
- Status: done (verified PASS by `verifier`)
- Files changed:
  - `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs` (A1)
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs` (A2)
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs` (A3)
  - `CCP.Avalonia/Views/Windows/CornerGifWindow.axaml.cs` (A4)
  - `CCP.Avalonia/Views/Windows/LayeredAudioWindow.axaml.cs` (A5)
  - `CCP.Avalonia/Views/Windows/WebcamLoadingSplash.axaml.cs` (A6)
  - `CCP.Avalonia/Views/Windows/BubbleCountResultWindow.axaml.cs` (A7)
  - `Tests/CCP.Avalonia.Tests/WindowLifetimeLeakTests.cs`
- Tests:
  - Red before fixes: `WindowLifetimeLeakTests` 0 passed / 7 failed
  - Green after fixes: `WindowLifetimeLeakTests` 7 passed / 0 failed
  - Filtered regression check (`CornerGifOverlayTests`, `BubbleResultMultiMonitorTests`, `EmiDeskSummonTests`, `LauncherWindowTests`): 80 passed / 0 failed

## Row B: `agy/s21-leaks-shell-b`
- Base: `f7e3a282d3fe80d7642e97b0bd0de76a5b7cc0d2` (`agy/s21-leaks-shell-a`, stacked fast-forward)
- Pushed commit: `0775e35e757ba861e6e9ea35bcdbd09d02a294a8` on `fork` (`refs/heads/agy/s21-leaks-shell-b`) on 2026-12-05
- Diff stats vs parent (`f7e3a282d3fe80d7642e97b0bd0de76a5b7cc0d2`): `7 files changed, 256 insertions(+), 26 deletions(-)` (282 changed lines, under 300)
- Status: partial (all 6 planned `MainShellWindow` leaks verified PASS by `verifier` and pushed; 5 lower-severity or high-PR-overlap overflow items remain documented in `leak-audit.md`)
- Files changed:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs` (B1)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TakeoverUi.cs` (B2)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileBubble.cs` (B3)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.ChasterBill.cs` (B4)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.JustDrop.cs` (B5)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.InviteTicket.cs` (B6)
  - `Tests/CCP.Avalonia.Tests/WindowLifetimeLeakTests.cs`
- Tests:
  - Red before fixes: `WindowLifetimeLeakTests` 7 passed (Row A) / 6 failed (Batch B)
  - Green after fixes: `WindowLifetimeLeakTests` 13 passed / 0 failed
  - Filtered shell regression checks (`ChasterBillTests` exit-bill 4/4, `LeashGateHooksTests` 1/1, `InvitePanelTests` shell ticket 3/3, `ProfileBubbleTests` 1/1, `TakeoverTabUiTests` 1/1, `JustDropWindowTests` 1/1): 11 passed / 0 failed
