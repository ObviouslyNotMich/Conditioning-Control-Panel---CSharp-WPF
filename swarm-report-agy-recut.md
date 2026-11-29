# Swarm Report — Lane `agy-recut`

- **Date**: 2026-11-29
- **Base (`agy/base`)**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`, `Merge pull request #5842 from CC-Labs-it/restack/r3-wave-1`)
- **Fork remote**: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Rows

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| recut-5108 | `agy/recut-5108` | `8f420f57523d77e13cf07bf3e79a1a18e1d8304d` | done | 4 (`CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/PersonalityLegacyMigrationTests.cs`, `Tests/CCP.Core.Tests/PersonalityWpfMigrationTests.cs`, `docs/avalonia-parity.html`; +264/-5) | `PersonalityWpfMigrationTests` 4/4 pass; `PersonalityLegacyMigrationTests` + `LaunchMigrationsTests` 13/13 pass; `LanguageSelectorTests` 2/2 pass; `avalonia_docs.py` + `core-guards.sh` pass | Calls `PersonalityService.Shared.MigrateFromLegacy` on every launch beside `CompanionService` migration (no latch, no decisions line, clean returning profiles avoid startup save). |
| recut-5724 | `agy/recut-5724` | `c5e575fb45db63af97085a3561f0b8ecb0335fa0` | done | 13 (`AvatarTubeWindow.{Panic,Reactions,ServiceReactions,SpeechQueue,axaml}.cs`, `FlashOverlay{,.Remix}.cs`, `AwarenessTubeReactionTests.cs`, `DeeperFlashCleanupTests.cs`, `FlashCuesTests.cs`, `FlashVoiceTests.cs`, `JackpotRemixFlowTests.cs`, `docs/avalonia-parity.html`; +510/-72) | `AwarenessTubeReactionTests` + `TubeServiceReactionTests` + `FlashCuesTests` + `FlashVoiceTests` (excl. libvlc test) + `JackpotRemixFlowTests` + `DeeperFlashCleanupTests` 75/75 pass; `avalonia_docs.py` + `core-guards.sh` pass | Unified `CancelSpeech(SpeechSource)` path for `VideoAnnouncement` + `FlashPre`, preserved #5184 owned bursts/`LoadPicturesAsync`, fixed `StopOwned` isolation + off-UI race via `_announceOwner` under `BurstGate` after verifier FAIL on `f6786175`. |
| recut-5429 | `agy/recut-5429` | `7380692d3e8f637ec3fd552b24067f3c43017ed0` | done | 1 (`docs/avalonia-parity.html` line 204; +1/-1) | Docs-only; `test-plan-coverage.sh`, `avalonia_docs.py`, HTML tag balance pass | Updated `svc-media-session-watcher` row to record composed v2 observer (`CreateAwarenessObserver` / `InstallPrivacyLedger`, #5326/#5613) and open lifecycle + live media probe gaps, all verified with `git grep`. |

## Panic / Safety Red-Before-Fix Proof (`recut-5724`)

1. **Before flash announce wiring (on unmodified `origin/port/7.2`):**
   - `AwarenessTubeReactionTests.FlashBurstAnnouncesThroughAvatarAndPanicDropsPendingSpeech`: **FAILED** (`Failed: 1, Passed: 0`) at `Assert.Single(pending)` (`Assert.Single() Failure: The collection was empty`).
2. **Before `FlashOverlay.Stopped` + unified `CancelSpeech`:**
   - `AwarenessTubeReactionTests` + `DeeperFlashCleanupTests`: **FAILED** (`Failed: 5, Passed: 6`) — `FlashStopCancelsDelayedPrePhraseAndPreservesFollowingSpeech` (`Assert.True(pending[0].Cancelled())` failed), `FlashStopRemovesQueuedPrePhraseWithoutStoppingOtherSpeech` (`Expected: 0, Actual: 1`), `FlashStopCutsAnActivePrePhrase` (`HasBubbleUp` remained `True`), `OwnedBurstAnnouncesAndStopCancelsPendingPrePhrase` (`HasBubbleUp` remained `True`), and `FlashBurstAnnouncesThroughAvatarAndPanicDropsPendingSpeech`.
3. **Before `_announceOwner` isolation fix in `FlashOverlay.StopOwned` (between `f6786175` and `c5e575fb`):**
   - `DeeperFlashCleanupTests`: **FAILED** (`Failed: 3, Passed: 3`) — `OwnedStopOnlyCancelsItsOwnPrePhrase` failed for `"duringLoad"` (Expected `True`, Actual `False`), `"afterFinish"` (Expected `False`, Actual `True`), and `"otherActive"` (Expected `True`, Actual `False`).

## Skipped Rows

None — all 3 assigned rows were free on `fork`, completed, verified PASS, and pushed.

## Tests That Already Failed on `agy/base` (`8e67dba1da0ccda94eab9aab9eaaca014b928a35`)

- `CCP.Avalonia.Tests.FlashVoiceTests.Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration` — **FAILED** (0/1) directly on `agy/base` with `System.DllNotFoundException : Unable to load shared library 'libvlc' or one of its dependencies` (`CCP.Avalonia/Platform/LibVlcAudio.cs:138`). Native `libvlc.so` is not installed on this Linux VM, and unlike other native-VLC tests in `CCP.Avalonia.Tests`, `FlashVoiceTests.cs:336-338` rethrows instead of skipping off-CI.

## Lane Wiki & Retrospective

Included under `lane-wiki/`:
- `lane-wiki/index.md`
- `lane-wiki/setup.md`
- `lane-wiki/recut-5108.md`
- `lane-wiki/recut-5724.md`
- `lane-wiki/recut-5429.md`
- `lane-wiki/retro.md` (retrospective on `Worker recut-5724`, the roughest worker run due to `flock`/VBCSCompiler lock inheritance and the `StopOwned` verifier FAIL)
