# Row Results (`agy2-browser`)

Updated: 2026-11-29

## Row 2: `s12-browser-domcontent-autoplay`
- Date: 2026-11-29
- Status: `done` (verified PASS, pushed to `fork`)
- Branch: `agy/s12-browser-domcontent-autoplay`
- Commit: `7de9960876c69fe0673c1e7400b0cbef81e55bf7`
- Diffstat: 5 files changed, 265 insertions(+), 20 deletions(-) (285 changed lines)
- Files: `CCP.Avalonia/Views/Controls/WebHost.axaml.cs`, `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserDomContentAutoPlayTests.cs`, `docs/avalonia-parity.html`
- Tests: `BrowserDomContentAutoPlayTests` + `CompanionVideoAutoPlayTests` + `RemoteHypnotubeShellTests` + `WebHostScrolllerGateTests` (32 passed, 0 failed, 0 skipped)
- Worker conversation: `fd580523508398dfd7ac685f82d5601e`; Verifier conversation: `79e7ebedb00af1e47774b8d30ebcc241`
- Notes: Shared `MainShellWindow.ArmVideoAutoPlay` + opt-in tokenized `WebHost.DomContentLoaded` script handles both remote HypnoTube takeover and companion watch links; BambiCloud playlists remain on `NavigationFinished`; `NavigationFinished` remains completion fallback. Worker hit one transient gRPC stream drop and `/tmp/dotnet.lock` waits.

## Row 1: `s12-browser-iframe-media`
- Date: 2026-11-29
- Status: `done` (verified PASS, pushed to `fork`)
- Branch: `agy/s12-browser-iframe-media`
- Commit: `dd600278737ac6593f0d46d1b51d466def6bae1d`
- Diffstat: 7 files changed, 223 insertions(+), 20 deletions(-) (243 changed lines)
- Files: `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserMedia.cs`, `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs`, `CCP.Avalonia/Views/Controls/WebHost.axaml.cs`, `Tests/CCP.Avalonia.Tests/BrowserMediaReporter.test.mjs`, `Tests/CCP.Avalonia.Tests/BrowserMediaRoutingTests.cs`, `Tests/CCP.Avalonia.Tests/WebHostScrolllerGateTests.cs`, `docs/avalonia-parity.html`
- Tests: `BrowserMediaRoutingTests` + `WebHostScrolllerGateTests` + `BrowserDocumentCarrierTests` (31 passed, 0 failed) plus Node JS tests (`BrowserMediaReporter.test.mjs` 6/6, `BrowserFrameMedia.test.js` 1/1, `JackpotRemixMedia.test.mjs` 2/2)
- Worker conversation: `79b64402ab0b95981b7a7f6e422090e1`; Verifier conversation: `1c6ce811456c6f8e163c6cb35d56e489`
- Notes: Registered `BrowserMediaReporterScript` on `AllFramesDocumentStartScript`, added subframe `window.top.postMessage` relay with idle subframe `pagehide` and muted `ended` guards, and hooked `CoreWebView2.FrameCreated` -> `Frame.WebMessageReceived` with `SelectWebMessageBody` and engine-generation guard. Discovered `VBCSCompiler` flock fd leak (see `dotnet-lock-friction.md`).

## Row 5: `s12-browser-fullscreen-raise`
- Date: 2026-11-29
- Status: `done` (verified PASS, pushed to `fork`)
- Branch: `agy/s12-browser-fullscreen-raise`
- Commit: `eacb6e9d24b0ba2f7cb9a0de053b590d072bbdd1`
- Diffstat: 5 files changed, 238 insertions(+), 18 deletions(-) (256 changed lines)
- Files: `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs`, `CCP.Avalonia/Views/Deeper/EnhancementPlayerWindow.Fullscreen.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserFullscreen.cs`, `Tests/CCP.Avalonia.Tests/BrowserEmbeddedFullscreenTests.cs`, `docs/avalonia-parity.html`
- Tests: `BrowserEmbeddedFullscreenTests` + `BrowserPopoutTests` + `EnhancementScreenMirrorTests` (58 passed, 0 failed, 0 skipped)
- Worker conversation: `be311e6bb65d7f74cd4cfc8ce94f91f9`; Verifier conversation: `d0ef965943b16d8f723c6246873ad50f`
- Notes: Extracted shared `SharedOverlayHost.ReassertEffects` / `ReassertedEffects` (reused by both Deeper player and fullscreen Home browser), wired 500 ms `DispatcherTimer` + entry/activation/exit reassert for embedded takeover and pop-out fullscreen, skipped while `CoreEngine.Video.IsPlaying`, excludes panic/Lockdown/toasts/non-effect windows, stops cleanly on exit/panic/dispose.

## Row 3: `s12-browser-avatarlink-claim`
- Date: 2026-11-29
- Status: `done` (verified PASS, pushed to `fork`)
- Branch: `agy/s12-browser-avatarlink-claim`
- Commit: `4cbdcf1543e85262463d3d9988421784dbdac2e2`
- Diffstat: 4 files changed, 247 insertions(+), 5 deletions(-) (252 changed lines)
- Files: `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs`, `Tests/CCP.Avalonia.Tests/CompanionAvatarLinkClaimTests.cs`, `Tests/CCP.Core.Tests/BrowserMediaSessionTests.cs`, `docs/avalonia-parity.html`
- Tests: `CompanionAvatarLinkClaimTests` + `CompanionLinkLauncherTests` + `CompanionVideoAutoPlayTests` + `BrowserMediaRoutingTests` (23 passed, 0 failed) and `CCP.Core.Tests` `BrowserMediaSessionTests` (5 passed, 0 failed)
- Worker conversation: `7f27148dff21dac1d7e13fbb5fdfea0c`; Verifier conversation: `4e401ef357c9625b80a612cde973ae53`
- Notes: Claims `BrowserMediaSession.Shared.ReplaceSession(MediaOwner.AvatarLink, takeover: true)` in `NavigateCompanionUrlAsync` before `NavigateWhenReadyAsync`, guarded by `_browserMediaClaimGeneration` + `Owner == AvatarLink` so failed/refused/offline/missing-engine/throwing requests release with `"embedded-browser-unavailable"` without clobbering newer watch chips, remote takeovers, or post-panic user sessions.

## Row 4: `s12-browser-offline-chip`
- Date: 2026-11-29
- Status: `done` (verified PASS, pushed to `fork`)
- Branch: `agy/s12-browser-offline-chip`
- Commit: `c13dd4364c1e0ee4028e0170afff36d778ff12bf`
- Diffstat: 3 files changed, 50 insertions(+), 14 deletions(-) (64 changed lines)
- Files: `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs`, `Tests/CCP.Avalonia.Tests/CompanionLinkLauncherTests.cs`, `docs/avalonia-parity.html`
- Tests: `CompanionLinkLauncherTests` + `ChatThresholdLinksTests` + `CompanionWatchRecutTests` (21 passed, 0 failed, 0 skipped)
- Worker conversation: `aee7c217eaae33640be5a30c320fbd0a`; Verifier conversation: `656a1905cbf5a417e793fe289a18b9ea`
- Notes: Strict WPF parity per `offline-chip-decision.md`: removed inaccurate `OfflineMode` early return in `CompanionLinkLauncher.cs` so embedded refusal still shows the offline toast and returns false, then HTTPS links fall back externally while HTTP stays blocked. Isolated PR so owner can merge for strict WPF parity or close if WPF is changed instead. Hit `VBCSCompiler` fd 3 lock stall before switching to `flock -o` and `-p:UseSharedCompilation=false`.
