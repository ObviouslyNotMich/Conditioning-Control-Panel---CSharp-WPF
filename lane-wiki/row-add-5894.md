# Row 5: `agy/add-5894` (`views-tab-chaster`, PR #5894)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s12-views-tab-chaster-1` (`661c89182`)
- **Final commit**: `17003d35622befdd8528f381a9fdcaa54978e02c` (`port(chaster): add hover lift, hero clock glow/count-up, StatRun pop, and CapBloom`)
- **Diff vs merge-base `8e67dba1da`**: `11 files changed, 589 insertions(+), 7 deletions(-)` (596 changed lines — tightened from ~703 to fit under 600 cap without dropping behavior or test assertions)
- **Fork reference**: `fork/agy/views-tab-chaster` (`3ecc3de15`)

## Key Decisions
- **CTA press squish overlap**: Kept PR #5894's `ChasterTabView.Press.cs` and `ChasterPressTests.cs` untouched; wired `tab.StopFxForPanic()` into the existing `StopTrailersForPanic()` seam (`ChasterTabView.Trailer.cs:145`) alongside `tab.StopPressFeedback()`.
- **Extras carried over (all 4)**:
  1. Stat / preset hover lift (7 cards, 1.02x / 150 ms quad-out) with `EffectiveVisibility.Watch` + `SyncHoverStates()` on `Refresh()`/`RefreshPresets()` and Full / GentleVisuals / Off motion gates.
  2. Tier-gated hero clock glow (`HeroClockGlow` `DropShadowEffect`, blur capped at `Math.Min(22, Env.MaxGlowBlurRadius(tier))`, `Env.GlowColor`, updated on show/visibility/`MotionGateChanged`/`ModChanged`).
  3. Clock lead-digit count-up (0.9 s quad-out, 1.2 s hold against `PaintHeroClock`, snaps under Off/hide/detach/panic).
  4. `StatRun` pop (`FxPop`, 380 ms to 1.04x) + `CapBloom` bar-fill bloom synced to `CapFill.Width`.

## Verification
- **Pre-fix RED**: All 4 `ChasterHoverAndClockFxTests` failed before implementation (null `CapBloom`, expected `"0"` got `"12"` on count-up, null `DropShadowEffect`, hover lift stayed at `1.0`).
- **Post-fix GREEN**: Worker and verifier independently confirmed 7/7 passing (`ChasterHoverAndClockFxTests` 4/4 + `ChasterPressTests` 1/1 + `ChasterArrivalTests` 1/1 + `ChasterGroundFxTests` 1/1) and PASS.
