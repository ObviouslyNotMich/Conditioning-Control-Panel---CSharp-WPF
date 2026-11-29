# Architecture & Cross-Head Rules (`agy-1129-pc-hosts`)

Recorded: 2026-11-29 against `CC-Labs-it/Conditioning-Control-Panel@42848928e618de490f52fcd3ccf3a2f48c37085b` (`agy/base`).

## Core Move Conventions (verified at `42848928e6`)
1. `CCP.Core` targets `net10.0` with `<RootNamespace>ConditioningControlPanel</RootNamespace>` and `InternalsVisibleTo` for `ConditioningControlPanel`, `ConditioningControlPanel.Tests`, `CCP.Core.Tests`, `CCP.Avalonia`, and `CCP.Avalonia.Tests`.
2. **CI Guard**: `bash .github/scripts/core-guards.sh` MUST pass on every branch. Forbidden in `CCP.Core`: `using System.Windows`, `DllImport`, `pack://`, `Microsoft.Win32`, `ProtectedData`, `Registry`, `App.*`, `GetManifestResourceStream`, `GetExecutingAssembly`, `typeof(...).Assembly`, `Assembly.GetEntryAssembly`. Also never add em dashes (`—`) in C# comments (matches `42848928e6`).
3. **Keeping WPF green**: When moving types to `CCP.Core`, update WPF callers in `ConditioningControlPanel/` and `Tests/ConditioningControlPanel.Tests/` so WPF stays compile-clean.

## Shared Core Shapes (keep identical across branches that touch them)
### 1. `CCP.Core/Services/PrizeCounter/CounterSheetRules.cs` (moved from WPF)
- Namespace: `ConditioningControlPanel.Services.PrizeCounter`.
- Replace `System.Windows.Size`/`Rect` with Core value types in the same file:
  ```csharp
  internal readonly record struct SheetSize(double Width, double Height);
  internal readonly record struct SheetRect(double Left, double Top, double Width, double Height)
  {
      public double Right => Left + Width;
      public double Bottom => Top + Height;
      public bool IsEmpty => Width < 0 || Height < 0;
      public static SheetRect Empty => new(double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
  }
  ```
- Define `public const string WhyFailed = "failed";` on `CounterSheetRules` (WPF `CounterSheetView.WhyFailed` forwards to `CounterSheetRules.WhyFailed`).
- Move `public static readonly string[] GameDoors = { "glassroad", "piecebypiece", "backroom", "rain-wardrobe" };` to `CCP.Core/Services/PrizeCounter/PrizeCounterRules.cs` (WPF `PrizeCounterHostService.GameDoors` forwards to `PrizeCounterRules.GameDoors`).
- `CounterSheetRules.SheetCloseReason` uses `CounterSheetRules.WhyFailed`, `PrizeCounterRules.CloseFailed`, `PrizeCounterRules.CloseBack`.
- Constants at WPF HEAD (`51850a9bb1`): `SideInsetDip = 44`, `BottomInsetDip = 40`, `GameTopDip = 28`.
- Update WPF call sites of `CounterSheetRules.Frame`: `ConditioningControlPanel/Controls/CounterSheetView.cs:753` and `Tests/ConditioningControlPanel.Tests/CounterSheetRulesTests.cs`.

### 2. `CCP.Core/Services/PrizeCounter/CounterSurface.cs` (moved `ICounterSurface` from WPF)
- Namespace: `ConditioningControlPanel.Services.PrizeCounter`.
- `internal interface ICounterSurface` with `object? Window { get; }` (replacing WPF `System.Windows.Window?`), `bool IsReady { get; }`, `bool IsForeground { get; }`, `void NavigatePage(string url, Action ready, Action<JObject> message)`, `void Post(object msg)`, `void FocusWeb()`, `void Close(bool animate)`.
- Keep WPF `WindowCounterSurface` in `ConditioningControlPanel/Services/PrizeCounter/CounterSurface.cs` (without duplicating `ICounterSurface`, returning `object? ICounterSurface.Window => _host.Window;`). Update WPF `PrizeCounterHostService.cs` sign-in call to `_host.Window as Window` AND update `Tests/ConditioningControlPanel.Tests/PrizeCounterHostTests.cs:86` (`Assert.Contains("RequestSignIn(_host.Window as Window)", src);` — discovered by `pc-1124-40` verifier on 2026-11-29).

### 3. Row #42 (`CounterSheetView.cs`) Seam in Avalonia
- At `42848928e6`, `CCP.Avalonia/Views/Controls/CounterSheetView.cs` (row #42) lives in another lane and is absent on `agy/base`.
- Host rows (`pc-1124-16`, `pc-1124-43`, `pc-1124-57`) define `CCP.Avalonia/Views/Controls/ICounterSheetView.cs`:
  - `ICounterSheetView`: `Window? DoorWindow`, `bool FocusDoorOnClose { get; set; }`, `Control? ScrimLayer { get; }`, `event Action? Retracted`, `int Open(Action<string> wantsClose)`, `void Load(int session, string url, Action ready, Action<JObject> message)`, `void Post(int session, object msg)`, `bool IsPageReady(int session)`, `bool IsForeground(int session)`, `void FocusPage(int session)`, `void Close(int session, bool animate)`.
  - `ICounterSheetDoor`: `ICounterSheetView? CounterSheet { get; }`.
  - `CounterSheetHost.MountFactory`: nullable static factory delegate matching WPF `CounterSheetView.Mount` signature (`Window door, Panel host, Control bar, string from, int zIndex, int insertAt, Func<Control?>? walletChip, bool warm`). Defaults to `null` until row #42 registers `CounterSheetView.Mount`, preserving WPF's exact fallback to the standalone counter window when no sheet is mounted.
  - `SheetCounterSurface`: `ICounterSurface` adapter wrapping `(ICounterSheetView view, int session)`.
- Document this seam in `docs/avalonia-decisions.html` and mark rows #16, #43, #57 as `partial` in `docs/avalonia-main-sync-20261124.html` (pending row #42 `CounterSheetView.cs`). Rows #40, #45, #76 close all gaps and are marked `wired`.
- **LauncherWindow `LockdownVeil` gotcha (`2026-11-29`, `pc-1124-16` verifier)**: On `agy/base`, `CCP.Avalonia/Views/Windows/LauncherWindow.axaml:455` nests `<Border x:Name="LockdownVeil">` inside `ContentRoot` instead of `RootGrid`, so `RootGrid.Children.IndexOf(LockdownVeil)` returns `-1`. Move `LockdownVeil` (dropping `Grid.RowSpan="3"`) to be a direct child of `RootGrid` directly before `EdgeHost` (matching WPF `LauncherWindow.xaml:630`), assert `InsertAt >= 0`, and run `LockdownVeilTests`.

### 4. Wear Routing (`pc-1124-76`)
- Move `FamilyRain/Desk/Chess/Profile/Kart`, `WearFamily(string? id)` (incl. `chess.finish.*`, `chess.board.*`, `chess.companion.*`, `chess.set.*`, `chess.banner.*`, `chess.insignia.*`, `prime.banner.*`), and `WearsFor(string? from, bool rainOn)` to `CCP.Core/Services/PrizeCounter/PrizeCounterRules.cs`; delegate WPF `PrizeCounterHostService` to `PrizeCounterRules`.
- Wire `GameWindow.Pbp.Wardrobe.cs` static `WearChessFromCounter`, `EmiDeskWindow.DeskItems.cs` static `WearDeskFromCounter`, `GlassroadHostRules.cs` + `GameWindow.Glassroad.cs` kart wear return, and `GameWindow.PrizeCounter.cs` `RouteWear` + `init.wears`.

## Build & Test Serialization
- Machine: 2 CPUs / 8 GB RAM.
- Always wrap `dotnet build` and `dotnet test` in `flock /tmp/dotnet.lock ...`.
- Always use filtered tests (`--filter "FullyQualifiedName~..."`). Never run the full `CCP.Avalonia.Tests` suite.
