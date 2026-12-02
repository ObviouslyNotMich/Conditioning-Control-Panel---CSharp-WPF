# Row 3: s16-tube-legacy-gif

## Outcome (2026-12-02)
- Branch: `agy/s16-tube-legacy-gif` (fast-forward of `origin/avalonia-port/agy-s15-tube-rapid-click-collapse`, commit `f89cd326ce11b51bc4487709a360faf043cb1827`).
- Status: done (verified PASS on first review).
- Diff size: 279 changed lines (271 added, 8 deleted across 8 files; under 300-line cap).
- Tests: `AvatarTubeLegacyGifTests` (3) + `TubeAvatarClickTests` (15) + `RainPlaybackTests` (3) passed 21/21 in Release.

## Key Implementation Notes
- Ported legacy mod animated GIF avatar (`animated{set}_1.gif`) in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.LegacyGif.cs` and extended `RainClipPlayer` with optional `Loop` property, matching `origin/main` (`AvatarTubeWindow.Avatar.cs:274-386,444-455,673-684`, `AvatarTubeWindow.ChatInput.cs:51-57`).
- Wired 4-click refresh in `AvatarTubeWindow.AvatarClick.cs` right above `#6047`'s rapid-click collapse counter without disturbing `#6047`.
- Pauses animation when tube is hidden/minimized or attached parent hides/minimizes, and keeps animating when detached (#744).
- Portrait and Rain emotes take precedence; missing or corrupt GIFs fall back to static poses; `StopLegacyGif` and `ReleaseLegacyGif` use a generation counter so close/switch cancels in-flight async loads cleanly.
- Updated only the `avatar-tube-window` row in `docs/avalonia-parity.html`.
