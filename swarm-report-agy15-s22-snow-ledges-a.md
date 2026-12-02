# Swarm Report: agy15-s22-snow-ledges-a

Base branch: `agy/base` at `4886f5ae20b0168d75e9cb11b4461ac152809873` (`avalonia-port/agy-s22-winter-snowfall`).

Row `s22-winter-snow-ledges-a` exceeded 300 changed lines as one patch, so per the lane instructions it was split into Part 1 (Core `SnowLedge` + tests, 290 changed lines) and stacked Part 2 (Avalonia `SnowEdges`, `SnowSilhouette`, `WinterLayer` hook + cap rendering + panic clear + tests, 276 changed lines).

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-winter-snow-ledges-a` (part 1) | `agy/s22-winter-snow-ledges-a` | `2f3ab430e70ac26cfd9ff610f6f2c41da1b0deb7` | partial | `CCP.Core/Services/Season/SnowLedge.cs` (git mv from WPF), `ConditioningControlPanel/Services/Season/SnowScene.cs`, `ConditioningControlPanel/Services/Season/SnowSilhouette.cs`, `Tests/CCP.Core.Tests/SnowLedgeTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-main-sync-20261202.html` (290 lines: +275/-15) | `SnowLedgeTests` 7/7 pass, `SnowFallTests` 2/2 pass (0 fail); WPF cross-target build 0 errors | Moved `SnowLedge` to Core with `SKRect Clip` and `OnWords`/`HoldScale`/`SetHoldScale`; `core-guards.sh` and HTML ledger checks pass. |
| `s22-winter-snow-ledges-a` (part 2, stacked) | `agy/s22-winter-snow-ledges-a-part2` | `e8c504bf58701cf1f631675b1b38ec67e193d93e` | done | `CCP.Avalonia/Views/Overlays/SnowEdges.cs`, `CCP.Avalonia/Views/Overlays/SnowSilhouette.cs`, `CCP.Avalonia/Views/Overlays/WinterLayer.cs`, `Tests/CCP.Avalonia.Tests/WinterLayerTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-main-sync-20261202.html` (276 lines: +261/-15) | `WinterLayerTests` 8/8 pass (0 fail), `SnowLedgeTests` 7/7 pass, `SnowFallTests` 2/2 pass | Ported `SnowEdges`, `SnowSilhouette`, `WinterLayer` discovery/retry/cap draw/panic clear; Verifier 2 caught `IsEffectivelyVisible`, `_walkSoon` reset order, and `_mem > 800` cap, all fixed and re-verified PASS. |

## Safety Path Fail-Without-Change Proof (Panic Clears Ledges)

In Part 2 (`Tests/CCP.Avalonia.Tests/WinterLayerTests.cs`, `Ledges_DiscoverRenderCalmRetryFading_AndPanicClearsLedges`), running with ledges hooked into `WinterLayer` before adding `ClearLedges()` to `StopAndClear()` failed on the panic assertion while discovery, calm cap draw, and fading retry passed:

```text
Failed CCP.Avalonia.Tests.WinterLayerTests.Ledges_DiscoverRenderCalmRetryFading_AndPanicClearsLedges [102 ms]
Error Message:
 Assert.Equal() Failure: Values differ
Expected: 0
Actual:   2
Stack Trace:
   at CCP.Avalonia.Tests.WinterLayerTests.<>c.<Ledges_DiscoverRenderCalmRetryFading_AndPanicClearsLedges>b__8_0() in .../Tests/CCP.Avalonia.Tests/WinterLayerTests.cs:line 185
Failed: 1, Passed: 7, Skipped: 0, Total: 8
```

After adding `ClearLedges()` to `StopAndClear()` (used by `PanicClear()` and `Detach()`, with `_stopGen` and `_panicUntil` ensuring stop wins over queued `Wake`), the suite passed 8/8.

Verifier 2 also caught `Visual.IsVisible` vs `IsEffectivelyVisible` on hidden parents; adding hidden-parent assertions failed 2/8 before the fix (`SnowEdges.BoundsIn` returned `280, 544, 80, 44` instead of `0, 0, 0, 0`; `SnowSilhouette.HoldScale` returned `[0.18, ...]` instead of `null`) and passed 8/8 after switching to `IsEffectivelyVisible`.

## Skipped Rows

None. Preflight checked open PRs (#6165 `s22-winter-core`, #6216 `s22-winter-snowfall`, #6219 `s22-winter-sounds`) and `git ls-remote fork 'refs/heads/agy/s22-winter-snow-ledges*'`; no existing PR or fork branch covered snow ledges.

## Tests That Already Failed on agy/base

None. On `agy/base` (`4886f5ae20b0168d75e9cb11b4461ac152809873`), `SnowFallTests` (2/2) and `WinterLayerTests` (5/5) passed, and `core-guards.sh` passed.

## Lane Wiki and Retrospective

Included under `lane-wiki/`:
- `lane-wiki/index.md`
- `lane-wiki/lane-setup.md`
- `lane-wiki/env-gotchas.md`
- `lane-wiki/part1-snowledge.md`
- `lane-wiki/part2-avalonia-ledges.md`
- `lane-wiki/retro.md` (retrospective on Worker 2, `6e65a70633c8cfaaa28f0916d23f96f8`)
