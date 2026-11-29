# Row 6: `agy/add-5878` (`theme-main-window`, PR #5878)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s12-theme-main-window-1` (`bb99de5bd`)
- **Final commit**: `acebe6d408b28a0b76d7f246a3edf4de7fa3d16e` (`port(theme): add Blink trainer thumb glow and combo popup slide`)
- **Diff vs merge-base `8e67dba1da`**: `5 files changed, 250 insertions(+), 16 deletions(-)` (266 changed lines)
- **Fork reference**: `fork/agy/theme-main-window` (`ee256639e`)

## Key Decisions
- **`CollapsibleCard` glow overlap**: Kept PR #5878's `CardGlow` outer border + clipped inner card and `CollapsibleCardGlowFollowsAccentOutsideClippedCard` untouched (WPF `MainWindow.xaml:1433-1448` did not prove the fork's refactor superior).
- **Extras carried over (both)**:
  1. `BlinkTrainerGradientSlider` unclipped thumb glow (`ClipToBounds="False"` on Slider/Grid/Track/Thumb/Border#ThumbBody, 16x16 circular thumb with `InputFx.GlowColor="{DynamicResource PinkColor}"`, `GlowBlur="8"`, `GlowOpacity="0.8"` via BoxShadow, zero new XAML `Effect` per P82).
  2. `InputPopupFx.Motion.Slide` 150 ms `-12px -> 0` slide targeting the `Visual` child (`popup.Child`, never a `Transform`) attached to `InputComboBoxTheme`'s `PART_Popup` (inherited by `DarkComboBoxStyle`); skips at `MotionLevel.Off`, closes immediately with no reverse slide, and closes immediately on panic via existing `PanicSurfaces` `"input-popups"` both mid-slide and at `MotionLevel.Off`.

## Verification
- **Pre-fix RED**: `BlinkTrainerSliderThumbDrawsPinkGlowAndFollowsAccent` failed (`Expected: False, Actual: True` on `ClipToBounds`); `ComboPopupClosesImmediatelyOnPanic` failed for both `compact: False` and `compact: True` (`Assert.False(popup.IsOpen)` got `True` after `"input-popups"` panic stop); `ComboPopupSlidesOnOpenAndSkipsAtMotionOff` failed (`Assert.Single()` empty).
- **Post-fix GREEN**: Worker and verifier independently confirmed 32/32 passing (`MainWindowThemeParityTests` 23/23 + `InputPopupFadeTests` 4/4 + `InputComboChromeTests` 4/4 + `AmbientBeatLoopsTests.NoNewEffectInXaml` 1/1) and PASS.
