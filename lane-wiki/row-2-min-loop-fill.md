# Row 2: agy/s16-bvs-min-loop-fill

- Date: 2026-12-02
- Branch: `agy/s16-bvs-min-loop-fill`
- START: `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`)
- Commits:
  - `39370c351`: pure `git mv` of `VideoMinFill.cs`, `VideoMinLoop.cs`, `VideoMinFillTests.cs`, `VideoMinLoopTests.cs` from `ConditioningControlPanel` / `Tests/ConditioningControlPanel.Tests` into `CCP.Core` / `Tests/CCP.Core.Tests` (matching `#5336` `fcbb5d609`).
  - `7bf782b6b`: initial browser-engine `LoopUntilMs` + `FillUrls` implementation.
  - `d65fceb3c`: verifier follow-up fixing `CanLoopShortClip` gate in `MandatoryVideoScheduler`, final `postTime()` before `ended`, `len > 0` guard before `LengthMs` mutation, and `fail()` pause/ended teardown.
- Worker: `10cf94eb764f7b8d1b6a90f027134661`
- Verifier: `d657907cd61693cb050dfc9ab779ce7a` (FAIL on first pass -> PASS on re-verify)
- Diff: 12 files changed (4 pure 100% `git mv` renames + 8 modified), 251 insertions(+), 32 deletions(-) (283 changed lines).
- Behavior: Ports WPF browser-engine minimum-duration loop (`loopUntilMs`) and multi-clip fill (`fillUrls`) to `BrowserVideoSurface.cs` and `MandatoryVideoOverlay.Browser.cs` using shared `VideoMinLoop` and `VideoMinFill`, extends `SafetyDeadline` via `PlannedSeconds`, accumulates `playedMs`, suppresses fill `meta`, ends cleanly on fill error, and gates `MandatoryVideoScheduler` short-clip retention via `IMandatoryVideoHost.CanLoopShortClip` so LibVLC-routed and floating clips retain the minimum filter.
- Safety path (close): Proved failing before fix in `BrowserVideoGateTests.StopDuringShortClipLoop_WinsOverLoopAndRejectsLateEnd`, `MandatoryVideoBrowserTests.ShortClipLoopAndFillConfigurePageExtendDeadlineAndStopCleanly`, and `BrowserVideoScript.test.mjs` (host pause during loop/fill suppresses replay, next `src`, and `ended`).
- WPF refs verified on `origin/main`: `VideoService.Browser.cs:135-153,495-509,555-591,637-657`, `VideoService.cs:6955-6957,7108-7123,9016`, `Resources/web/player/player.js:267-276,406-412,447,479,607-646`.
- Tests: `BrowserVideoScript.test.mjs` (18/18 pass), `BrowserVideoGateTests|VideoMinLoopTests|VideoMinFillTests|MandatoryVideoSchedulerTests` (184/184 pass), `MandatoryVideoBrowserTests` (12 pass, 5 pre-existing LibVLC skips).
