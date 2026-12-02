# Row 5: s16-flash-raiseall-shared (2026-12-02)

- Status: done (verified PASS and pushed to `fork`)
- Branch: `agy/s16-flash-raiseall-shared`
- START: `origin/avalonia-port/agy-s12-flash-natasha-dodge` (`ad7690b5531913017879da38ba3a513c2677a9a7`)
- Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@34c556662aee2a84c2ba65dc8cbfd0dd90a9dc00`
- Diff size: 3 files changed, 148 insertions(+), 13 deletions(-) (161 changed lines)

## Decisions and Findings
- On 2026-12-02, verified no open PR (`#6005`, `#6006`, `#5997`, `#5977`, `#5327`, `#6026`, `#6229`, `#6194`, `#5931`) already implemented hosted-flash shared-stage raising in `FlashOverlay.RaiseAll` or legacy solid-mode ZIndex 1000.
- Left `SharedOverlayHost.cs` untouched (resolved the stage window via `TopLevel.GetTopLevel(lease.Canvas) as Window`, matching `BubbleOverlay.cs:1341`, avoiding any merge conflict with `#5327` or `#6026`).
- Replaced the unnamed 3-tuple in `FlashOverlay.Hosted` with `HostedFlash` tracking `Item`, `Rect`, `Stage`, `Unified`, `Stop`, and live `IsFadingOut`.
- Updated `FlashOverlay.RaiseAll` to raise each distinct visible shared stage once for non-fading hosted flashes, skipping fading-out hosted flashes, closed/hidden stages, and unified stages during mandatory video (`CoreEngine.Video?.IsPlaying == true || SharedOverlayHost.LiveVideos().Count > 0`), while still raising legacy solid-mode stages during video playback.
- Updated `FlashOverlay.ShowHosted` to assign `ZIndex = unified ? CompositorLayers.Flash : 1000`, placing legacy solid-mode flashes below hosted subliminal cards at 1200.
- Verified tests on 2026-12-02: `FlashSharedStageTests` 13/13 pass (plus 42/42 across related shared-stage/solid-host regression tests).
- WPF references checked on `origin/main` (`5c1cbd82f`): `ConditioningControlPanel/Services/Flash/FlashService.cs:342-375,1696-1697,2100`, `ConditioningControlPanel/Chaos/ChaosBubbleHostOverlay.cs:125`, `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:788-806`.
