# Row 5: agy/s16-bvs-strict-media-session

- Date: 2026-12-02
- Branch: `agy/s16-bvs-strict-media-session`
- START: `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`)
- Commit: `0da0ea98755b7e10521b5a51c3fc841eb2a529dc`
- Worker: `8b301dba106cca981d290d57cf6bc17f`
- Verifier: `f44b82ca3c41d62313f4533f0ec59504` (PASS)
- Diff: 5 files changed, 126 insertions(+), 15 deletions(-) (141 changed lines).
- Behavior: Ports WPF strict-mode Media Session guard to `CCP.Avalonia/Platform/BrowserVideoSurface.cs` (claims all 8 Media Session actions `play`, `pause`, `stop`, `seekbackward`, `seekforward`, `seekto`, `previoustrack`, `nexttrack` with no-op handlers before `v.src` when `strict` is true, keeps guard armed during host pause, releases handlers to `null` on host `stop()`) and passes fixed `_strict` from `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs` to primary and mirror surfaces while leaving `BubbleCountWindow` default `false`.
- Safety path (input): Proved failing before fix in both `BrowserVideoScript.test.mjs` (strict mode blocks OS/Bluetooth media-key pause/stop while host pause/stop still control playback) and `MandatoryVideoBrowserTests.StrictClipArmsMediaSessionGuardOnEverySurfaceAndPanicStopsIt` (panic stops every surface and releases guard).
- WPF refs verified on `origin/main`: `BrowserVideoEngine.cs:61-67,554-557`, `VideoService.Browser.cs:176-179`, `Resources/web/player/player.js:153-194,244-246,390,416,911-919`.
- Tests: `BrowserVideoScript.test.mjs` (17/17 pass), `MandatoryVideoBrowserTests|BubbleCountBrowserTests|BrowserSurface` (42 pass, 5 pre-existing LibVLC skips).
