# Row 1: s16-tube-service-reactions

## Outcome (2026-12-02)
- Branch: `agy/s16-tube-service-reactions` (fast-forward of `origin/avalonia-port/agy-s15-tube-dblclick-comment`, commit `06f021ab91e18e29ad2318a047f8014cb47b68c8`).
- Status: done (passed after one verifier cycle).
- Diff size: 291 changed lines (288 added, 3 deleted across 7 files; under 300-line cap).
- Tests: `CCP.Core.Tests` (`AmbientBubblesTests` + `ChaosLiveBubbleTests` + `ChaosBrittleTests` + `BubbleMotionRollTests`) passed 54/54; `CCP.Avalonia.Tests` (`AvatarTubeWindowingTests` + `TubeCompanionLevelTests` + `TubeServiceReactionTests`) passed 35/35 in Release (pre-fix TDD red verified on `AmbientServiceReactionsSpeakAtWpfCadencesAndDetachOnClose` and `EngineStopSilencesReactionsAndStopWinsOverQueuedStart`).

## Key Implementation Notes
- Ported ambient service reactions on the avatar tube in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs`, matching `origin/main` (`AvatarTubeWindow.Reactions.cs:472-497,505-513,601-611,631-635`, `AvatarTubeWindow.xaml.cs:284-295,326-341`):
  - `SubliminalOverlay.Displayed` (1 in 10, `SubliminalAck`)
  - `BubbleOverlay.Popped` (1 in 5, `BubblePop`)
  - `BubbleOverlay.Missed` (1 in 3 random, `BubbleMissed`)
  - `MindWipePlayer.Triggered` (1 in 6, `MindWipe`, one-shot `PlayOnce` only, never `StartLoop`)
  - `MainShellWindow.EngineStopped` (`EngineStop`)
- Safety path (audio): reused trunk's single `PanicSurfaces.StopAll` -> `PanicAftermath.ArmQuiet()` + `AvatarTubeWindow.PanicSilence()` seam, plus `_serviceReactionGeneration` and `_levelReactionVersion` checks in `PostServiceReaction` so panic and `EngineStopped` win over active audio, queued speech, and off-thread dispatcher posts.
- Added `AmbientBubbleField.AmbientMissed` (`CCP.Core/Services/AmbientBubbles.cs:678`) invoked only when `r == AmbientBubble.Result.Missed && b.Spec == null` so plain ambient misses raise `BubbleOverlay.Missed` while preserving `Step()`'s existing `int` return contract for `ChaosLiveBubbleTests` and avoiding false `BubbleMissed` reactions on Chaos Brittle or other `Spec != null` bubbles.
- Updated only the `avatar-tube-window` row in `docs/avalonia-parity.html`.

## Verifier Cycle Notes
- First review (`2ab24fc80`) caught a real WPF parity bug: hooking `BubbleOverlay.Missed` directly to `Field.Step()`'s return count caused non-ambient `Spec != null` bubbles (e.g. dodged Chaos Brittle mines) to trigger `BubbleMissed` on exit, contradicting WPF `BubbleService.cs:4452-4461, 1464-1471`.
- Fixed via `AmbientBubbleField.AmbientMissed`, added a Chaos Brittle regression assertion, amended to `06f021ab9`, and verified PASS.
