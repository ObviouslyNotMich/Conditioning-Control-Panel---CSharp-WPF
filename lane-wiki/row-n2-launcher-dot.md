# Row N2: Launcher Running-Dot Breath

- Date: 2026-12-08
- Branch: `agy/1208-launcher-dot` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`)
- Commit: `71c6d1c39c9ef41ed17b130c7738ce6947ea3f4d`
- Status: done, verified by `verifier` (board #10), pushed to `fork` (`refs/heads/agy/1208-launcher-dot`).

## Changes (as of `71c6d1c39c`)
- `CCP.Avalonia/Views/Windows/LauncherWindow.BadgeMotion.cs` (+42 / -8): reused shared parked frame clock seam (`StepBadgeMotion` / `ParkBadgeMotion`) for running-dot breath (0.55..1.0 over 2.6 s half-cycle sine in-out), park settle (`running ? 1.0 : 0.35`), close guard (`_dotClosed`), and panic latch (`_dotPanicked`) via `StopRunningDotForPanic()`.
- `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs` (+13 / -3): wired `SyncRunningDot()` on `FxOnShown`, unminimize, `OnFxActivated`, and `MotionGateChanged` (unhooked on `Closed`), cleared stale not-ported comment at `:7`.
- `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs` (+1): called `SyncRunningDot()` from `RefreshStatus`.
- `CCP.Avalonia/Views/Windows/PanicSurfaces.cs` (+1): registered `launcher-running-dot` (`After: ["engine"]`) calling `LauncherWindow.StopRunningDotForPanic()`.
- `Tests/CCP.Avalonia.Tests/LauncherFxTests.cs` (+151): 4 headless tests covering breath gating, park on deactivate/hide, close stop, and panic stop winning over queued start.

## WPF Spec Citations (checked on `origin/main`)
- `ConditioningControlPanel/Windows/Launcher/LauncherWindow.xaml:542`
- `ConditioningControlPanel/Windows/Launcher/LauncherWindow.xaml.cs:450-467, 469-492`
- `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Fx.cs:51, 84-120, 187-237`
- `ConditioningControlPanel/Services/MotionFx.cs:75-77, 312-338`

## Verification
- Worker red-before-fix (board #8): 3 failed, 1 passed (`RunningDot_BreathesOnlyWhileRunningWithFullMotion_AndStaysStillOtherwise`, `RunningDot_ParksOnDeactivateAndHide_AndStopsOnClose`, `RunningDot_StopsImmediatelyOnPanic_AndQueuedStartCannotResumeIt`).
- Verifier green run (board #10): 18 passed, 0 failed, 0 skipped (`LauncherFxTests.RunningDot` + `PanicSurfacesTests`).
- Diff size: 219 changed lines (under 300 limit); no forbidden files touched.
