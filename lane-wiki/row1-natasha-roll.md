# Row 1: s12-flash-natasha-roll (2026-11-29)

- Branch: `agy/s12-flash-natasha-roll` (pushed to `fork` at `e70b900c101e2b496f5fba8fac2db3b6bb93e812`, base `ab1886865d`).
- Diff stat: `5 files changed, 273 insertions(+), 13 deletions(-)` (286 changed lines).
- Files: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.Deck.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs`, `docs/avalonia-parity.html` (line 515).
- Verification: Verifier `PASS`; filtered tests `FlashNatashaTests|FlashLuckyTests|FlashWireTests` 28/28 passed (and `FlashNatashaTests` 3/3 passed after `origin/main` line-citation amend).

## Seams Available for Row 2 (`s12-flash-natasha-dodge`)

As of `e70b900c101e2b496f5fba8fac2db3b6bb93e812`:
- `FlashOverlayWindow.IsNatasha` (set before `Spawn`)
- `FlashOverlayWindow.NatashaDodgeUntil` (`FlashOverlay.Clock` timestamp = spawn + `DodgeMs`)
- `FlashOverlayWindow.NatashaDodgeRing`
- `FlashOverlayWindow.HideDodgeRing()`
- `FlashOverlay.ShowOwned`: calls `Spawn(...)`; Row 2 can start Natasha dodge tracking right after `Spawn(...)` returns true.
- `FlashOverlayWindow.MakeClickable`: handles `PointerReleased` (`outcome == FlashDragOutcome.Fling`); Row 2 can handle fling-as-dodge there.

## Friction Noted

- Worker 1 initially cited `sync/73-linux` line numbers for `FlashService.cs` (+6 offset after L1672); verifier caught it, Worker 1 amended to exact `origin/main` lines. See [wpf-line-offset.md](wpf-line-offset.md).
- `dotnet` under `flock` needs `flock -o` and `--disable-build-servers`. See [dotnet-flock.md](dotnet-flock.md).
