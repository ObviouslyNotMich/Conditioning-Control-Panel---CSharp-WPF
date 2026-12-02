# Row 1: s14-session-resume-fix

Date: 2026-12-01
Status: done (verified PASS, pushed)

## Metadata
- Branch: `agy/s14-session-resume-fix`
- START ref: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit SHA: `8f41bb696e8e2a977d065e511870ee3ae530acbd`
- Diff stat vs START: 2 files changed, 174 insertions(+), 14 deletions(-) (188 lines)

## What Changed
- `CCP.Core/Services/Session/SessionRunner.cs`: Added deferred holdback cases for `"mandatory videos"` (`CoreEngine.Video?.Stop()`) and `"bubble count"` (`CoreEngine.BubbleCount?.Stop()`), replaced unconditional Mind Wipe stop-only tail with stop global/plain Mind Wipe followed by `CoreMindWipe.StartSession(ss.MindWipeBaseMultiplier, ss.MindWipeVolume / 100.0)` when enabled and not pending, and checked `StillActive()` (`CoreEngine.IsRunning && IsRunning && !IsPaused && ReferenceEquals(CurrentSession, session)`) so a panic or stop during Resume wins over lock-card and Mind Wipe restarts.
- `Tests/CCP.Core.Tests/SessionRunnerTests.cs`: Added 3 headless tests covering Mind Wipe restart/hold, deferred video and bubble-count holdback, and panic during Resume winning over queued lock-card and Mind Wipe restarts.

## WPF Spec Citations (origin/main)
- `ConditioningControlPanel/Services/Session/SessionEngine.cs:651-682` (`ReassertScheduleAfterEngineStart`)
- `ConditioningControlPanel/Services/Session/SessionEngine.cs:589-617` (`ResumeSession`)
- `ConditioningControlPanel/MainWindow/MainWindow.StartStop.cs:125-146` (`StartEngineFromUser`)
- `ConditioningControlPanel/Services/LockCard/MindWipeService.cs:297-335` (`StartSession`, `Stop`)

## Tests
- Pre-fix red: 3 failed, 46 passed (`ResumeAfterEngineStart_RestartsActiveSessionMindWipe_AndHoldsPendingMindWipe`, `ResumeAfterEngineStart_HoldsBackDeferredVideosAndBubbleCountUntilTheirMinute`, `ResumeAfterEngineStart_PanicDuringResumeWinsOverLockCardAndMindWipeRestart` where `LockCardScheduler.Instance.IsRunning` stayed true after panic).
- Post-fix green (worker and verifier): `SessionRunnerTests` 49 passed, 0 failed, 0 skipped; verifier also passed `SessionRunWireTests.UserStartAfterPanicResumesTheSameSession` (2/2).
