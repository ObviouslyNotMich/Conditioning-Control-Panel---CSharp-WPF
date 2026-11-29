# Swarm Report — `agy-1129-pc-hosts`

- **Date**: 2026-11-29
- **Base (`agy/base`)**: `42848928e618de490f52fcd3ccf3a2f48c37085b` (`avalonia-port/agy-pc-1124-27`)
- **Fork remote**: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Budget**: 6 / 6 rows completed, verified (`ponytail-review` + `code-review` + `core-guards.sh`), and pushed.

## Results

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| `pc-1124-16` | `agy/pc-1124-16` | `155818d53234ab478e143cdddff731473b72931d` | `partial` | 16 (+582/-75) | `CounterSheetRulesTests` (22/22 pass); `PrizeCounterSheetDoorTests` + `GameWindowTests.PrizeCounter` (11/11 pass); `LockdownVeilTests` + `SparkleWalletTests` (18/18 pass) | Moved `CounterSheetRules` to Core, wired `SparkleWallet.CounterRequested`, `MainShellWindow`/`LauncherWindow` doors (`LockdownVeil` under `RootGrid`), and `sheet.html`/`init.sheet`; awaits row #42 `CounterSheetView.cs` via `ICounterSheetView` seam. |
| `pc-1124-40` | `agy/pc-1124-40` | `d74ef8ee04b382271982452777fed400525db3a3` | `done` | 12 (+542/-109) | `CounterSurfaceTests` (4/4 pass); `PrizeCounter*` Avalonia (13/13 pass); Core `PrizeCounter` (38/38 pass) | Moved `ICounterSurface` (`object? Window`) to Core, refactored `GameWindow.PrizeCounter` + Escape/panic/exit/PBP hooks over `ICounterSurface` + `WindowCounterSurface`, updated WPF `PrizeCounterHostTests.cs:86`; row #40 marked `wired`. |
| `pc-1124-43` | `agy/pc-1124-43` | `03378a6d31474e8ddc1b5643867d46ecac4e8ff9` | `partial` | 20 (+688/-110) | `CounterSheetDoorOwnershipTests` (5/5 pass); `PrizeCounter*` Avalonia (14/14 pass); `LockdownVeilTests` (9/9 pass); Core `PrizeCounter` (38/38 pass) | Wired per-window `ICounterSheetDoor` ownership on `MainShellWindow` (`zIndex: 9990`, `BuildingHiddenForBoot`) & `LauncherWindow` (before `LockdownVeil`), `SheetCounterSurface`, kept-Escape, and generation/token-guarded sign-in; awaits row #42 `CounterSheetView.cs`. |
| `pc-1124-45` | `agy/pc-1124-45` | `71fa51cecc8aa7bad4f95694a191040cb401cddb` | `done` | 7 (+132/-22) | `CounterSheetInsetTests` + Core `PrizeCounter` (47/47 pass) | Moved `CounterSheetRules.cs` to Core preserving `SideInsetDip = 44`, `BottomInsetDip = 40`, `GameTopDip = 28` and updated WPF callers/tests; row #45 marked `wired`. |
| `pc-1124-57` | `agy/pc-1124-57` | `8ebcc01f4f19795131b5b281935a62561e2f4c60` | `partial` | 20 (+685/-135) | `GameCounterSheetTests` (6/6 pass); `PbpCounter` + `Glassroad` + `PrizeCounter` (75/75 pass); Core `PrizeCounter` (38/38 pass) | Added `GameCounterSheet` + `GameWindow.RootGrid`, cold mount (`GameTopDip = 28`), `Freeze()`/`Thaw()` with calm-close focus restore, `Force3D`, `PickSurface`/`ClosesOpenFirst`, and counter-first Escape; awaits row #42 `CounterSheetView.cs` + BackRoom/RainWardrobe hosts (`GameWindow.Pbp.Wardrobe.cs` untouched). |
| `pc-1124-76` | `agy/pc-1124-76` | `8ea36210dc88784081f5028c3be95529aa80d6e2` | `done` | 14 (+551/-76) | `PrizeCounterWearRulesTests` + `PbpLookRules` (45/45 pass); `PrizeCounterWearRouteTests` (4/4 pass; 73/73 with `PrizeCounter` + `Glassroad`) | Moved `WearFamily` (incl. all 5 `chess.finish.*`), `WearsFor`, and `PbpLookRules.Wears` to Core; wired `WearChessFromCounter`, `WearDeskFromCounter` (FIFO dispose settlement), Glassroad kart `OwnedFrame(wear)`/`CounterReturn`, and full `RouteWear`/`init.wears`; row #76 marked `wired`. |

## Skipped Rows
None. All 6 assigned rows were free on `origin` and `fork`, implemented in isolated worktrees from `agy/base`, verified, and pushed.

## Tests That Already Failed on `agy/base`
None. Baseline runs on `agy/base` (`42848928e618de490f52fcd3ccf3a2f48c37085b`) passed with 0 failures (`CCP.Core.Tests` `FullyQualifiedName~PrizeCounter`: 0 failed; `CCP.Avalonia.Tests` `FullyQualifiedName~PrizeCounter|ShopPreviewAvaloniaTests`: 10/10 passed).

## Lane Wiki & Retrospective
Included in `lane-wiki/` on this branch (`index.md`, `environment.md`, `architecture.md`, `row-pc-1124-*.md`, and `retro.md` covering `pc-1124-16` and `/tmp/dotnet.lock` improvements).
