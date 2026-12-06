# Overlay Per-Frame / Per-Tick Allocation Audit

- **Date:** 2026-12-06
- **Repo / Commit:** `CC-Labs-it/Conditioning-Control-Panel` @ `be9ccf902a` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`, `agy/base`)
- **Lane:** `agy18-perf-overlays`
- **Scope:** Read-only audit of per-frame (`Render`, `ICustomDrawOperation`, `RequestAnimationFrame`) and per-tick (`BeatLoop`, `FrameClock`, `DispatcherTimer`) allocations across `CCP.Avalonia/Views/Overlays/` and `CCP.Avalonia/Views/Chaos/`.

---

## 1. Ranked Table of Hot Per-Frame / Per-Tick Allocation Sites

Only genuine **hot-path** allocations (firing every 16-50 ms while an overlay is active) are ranked below. One-time spawn/setup allocations and already-clean overlays are listed separately in §2.

| Rank | Frequency & Scope | File | Method & Lines | Exact Allocating Expressions | Est. Diff Lines | Existing Test Classes |
|---:|---|---|---|---|---:|---|
| 1 | **30 fps** (always-on while Chaos Hub open) | `CCP.Avalonia/Views/Chaos/ChaosHubMenuFx.cs` | `Render` `:185-213`, `DrawFrame` `:160-184`, `Step` `:146` | `:190` **`new SKRoundRect(...)` undisposed native leak every frame**; `:189` `new SKPictureRecorder()`; `:206-210` `new SKPaint` + **14× per frame** `new[] { SKColor, SKColor }` + `SKShader.CreateRadialGradient(...)` (420 shaders/sec); `:196,201` `new SKPaint` + per-twinkle `new[] { SKColor, SKColor }` + `SKShader.CreateRadialGradient`; `:167,177-180` 4× `new SKPaint`, `new[] { SKColor[3] }`, `new[] { float[3] }`, `SKShader.CreateLinearGradient`, `Channel(2)` (`new float[20]` + `SKColorFilter.CreateColorMatrix`); `:146` `_spots.Sum(...)` | ~55 | `ChaosHubMenuFxTests` |
| 2 | **30 fps** (always-on during Chaos Story run) | `CCP.Avalonia/Views/Chaos/ChaosBackdropWindow.cs` | `ChaosBackdropPlate.Render` `:209-273`, `Step` `:190` | `:216` `new SKPictureRecorder()`; `:226,237,259` 3× `new SKPaint`; `:248-254` during sheen: 3× `new SKPaint`, `SKColor[3]`, `float[3]`, `SKShader.CreateLinearGradient`, `ChaosHubLogoFx.Channel(2)` (`new float[20]` + `SKColorFilter`); `:265-266` per-twinkle `SKColor[2]` + `SKShader.CreateRadialGradient`; `:190` `_spots.Sum(...)` | ~45 | `ChaosBackdropTests` |
| 3 | **30 fps** (always-on while Chaos Hub open) | `CCP.Avalonia/Views/Chaos/ChaosHubLogoFx.cs` | `Render` `:172-220`, `Step` `:156` | `:180` `new SKPictureRecorder()`; `:185,206` 2× `new SKPaint`; `:196-202` during sheen: 3× `new SKPaint`, `SKColor[3]`, `float[3]`, `SKShader.CreateLinearGradient`, `Channel(2)` (`new float[20]` + `SKColorFilter`); `:213-214` per-twinkle `SKColor[2]` + `SKShader.CreateRadialGradient`; `:156` `_spots.Sum(...)` | ~40 | `ChaosHubLogoTests` |
| 4 | **60 fps** (always-on during Chaos runs with field FX / tethers / residue) | `CCP.Avalonia/Views/Overlays/ChaosFieldFxOverlay.cs` | `FieldCanvas.Render` `:251-285` | `:267` `new ImmutablePen(S(p.Color), p.Thickness)` per Ring; `:270` `new ImmutablePen(..., PenLineCap.Round)` per Shard; `:273-274` `new ImmutablePen(..., new ImmutableDashStyle(new double[] { 4, 3 }, 0), PenLineCap.Round)` (3 heap allocs per Tether per frame) | ~25 | `ChaosFieldFxOverlayTests`, `ChaosBoundTetherTests`, `ChaosSizeQueenTests`, `ChaosAftermathResidueTests`, `ChaosRabbitTrailOverlayTests` |
| 5 | **60 fps** (always-on desktop overlay + shared by Chaos DVD/Pop/Banner/Announcer/Takeover) | `CCP.Avalonia/Views/Overlays/BouncingTextOverlay.cs` | `NextFrame` `:211-216`, `OutlinedTextBlock.Render` `:487-492` | `:215` `w.RequestAnimationFrame(now => { ... })` allocates display class + `Action<TimeSpan>` every 16 ms frame; `:490` `new Pen(Stroke, (Pad - 6) * 2, lineJoin: PenLineJoin.Round)` allocates mutable `Pen` on every frame for every outlined word | ~15 | `TextOverlayTests`, `BouncingTextScrawlTests`, `ScrawlOverlayTests` |
| 6 | **30-60 fps** (always-on ambient + Chaos bubble field) | `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs` | `StepRabbitTrails` `:1185-1196`, `TickChaosRipples` `:459`, `TickChaosResidues` `:497`, `StepPlayerRipples` `:574`, `TickBoundPairs` `:708`, `Layer.Render` `:1561,1587-1588` | `:1185` **`RabbitTrails.Keys.Where(...).ToList()` runs every 30 ms even in ambient-only mode (0 rabbits)**; `:1188,1196` `new List<AmbientBubble>()` + `trail.Points.Any(t => ...)` closure per bubble per darter; `:459,497,574` `Field.Bubbles.ToArray()` per active ripple/residue; `:708` `BoundHalves.ToArray()`; `:1561` `new EllipseGeometry(rect)` per tease bubble per frame; `:1587-1588` `new FormattedText(...)` (full text shaping) per tease bubble hint per frame | ~45 | `BubbleOverlayTests`, `BubbleChaosShineTests`, `BubbleLuckyGlowTests`, `BubbleOverlayGoldenGlowTests`, `BubbleSharedStageTests`, `FrothOverlayTests`, `TeaseReviewTests`, `ChaosRabbitTrailTests` |
| 7 | **60 fps** (always-on entire Chaos run via infinite `lust:shimmer` tween) | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs` | `StepTweens` `:1366-1388`, `ShakeOffsetAt` `:1392-1398` | `:1368` `foreach (var pair in _tweens.ToList())` allocates `List<KeyValuePair<string, Tween>>` + array every 16 ms for the entire run; `:1394` `double[] xs = { ... }` allocates array per streak-shake frame | ~15 | `ChaosHudLiveRunTests`, `ChaosHudShimmerTests`, `ChaosHudGraceTests`, `ChaosHudInputTests` |
| 8 | **60 fps** (while Chaos draft / story / recap open; infinite `story:chevron`, 16s `story:bgzoom`) | `CCP.Avalonia/Views/Chaos/ChaosOverlayWindow.axaml.cs` | `StepTweens` `:1466-1488` | `:1468` `foreach (var pair in _tweens.ToList())` allocates `List<KeyValuePair<string, Tween>>` + array every 16 ms while any tween is active | ~12 | `ChaosOverlayArtTests`, `ChaosCountdownInputTests`, `ChaosRunHostTests` |
| 9 | **30 fps** (always-on Super Steam) | `CCP.Avalonia/Views/Overlays/SteamOverlay.cs` | `SteamCanvas.Draw` `:209-256` | `:218` `rect.ToString()` allocates formatted string every 33 ms despite `_px` being `readonly`; `:250` `AfterglowLineDraw.FaceFor(CoreSettings.Current.SubliminalFont)` trims/locks/looks up every 33 ms (same in `AfterglowLineOverlay.cs:174`) | ~12 | `SteamOverlayTests`, `SteamOverlayGentleTests` |
| 10 | **30 fps** (always-on Windows Brain Drain capture) | `CCP.Avalonia/Views/Overlays/BrainDrainOverlay.cs` | `PresentFrames` `:175-199` | `:177` `foreach (var w in Frames.Keys.ToArray())` allocates `Window[]` every 33 ms solely because `:194` rewrites the value-tuple entry (note: `Reconcile` `:167-171` also does LINQ allocs at 500 ms) | ~18 | `BrainDrainOverlayLifecycleTests`, `BrainDrainIntegrationTests`, `BrainDrainRestackTests` |
| 11 | **30 fps** (while floating mandatory video is audible) | `CCP.Avalonia/Views/Overlays/FloatingVideoFrame.cs` | `Tick` `:139-170` | `:160` `_frame.BorderBrush = new SolidColorBrush(color)` allocates a new `SolidColorBrush` every 33 ms as the breathing border color shifts, instead of mutating `brush.Color = color` in place | ~5 | `MandatoryVideoOverlayTests`, `LightsDownOverlayTests.Video` |
| 12 | **16-50 ms** (while Flicker Deck / Whirlpool / Video Clips / Remix active on Flash) | `FlashOverlay.Stage.cs`, `FlashOverlay.Deck.cs`, `FlashOverlay.Clip.cs`, `FlashOverlay.Remix.cs` | `PoolTick` `:118-158`, `DeckHover` `:143-165`, `ClipTick` `:55-77`, remix timer `:109-113` | `Stage.cs:124,148` 2× `new List<...>()`, `:132` `Drifting.Any(e => e.Window == w)` closure per flash/33 ms; `Deck.cs:146` `Active.FindIndex(e => e.Window == w)` closure/16 ms while hovered; `Clip.cs:57` `Clips.ToArray()`/50 ms; `Remix.cs:112` `windows.ToArray()`/GIF frame | ~25 | `FlickerDeckOverlayTests`, `FlickerDeckOverlayTests.Stage`, `FlashClipPlayerTests`, `JackpotRemixFlowTests` |
| 13 | **60 fps** (intermittent: VibePopping toy, Takeover cues, Video spiral, Attention targets, Chaster pops) | `ChaosRunHost.Toys.cs`, `TakeoverAnnouncerOverlay.cs`, `SpiralOverlay.Video.cs`, `MandatoryVideoOverlay.cs`, `ChasterBookedPop.cs` | `SweepToyPointer` `:201`, `TakeoverAnnouncerOverlay.Frame` `:87` / `FxLayer.Render` `:285` / `Op.Paint` `:315`, `ShowVideoFrame` `:32`, `OutlinedText.Render` `:1366`, `PopStage.Render` `:266-281` | `Toys.cs:201` `Bubbles.ToArray()`/16 ms during VibePopping; `Takeover:87` per-frame RAF closure, `:285` `_sparks.AsSpan().ToArray()`, `:315` `new SKPaint`; `SpiralOverlay.Video.cs:32` boxed `IReadOnlyList` enumerator; `MandatoryVideoOverlay.cs:1366` `new Pen(...)`; `ChasterBookedPop.cs:266,274-281` per-frame brushes/pens/gradient (short-lived toast; overlaps #6292) | ~35 total | `ChaosToyEffectsTests`, `SpiralOverlayTests`, `MandatoryVideoOverlayTests` |

---

## 2. Clean / Already-Optimized Overlays & One-Time Setup Allocations

### Verified Clean in Hot Paths (Do Not Churn)
- **`TintOverlayWindow.cs`**: `SetTint` (`:73-74`) mutates `_fill.Color` in place - zero per-frame allocations.
- **`PinkFilterOverlay.cs`**: Event-driven `Refresh` only; no per-frame timer.
- **`SpiralOverlay.cs`**: `Tick()` (`:401-409`) swaps cached `Bitmap` references and is already guarded by `SpiralOverlayTests.cs:203-209` (`GC.GetAllocatedBytesForCurrentThread()` < 4096 B/tick). Minor optimization: guard `if (_timer.Interval != delay) _timer.Interval = delay;` at `:404`.
- **`FlashOverlay.cs` (`DriftTick`)**: `:720-740` already uses an explicit `for` loop (`// a loop, not FindIndex: no closure per frame`).
- **`FlashOverlayWindow.cs`**: `ApplyMotion`, `ExitFrame`, `Apply`, `StartLuckyPulse` (`SetGlow` constructs `BoxShadows(BoxShadow)` value struct, zero heap alloc) are already clean on their 16-33 ms ticks. (`Fade` at `:679-684` allocates one-shot timers per flash spawn/expire - one-time per flash, and #6269 touches flash fade ramp.)
- **`BouncingTextOverlay.Scrawl.cs` (`ScrawlLayer.Render`)**: Already caches `Solids`, `Glows`, `Strokes` (64-step alpha) and per-stamp glyph `Geometry`.
- **`LightsDownCanvasView.cs` & `LightsDownOverlay.cs`**: Pre-allocates `_bitmap`, `_copy`, and static scratch `List`s (`Screens`, `Floats`, `Videos`, `Above`, `Cut`); zero-alloc per frame.
- **`GazeDebugCursor.cs` & `GazeCursorTrailControl.cs`**: `Render` uses pre-baked static `Pen[]` and `IBrush` fields. (Minor: `GazeDebugCursor.Move` `:106-107` calls `Screens.All.FirstOrDefault(...)` on webcam sample.)
- **`WhirlpoolOverlay.cs`, `UndertowOverlay.cs`, `AfterglowLineOverlay.cs`**: Core painters (`WhirlpoolDraw`, `UndertowDraw`, `AfterglowLineDraw`) already cache `SKPaint`/`SKShader`/`SKMaskFilter`. Each `Control.Render` allocates only a tiny `Op : ICustomDrawOperation` (~32 B) because Avalonia's `ICustomDrawOperation` is submitted per render pass (and `AfterglowLineOverlay.ReadLook` calls `FaceFor` at 30 fps - minor).
- **`ChaosSkiaFxOverlay.cs`**: `OnFrame` is clean; `ChaosFxLayer` in Core caches paints/filters. `FxSurface.Render` (`:323-326`) creates `SKPictureRecorder` + `SKPicture` per frame - `SKPicture` MUST stay per-frame for UI-thread/render-thread immutability (P82), though `SKPictureRecorder` could be a field if worth touching (not worth conflicting with #6362).
- **`ChaosCursorGlowOverlay.cs`, `ChaosVibeTrailOverlay.cs`, `ChaosBoonBarOverlay.cs`, `ChaosWaveTimerWindow.cs`, `ChaosFxWindow.cs`, `ChaosGifCascadeOverlay.cs`, `ChaosAnnouncerOverlay.cs`, `ChaosEffectBannerOverlay.cs`, `ChaosPopText.cs`, `ChaosDvdOverlay.cs`, `AttentionTestTarget.cs`, `CornerGifOverlay.cs`, `SubliminalOverlay.cs`, `SpeakCueOverlay.cs`, `OverlayPulse.cs`**: Tick handlers mutate existing `Transform`/`Opacity`/`Image.Source`/`Position` properties without per-frame heap allocations. (`ChaosDvdOverlay`, `ChaosPopText`, `ChaosEffectBannerOverlay`, `ChaosAnnouncerOverlay` all reuse `OutlinedTextBlock` and automatically get the fix in `BouncingTextOverlay.cs:490`.)

### One-Time / Spawn-Time Allocations (Out of Scope for Per-Frame Perf)
- `ChaosOverlayWindow.axaml.cs`: Draft card/recap construction (`:559-654, :740-845, :1062-1085, :1610-1631`) - runs once per wave draft or run end, not per frame.
- `ChaosEStimOverlay.cs`: `Draw` (`:204-234`) and `Jitter` (`:236-245`) run only during brief ~250 ms E-Stim strikes (3-4 jitter steps total); `ChaosEStimGlow.Step` (`:396-404`) is already zero-alloc.
- `FlashOverlayWindow.Deck.cs`: `DrawCracks` (`:294`) builds `new StreamGeometry()` only when `(amount, reach, fit)` changes; `TryBeginDeckShatter` runs once at break.

---

## 3. SkiaSharp Version & API Notes

- **`CCP.Avalonia/CCP.Avalonia.csproj`** has no direct `<PackageReference Include="SkiaSharp" />`. Instead, `Avalonia.Skia` `12.2.0` (`:57`) brings in **`SkiaSharp` `3.119.4`** and `SkiaSharp.NativeAssets.Linux` `3.119.4` transitively (unifying over `CCP.Core`'s `SkiaSharp` `2.88.8` pin). **No SkiaSharp 4.x packages exist in this repo.**
- **SkiaSharp 3.x APIs already used in `CCP.Avalonia`:**
  - `new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None)` (`SpiralOverlay.cs:673`, `BlinkTrainerSession.cs:391`, `ChaosFlashOverlay.cs:167`, `TakeoverAnnouncerOverlay.cs:339`).
  - `SKRuntimeEffect.CreateShader(...)` (`UndertowOverlay.cs:138`).
  - Note: `ChaosHubMenuFx.cs`, `ChaosBackdropWindow.cs`, `ChaosHubLogoFx.cs`, and `UndertowOverlay.cs` still use `SKPaint.FilterQuality` (works on 3.119.4, deprecated in 3.x). Prefer `SKSamplingOptions` when touching `DrawImage` calls only if trivial; keep diffs minimal.
- **Disposal rules:**
  - **NEVER dispose shared/static `SKTypeface`** (e.g., `SteamCanvas.Face`, `AfterglowLineOverlay.Face`, `AfterglowLineDraw.StockFace`), or static cached `SKColorFilter` / `SKShader` instances.
  - **DO dispose instance-owned Skia objects** (`SKPaint`, `SKPictureRecorder`, `SKRoundRect`) in `OnDetachedFromVisualTree` / `Release()`. If a control can re-attach (`OnAttachedToVisualTree` after detach), null out disposed fields and lazily re-allocate on next `Render` (or allocate in `EnsurePaints()`), so a re-attached control never touches a disposed native handle.
  - **Unit radial shader trick for `ChaosHubMenuFx` / `ChaosBackdropPlate` / `ChaosHubLogoFx`:** A single static `SKShader.CreateRadialGradient(SKPoint.Empty, 1f, ...)` drawn under `canvas.Save(); canvas.Translate(x, y); canvas.Scale(r); paint.Color = SKColors.White.WithAlpha(a); canvas.DrawCircle(0, 0, 1f, paint); canvas.Restore();` modulates the shader alpha via `paint.Color` with **zero** per-frame `SKShader` or `SKColor[]` allocations (eliminates 14+ radial shaders/frame for fog puffs and 1-3/frame for twinkles across all three colors).

---

## 4. Parity Ledger & Open PR Overlap Check

### Parity Ledger (`docs/avalonia-parity.html`)
- Verified: **no parity ledger row applies** to pure per-frame allocation optimizations. All overlay/chaos rows in `docs/avalonia-parity.html` track functional parity and missing WPF features; keeping rendering output identical requires zero ledger edits.

### Open PR Overlap (`/home/antigravity/lane-wiki/open-prs.md`)
- **#6292** (`avalonia-port/agy-s20-static-brushes-d`): touches static brush/pen fields in `BubbleOverlay.cs`, `ChasterBookedPop.cs`, `GazeDebugCursor.cs`, `KnockCard.cs`, `SpeakCueOverlay.cs`.
  - **Avoid conflict:** In `BubbleOverlay.cs`, do NOT edit lines `:1224-1256` (static brushes/pens). Follow its convention: use `ImmutableSolidColorBrush` / `ImmutablePen` / `ImmutableDashStyle` for any new static or cached Avalonia brushes/pens. Skip `ChasterBookedPop.cs` (short-lived toast + direct conflict with #6292).
- **#6285** (`avalonia-port/agy-s20-static-brushes-b`): touches static brushes in `ChaosPopText.cs`, `ChaosToyButtonWindow.cs`, `ChaosWaveTimerWindow.cs` - none of those are in our proposed split.
- **#6362** (`avalonia-port/agy-s21-leaks-overlays-a`): releases timers/events/static refs on close in `SpiralOverlay.cs`, `BouncingTextOverlay.cs`, `ChaosFieldFxOverlay.cs`, `ChaosSkiaFxOverlay.cs`, `WhirlpoolOverlay.cs`, `KeywordHighlightOverlay.cs`.
  - **Avoid conflict:** Skip `ChaosSkiaFxOverlay.cs` and `SpiralOverlay.cs`. In `BouncingTextOverlay.cs`, only touch `NextFrame` (`:211-216`) and `OutlinedTextBlock` (`:463-493`) - far from `Stop()`. In `ChaosFieldFxOverlay.cs`, only touch nested `FieldCanvas` (`:229-286`) - far from `CloseActive()`.
- **#6304** (`avalonia-port/agy-s19-overlays-screen-refresh`): screen-change refresh in `BouncingTextOverlay.cs` - disjoint from `NextFrame` / `OutlinedTextBlock`.
- **#6313 / #6290**: non-render changes in `BubbleOverlay.cs` - keep `BubbleOverlay.cs` edits confined to `Tick*`/`StepRabbitTrails` scratch buffers and `Layer.Render` tease clip/hint caches.
- **#6269 / #6275 / #6268 / #6284**: functional changes in `FlashOverlay.cs` and `FlashOverlayWindow.cs` - our Branch B only touches `FlashOverlay.Stage.cs`, `FlashOverlay.Deck.cs`, and `FlashOverlay.Clip.cs` (zero overlap with `FlashOverlay.cs` / `FlashOverlayWindow.cs`).
- **#6367**: blindfold screen-busy windows in `ChaosOverlayWindow.axaml.cs` - disjoint from `StepTweens` (`:1466-1488`).

---

## 5. Headless Render & Allocation Test Patterns in This Repo

1. **UI thread + Skia headless bootstrap** (see `GlowRenderProofTests.cs:29-35`, `SpiralOverlayTests.cs:163-169`, `ChaosHubMenuFxTests.cs:21-41`):
   - Wrap tests in `AvaloniaTestDispatcher.RunAsync(...)` (or `.Run(...)`).
   - Initialize once: `if (Application.Current is null) Program.BuildAvaloniaApp().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();`
   - Freeze ambient clocks with `SteppedTime` (`BeatLoop.Time = new SteppedTime();`) so background beats don't add noise to allocation counts.
2. **Real compositor render pass** (`HeadlessRendering.cs:19-33` and `GlowRenderProofTests.cs:49-56`):
   - Call `HeadlessRendering.RenderLiveTree(window)` (flushes layout + `RequestCompositionBatchCommitAsync` + `AvaloniaHeadlessPlatform.ForceRenderTimerTick()` + `Dispatcher.UIThread.RunJobs()`) or `using var frame = window.CaptureRenderedFrame();` to exercise the real `Control.Render(DrawingContext)` and `ICustomDrawOperation.Render(ImmediateDrawingContext)` Skia pipeline.
   - Use pixel-sum checks (as in `ChaosHubMenuFxTests.cs:45-51` and `ChaosBackdropTests.cs:96`) to prove the cached-resource refactor still draws non-blank matching pixels.
3. **`GC.GetAllocatedBytesForCurrentThread()` budget assertions** (established in `SpiralOverlayTests.cs:203-209` and `AmbientBubblesTests.cs:179-190`):
   - **Always warm up first** (1-3 ticks/renders) so one-time static/cache initialization and JIT don't pollute the measurement.
   - Measure across **N = 200-1000 iterations** for pure tick/step paths (`BubbleOverlay.OnFrame`, `StepTweens`, `PoolTick`, `DeckTick`, `ClipTick`, `FloatingVideoFrame.Tick`):
     ```csharp
     var before = GC.GetAllocatedBytesForCurrentThread();
     for (var i = 0; i < 500; i++) Step();
     var perTick = (GC.GetAllocatedBytesForCurrentThread() - before) / 500.0;
     Assert.True(perTick < 64, $"{perTick:F1} B/tick"); // or Assert.Equal(0, ...) for pure managed loops
     ```
   - For full `Control.Render` / `CaptureRenderedFrame` loops (where Avalonia's own `DrawingContext` / `SKPicture` / `WriteableBitmap` wrapper allocates a small constant overhead per frame), assert a tight ceiling (e.g. `< 1024 B/frame` for direct `Render` or verify managed + Skia object churn drops sharply, and explicitly test **zero** `new SKRoundRect` / `SKShader` / `Pen` / `FormattedText` / `EllipseGeometry` allocations by driving `Render` on a headless `RenderTargetBitmap` or `CaptureRenderedFrame` after warm-up).
   - Always restore static settings/seams and call `window.Close(); Dispatcher.UIThread.RunJobs();` in `finally` blocks (see `TestIsolation.cs` conventions).

---

## 6. Proposed Disjoint Two-Branch Split (< 300 Changed Lines Each, Tests Included)

The two branches share **zero files** and can be implemented, tested, and merged in parallel with no cross-conflicts.

### Branch A: `agy/s21-perf-overlay-alloc-a` - Always-On Desktop Overlays (Avalonia Render & Tick Paths)
| File | Planned Changes | Est. Diff Lines |
|---|---|---:|
| `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs` | Reuse static scratch lists in `StepRabbitTrails` (`:1185,1188,1196`), `TickChaosRipples` (`:459`), `TickChaosResidues` (`:497`), `StepPlayerRipples` (`:574`), `TickBoundPairs` (`:708`); cache tease hint `FormattedText` (like `LabelCache`) and reuse `EllipseGeometry` in `Layer.Render` (`:1561,1587-1588`). Leave `:1224-1256` untouched (#6292). | ~45 |
| `CCP.Avalonia/Views/Overlays/BouncingTextOverlay.cs` | Cache `Action<TimeSpan>` frame callback for `NextFrame` (`:215`); cache stroke `IPen` in `OutlinedTextBlock` rebuilt in `Build()` instead of `new Pen` per frame (`:490`). | ~15 |
| `CCP.Avalonia/Views/Overlays/ChaosFieldFxOverlay.cs` | Static `TetherDash` + pen cache `(FieldFxColor, int QuarterThick, FieldFxKind)` in `FieldCanvas.Render` (`:267,270,273-274`). | ~25 |
| `CCP.Avalonia/Views/Overlays/SteamOverlay.cs` | Cache `_fieldKey` in `SteamCanvas` ctor (removes `rect.ToString()` at `:218`); cache last `(fontName, SKTypeface)` for `FaceFor` (`:250`). | ~12 |
| `CCP.Avalonia/Views/Overlays/BrainDrainOverlay.cs` | Replace value-tuple in `Frames` dictionary with small mutable `FrameState` class so `PresentFrames` iterates `Frames.Values` without `Frames.Keys.ToArray()` (`:177,194`). | ~18 |
| `CCP.Avalonia/Views/Overlays/FloatingVideoFrame.cs` | Mutate `brush.Color = color` in place at `:160` instead of `new SolidColorBrush(color)` every 33 ms. | ~5 |
| `Tests/CCP.Avalonia.Tests/OverlayAllocTests.cs` | New headless + `GC.GetAllocatedBytesForCurrentThread()` tests covering `BubbleOverlay` (ambient + chaos ticks & tease render), `BouncingTextOverlay` (`OutlinedTextBlock.Render` + frame loop), `ChaosFieldFxOverlay.FieldCanvas.Render`, `SteamCanvas`, `BrainDrainOverlay.PresentFrames`, and `FloatingVideoFrame.Tick`. | ~110 |
| **Total Branch A** | **7 files (6 prod + 1 new test)** | **~230 lines** |

### Branch B: `agy/s21-perf-overlay-alloc-b` - Chaos Skia FX Renderers, Tween Pumps & Flash Sub-Ticks
| File | Planned Changes | Est. Diff Lines |
|---|---|---:|
| `CCP.Avalonia/Views/Chaos/ChaosHubLogoFx.cs` | Expose `internal static readonly SKColorFilter BlueChannel = Channel(2);` and static unit radial twinkle `SKShader` helper; reuse `SKPictureRecorder`, `SKPaint`s, and scratch `SKColor[3]`/`float[3]`; dispose instance-owned Skia objects on detach (lazy re-init if re-attached). | ~40 |
| `CCP.Avalonia/Views/Chaos/ChaosHubMenuFx.cs` | Fix undisposed `SKRoundRect` leak (`:190`, cache & resize on size change); reuse `SKPictureRecorder`, `SKPaint`s, scratch arrays, `ChaosHubLogoFx.BlueChannel`, and static unit radial shaders for **all 14 fog puffs** + twinkles; dispose instance-owned Skia objects on detach. | ~55 |
| `CCP.Avalonia/Views/Chaos/ChaosBackdropWindow.cs` | Reuse `SKPictureRecorder`, `SKPaint`s, scratch arrays, `ChaosHubLogoFx.BlueChannel`, and static unit radial twinkle shaders in `ChaosBackdropPlate.Render`; dispose instance-owned Skia objects in `Release()`/`OnDetachedFromVisualTree`. | ~45 |
| `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs` | Reuse `List<KeyValuePair<string, Tween>> _tweenScratch` in `StepTweens` (`:1368`); hoist `ShakeOffsetAt` array (`:1394`) to `static readonly double[]`. | ~15 |
| `CCP.Avalonia/Views/Chaos/ChaosOverlayWindow.axaml.cs` | Reuse `List<KeyValuePair<string, Tween>> _tweenScratch` in `StepTweens` (`:1468`). | ~12 |
| `CCP.Avalonia/Views/Overlays/FlashOverlay.Stage.cs` | Reuse static `PoolMoved` / `PoolEaten` scratch lists and replace `Drifting.Any(...)` closure (`:124,132,148`) with `for` loop. | ~14 |
| `CCP.Avalonia/Views/Overlays/FlashOverlay.Deck.cs` | Replace `Active.FindIndex(e => e.Window == w)` closure in `DeckHover` (`:146`) with `for` loop. | ~6 |
| `CCP.Avalonia/Views/Overlays/FlashOverlay.Clip.cs` | Reuse static `ClipScratch` list in `ClipTick` (`:57`) instead of `Clips.ToArray()`. | ~5 |
| `Tests/CCP.Avalonia.Tests/ChaosOverlayAllocTests.cs` | New headless + `GC.GetAllocatedBytesForCurrentThread()` + pixel-parity tests covering `ChaosHubMenuFx`, `ChaosBackdropPlate`, `ChaosHubLogoFx`, `ChaosHudWindow.StepTweens`, `ChaosOverlayWindow.StepTweens`, and `FlashOverlay` (`PoolTick`, `DeckTick`, `ClipTick`). | ~95 |
| **Total Branch B** | **9 files (8 prod + 1 new test)** | **~287 lines** |

*(Optional trim if extra line headroom is desired on Branch B: deferring the 3 `FlashOverlay.{Stage,Deck,Clip}.cs` files (~25 lines) brings Branch B to ~250 lines while keeping the highest-impact 30/60 fps Chaos Skia FX and Tween fixes.)*
