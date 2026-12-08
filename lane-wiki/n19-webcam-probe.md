# Row N19: shell-webcam (`agy/1208-webcam-probe`)

## Status (2026-12-08)
- Status: **done**, verified PASS on first try, pushed to `fork` as `refs/heads/agy/1208-webcam-probe` at `776b2f4f9d0487ebe4c21b299a5f8d13c4564253`.
- Base: `origin/lp/candidate-1207` (`fc80458e67b2f28c710025826533ce9a6848c490`).
- Diff: 5 files changed, 273 insertions(+), 10 deletions(-) (283 changed lines total, under 300).
- Scope implemented:
  - `CCP.Avalonia/Platform/WebcamTracker.cs`: Linux V4L2 MJPG fallback after default format, `BufferSize = 1` and 3 s spatial/temporal warm-up probe on Linux, generation capture before `StartHopForTest` in synchronous `Start()`, and a `published` flag guard so a racing `Stop()` is not overwritten with `Error`.
  - `CCP.Avalonia/Platform/WindowsCameras.cs`: WinRT `DeviceInformation.FindAllAsync(DeviceClass.VideoCapture)` fallback (`EnumerateWinRtStrict` with 5 s timeout, sequential indexing, localized unnamed-device fallback, testable seam) chained DirectShow -> WinRT -> Media Foundation.
  - `CCP.Avalonia/App.axaml.cs`: wired `CoreQuests.CameraProbe` to `WindowsCameras.EnumerateWinRtStrict`.
  - `Tests/CCP.Avalonia.Tests/WebcamProbeFallbackTests.cs` and `Tests/CCP.Avalonia.Tests/WindowsCaptureTests.cs`.
- Verifier N19 confirmed PASS on 2026-12-08: 58/58 filtered Release tests passed (`WebcamProbeFallbackTests`: 7/7, `WindowsCaptureTests`: 15/15, `WebcamTrackerTests`: 20/20, `WindowsCameraTests`: 9/9, `DareMeterHeadTests`: 5/5, `WebcamDevicePickerTests`: 2/2), `core-guards.sh` passed, Windows CI portability clean, 0 compiler/analyzer warnings including `CA1416`.

## Operational Friction (2026-12-08)
- Worker N19 took ~64 minutes wall-clock largely because earlier `flock /tmp/dotnet.lock` runs without `-o` let `VBCSCompiler` hold the lock fd for 10 minutes between builds; Verifier N19 also had to run `dotnet build-server shutdown` to release an orphaned `VBCSCompiler` lock before its test run succeeded in 17 s. Recorded in [dotnet-lock.md](dotnet-lock.md).
