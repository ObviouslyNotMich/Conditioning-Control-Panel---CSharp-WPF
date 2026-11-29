# Row: `shell-lab-tab`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-shell-lab-tab` at commit `1843069929e13e810149991984bef9621c2b94b7` (amended after verifier caught 3 citation range/bounds defects on initial commit `8bfd6e588f`)
- Status: `stub` (verified PASS on re-verification; all 78 `file:line` citations within bounds)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Closed previously claimed gaps:
  - Gaze-lock attractor & debug cursor lock tint (`GazeFocus.cs:261-275`, `WebcamTracker.cs:259-260,660`, `GazeLock.cs:40`, `GazeDebugCursor.cs:16-161`). Focus Gaze cursor requester is NOT a gap vs WPF (`GazeFocusService.cs:259-261` runs silently in WPF too).
  - Auto drift correction math, head-reposition fast adaptation, and hook lifecycle on Windows/X11 (`GazeDriftCorrection.cs:11-143`, `Platform/GazeDriftCorrection.cs:13-88`, `App.axaml.cs:1477,2193`).
  - Two-stage zoom refine (`GazeFocus.cs:278-324,390-469`, `GazeRefineOverlay.cs:15-165`, `PanicSurfaces.cs:198`).
  - Global Quick Recal shortcut across Windows/X11/Wayland GlobalShortcuts portal (`MainShellWindow.QuickRecal.cs`, `PortalQuickRecalHotkey.cs`).
  - MAR mouth + Core HSV tongue detector + Companion webcam barks (`BarkHead.cs:60-69`).
- Genuine open gaps retained:
  1. Manual camera stop hold (`CameraHeldOff` / `HoldCameraOff`) - OPEN PR `#5646` (`sync/73-linux`).
  2. Off-UI-thread camera enumeration & post-shutdown start guard - OPEN PRs `#5904` (`avalonia-port/main-20261128-compat`) and `#5804` (`sync/73-linux`).
  3. Immediate `GazeFocus.Stop()` on `WebcamActivePill_Click` (`MainShellWindow.SafetyPills.cs:48-54` vs WPF `MainWindow.LabTab.cs:474`) - unblocked, no open PR.
  4. Six-blink stop `SparkleFlightDirector.Stop()` and `InteractionQueue.ForceReset()` (`MainShellWindow.BlinkStop.cs:121-134` vs WPF `MainWindow.LabTab.cs:230,287`) - blocked on missing Avalonia hosts.
  5. Platform limits (Wayland click hooks for auto drift, `GazeRefineOverlay` X11 requirement, Linux single V4L2 attempt) and unverified real hardware/desktop checks.
- Closed/merged PRs removed from open-gap text: `#3711`, `#3915`, `#3517`, `#4038`, `#4292`, `#4625`, `#3624`, `#4780`, `#5321`, `#5468`.

## Candidate Free Code Gap (< ~200 lines, not coded)
- Immediate `GazeFocus.Instance.Stop()` in `CCP.Avalonia/Views/Windows/MainShellWindow.SafetyPills.cs:48-54` (~5 lines + unit test in `BlinkStopTests.cs`; WPF `MainWindow.LabTab.cs:474`).

## Verifier Friction Caught (worth tracking for retro)
- Initial commit `8bfd6e588f` failed verification on 3 `file:line` citation defects: out-of-bounds line `:33-542` on 541-line `GazeDebugCursorService.cs`, two mid-method truncated WPF ranges (`MainWindow.xaml.cs:1286-1459` -> `:1286-1510`, `WebcamTrackingService.cs:1308-1450` -> `:1308-1486`), and uncited Play card dimming (`PlayTabView.axaml.cs:96`). Fixed cleanly in `1843069929`.
