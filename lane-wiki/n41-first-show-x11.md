# Row N41: feat-first-show (`agy/1208-first-show-x11`)

## Status (2026-12-08)
- Status: **done**, verified PASS, pushed to `fork` as `refs/heads/agy/1208-first-show-x11` at `535b9c61495f4e7e5a22025c73c7ed41e32eebbd`.
- Base: `origin/lp/candidate-1207` (`fc80458e67b2f28c710025826533ce9a6848c490`).
- Diff: 3 files changed, 288 insertions(+), 9 deletions(-) (297 changed lines total, under 300).
- Initial worker commit `f6cf776d3d2d6fb0638371c0634e96f061e36036` implemented Linux X11 desktop capture blur in `CCP.Avalonia/Platform/FirstShowCapture.cs` reusing `X11ScreenCapture.Read`, preserved the 70/255 milky veil on Wayland without calling X11 capture, and added 5 headless tests in `Tests/CCP.Avalonia.Tests/FirstShowX11CaptureTests.cs` (70/70 filtered tests passed on Linux, 298 changed lines).
- Verifier caught a must-fix Windows CI issue on 2026-12-08: `.github/workflows/build.yml:534-568` runs all `CCP.Avalonia.Tests` shards on `windows-latest`, and `FirstShowX11CaptureTests.WithSession` lacked an `OperatingSystem.IsLinux()` skip guard. Verifier also noted unused `_readX11` / `read` parameters in `FirstShowCapture.cs`.
- Follow-up commit `535b9c61495f4e7e5a22025c73c7ed41e32eebbd` added the `OperatingSystem.IsLinux()` skip guard in `WithSession` and removed the unused parameters.
- Verifier re-verified `535b9c61495f4e7e5a22025c73c7ed41e32eebbd`: PASS, 70/70 filtered Release tests passed (`FirstShowX11CaptureTests`: 5/5, `FirstShowStageTests`: 50/50, `WindowsCaptureTests`: 15/15).

## Durable Lesson (2026-12-08)
- As of `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, `CCP.Avalonia.Tests` runs in CI on both Linux and Windows (`avalonia-windows` shards in `.github/workflows/build.yml:534-568`). Any headless test that exercises `OperatingSystem.IsLinux()` session/platform paths must guard with `OperatingSystem.IsLinux()` skip (matching `LinuxScreenOcrTests.cs` and `WebKitEnvStartupTests.cs`) or test platform-independent helpers directly.
