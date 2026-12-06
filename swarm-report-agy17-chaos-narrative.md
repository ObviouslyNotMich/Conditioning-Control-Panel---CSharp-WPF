# Swarm Report: agy17-chaos-narrative

Base commit (`agy/base`, `origin/sync/73-linux`): `be9ccf902a08f0beaad164fef369ffb3eee2e085`
WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
Date: 2026-12-05

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s19-chaos-payload-firers | `agy/s19-chaos-payload-firers` | `1450960b44186b661b5ef9ab8f883ecb13d89e89` | done | `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `CCP.Avalonia/Views/Chaos/HtLinkPool.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs`, `CCP.Core/Services/Browser/BrowserMediaSession.cs`, `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs`, `docs/avalonia-parity.html` (287 lines: +282/-5) | `ChaosRunHostTests` (111 pass / 0 fail; 4/4 new targeted tests re-verified on final SHA), `BrowserMediaSessionTests` (5 pass / 0 fail) | Fires BambiFreezePayload and HtLinkPayload (pre-gated on OfflineMode and HasBrowserEngine), releases Chaos browser takeover on run exit and panic without touching user media; AudioPayload and BrainDrainMeltPayload untouched. |
| s19-chaos-narrator-voice | `agy/s19-chaos-narrator-voice` | `226bec7236d29f7ea0e260ef12dbb01cdb89b1f1` | done | `CCP.Avalonia/Platform/BarkHead.cs`, `CCP.Avalonia/Views/Chaos/ChaosAnnouncerOverlay.cs`, `CCP.Avalonia/Views/Chaos/ChaosArt.cs`, `CCP.Avalonia/Views/Chaos/ChaosNarrator.cs`, `CCP.Avalonia/Views/Chaos/ChaosOverlayWindow.axaml.cs`, `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `CCP.Core/Services/Bark/BarkEngine.cs`, `Tests/CCP.Avalonia.Tests/ChaosAnnouncerOverlayTests.cs`, `Tests/CCP.Core.Tests/BarkEngineTests.cs`, `docs/avalonia-parity.html` (296 lines: +284/-12) | `ChaosAnnouncerOverlayTests` (17 pass / 0 fail), `BarkEngineTests` (34 pass / 0 fail) | Replaces ChaosNarrator stub with voice playback, audio ducking, AnnounceNarrator/CutShort, BarkEngine narrator hold, and panic/run-end reset (plus ActiveMode reset in CleanupAfterRun and root-outer mp3/wav lookup). |
| s19-chaos-narrative-director | `agy/s19-chaos-narrative-director` | `a96389a45798ba7c6f85f073698902908adc6a81` | done | `CCP.Core/Services/Chaos/ChaosNarrativeDirector.cs`, `CCP.Core/Services/Chaos/ChaosNarrativeHooks.cs`, `Tests/CCP.Core.Tests/ChaosNarrativeDirectorTests.cs` (299 lines: +299/-0) | `ChaosNarrativeDirectorTests` (5 pass / 0 fail) | Core ChaosNarrativeDirector and ChaosNarrativeHooks (register, gates, cooldown/once persistence, 3500 ms min-gap with Story interrupt, band priority, placeholder cues/conversations); ChaosRunHost and ChaosHubWindow wiring left for later row. |

## Safety Path Red-Before-Fix Evidence

- `s19-chaos-payload-firers`: Before the fix, `ChaosRunHostTests.Run_exit_and_panic_release_chaos_htlink_takeover_without_touching_user_media(panic: False)` and `(panic: True)` both failed with `Assert.Single() Failure: The collection was empty` (4/4 new tests failed before fix: `Failed: 4, Passed: 0, Total: 4`).
- `s19-chaos-narrator-voice`: Before the fix, `BarkEngineTests` failed to compile on missing `BarkEngine.IsNarratorPlaying` (`CS1061`), and `ChaosAnnouncerOverlayTests` (`Safety_panic_and_run_end_cut_narrator_release_duck_and_bark_hold`) failed to compile on missing `ChaosNarrator` (`CS0103`), `ChaosAnnouncerOverlay.AnnounceNarrator` (`CS0117`), and read-only `ChaosRunHost.ActiveMode` (`CS0200`). After implementation, `Safety_panic_and_run_end_cut_narrator_release_duck_and_bark_hold` exercises `PanicSurfaces["chaos"]`, `RequestStop`, and in-flight start vs reset races.
- `s19-chaos-narrative-director`: Against no-op stubs before implementation, all 5 unit tests in `ChaosNarrativeDirectorTests` failed (`Failed: 5, Passed: 0, Total: 5`).

## Skipped Rows

None. All three assigned rows were open (verified against `fork` via `git ls-remote` and against open upstream PRs `#5257`, `#5296`, `#6111`, `#5981`, `#5994`, `#6282`, and all other open PRs touching target files) and completed within budget.

## Tests That Already Failed on agy/base

None. On `agy/base` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`), baseline filtered run `ChaosRunHostTests|ChaosAnnouncerOverlayTests` passed 121/121 (0 failed, 0 skipped).

## Lane Wiki and Retrospective

Copied to `lane-wiki/` on this orphan branch (`index.md`, `setup.md`, `row1-chaos-payload-firers.md`, `row2-chaos-narrator-voice.md`, `row3-chaos-narrative-director.md`, `retro.md`).
