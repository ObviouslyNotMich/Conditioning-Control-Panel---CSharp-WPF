# Lane Wiki: agy18-perf-overlays

Index of decisions, investigations, recurring problems, and lessons for lane `agy18-perf-overlays` (render-loop allocations in always-on overlays).

## Decisions and Plans
- [decisions.md](decisions.md): Disjoint two-branch split (`agy/s21-perf-overlay-alloc-a` and `-b`) rooted at `origin/sync/73-linux` (`be9ccf902a`), SkiaSharp 3.119.4 disposal guardrails, and open-PR avoidance rules.

## Findings and Open PR Checks
- [open-prs.md](open-prs.md): Open PR scan on 2026-12-06 confirming no existing overlay render-loop alloc PR and listing adjacent overlay PRs.
- [overlay-alloc-audit.md](overlay-alloc-audit.md): Ranked inventory of per-frame and per-tick allocations across `CCP.Avalonia/Views/Overlays/` and `CCP.Avalonia/Views/Chaos/` at `be9ccf902a`, plus headless testing patterns.

## Problems and Lessons
- [lessons.md](lessons.md): `flock /tmp/dotnet.lock` fd leak into `VBCSCompiler`, static window-retention pitfall (`BouncingTextOverlay`), and `CCP_TEST_ORDER_SEED` static clock isolation (`FlashOverlay._lastPoolTick`).

## Retrospectives
- [retro.md](retro.md): Retrospective on `worker-a` (`16e4809d`, `agy/s21-perf-overlay-alloc-a`) with ranked environment and guardrail improvements (2026-12-06).
