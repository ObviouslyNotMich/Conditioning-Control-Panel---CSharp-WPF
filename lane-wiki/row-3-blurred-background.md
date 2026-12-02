# Row 3: agy/s16-bvs-blurred-background

- Date: 2026-12-02
- Branch: `agy/s16-bvs-blurred-background`
- START: `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`)
- Commit: `17f13913ba8c13977f6ba9fa08da0c224b18d561`
- Worker: `0f814bc13b0ad5db8b07af713549e2ef`
- Verifier: `3750d90a3508d2e94dea0f82d71b29e9` (PASS)
- Diff: 5 files changed, 125 insertions(+), 28 deletions(-) (153 changed lines).
- Behavior: Ports WPF blurred background canvas backdrop (`<canvas id="bg" width="96" height="54">` behind `<video id="fg">`, `BG_PAINT_MS = 160`, `BG_PAD = 6`, `BG_FILTER = 'blur(2px) brightness(0.7)'`, pause hold, seek repaint, error/watchdog clear, drawImage catch black fallback) to `CCP.Avalonia/Platform/BrowserVideoSurface.cs` and wires `CoreSettings.Current.VideoBlurredBackgroundEnabled` from `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs` while keeping `BubbleCountWindow` default `false`.
- WPF refs verified on `origin/main`: `VideoService.Browser.cs:166`, `BrowserVideoEngine.cs:37-38,546`, `BubbleCountWindow.xaml.cs:879`, `Resources/web/player/index.html:14-21`, `player.css:33-60,70-78`, `player.js:26-28,73-75,102-139,252-253,275,387,415,422`.
- Tests: `BrowserVideoScript.test.mjs` (18/18 pass, 2 fail-proven before fix), `MandatoryVideoBrowserTests` (13 pass, 5 pre-existing LibVLC skips), `BubbleCountBrowserTests` (27/27 pass).
- Friction noted: `VBCSCompiler` inherited `/tmp/dotnet.lock` from sibling workers until `--disable-build-servers` was used; see [dotnet-lock.md](dotnet-lock.md).
