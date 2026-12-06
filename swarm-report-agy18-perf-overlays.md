# Swarm Report: agy18-perf-overlays

- **Date:** 2026-12-06
- **Base commit (`agy/base`, `origin/sync/73-linux`):** `be9ccf902a08f0beaad164fef369ffb3eee2e085`
- **Fork remote:** `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Completed Rows

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass / Fail / Skip) | Notes |
|---|---|---|---|---|---|---|
| `s21-perf-overlay-alloc-a` | `agy/s21-perf-overlay-alloc-a` | `fa26045ae413bb85411de1914c545e0e877a59ca` | done | `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`, `CCP.Avalonia/Views/Overlays/BouncingTextOverlay.cs`, `CCP.Avalonia/Views/Overlays/ChaosFieldFxOverlay.cs`, `CCP.Avalonia/Views/Overlays/SteamOverlay.cs`, `CCP.Avalonia/Views/Overlays/FloatingVideoFrame.cs`, `Tests/CCP.Avalonia.Tests/OverlayAllocTests.cs` (6 files, +249/-37 = 286 lines) | `OverlayAllocTests` (5/0/0), `BubbleOverlayTests` (33/0/0), `TextOverlayTests` (6/0/0), `BouncingTextScrawlTests` (3/0/0), `ChaosFieldFxOverlayTests` (4/0/0), `SteamOverlayTests` (2/0/0), extended suite incl. `TeaseReviewTests` (34/0/0) | Verified desktop overlay tick/render alloc reductions (e.g. Bubble ticks 0.0 B/tick, tease render 41560 -> 22072 B/frame, OutlinedTextBlock 10560 -> 448 B/frame, FieldCanvas 4160 -> 1360 B/frame, SteamCanvas 248 -> 104 B/draw, FloatingVideoFrame 843 -> 281 B/tick); zero overlap with open PRs #6292 and #6362. |
| `s21-perf-overlay-alloc-b` | `agy/s21-perf-overlay-alloc-b` | `96035be4babe0b7cff5aa3114e4df57301a41cb8` | done | `CCP.Avalonia/Views/Chaos/ChaosHubLogoFx.cs`, `CCP.Avalonia/Views/Chaos/ChaosHubMenuFx.cs`, `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`, `CCP.Avalonia/Views/Chaos/ChaosOverlayWindow.axaml.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.Stage.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.Deck.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.Clip.cs`, `Tests/CCP.Avalonia.Tests/ChaosOverlayAllocTests.cs` (8 files, +231/-63 = 294 lines) | `ChaosOverlayAllocTests` + `ChaosHubMenuFxTests` + `ChaosHubLogoTests` + `ChaosOverlayArtTests` + `ChaosHudShimmerTests` + `ChaosHudLiveRunTests` + `FlickerDeckOverlayTests` + `FlashClipPlayerTests` (50/0/1 skipped); `CCP_TEST_ORDER_SEED=1..5` on `ChaosOverlayAllocTests\|FlickerDeckOverlayTests` (25/0/0 on all 5 seeds) | Fixed undisposed per-frame `SKRoundRect` leak and 14 radial shaders/frame in `ChaosHubMenuFx`, cached Skia paints/shaders in `ChaosHubLogoFx`, zero-alloc `StepTweens`/`ShakeOffsetAt` and Flash `PoolTick`/`DeckHover`/`ClipTick` (0.0 B/iter), pixel-sum parity and detach/re-attach verified; strictly disjoint from Branch A. |

## Skipped Rows and Unmodified Overlays

- **Skipped rows:** None. Both `agy/s21-perf-overlay-alloc-a` and `agy/s21-perf-overlay-alloc-b` were completed, verified, and pushed to `fork`.
- **Named overlays audited and left unmodified (already clean or active open PR overlap on `be9ccf902a`):**
  - `TintOverlayWindow.cs`: `SetTint` already mutates `_fill.Color` in place (zero per-frame allocations).
  - `SpiralOverlay.cs`: `Tick` swaps cached `Bitmap` references and is already guarded by a `GC.GetAllocatedBytesForCurrentThread()` regression test in `SpiralOverlayTests.cs:203-209`; open PRs #6362 and #6294 also modify this file.
  - `PinkFilterOverlay.cs`: event-driven refresh only, no per-frame timer.
  - `FlashOverlay.cs` and `FlashOverlayWindow.cs`: hot ticks (`DriftTick`, `ApplyMotion`, `ExitFrame`, `StartLuckyPulse`) are already loop-based / zero-alloc; open PRs #6268, #6269, #6275, and #6284 touch these files.
  - `ChaosBackdropWindow.cs` and `BrainDrainOverlay.cs`: deferred from `-b` and `-a` respectively to keep each branch strictly under the 300-line diff cap (documented in `lane-wiki/overlay-alloc-audit.md` for any future follow-up).
  - `docs/avalonia-parity.html`: untouched because no parity ledger row tracks pure per-frame allocation optimizations.

## Tests Already Failing or Skipped on `agy/base`

- **Already failing on `agy/base`:** None among the filtered overlay/chaos render test suites run in this lane.
- **Skipped due to environment:** `FlashClipPlayerTests.NativePlayerDecodesIntoTheWindow` skipped (LibVLC native library unavailable in this Linux container).
