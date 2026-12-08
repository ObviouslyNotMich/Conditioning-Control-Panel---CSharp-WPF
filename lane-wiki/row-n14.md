# Row N14: RoomWarpEffect SizeToContent Restore (2026-12-08)

- Branch: `agy/1208-room-warp-restore` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, `origin/lp/candidate-1207`)
- Final commit: `0e3d4b8292f0bca4432e92a8ecc39bdf64410536`
- Worker: `worker-n14`
- Verifier: `verifier` (first review #17 requested changes; re-review #21 passed)

## Decisions and Key Lessons
On 2026-12-08, `worker-n14` ported `SizeToContent` content-sized restore in `CCP.Avalonia/Possession/Effects/RoomWarpEffect.cs` matching WPF `ConditioningControlPanel/Services/Possession/Effects/RoomWarpEffect.cs:61,310-321,326-365`:
- Avalonia `Window.Show()` writes `BindingPriority.LocalValue` to `WidthProperty`/`HeightProperty` via `HandleResized` even on `SizeToContent` windows, so `_sizeToContent0` itself determines which axes are content-sized.
- Single-axis `SizeToContent.Width`/`Height` fights `OnEscape` shrinking unless `SizeToContent` is temporarily set to `Manual` while squeezed and restored in `Finish()`.
- Writing manual-axis pixel `Width`/`Height` before calling `ClearValue` on content-sized axes prevents Avalonia `HandleResized` from re-pinning the cleared axis.
- During verification (#17), `verifier` caught an Avalonia-vs-WPF asymmetry in `09b58e461f`: because WPF never mutates `SizeToContent`, skipping restore when `WindowState != WindowState.Normal` (WPF `:332`) leaves `SizeToContent` intact, whereas Avalonia would leave `SizeToContent` stuck at `Manual`. In `0e3d4b8292`, `Finish()` keeps manual pixel `Width`/`Height` and `Position` writes gated on `window.WindowState == WindowState.Normal` while unconditionally clearing pinned content-sized axes and restoring `window.SizeToContent = _sizeToContent0` when `_sizeToContent0 != SizeToContent.Manual`.

## Verification
- Command: `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~PossessionRoomWarpTests"`
- Result: 26 passed, 0 failed, 0 skipped (including squeeze/undo across `Manual`, `Width`, `Height`, `WidthAndHeight`, panic/reuse safety path, and `Maximized`/`Minimized` `WindowState` regression).
- Diff: `CCP.Avalonia/Possession/Effects/RoomWarpEffect.cs` (+28/-3), `Tests/CCP.Avalonia.Tests/PossessionRoomWarpTests.cs` (+210), total 241 changed lines.
