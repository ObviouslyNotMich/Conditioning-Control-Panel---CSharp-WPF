# Scope, Overlap, and Split Plan (2026-12-05)

Inventory conducted on 2026-12-05 against `CC-Labs-it/Conditioning-Control-Panel` `sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`) and WPF `origin/main` (`19cf63a29d66d4f54285c4a4170502e4cf887481`).

## Exclusions Checked
- **PR #6308 (`avalonia-port/agy-s20d-titlebar-pills-loc`)**: `MainShellWindow.axaml` title bar pills (Takeover, Mic, Camera). Excluded by lane brief.
- **PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`)**: `MainShellWindow.axaml` (`BtnMinimize`, `BtnMaximize`, `BtnClose`, `BtnInbox`, `BtnRemember`, `BtnStartMenu`, `BtnPauseSession`, `BtnTitleBarBugReport`, `BtnMainHelp`), `MainShellWindow.Inbox.cs`, `MainShellWindow.Remember.cs`, `MainShellWindow.SessionRun.cs`, `WebcamCalibrationWindow.axaml:110` (`ToolTip.Tip="Calibration help"`), and icon a11y lines in `EmiBookWindow.axaml`, `EmiDeskWindow.axaml`, `ModCreatorWindow.axaml`, `SessionEditorWindow.axaml`. Excluded to prevent merge conflicts and duplication.
- **CB Areas**: `SessionEditorWindow.axaml.cs:260` (`brain_drain`), `ModCreatorWindow.axaml.cs:143` (`Brain Drain`), and all Super / Undertow / Readable Rows / Live Preview / presets door / pink comfort / PanelQuiet copy.
- **Intentional untranslated / placeholders / dev-only**: `EasterEggWindow.axaml` personal letter, `GoonTestWindow`, `MainShellWindow.Possession.cs` (`PossessionTree.Name`, explicitly untranslated in WPF `MainWindow.Possession.cs:603`), `SANDBOX` dev badge, stylized `MOD MANAGER` logo, `A/B/C/D` letters, single-char `X`/`x`, design placeholders overwritten on load.

## Split Plan (Each Branch Strictly Under 300 Changed Lines Including Tests)

### Part A: `agy/s21-loc-windows-a` (START: `origin/sync/73-linux`)
Existing 10/10 Loc keys only (zero JSON edits). Every key verified to exist in all 10 language JSONs under `CCP.Core/Localization/Languages/` and to differ between `en.json` and `de.json`:
1. `AchievementPopup.axaml:66` (`achievement_unlocked`)
2. `CornerGifWindow.axaml:57` (`btn_done`)
3. `FeatureIntroPopup.axaml:127,170` + `.axaml.cs:32` (`btn_close`, `btn_got_it`)
4. `FeatureSettingsPopup.axaml:65,67` + `.axaml.cs:535,545,648` (`btn_delete`, `btn_done`, `btn_add_2`, `btn_clear`, `btn_import`)
5. `FirstRunWizard.axaml:36` (`fr8_wizard_title`)
6. `LayeredAudioWindow.axaml:18,36,122` + `.axaml.cs:211,285` (`title_audio_layers`, `btn_done`, `setting_volume`, `audio_player_picker_filter`)
7. `ProgramsIntroPopup.axaml:26,150,228` (`programs_browse_header`, `btn_got_it`)
8. `SplashScreen.axaml:28` (`label_loading_2`)
9. `TutorialOverlay.axaml:219,290,297` + `.axaml.cs:293,753` (`login_welcome`, `btn_previous`, `btn_next`, `fr8_wizard_step_of`)
10. `WebcamCalibrationWindow.axaml:273,312,317` + `.axaml.cs:349` (`btn_close`, `toast_legacy_calibration_action`, `btn_done`, `btn_yes`; skip L110 PR #6263)
11. `WebcamGazeTrackerWindow.axaml:75` (`btn_close`)
12. `WebcamQuickRecalWindow.axaml:71` (`btn_close`)
13. `IntakeHostWindow.cs:41,69,157` + `MainShellWindow.Browser.cs:79` (`tab_gradedintake`)
14. `MainShellWindow.OfflineMode.cs:80` (`lb_tooltip_offline`, `modpicker_status_done`, plus `LanguageChanged` refresh)
15. `MainShellWindow.QuestStamps.cs:639` (`leash_step_done`, `shop_sheet_to_go`)
16. `MainShellWindow.RemoteControl.cs:321` (`label_paused`)
17. `MainShellWindow.Roadmap.cs:69` (`label_badge_earned`)
18. `MainShellWindow.BlinkStop.cs:107` (`btn_yes`, `btn_no`)
19. Tests in `Tests/CCP.Avalonia.Tests/WindowsLocTests.cs` (TDD: fails on English strings, passes when switched to `de`).

### Part B: `agy/s21-loc-windows-b` (Stacked on `agy/s21-loc-windows-a`)
Remaining existing keys in `ModCreatorWindow` plus 13-14 high-visibility new keys added cleanly across all 10 JSON files under `CCP.Core/Localization/Languages/` (exact WPF wording, dry, short, no em/en dashes, no exclamation marks):
1. `ModCreatorWindow.axaml.cs` (L401 `mod_art_title`/`mod_emote_title`; L757,993,1138,1164,1173,1626), `ModCreatorWindow.Pools.cs` (L74,88), `ModCreatorWindow.Personalities.cs` (L41,43,47,115).
2. New 10-language keys:
   - `SplashScreen` (4): `splash_starting_up`, `splash_please_wait`, `splash_still_loading`, `splash_almost_there`
   - `TutorialOverlay` (4): `tutorial_visit_support`, `tutorial_skip`, `tutorial_skip_step`, `btn_finish`
   - `AnnouncementPopup` (2): `title_announcement`, `btn_download_mod`
   - `PinkRushPopup` (1): `pink_rush_remaining`
   - `SettingsPaletteWindow` (1): `title_command_palette`
   - `DescentFuseWindow` (1): `title_the_descent`
   - `HelpVideoWindow` (1): `title_help`
3. Extended `Tests/CCP.Avalonia.Tests/WindowsLocTests.cs` asserting `de` localization for all Part B controls and 10/10 JSON key parity.

### Remaining Backlog (Beyond `-a` and `-b` 300-Line Budget)
- `LayeredAudioWindow` body/picker (9 keys), `CornerGifWindow` (12 keys), `LockCardWindow` voice mode (9 keys), `BubbleCountResultWindow` (4 keys), `ProgramsIntroPopup` body (6 keys), `FeatureSettingsPopup` (13 keys), `SessionEditorWindow` tooltips (16 keys), `Webcam*` suite (~64 keys), `Quiz*` suite (~26 keys), `MainShellWindow` voice/takeover/dialogs (~55 keys), `FeatureIntroPopup` prose (~114 keys), `ModCreatorWindow` remaining authoring UI (~180+ keys).
