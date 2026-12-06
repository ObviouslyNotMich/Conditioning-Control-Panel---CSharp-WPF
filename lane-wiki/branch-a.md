# Branch A: `agy/s21-leaks-overlays-a` (2026-12-05)

- Base: `origin/sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`)
- Commit: `fd62d1e14706e124c7154ecb6c2614d3a370f785` (pushed to `fork/agy/s21-leaks-overlays-a`)
- Worker: `worker-leaks-a` (`37c42630aa86e9ca86aabe4acb934182`)
- Verifier: `verifier-a` (`33d5d6162822170f968972867a3e05da`) - PASS
- Diff stat: `12 files changed, 255 insertions(+), 15 deletions(-)` (270 total changed lines, < 300)
- Fixed types (11):
  - `Views/Overlays` (all 7): `ChaosFieldFxOverlay`, `ChasterBookedPop`, `TakeoverAnnouncerOverlay`, `SpiralOverlay` (reconciler host + `SpiralOverlayWindow`), `BouncingTextOverlay`, `WhirlpoolOverlay`, `KeywordHighlightOverlay`
  - `Views/Chaos` (top 4): `ChaosHudWindow`, `ChaosSkiaFxOverlay`, `ChaosOverlayWindow`, `ChaosEffectBannerOverlay`
- Deferred `Views/Chaos` (5 files / 6 types): `ChaosEStimOverlay`/`ChaosEStimGlow`, `ChaosGifCascadeOverlay`, `ChaosVibeTrailOverlay`, `ChaosPopText`, `ChaosDvdOverlay`
- Tests: `OverlayLifetimeLeakTests` 11/11 passed (red->green verified; 5 order seeds clean); 13 regression test classes 107/107 passed.
- Notable lesson: `worker-leaks-a` took ~78 minutes wall time (likely due to build lock/VBCSCompiler debugging before discovering `flock -o` + `-p:UseSharedCompilation=false -nr:false`, plus running 13 regression suites). Candidate for end-of-lane `retro` if `-b` runs smoother.
