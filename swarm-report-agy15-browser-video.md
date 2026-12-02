# Swarm Report: agy15-browser-video

- Date: 2026-12-02
- Base branch: `agy/base` at `f0a4c8a1b1143dd11994bcdb347ba3be7d4f14c5` (`origin/avalonia-port/agy-s14-video-browser-noactivate`)
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Rows finished: 5 / 5 (all independently verified and pushed)

## Summary Table

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| s16-bvs-meta-duration-cache | `agy/s16-bvs-meta-duration-cache` | `e088b7e43724e7da456d6a3751f8b03d970ca7b3` | done | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Core/Services/Video/VideoMetadataCache.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserMetaTests.cs`, `docs/avalonia-parity.html` (299 changed lines) | `MandatoryVideoBrowserMetaTests` + `MandatoryVideoBrowserTests` + `MandatoryVideoClickRaiseTests` + `BubbleCountDurationTests`: 20 passed, 0 failed, 5 skipped | Backfills `VideoMetadataCache` from primary browser `meta` without LibVLC, skips media temp paths, and flushes retiring cache on `LibVlcAudio.Shared` transition (caught by Verifier 1). |
| s16-bvs-min-loop-fill | `agy/s16-bvs-min-loop-fill` | `d65fceb3cbe11d50346aa8fc64142ae0e0c3f17f` | done | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`, `Tests/CCP.Core.Tests/BrowserVideoGateTests.cs`, `docs/avalonia-parity.html` + 4 pure `git mv` renames from `#5336` (`VideoMinFill.cs`, `VideoMinLoop.cs`, `VideoMinFillTests.cs`, `VideoMinLoopTests.cs`) (283 changed lines) | `BrowserVideoScript.test.mjs`: 18 passed, 0 failed; `BrowserVideoGateTests` + `VideoMinLoopTests` + `VideoMinFillTests` + `MandatoryVideoSchedulerTests`: 184 passed, 0 failed; `MandatoryVideoBrowserTests`: 12 passed, 0 failed, 5 skipped | Ports browser `LoopUntilMs` + `FillUrls`, safety stop-during-loop, and `CanLoopShortClip` gate so LibVLC/floating retain min filter (Verifier 2 caught LibVLC gate, final `postTime()`, and `len > 0` guard). |
| s16-bvs-blurred-background | `agy/s16-bvs-blurred-background` | `17f13913ba8c13977f6ba9fa08da0c224b18d561` | done | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`, `docs/avalonia-parity.html` (153 changed lines) | `BrowserVideoScript.test.mjs`: 18 passed, 0 failed; `MandatoryVideoBrowserTests`: 13 passed, 0 failed, 5 skipped; `BubbleCountBrowserTests`: 27 passed, 0 failed | Ports 96x54 canvas blurred background (`BG_PAINT_MS=160`, `BG_PAD=6`, blur/brightness filter, black fallback on `drawImage` error) gated on `VideoBlurredBackgroundEnabled`. |
| s16-bvs-gentle-visuals | `agy/s16-bvs-gentle-visuals` | `fc5feb99fff5d7fa6bbf083ed7debc170872120d` | done | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Gentle.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`, `Tests/CCP.Core.Tests/BrowserVideoGateTests.cs`, `docs/avalonia-parity.html` (195 changed lines) | `BrowserVideoScript.test.mjs`: 18 passed, 0 failed; `BrowserVideoGateTests`: 20 passed, 0 failed; `MandatoryVideoBrowserTests` + `MandatoryVideoGentleTests`: 23 passed, 0 failed, 5 skipped | Ports `PlaybackRate` + `FadeInMs` (`#stage` fade-in with 3000 ms backstop, `#attn` outside fade), lifts `GentleVisuals.On` LibVLC-only gate, delays controls via `VideoReveal`, and cancels cleanly on panic. |
| s16-bvs-strict-media-session | `agy/s16-bvs-strict-media-session` | `0da0ea98755b7e10521b5a51c3fc841eb2a529dc` | done | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`, `docs/avalonia-parity.html` (141 changed lines) | `BrowserVideoScript.test.mjs`: 17 passed, 0 failed; `MandatoryVideoBrowserTests` + `BubbleCountBrowserTests` + `BrowserSurface`: 42 passed, 0 failed, 5 skipped | Ports strict-mode Media Session guard claiming all 8 media-key actions with no-ops on primary and mirror surfaces while host pause/stop and panic still stop and release handlers. |

## Safety Path Failure Proofs (Before Fix)

- Row 2 (`s16-bvs-min-loop-fill`, close/stop during loop):
  - `BrowserVideoGateTests.StopDuringShortClipLoop_WinsOverLoopAndRejectsLateEnd(loop: True, fill: False)` and `(loop: False, fill: True)` failed with `Assert.True() Failure: Expected True, Actual False` at `BrowserVideoGateTests.cs:121`.
  - `BrowserVideoScript.test.mjs` (`stop (host pause) during loop or fill suppresses replay, next src, and ended`) failed with `AssertionError: [ { session: 'test', type: 'ended' } ] !== []`.
  - Follow-up `BrowserVideoGateTests.ShortClipsAreKeptOnlyWhenBrowserCanLoopThem` failed on `(engineOn: True, clip: "a.mkv")` and `(engineOn: False, clip: "a.mp4")` (`Expected: null, Actual: "a.mkv"` / `"a.mp4"`) before adding `IMandatoryVideoHost.CanLoopShortClip`.
- Row 4 (`s16-bvs-gentle-visuals`, panic during gentle fade):
  - `MandatoryVideoBrowserTests.PanicDuringGentleBrowserFadeCancelsQueuedControlsAndDropsCurtains` failed before fix (`Assert.IsType() Failure: Value is null; Expected BrowserPlayback, Actual null`).
- Row 5 (`s16-bvs-strict-media-session`, strict media-key input + panic stop):
  - `BrowserVideoScript.test.mjs` (`strict mode blocks media-key pauses while host pause and stop still control playback`) failed before fix (`AssertionError: actual 'undefined' !== expected 'function'` at `BrowserVideoScript.test.mjs:239:40`).
  - `MandatoryVideoBrowserTests.StrictClipArmsMediaSessionGuardOnEverySurfaceAndPanicStopsIt` failed before fix (`Sub-string not found: "\"strict\":true"` at `MandatoryVideoBrowserTests.cs:204`).

## Skipped Rows

None. All 5 assigned rows were checked against `fork` and against open PRs (`#6091`, `#5978`, `#5971`, `#5226`, `#6067`, `#6050`, `#6045`, `#5336`, `#6019`, plus `#5342`, `#6197`, `#6200`, `#6203`, `#6204`, `#6206`, `#6208`, `#6209`, `#6214`), confirmed untaken, implemented, independently verified, and pushed.

## Tests That Already Failed on agy/base

None of the targeted suites failed on `agy/base`. Note that 5 pre-existing theory cases in `MandatoryVideoBrowserTests.BrowserFailureFallsBackOrEnds` skip via `Assert.Skip` on headless Linux when native `libvlc` is not installed.

## Lane Wiki and Retrospective

See [lane-wiki/index.md](lane-wiki/index.md) and [lane-wiki/retro.md](lane-wiki/retro.md) for dated decisions, per-row notes, the `VBCSCompiler` `/tmp/dotnet.lock` fix (`DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` + `--disable-build-servers`), and the retrospective on the Row 2 worker session.
