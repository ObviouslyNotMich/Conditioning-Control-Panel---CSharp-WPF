# Row 1: s14-tube-zorder-stand-down

Date: 2026-12-01

## Outcome
- On 2026-12-01, `agy/s14-tube-zorder-stand-down` was pushed to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@567656df4439fe307126ed4e1d8ee00211640566` (branched from `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- Initial commit `aea52ed3d1` failed verification on test coverage (`EmergencyExitWindow` and hidden-to-visible tube stand-down were untested).
- Rework commit `567656df44` passed verification (0 must-fix, 0 should-fix, 276 changed lines).
- Tests: `GameActivityTests` 5/6 failed before initial fix, 1/7 failed before removing redundant visibility handler, 7/7 passed after fix (and 72/72 combined regression tests passed).

## Technical Decisions
- As of `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@567656df44`, `GameActivity.AnyHostActive` and `HostActiveChanged` track all open hosts (games plus non-game hosts `fyp`, `loom`, and `EmergencyExitWindow`), while `AnyGameActive` and `GameActiveChanged` remain game-only (WPF `CC-Labs-it/Conditioning-Control-Panel@3e548931e9` `ChaosWebViewHost.cs:1787-1820`).
- `AvatarTubeWindow.SinkToMainZOrder()` uses `Win32Overlay.RestackAbove(tube, parent)` on Windows (because the Avalonia tube is not natively `GWL_HWNDPARENT`-owned on Win32), clears stray managed `Topmost`, skips hidden or detached tubes, and re-runs on `Opened -> ApplyStacking()`.
- `NativeWindowOwner.SlotAboveOwner` sinks any live attached tube synchronously on the single Avalonia UI thread, slots the host above an attached visible tube via `Win32Overlay.RestackAbove(hwnd, tubeHandle)` (falling back to `SetWindowPos(hwnd, parent, 0x213)` when hidden/detached), and re-asserts `HWND_TOPMOST` when `topmost` is true.
- Adding the hidden-to-visible tube test (`tube.Hide(); tube.SinkToMainZOrder(); tube.Show();`) caught a real double-sink: in Avalonia, `Window.Show()` after `Hide()` raises both `IsVisibleProperty` change and `Opened` (`ApplyStacking()`). Removing the redundant `PropertyChanged += OnVisibilityChangedForStacking` handler fixed the double-sink and saved 7 lines.
