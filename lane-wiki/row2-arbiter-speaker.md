# Row 2: s12-awareness-arbiter-speaker

- Date: 2026-11-29
- Branch: `agy/s12-awareness-arbiter-speaker` (stacked on `agy/s12-awareness-media-watcher` at `0fab9c5b6b`)
- Pushed commit: `be81354fab20fa65508d057aa7d1400b73e69284` to `fork`
- Status: done (verified PASS on second review after fixing `TryBark` cancellation race, pushed)

## Key Decisions and Findings

- On 2026-11-29 at `be81354fab`, wired `ReactionArbiter` in `CCP.Avalonia/App.axaml.cs` (`CreateAwarenessObserver`) with `speaker: new AvatarAwarenessSpeaker(() => observer?.CurrentAppId)` and `lineSource: new BrainAwarenessLineSource()`, and attached/detached `AwarenessV2Routing` across `V2Lifecycle`, `StopAwarenessObserverForPanic`, and `ReleasePrivacyLedger`.
- Made awareness speech delivery panic-safe in two layers:
  1. `CCP.Core/Services/Awareness/ReactionArbiter.cs`: threaded `CancellationToken` through `FallbackBark` and `TryBark` with an entry guard returning `ArbiterDecision.Silent("cancelled")`, plus checks at `SubmitAsync`/`RunLlmAsync` entry, after `Task.WhenAny`, after `await call` (catching swallowed `OperationCanceledException` from `AwarenessReactionService`), and before `_speaker.TrySpeakLine`. Uncancelled LLM timeout still falls back to a bark.
  2. `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Reactions.cs` and `AvatarTubeWindow.Panic.cs`: added `_awarenessSpeechGeneration` (`Interlocked.Increment` in `PanicSilence`) plus `PanicAftermath.TriggersSilenced()` and `_avatarSetsClosed` guards on `SpeakAwarenessLine`.
- First review (`fd3f9a6127`) caught a real race: `FallbackBark(frame, "llm-empty")` after `IsStale(frame)` and `TryBark` had no cancellation check, allowing a panic during `IsStale` on an empty reply to still emit a bark. Threading `cancellationToken` into `TryBark` closed all bark fallback races in one seam and added the `"empty-before-fallback"` regression test.
- Verified `origin/main` WPF lines: `ConditioningControlPanel/App.xaml.cs:2437-2452,2456-2500,6061-6065`, `ConditioningControlPanel/Services/Companion/Brain/AwarenessRouting.cs:26-58,67-117`, `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:287`, `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:1971`.
