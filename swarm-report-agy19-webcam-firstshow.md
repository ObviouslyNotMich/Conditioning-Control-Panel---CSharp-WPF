# Swarm Report: agy19-webcam-firstshow

- Date: 2026-12-08
- Base commit (`agy/base` / `origin/lp/candidate-1207`): `fc80458e67b2f28c710025826533ce9a6848c490`
- WPF reference (`origin/main`): `e3a52b6931494a349cca36b875efedb5f8283f2b`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| N19 (`shell-webcam`) | `agy/1208-webcam-probe` | `776b2f4f9d0487ebe4c21b299a5f8d13c4564253` | done | `CCP.Avalonia/Platform/WebcamTracker.cs`, `CCP.Avalonia/Platform/WindowsCameras.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/WebcamProbeFallbackTests.cs`, `Tests/CCP.Avalonia.Tests/WindowsCaptureTests.cs` (283 changed lines) | `WebcamProbeFallbackTests` (7/0), `WindowsCaptureTests` (15/0), `WebcamTrackerTests` (20/0), `WindowsCameraTests` (9/0), `DareMeterHeadTests` (5/0), `WebcamDevicePickerTests` (2/0); 58 passed, 0 failed | Ported Linux V4L2 3s warm-up probe and MJPG fallback, WinRT DeviceInformation fallback (picker + quest probe), and racing Start/Stop safety fixes; verified PASS on first review. |
| N41 (`feat-first-show`) | `agy/1208-first-show-x11` | `535b9c61495f4e7e5a22025c73c7ed41e32eebbd` | done | `CCP.Avalonia/Platform/FirstShowCapture.cs`, `CCP.Avalonia/Views/Windows/WelcomeShow/FirstShowEffects.cs`, `Tests/CCP.Avalonia.Tests/FirstShowX11CaptureTests.cs` (297 changed lines) | `FirstShowX11CaptureTests` (5/0), `FirstShowStageTests` (50/0), `WindowsCaptureTests` (15/0); 70 passed, 0 failed | Ported X11 desktop capture backdrop blur reusing `X11ScreenCapture.Read` (single root grab per beat, animated melt in beat 2), Wayland keeps milky veil, close/panic disposes bitmap, Linux OS guard added after initial verifier catch. |

## Safety Red-Before-Fix Evidence

- **N19 (`agy/1208-webcam-probe`)**: Before the production fix, 6/6 tests in `WebcamProbeFallbackTests` failed under Release (`LinuxV4l2_FlatFirstFrames_RejectsDefaultAndFallsBackToMjpg` only tried `[V4L]` instead of `[V4L, V4L]`, `LinuxV4l2_StopDuringWarmup_ReleasesDeviceAndSkipsMjpgRetry` failed with `Expected False, Actual True` because Linux skipped warm-up and started on the flat feed, and `StopWinsOverQueuedOrRacingStartAndReleasesDeviceCleanly` failed with `Expected False, Actual True` because sync `Start()` read `_gen` after `StartHopForTest`). The WinRT fallback test failed to compile before `WindowsCameras.EnumerateWinRtStrict` existed.
- **N41 (`agy/1208-first-show-x11`)**: Before the production fix, 5/5 tests in `FirstShowX11CaptureTests` failed under Release, including `CloseAndPanicDisposeCapturedBlurredBitmapCleanly(viaPanicStop: False)` and `(viaPanicStop: True)` timing out on `fx.HasDrainFrame`, `WaylandKeepsMilkyVeilAndNeverCallsX11Capture` failing `IsWaylandSession`, and `X11CaptureBlursDesktopBackdropIntoFirstShow` failing `IsX11Session`.

## Skipped Rows

None. Both assigned rows (N19 and N41) were unclaimed on `fork`, implemented, verified PASS, and pushed.

## Tests Already Failing on `agy/base`

None observed across the filtered Release test suites executed (`WebcamTrackerTests`, `WindowsCameraTests`, `WindowsCaptureTests`, `DareMeterHeadTests`, `WebcamDevicePickerTests`, `FirstShowStageTests`).

## Lane Wiki and Retrospective

Included in `lane-wiki/`:
- `lane-wiki/index.md`
- `lane-wiki/lane-setup.md`
- `lane-wiki/dotnet-lock.md`
- `lane-wiki/n19-webcam-probe.md`
- `lane-wiki/n41-first-show-x11.md`
- `lane-wiki/retro.md` (retrospective on Worker N41's first-pass verification failure and cross-worker build-lock/log-truncation friction)
