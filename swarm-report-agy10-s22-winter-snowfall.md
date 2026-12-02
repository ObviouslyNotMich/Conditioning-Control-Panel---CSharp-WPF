# Swarm Report: agy10-s22-winter-snowfall

- Base branch: `agy/base` at `a62a8e15f9cd7b1cdb8ddf774a5878f8796db020` (`avalonia-port/agy-s22-winter-core`)
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-winter-snowfall` | `agy/s22-winter-snowfall` | `adc5f69e3a4078ca6e746e046e82fd19c8eb5892` | `done` | `CCP.Core/Services/Season/SnowFall.cs` (rename), `CCP.Core/Services/Season/SnowSprites.cs` (rename), `CCP.Core/Services/Season/SnowSplat.cs` (rename + ABI fix), `CCP.Avalonia/Views/Overlays/WinterLayer.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.axaml.cs`, `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs`, `Tests/CCP.Core.Tests/SnowFallTests.cs`, `Tests/CCP.Avalonia.Tests/WinterLayerTests.cs`, `Tests/CCP.Avalonia.Tests/WinterSettingsCardTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-main-sync-20261202.html` (11 files, 277 insertions, 20 deletions; 297 changed lines) | `SnowFallTests` (2 passed, 0 failed; combined with `WinterSeasonTests`: 15 passed, 0 failed); `WinterLayerTests` (2 passed, 0 failed; combined with `WinterSettingsCardTests`: 8 passed, 0 failed); `core-guards.sh` passed | Moved pure snowfall logic to Core via `git mv`, fixed SkiaSharp 2.88/3.119 `GetPixelSpan` ABI break in `SnowSplat`, ported click-through non-focusable `WinterLayer` snowfall overlay with `WinterSeason` stand-down, panic hide/clear + stop-wins-over-wake, and per-instance `Stopwatch.StartNew()` clock. |

## Safety and Regression TDD Failures (Red Phase Before Fix)

### Panic path (`WinterLayerTests.Panic_HidesClearsStopsTimer_AndStopWinsOverQueuedWake`)
Failed before wiring `WinterSeason.Panic` in `CCP.Avalonia/Views/Overlays/WinterLayer.cs`:
```text
[xUnit.net 00:00:13.99]     CCP.Avalonia.Tests.WinterLayerTests.Panic_HidesClearsStopsTimer_AndStopWinsOverQueuedWake [FAIL]
  Failed CCP.Avalonia.Tests.WinterLayerTests.Panic_HidesClearsStopsTimer_AndStopWinsOverQueuedWake [62 ms]
  Error Message:
   Assert.False() Failure
Expected: False
Actual:   True
  Stack Trace:
     at CCP.Avalonia.Tests.WinterLayerTests.<>c.<Panic_HidesClearsStopsTimer_AndStopWinsOverQueuedWake>b__3_0() in /home/antigravity/wt-s22-winter-snowfall/Tests/CCP.Avalonia.Tests/WinterLayerTests.cs:line 141
```

### Default clock epoch (`WinterLayerTests.Attach_StandDown_And_Skia3Draw_HonorsGatesAndShellWiring`)
Caught by verifier at `60eb737002` and confirmed failing before switching `WinterLayer.Clock` from raw monotonic uptime (`Stopwatch.GetTimestamp() / Frequency`) to per-instance `Stopwatch.StartNew()` matching WPF `ConditioningControlPanel/Services/Season/WinterLayer.cs:42,141`:
```text
[xUnit.net 00:00:20.57]     CCP.Avalonia.Tests.WinterLayerTests.Attach_StandDown_And_Skia3Draw_HonorsGatesAndShellWiring [FAIL]
  Failed CCP.Avalonia.Tests.WinterLayerTests.Attach_StandDown_And_Skia3Draw_HonorsGatesAndShellWiring [8 s]
  Error Message:
   Assert.InRange() Failure: Value not in range
Range:  (0 - 2)
Actual: 10798.97289279
  Stack Trace:
     at CCP.Avalonia.Tests.WinterLayerTests.<>c.<Attach_StandDown_And_Skia3Draw_HonorsGatesAndShellWiring>b__1_0() in /home/antigravity/wt-s22-winter-snowfall/Tests/CCP.Avalonia.Tests/WinterLayerTests.cs:line 36
```

## Skipped Rows
- None. All assigned rows (1 of 1) completed, verified, and pushed.

## Tests That Already Failed on `agy/base`
- None in the baseline winter suites run on `agy/base` (`a62a8e15f9`):
  - `WinterSeasonTests`: 13 passed, 0 failed.
  - `WinterSettingsCardTests`: 6 passed, 0 failed.
- Full `CCP.Avalonia.Tests` suite was not run per resource rules (2 CPUs / 8 GB RAM).
