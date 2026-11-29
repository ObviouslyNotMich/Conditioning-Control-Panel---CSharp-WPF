# Row: `shell-webcam`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-shell-webcam` at commit `a140beb08d7a3fe6603f83c816cfee5e8f119e43`
- Status: `stub` (verified PASS by independent verifier)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Closed previously claimed gaps: Core pipeline/models/gaze/gestures/calibration math, webcam windows (sibling rows), Windows DirectShow+MF fallback (`WindowsCameras.cs:55,74,105,162`) & strict quest probe (`App.axaml.cs:454`), Windows capture ladder/warm-up/frozen-feed/retry/timeout (`WebcamTracker.cs:94-177,211,315,395-430,508-525`), desktop debug cursor + gold lock tint (`GazeDebugCursor.cs:16,61,86`), sensitivity claim (WPF has no UI slider either), tongue bark consumer (`BarkHead.cs:57-69`), and font bootstrap blocker.
- Genuine open gaps retained:
  1. Shutdown latch & post-dispose start guard - OPEN PR `#5804` (`sync/73-linux`).
  2. Off-UI-thread coalesced device scan - OPEN PR `#5904` (`avalonia-port/main-20261128-compat`).
  3. Manual camera stop hold (`CameraHeldOff`) - OPEN PR `#5646` (`sync/73-linux`).
  4. Permanent ONNX ETW init failure latch - unblocked, no open PR (`WebcamTracker.cs:379-391` vs WPF `WebcamTrackingService.cs:305,824-831,1537-1545`).
  5. Physical camera / Windows desktop runtime verification.
- Closed/merged PRs removed from open-gap text: `#3333`, `#3517`, `#4038`, `#5233`, `#5234`.

## Candidate Free Code Gap (< ~200 lines, not coded)
- Permanent ONNX ETW init failure latch in `CCP.Avalonia/Platform/WebcamTracker.cs:379-391` (~15-25 lines + unit test).

## Verifier Note
- Non-blocking wording nit noted by verifier: `WebcamCalibrationFit` is delegated by WPF `WebcamCalibrationWindow.xaml.cs:49,265,373` rather than `WebcamTrackingService.cs`.
