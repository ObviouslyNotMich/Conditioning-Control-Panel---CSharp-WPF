# Swarm Report: agy17-leaks-shell

Baseline: `CC-Labs-it/Conditioning-Control-Panel` branch `sync/73-linux` checked out as `agy/base` at `be9ccf902a08f0beaad164fef369ffb3eee2e085` on 2026-12-05.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s21-leaks-shell-a | `agy/s21-leaks-shell-a` | `f7e3a282d3fe80d7642e97b0bd0de76a5b7cc0d2` | done | `LauncherWindow.axaml.cs`, `EmiDesk/EmiDeskService.cs`, `EmiDesk/EmiDeskWindow.axaml.cs`, `CornerGifWindow.axaml.cs`, `LayeredAudioWindow.axaml.cs`, `WebcamLoadingSplash.axaml.cs`, `BubbleCountResultWindow.axaml.cs`, `WindowLifetimeLeakTests.cs` (8 files, +267/-4 = 271 lines) | `WindowLifetimeLeakTests` (7 passed, 0 failed; red before fix: 0 passed, 7 failed); filtered regressions (80 passed, 0 failed) | Fixed 7 non-shell window handler and timer leaks (A1 to A7) with zero open-PR overlap; verified PASS. |
| s21-leaks-shell-b | `agy/s21-leaks-shell-b` | `0775e35e757ba861e6e9ea35bcdbd09d02a294a8` | partial | `MainShellWindow.LeashGate.cs`, `MainShellWindow.TakeoverUi.cs`, `MainShellWindow.ProfileBubble.cs`, `MainShellWindow.ChasterBill.cs`, `MainShellWindow.JustDrop.cs`, `MainShellWindow.InviteTicket.cs`, `WindowLifetimeLeakTests.cs` (7 files, +256/-26 = 282 lines vs `-a`) | `WindowLifetimeLeakTests` (13 passed, 0 failed; red before fix: 7 passed, 6 failed); filtered shell regressions (11 passed, 0 failed) | Stacked on `-a`; fixed 6 `MainShellWindow` runner/timer leaks (B1 to B6); 5 low-severity or high-PR-overlap items remain in `lane-wiki/leak-audit.md`. |

## Skipped Rows and Skipped Leaks

- No assigned rows were skipped. Both `agy/s21-leaks-shell-a` and `agy/s21-leaks-shell-b` were untaken on `fork`, verified, and pushed.
- Three confirmed leaks found during the 287-file audit were skipped because open PRs already fix them:
  - `MainShellWindow.ServerBanners.cs:32-33` (startup marquee and server update `DispatcherTimer.RunOnce` handles): already fixed in open PR `#6129` (`avalonia-port/agy-s14-banner-timers-dispose`).
  - `LauncherWindow.Lobby.cs:45` and `LauncherWindow.axaml.cs:120` (`_lobby.Changed -= PaintLobby`): already fixed in open PR `#6018` (`avalonia-port/agy-s12-billboard-live-card`).
  - `EmiDesk/EmiDeskService.Speech.cs:115` and `EmiDesk/EmiDeskService.AppMoments.cs:43-46` (`_avatarHoldTimer` and `AppMoments` subscriptions): already fixed in open PR `#6202` (`avalonia-port/agy-s17-emidesk-exit-wiring`).
- Five lower-severity or high-PR-overlap items were left as overflow beyond the two under-300-line branches and are documented in `lane-wiki/leak-audit.md` (`MainShellWindow.Tray.cs:116` with 4 open PRs, `MainShellWindow.BrowserPopout.cs:84`, `MantraWindow.axaml.cs:226`, `MainShellWindow.PanicKey.cs:302` with 3 open PRs, and bounded 200 ms fade-to-close `RunOnce` helpers).

## Tests That Already Failed on agy/base

- Baseline warmup on `agy/base` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`): `DevicesCalibrateLifetimeTests` passed (4 passed, 0 failed).
- During Row B regression testing on 2 CPUs, the unrelated pre-existing test `CCP.Avalonia.Tests.ChasterBillTests.LeashCutRefreshesBalanceRunAndOpenReceipt` hit VSTest's 25 s blame-hang inactivity timeout when run inside a broader `ChasterBillTests` class run (`worker-b` `task-124.log`); the 4 exit-bill `ChasterBillTests` methods relevant to Row B all passed (4 passed, 0 failed).
- The full `CCP.Avalonia.Tests` suite was not run (per lane rules).
