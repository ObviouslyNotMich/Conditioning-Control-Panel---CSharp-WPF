# Swarm Report: agy19-linux-platform

- Date: 2026-12-08
- Base branch / commit: `agy/base` at `fc80458e67b2f28c710025826533ce9a6848c490` (`origin/lp/candidate-1207`)
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Rows

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| N14 | `agy/1208-room-warp-restore` | `0e3d4b8292f0bca4432e92a8ecc39bdf64410536` | done | `CCP.Avalonia/Possession/Effects/RoomWarpEffect.cs`, `Tests/CCP.Avalonia.Tests/PossessionRoomWarpTests.cs` (241 lines) | `PossessionRoomWarpTests` (26 passed, 0 failed, 0 skipped) | Ported `SizeToContent` content-sized restore per WPF `RoomWarpEffect.cs:61,310-321,326-365`; red-before-fix confirmed on squeeze/undo/panic (4 failed) and non-Normal `WindowState` (2 failed). |
| N16 | `agy/1208-x11-alttab` | `052d139763690f5b769a3587c18706fe5c87604f` | done | `CCP.Avalonia/Platform/X11PanicKey.cs`, `Tests/CCP.Avalonia.Tests/X11AltTabTests.cs` (221 lines) | `X11AltTabTests`, `X11PauseKeyTests` (6 passed, 0 failed, 0 skipped) | Ported X11 Alt+Tab Gamer Girl check on existing `X11PanicKey.Listen` seam per WPF `MainWindow.xaml.cs:934-948` and `AchievementEngine.cs:98-101` using gated `XQueryKeymap`. |
| N40 | `agy/1208-awareness-portal-notice` | `a35f097bb6cfc83f0a6c5c7d715568b09808f3da` | done | `CCP.Avalonia/Platform/ScreenOcrService.cs`, `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml`, `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/AwarenessPortalNoticeTests.cs`, 10 files in `CCP.Core/Localization/Languages/*.json` (275 lines) | `AwarenessPortalNoticeTests`, `ScreenOcrServiceTests`, `ScreenFrameSourceTests` (29 passed, 0 failed, 0 skipped) | Added Linux-only one-shot Wayland portal refusal toast and banner keeping switch state unchanged, localized (`awareness_ocr_portal_refused`) in all 10 language files. |

## Skipped Rows

None. All 3 assigned rows (`N14`, `N16`, `N40`) were implemented in separate worktrees from `origin/lp/candidate-1207`, verified by `verifier`, and pushed to `fork`.

## Tests That Already Failed on agy/base

None observed in the filtered test suites run for this lane:
- `PossessionRoomWarpTests`: 20 pre-existing tests passed on `agy/base` (only the 4 newly added tests failed before the fix).
- `X11PauseKeyTests`: 2 pre-existing tests passed.
- `ScreenOcrServiceTests` and `ScreenFrameSourceTests`: 17 pre-existing tests passed.
