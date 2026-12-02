# SkiaSharp ABI and Snowfall Port (2026-12-02)

## Cross-Version SkiaSharp ABI Break in `SnowSplat`
- Discovered on 2026-12-02 during worker run on `agy/s22-winter-snowfall` (`60eb73700282bd8f0fe55354946f214e12177afe`, based on `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`).
- `CCP.Core` compiles against `SkiaSharp` 2.88.8 (pinned to match WPF `SkiaSharp.Views.WPF` 2.88.8). `CCP.Avalonia` loads `SkiaSharp` 3.119.4 at runtime via `Avalonia.Skia` 12.2.0.
- `SKPixmap.GetPixelSpan()` changed its return type from `ReadOnlySpan<byte>` in 2.88.8 to `Span<byte>` in 3.119.4. Calling it from a `CCP.Core` binary inside `CCP.Avalonia` threw `MissingMethodException` at runtime (caught by `WinterLayerTests.Draw_RendersOnAvaloniaSkia3_RasterAndFallback`).
- Resolution at `60eb737002`: replaced `SKPixmap.GetPixelSpan()` in `CCP.Core/Services/Season/SnowSplat.cs` with `SKPixmap.GetPixels()` (`IntPtr`) and `Marshal.ReadInt32`/`Marshal.WriteInt32`.
- `SnowSprites.Atlas`, `SpriteBatch.DrawAtlas`, `SKPaint.FilterQuality`, and `SKRotationScaleMatrix.Create` all ran cleanly at runtime on both SkiaSharp 2.88.8 (`CCP.Core.Tests`) and 3.119.4 (`CCP.Avalonia.Tests`).

## Architecture Choice for `s22-winter-snowfall`
- On 2026-12-02 (`60eb737002`), moved `SnowFall.cs`, `SnowSprites.cs`, and `SnowSplat.cs` to `CCP.Core/Services/Season/` via `git mv` (preserving namespace `ConditioningControlPanel.Services.Season`).
- Ported snowfall-only `WinterLayer` to `CCP.Avalonia/Views/Overlays/WinterLayer.cs` and wired `Attach` into `MainShellWindow.axaml.cs` and `LauncherWindow.axaml.cs`.
- Kept ledges (`SnowEdges`, `SnowSilhouette`, `SnowLedge`, `SnowScene`), frost, lights, and hats out of this lane because they are tracked by later lanes (`s22-winter-snow-ledges-a`, `s22-winter-snow-ledges-b`, `s22-winter-frost-lights`, `s22-winter-hats`).
- On Avalonia GPU surfaces where `ISkiaSharpApiLease.SkSurface` is null or `PeekPixels()` returns null, `WinterLayer` falls back from `SnowSplat` to `SpriteBatch` so fine flakes still draw.

## Verifier Catch: Clock Epoch Mismatch (2026-12-02)
- At `60eb737002`, the verifier (`2ca365b26c`) caught that `WinterLayer` initialized `_fall = new(new Random(), 0)` (setting `SnowWind._gNext` to 4..8 s) while defaulting `Clock` to raw monotonic uptime (`Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency`).
- That fired an immediate `SeasonCues.RaiseGust` on frame 1 of every launch and caused float precision drift on multi-week Linux uptime.
- Sent back to worker to switch to per-instance `Stopwatch.StartNew()` matching WPF `ConditioningControlPanel/Services/Season/WinterLayer.cs:42,141`, plus `SnowSplat.Begin` disposal on `_ppd <= 0` and row 277 doc precision.
- Resolved and verified PASS at `adc5f69e3a4078ca6e746e046e82fd19c8eb5892` (297 changed lines, 15 Core tests and 8 Avalonia tests passing, `core-guards.sh` passing), pushed to `fork` as `agy/s22-winter-snowfall` on 2026-12-02.
