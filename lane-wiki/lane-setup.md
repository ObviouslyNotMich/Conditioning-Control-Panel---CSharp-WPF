# Lane Setup: agy15-s22-snow-ledges-a

## Base and Preflight (2026-12-02)
- Base repo: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Local branch `agy/base` checked out at `4886f5ae20b0168d75e9cb11b4461ac152809873` (`origin/avalonia-port/agy-s22-winter-snowfall`).
- Remote `fork`: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Taken check (`git ls-remote fork 'refs/heads/agy/s22-winter-snow-ledges*'`): empty on 2026-12-02.
- Open PR check on `CC-Labs-it/Conditioning-Control-Panel` (2026-12-02): #6165 (`s22-winter-core`), #6216 (`s22-winter-snowfall`, our START), #6219 (`s22-winter-sounds`); none touch `SnowLedge`, `SnowEdges`, or `SnowSilhouette`.
- Baseline checks on `agy/base` (`4886f5ae20b0168d75e9cb11b4461ac152809873`):
  - `bash .github/scripts/core-guards.sh`: PASS
  - `python3 .github/scripts/avalonia_docs.py --check`: PASS
  - `SnowFallTests` (Core, Release): PASS
  - `WinterLayerTests` (Avalonia, Release): PASS (5/5)

## SkiaSharp Pinning (as of 4886f5ae20)
- `CCP.Core/CCP.Core.csproj` pins `SkiaSharp` `2.88.8` (matches WPF `SkiaSharp.Views.WPF` `2.88.8`).
- `CCP.Avalonia` resolves `SkiaSharp` `3.119.4` transitively via `Avalonia.Skia` `12.2.0`.
- Core files moved by `git mv` (`SnowFall.cs`, `SnowSprites.cs`, `SnowSplat.cs`, `SnowLedge.cs`) must remain ABI-compatible between SkiaSharp 2.88.8 and 3.119.4 (avoid `SKPixmap.GetPixelSpan()` in Core).
- `CCP.Core/Properties/AssemblyInfo.cs` grants `InternalsVisibleTo` to `ConditioningControlPanel`, `ConditioningControlPanel.Tests`, `CCP.Core.Tests`, `CCP.Avalonia`, and `CCP.Avalonia.Tests`.

## Row Split Plan (decided 2026-12-02)
WPF source size at `4886f5ae20`: `SnowLedge.cs` (438 lines), `SnowEdges.cs` (235 lines), `SnowSilhouette.cs` (199 lines), plus `WinterLayer.cs` hook and tests -> over 300 changed lines in one PR. Per the row spec, split into two stacked PRs, each under 300 changed lines:

1. **Part 1 (`agy/s22-winter-snow-ledges-a`, base `4886f5ae20`)**:
   - `git mv ConditioningControlPanel/Services/Season/SnowLedge.cs CCP.Core/Services/Season/SnowLedge.cs`.
   - Replace `System.Windows.Rect Clip` with `SkiaSharp.SKRect Clip = SKRect.Empty` and update WPF `ConditioningControlPanel/Services/Season/SnowScene.cs` (2 lines: convert `Rect` to `SKRect` in `Saw`, guard `!l.Clip.IsEmpty` in `Move`).
   - Move `OnWords = 0.18f`, `WordScale` (`ConditionalWeakTable<float[], float[]>`), `HoldScale`, and `SetHoldScale` onto `SnowLedge` in Core; delegate WPF `ConditioningControlPanel/Services/Season/SnowSilhouette.cs` to `SnowLedge`.
   - Add `Tests/CCP.Core.Tests/SnowLedgeTests.cs` (TDD).
   - Update `docs/avalonia-parity.html` (`s22-winter-snow-ledges-a` -> `partial`) and `docs/avalonia-main-sync-20261202.html` for Part 1.

2. **Part 2 (`agy/s22-winter-snow-ledges-a-part2`, stacked on Part 1)**:
   - Port `CCP.Avalonia/Views/Overlays/SnowEdges.cs` and `CCP.Avalonia/Views/Overlays/SnowSilhouette.cs` (matching WPF commits `d21394007c`, `7052a57fad`, `1e97dafc41`, `c18c28acd6`, `7fd2007c9c`, `ce560945e8`).
   - Hook `SnowEdges`, `SnowSilhouette`, and `SnowLedge` discovery, measurement/retry/flat-fallback, growth/slump, cap rendering, and immediate panic clear into `CCP.Avalonia/Views/Overlays/WinterLayer.cs`.
   - Leave `SnowScene` knock-off/chunks/pointer-plow/holiday-card-no-knock to lane `s22-winter-snow-ledges-b`.
   - Add headless tests in `Tests/CCP.Avalonia.Tests/WinterLayerTests.cs` (including fail-before-fix proof for panic clearing ledges).
   - Update `docs/avalonia-parity.html` (`s22-winter-snow-ledges-a` -> `wired`) and `docs/avalonia-main-sync-20261202.html` (mark the 6 commits `ported`).
