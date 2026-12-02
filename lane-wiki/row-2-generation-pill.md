# Row 2: s16-tube-generation-pill

## Outcome (2026-12-02)
- Branch: `agy/s16-tube-generation-pill` (fast-forward of `origin/avalonia-port/agy-s15-tube-dblclick-comment`, commit `045bd61837402829b304325444ebe6188c890069`).
- Status: done (verified PASS on first review).
- Diff size: 289 changed lines (281 added, 8 deleted across 9 files; under 300-line cap).
- Tests: `AvatarTubeGenerationPillTests` + `RainPlaybackTests` + `RainLookSyncHeadTests` passed 13/13 in Release.

## Key Implementation Notes
- Ported `BtnAvatarGeneration` V1/V2 pill in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml` and `AvatarTubeWindow.GenerationPill.cs` against `origin/main` (`AvatarTubeWindow.GenerationPill.cs:29-128`, `AvatarTubeWindow.xaml:832-853`).
- Ported `RefreshRainLook()` in `AvatarTubeWindow.RainPlayback.cs` and wired it from `RainLookSyncHead.Adopt` (`RainLook.cs:13-17`, `RainLookSync.cs:332`).
- Reused existing `RainV2Gate.On`, `AvatarGenerationRule`, `GentleVisuals`, and existing `tube_pill_v1_tip`/`tube_pill_v2_tip` keys in all 10 language files.
- Updated only the `avatar-tube-window` row in `docs/avalonia-parity.html`.
