# Row 4: s14-fyp-ghost-offscreen

- On 2026-12-01, implemented and verified `agy/s14-fyp-ghost-offscreen` at `d0f32490b6f5dac3843c72dddbda5ed697d94d4b` based on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Diff: 4 files, 282 changed lines (258 insertions, 24 deletions).
- Scope implemented:
  - Kept X11-only borderless/topmost/home-screen-fill styling behind `if (FypGhostMirror == null)` in `GameWindow.FypGhost.cs`.
  - On Windows mirror path, normalized maximized window if needed, preserved `WindowDecorations` and `Topmost`, and parked off-screen atomically in physical pixels via `Win32GhostMirror.ComputeParkRect` + `ParkWindow` (`SetWindowPos` with `SWP_NOZORDER | SWP_NOACTIVATE`), matching `origin/main` `FypHostService.cs:776-824`. Restored physical bounds via `MoveWindow` on `ExitFypGhost` (`FypHostService.cs:957-970`) and re-parked full rect in `HealFypGhostSource` (`FypHostService.cs:1060-1065`).
  - Extended `Win32GhostMirror.Tick` (5 s watchdog) to check colour key, query `DwmGetWindowAttribute(DWMWA_CLOAKED)`, `GetWindowRect`, `IsWindowVisible`, and `IsIconic`, and log `"FypGhost diag: visible={Vis} iconic={Icon} cloaked={Cloak} rect=({X},{Y} {W}x{H})"` inside `try/catch` before topmost re-assert (`FypHostService.cs:1083-1115`). Added `_closing` guard to `ReassertFypGhost`.
- Tests: 2 new tests in `FypPanicLadderTests.cs` fail-proven before fix; 25/25 passed (`FypPanicLadderTests`).
- Minor non-blocking verifier note: `Win32GhostMirror.CreateForTests` uses synthetic `_hwnd = 0x100`; Win32 `DestroyWindow` rejects it safely, though a synthetic flag could avoid calling `DestroyWindow` on Windows CI.
