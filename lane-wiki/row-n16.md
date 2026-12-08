# Row N16: X11 Alt+Tab Gamer Girl Detection (2026-12-08)

- Branch: `agy/1208-x11-alttab` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, `origin/lp/candidate-1207`)
- Final commit: `052d139763690f5b769a3587c18706fe5c87604f`
- Worker: `worker-n16`
- Verifier: `verifier` (first review #7 requested changes; re-review #11 passed)

## Decision and Key Lesson
On 2026-12-08, `worker-n16` initially tracked `leftAltDown`/`rightAltDown` booleans from `XI_RawKeyPress`/`XI_RawKeyRelease` with an `XQueryKeymap` fallback (`fba375941c`). During verification (#7), `verifier` caught a stuck-Alt false positive on XWayland: if focus leaves to a native Wayland window while Alt is held, `XI_RawKeyRelease` is dropped and a later plain `Tab` during Gamer Girl would falsely call `TrackAltTab()`.

In `052d139763`, `worker-n16` removed the boolean tracking completely and queried `XQueryKeymap` directly on `Tab` press after gating on `CoreEngine.IsRunning && !MainShellWindow.LockdownActive`, matching WPF `ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:934-948` (`Keyboard.IsKeyDown`) and `Win32Input.cs:46-48` (`GetAsyncKeyState`). This reduced the diff from 231 to 221 lines while eliminating both the stuck-Alt defect and idle/Lockdown X11 round-trips.

## Verification
- Command: `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~X11AltTabTests|FullyQualifiedName~X11PauseKeyTests"`
- Result: 6 passed, 0 failed, 0 skipped (4 in `X11AltTabTests`, 2 in `X11PauseKeyTests`).
- Diff: `CCP.Avalonia/Platform/X11PanicKey.cs` (+35/-3), `Tests/CCP.Avalonia.Tests/X11AltTabTests.cs` (+183), total 221 changed lines.
