# Lane Decisions: agy18-perf-overlays

## 2026-12-06: Two-branch disjoint split rooted at `origin/sync/73-linux` (`be9ccf902a`)
- Both `agy/s21-perf-overlay-alloc-a` and `agy/s21-perf-overlay-alloc-b` start from `origin/sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`) and modify strictly disjoint files (including separate test files `OverlayAllocTests.cs` and `ChaosOverlayAllocTests.cs`).
- Rationale: keeps `git diff origin/sync/73-linux..HEAD` strictly under 300 changed lines (insertions + deletions, tests included) per branch, and allows independent review/merge without conflicts.
- **Branch A (`agy/s21-perf-overlay-alloc-a`)**: Always-on desktop overlays (Avalonia `Render` and tick loops): `BubbleOverlay.cs`, `BouncingTextOverlay.cs`, `ChaosFieldFxOverlay.cs`, `SteamOverlay.cs`, `FloatingVideoFrame.cs`, plus `Tests/CCP.Avalonia.Tests/OverlayAllocTests.cs`.
- **Branch B (`agy/s21-perf-overlay-alloc-b`)**: Chaos Skia FX renderers, Chaos tween pumps, and Flash sub-ticks: `ChaosHubLogoFx.cs`, `ChaosHubMenuFx.cs`, `ChaosOverlayWindow.axaml.cs`, `ChaosHudWindow.axaml.cs`, `FlashOverlay.{Stage,Deck,Clip}.cs` (plus `ChaosBackdropWindow.cs` if line budget allows), plus `Tests/CCP.Avalonia.Tests/ChaosOverlayAllocTests.cs`.
- **Verified already clean / skipped to avoid PR churn** (as of `be9ccf902a`, see [overlay-alloc-audit.md](overlay-alloc-audit.md)):
  - `TintOverlayWindow.cs`: `SetTint` already mutates `_fill.Color` in place (zero per-frame allocs).
  - `SpiralOverlay.cs`: `Tick` already swaps cached `Bitmap` refs and is guarded by an existing `GC.GetAllocatedBytesForCurrentThread()` test in `SpiralOverlayTests.cs:203-209`; open PRs #6362 and #6294 also touch it.
  - `PinkFilterOverlay.cs`: event-driven only, no per-frame timer.
  - `FlashOverlay.cs` (`DriftTick`) and `FlashOverlayWindow.cs`: already loop-based/zero-alloc on hot ticks; open PRs #6268, #6269, #6275, #6284 touch them.
  - `docs/avalonia-parity.html`: no parity ledger row applies to pure per-frame allocation optimizations.

## 2026-12-06: SkiaSharp version & disposal guardrails (as of `be9ccf902a`)
- `Avalonia.Skia` `12.2.0` pulls `SkiaSharp` `3.119.4` transitively (no 4.x package is referenced). Only use SkiaSharp APIs already present in `CCP.Avalonia`.
- Never dispose shared/static `SKTypeface`, static `SKColorFilter`, or static `SKShader`.
- Dispose instance-owned `SKPaint`, `SKPictureRecorder`, `SKRoundRect` on detach/release and null fields so re-attach lazily re-initializes safely.
- Do not touch static brush/pen declarations in `BubbleOverlay.cs:1224-1256` (open PR #6292). Follow #6292's convention (`ImmutableSolidColorBrush` / `ImmutablePen` / `ImmutableDashStyle`) for any new static/cached Avalonia brushes or pens.
