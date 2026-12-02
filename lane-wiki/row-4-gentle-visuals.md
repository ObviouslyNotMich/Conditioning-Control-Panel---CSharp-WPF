# Row 4: agy/s16-bvs-gentle-visuals

- Date: 2026-12-02
- Branch: `agy/s16-bvs-gentle-visuals`
- START: `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`)
- Commit: `fc5feb99fff5d7fa6bbf083ed7debc170872120d`
- Worker: `4b9f730e1682df56f72a00bfb5b085b9`
- Verifier: `5e2f993e730eb653876858e72282cf28` (PASS)
- Diff: 8 files changed, 176 insertions(+), 19 deletions(-) (195 changed lines).
- Behavior: Ports WPF browser Gentle Visuals (`PlaybackRate` + `FadeInMs`) to `CCP.Avalonia/Platform/BrowserVideoSurface.cs` (wraps `<video>` in `#stage`, leaves `#attn` outside `#stage`, clamps `rate` to `1` outside finite `(0, 1)`, sets `defaultPlaybackRate` and `playbackRate` before `v.src`, fades `#stage` in linearly from black on first `playing` with a 3000 ms backstop), lifts the `!GentleVisuals.On` gate in `MandatoryVideoOverlay.Browser.cs`, drops the redundant Avalonia entrance cover after browser start succeeds, and delays `ShowVideoControls` via `VideoReveal` for `GentleVisuals.FadeSeconds` while ensuring panic cancels queued controls and drops exit curtains immediately.
- WPF refs verified on `origin/main`: `VideoService.Browser.cs:172,175,630`, `BrowserVideoEngine.cs:56-59,552-553`, `Resources/web/player/index.html:18-26`, `player.css:26-31`, `player.js:419,954-976`, `GentleWindowRules.cs:16`, `VideoService.cs:7855,8263`.
- Tests: `BrowserVideoScript.test.mjs` (18/18 pass, 3 fail-proven before fix), `BrowserVideoGateTests` (20/20 pass), `MandatoryVideoBrowserTests|MandatoryVideoGentleTests` (23 pass, 5 pre-existing LibVLC skips; 2 fail-proven before fix including panic during fade).
