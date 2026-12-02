# Swarm Report: agy15-tube-window

Date: 2026-12-02
Base ref: `agy/base` at `de1e18fa0ba6ba7adc6355c1a5d62372a2e85fb3` (`avalonia-port/agy-s15-tube-dblclick-comment`)

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s16-tube-service-reactions | `agy/s16-tube-service-reactions` | `06f021ab91e18e29ad2318a047f8014cb47b68c8` | done | 7 files (+288/-3, 291 lines): `CCP.Avalonia/Platform/MindWipePlayer.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs`, `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`, `CCP.Core/Services/AmbientBubbles.cs`, `Tests/CCP.Avalonia.Tests/AvatarTubeWindowingTests.cs`, `Tests/CCP.Avalonia.Tests/AvatarTubeWindowingTests.ServiceReactions.cs`, `docs/avalonia-parity.html` | `AvatarTubeWindowingTests` + `TubeCompanionLevelTests` + `TubeServiceReactionTests` (35/0); `AmbientBubblesTests` + `ChaosLiveBubbleTests` + `ChaosBrittleTests` + `BubbleMotionRollTests` (54/0) | Wired Subliminal, Bubble pop/miss (plain ambient only via `AmbientMissed`), MindWipe one-shot, and `EngineStop` with panic/stop winning over queued starts; verified PASS after 1 fix cycle. |
| s16-tube-generation-pill | `agy/s16-tube-generation-pill` | `045bd61837402829b304325444ebe6188c890069` | done | 9 files (+281/-8, 289 lines): `CCP.Avalonia/Platform/RainLookSyncHead.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarSets.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.GenerationPill.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.RainPlayback.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Windowing.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/AvatarTubeGenerationPillTests.cs`, `docs/avalonia-parity.html` | `AvatarTubeGenerationPillTests` + `RainPlaybackTests` + `RainLookSyncHeadTests` (13/0) | Ported `BtnAvatarGeneration` V1/V2 pill, glitch hidden layout-slot preservation, greeting trigger, and `RefreshRainLook` wired from `RainLookSyncHead.Adopt`; verified PASS on first review. |
| s16-tube-legacy-gif | `agy/s16-tube-legacy-gif` | `f89cd326ce11b51bc4487709a360faf043cb1827` | done | 8 files (+271/-8, 279 lines): `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.LegacyGif.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.RainPlayback.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Windowing.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/RainClipPlayer.cs`, `Tests/CCP.Avalonia.Tests/AvatarTubeLegacyGifTests.cs`, `docs/avalonia-parity.html` | `AvatarTubeLegacyGifTests` + `TubeAvatarClickTests` + `RainPlaybackTests` (21/0) | Ported legacy mod `animated{set}_1.gif` looping via `RainClipPlayer.Loop`, hide/minimize pause with detached resume (#744), 4-click refresh above #6047, and close/switch cancellation; verified PASS on first review. |
| s16-tube-note-clip | `agy/s16-tube-note-clip` | `5345817407471848b8cd834205ae27b7c3470404` | done | 5 files (+250/-10, 260 lines): `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/AvatarTubeWindowingTests.cs`, `docs/avalonia-parity.html` | `AvatarTubeWindowingTests` (23/0) | Ported uninterruptible `PlayNoteClip` (`\u2661` caption, `CompanionVoiceGain.NoteTrim`), wired `SettingsTabView.ShowEasterEgg`, and guarded panic/close via `_stopSpoken` + `_noteClipGeneration`; verified PASS after 1 fix cycle. |

## Safety Path Pre-Fix TDD Failures

### Row 1 (`s16-tube-service-reactions`): EngineStop-silences-reaction
Before implementing `AvatarTubeWindow.ServiceReactions.cs` silencing and event wiring:
- `CCP.Avalonia.Tests.AvatarTubeWindowingTests.EngineStopSilencesReactionsAndStopWinsOverQueuedStart [FAIL]`: `Assert.True() Failure` (Expected `True`, Actual `False`) at `Tests/CCP.Avalonia.Tests/AvatarTubeWindowingTests.ServiceReactions.cs:218` (2 failed, 19 passed, 21 total).

### Row 4 (`s16-tube-note-clip`): Panic-stops-note-clip
Before routing note clips through `_stopSpoken` and adding `_noteClipGeneration` + `PanicSilence` cleanup:
- `CCP.Avalonia.Tests.AvatarTubeWindowingTests.PlayNoteClip_PanicStopsInProgressAndQueuedNoteClip [FAIL]`: `Assert.Equal() Failure` (Expected `1`, Actual `0`) at `Tests/CCP.Avalonia.Tests/AvatarTubeWindowingTests.cs:581` (1 failed, 22 passed, 23 total).

## Skipped Rows
- None. All four assigned rows were verified clear of open PR duplication and fork collisions, implemented, verified, and pushed to `fork`.

## Tests That Already Failed on `agy/base`
- None observed. Baseline `AvatarTubeWindowingTests` on `agy/base` (`de1e18fa0ba6ba7adc6355c1a5d62372a2e85fb3`) passed 19/19 in Release (`Failed: 0, Passed: 19, Skipped: 0, Total: 19`).

## Lane Wiki and Retrospective
- See `lane-wiki/index.md` for per-row pages, `lane-wiki/dotnet-lock-protocol.md`, `lane-wiki/git-author-config.md`, and `lane-wiki/retro.md` (retrospective on Row 1 and lane-wide friction).
