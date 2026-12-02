# Part 2: Avalonia Snow Ledges (`agy/s22-winter-snow-ledges-a-part2`)

- Date: 2026-12-02
- Base: `2f3ab430e70ac26cfd9ff610f6f2c41da1b0deb7` (`agy/s22-winter-snow-ledges-a` Part 1)
- Pushed commit: `e8c504bf58701cf1f631675b1b38ec67e193d93e` on `fork/agy/s22-winter-snow-ledges-a-part2`
- Diff vs Part 1: 6 files changed, 261 insertions(+), 15 deletions(-) (276 changed lines).

## Delivered
- `CCP.Avalonia/Views/Overlays/SnowEdges.cs`: attached `LedgeProperty` (`SetLedge`/`GetLedge`), `IsAutoEdge` (including hand-cursor rounded `Border`, `IsDecoration`, `Button` excluding `CheckBox`/`RepeatButton`), `Leaves`, `Find`, `Walk`, `BoundsIn` (`IsEffectivelyVisible`), and `IsCovered`.
- `CCP.Avalonia/Views/Overlays/SnowSilhouette.cs`: `FromPixels`, `Measure` (`RenderTargetBitmap` + pinned `CopyPixels` + alpha gain), `MarkWords` (`IsEffectivelyVisible` + skipping hidden containers, writing `SnowLedge.SetHoldScale`).
- `CCP.Avalonia/Views/Overlays/WinterLayer.cs`: wired edge walk (`Discover`), silhouette measure + `FlatGround` fallback + fading retry (`MaxTries = 10`), `OpacityOf`, `StableId`, `Grow`/`Relax`, cached SkiaSharp 3 cap rendering (drawing settled caps in `GentleVisuals` while keeping timer stopped after snowfall fade), bounded `_mem` (`> 800`), and immediate ledge/cap clear on `PanicClear`/`StopAndClear`/`Detach`.
- `Tests/CCP.Avalonia.Tests/WinterLayerTests.cs`: kept all 5 existing tests passing; added 3 headless tests covering `SnowEdges`, `SnowSilhouette`, `WinterLayer` discovery/calm render/fading retry, hidden-parent `IsEffectivelyVisible`, and panic ledge clear.
- Ledger updated: `docs/avalonia-parity.html` (`s22-winter-snow-ledges-a` -> `wired`) and `docs/avalonia-main-sync-20261202.html` (`d21394007c`, `7052a57fad`, `1e97dafc41`, `c18c28acd6`, `7fd2007c9c`, `ce560945e8` -> `ported`).

## Verification and Fixes
- Worker 2 (`6e65a70633c8cfaaa28f0916d23f96f8`) TDD red/green:
  - Panic ledge-clear test failed before adding `ClearLedges()` to `StopAndClear()` (`Expected: 0, Actual: 2`), then passed 8/8.
  - Verifier 2 (`36c5db3027b52cc61174e97a355c92b2`) initially returned FAIL on `90acdfd634` for 2 blockers (`IsVisible` vs `IsEffectivelyVisible` on hidden-parent controls/text, and `_walkSoon` clobber in `Discover()`) plus 1 should-fix (unbounded `_mem`).
  - Worker 2 added failing hidden-parent assertions (red: 2 failed, 6 passed), fixed all 3 items, amended to `e8c504bf58`, and passed 8/8.
  - Verifier 2 re-verified `e8c504bf58` and returned PASS (8/8 `WinterLayerTests`, `core-guards.sh` PASS, `avalonia_docs.py --check` PASS, 276 changed lines).
- Deferred to `s22-winter-snow-ledges-b`: `SnowScene` knock-off on click, chunks, pointer plow, packed-snow grain/glints, 250 ms calm idle follow, and holiday-card-no-knock.
