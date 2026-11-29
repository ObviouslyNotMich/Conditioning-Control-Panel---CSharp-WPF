# Swarm Report: agy2-awareness

- Base branch: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Date: 2026-11-29

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s12-awareness-media-watcher | `agy/s12-awareness-media-watcher` | `0fab9c5b6b56d1c9632e5e94ab93257372163b43` | done | `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/AwarenessObserverHostTests.cs`, `docs/avalonia-parity.html` (118+/9-) | `AwarenessObserverHostTests` + `MprisMediaWatcherTests` (13 passed, 0 failed; worker broader awareness filter 23 passed, 0 failed) | Wires Linux `MprisMediaWatcher` factory when unsandboxed; Windows left null (no SMTC backend on this branch); parity row stays `stub`. |
| s12-awareness-arbiter-speaker | `agy/s12-awareness-arbiter-speaker` | `be81354fab20fa65508d057aa7d1400b73e69284` | done | `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Reactions.cs`, `CCP.Core/Services/Awareness/ReactionArbiter.cs`, `Tests/CCP.Avalonia.Tests/AwarenessObserverHostTests.cs`, `Tests/CCP.Avalonia.Tests/AwarenessSpeechPanicTests.cs`, `Tests/CCP.Core.Tests/Awareness/ReactionArbiterCoreTests.cs`, `docs/avalonia-parity.html` (263+/27- over Row 1) | Core `ReactionArbiter` + `AwarenessArbiterMedia` + `AwarenessObserverCore` (13 passed, 0 failed); Avalonia `AwarenessObserverHostTests` + `AwarenessMouthSeedTests` + `AwarenessSpeechPanic` (7 passed, 0 failed) | Stacked on `agy/s12-awareness-media-watcher`; guards `ReactionArbiter` cancellation/fallback and `AvatarTubeWindow.SpeakAwarenessLine` against panic, wires speaker, line source, and `AwarenessV2Routing.Attach`/`Detach`. |
| s12-awareness-older-band | `agy/s12-awareness-older-band` | `da20dadae2a551c56c958f66cc1d18b2ad0a4209` | done | `CCP.Avalonia/Views/Controls/Companion/AwarenessPrivacyViewModel.cs`, `Tests/CCP.Avalonia.Tests/AwarenessObserverHostTests.cs`, `Tests/CCP.Avalonia.Tests/AwarenessPrivacyCardTests.cs`, `Tests/CCP.Avalonia.Tests/TestIsolationTests.cs`, `docs/avalonia-parity.html` (97+/5-) | `AwarenessPrivacy` + `AwarenessObserverHost` + `TestIsolationTests.Privacy` (14 passed, 0 failed; worker broader filter 19 passed, 0 failed) | Drives `_isLegacyPipeline` from `AwarenessObserver.IsEnabled` matching WPF `AwarenessPrivacyRuntimeVm.cs:323`; `CanReviewConsent` stays host-gated in headless/preview and true at desktop runtime. |

## Skipped Rows

None. All 3 assigned rows were verified on `fork` as unclaimed (`git ls-remote fork` returned empty) and checked against listed open PRs before coding:

- Row 1 (`#5996`, `#5429`, `#5382`, `#5483`): `#5996` and `#5429` edit only `docs/avalonia-parity.html`; `#5382` is video completion reactions; `#5483` is startup greeting and random bubbles. None wire the media watcher.
- Row 2 (`#5996`, `#5429`, `#5382`, `#5483`): none wire the awareness arbiter speaker, line source, or panic-safe awareness speech delivery.
- Row 3 (`#5430`, `#5678`, `#5715`): `#5430` and closed `#5678` edit only `docs/avalonia-parity.html`; `#5715` updates only `CanReviewConsent` comments in `AwarenessPrivacyViewModel.cs` and leaves `_isLegacyPipeline` bound to `AwarenessLive.ObserverEnabled`.

## Tests Already Failing on `agy/base`

None observed in the filtered awareness, media, arbiter, privacy, and isolation test suites run across all three rows. (Full `CCP.Avalonia.Tests` was not run per lane resource rules.)

## Panic and Safety Path Red-Before-Fix Proofs (Row 2)

1. Core `ReactionArbiter` cancellation fallback (before `ReactionArbiter.cs` guards):
   - `CancelledTokenDuringInFlightLlmCallReturnsSilentWithoutBarkOrLine(mode: "return-reply")` failed: `Expected: Silence, Actual: Bark`.
   - `CancelledTokenDuringInFlightLlmCallReturnsSilentWithoutBarkOrLine(mode: "hang")` failed: `Expected: Silence, Actual: Bark`.
   - `CancelledTokenDuringInFlightLlmCallReturnsSilentWithoutBarkOrLine(mode: "throw-oce")` failed: `Expected: Silence, Actual: Bark`.
   - `CancelledTokenDuringInFlightLlmCallReturnsSilentWithoutBarkOrLine(mode: "empty-before-fallback")` (added after first review caught the `IsStale` -> `FallbackBark` race) failed before guarding `TryBark`: `Expected: Silence, Actual: Bark`.
2. Avalonia `AvatarTubeWindow` queued awareness speech and panic routing (before `AvatarTubeWindow` generation guard and `App.axaml.cs` routing):
   - `AwarenessSpeechPanicTests.QueuedSpeakAwarenessLineInvalidatedByPanicSilenceDoesNotSpeak` failed: `Assert.False() Failure: Expected: False, Actual: True`.
   - `AwarenessSpeechPanicTests.StartAttachesRoutingWithSpeakerAndLineSourceAndPanicDetachesAndStopsSpeech` failed: `Assert.Same() Failure: Expected: ReactionArbiter, Actual: null`.

## Lane Wiki and Retrospective

Included in `lane-wiki/` on this orphan branch (`index.md`, `lane-setup.md`, `dotnet-flock-gotcha.md`, `row1-media-watcher.md`, `row2-arbiter-speaker.md`, `row3-older-band.md`, and `retro.md`).
