# Swarm Report: agy16-loc-controls

Base commit: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`, local `agy/base`)
WPF reference: `5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a` (`origin/main`)
Date: 2026-12-02

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass / Fail) | Notes |
|---|---|---|---|---:|---|---|
| s21-loc-controls-a | `agy/s21-loc-controls-a` | `b638851e84d5b920ee5d36bb5adcaa4cebb4eb23` | done | 14 (269+, 28-, 297 total) | `ControlsLocTests`: 8 pass / 0 fail; `FeatureCardFxTests`: 12 pass / 0 fail | Localized 8 `Views/Features` controls with existing WPF-matched keys and live `LanguageChanged` refresh; 8/8 failed red on English before edits. |
| s21-loc-controls-b | `agy/s21-loc-controls-b` | `a58152fba12378f904c76602cb16ce6c1e53141e` | partial | 29 (259+, 36-, 295 total vs `-a`) | `ControlsLocTests`: 11 pass / 0 fail; 8 related suites (`WebHostProbeTests`, `WorkshopCellsTests`, `InboxFlyoutTests`, `IconGuardTests`, `DevicesQuickRecalHintTests`, `WorkshopPhrasePresetTests`, `WorkshopAwarenessCellSaveTests`, `SeasonRecapPortTests`): 63 pass / 0 fail | Stacked on `-a`; localized existing-key `Views/Controls` surfaces plus 8 high-visibility new keys across all 10 language JSON files; lower-priority new-key follow-up listed below. |

## Skipped / Excluded Items and Remaining Partial Follow-Up

### Excluded by Scope or Open PRs
- Bubble Pop and Subliminal Solid mode labels (`BubblePopFeatureControl.axaml:142,147`, `SubliminalFeatureControl.axaml:145,150`): skipped, covered by Codex rows.
- Spiral library header tooltip and Open folder button (`SpiralFeatureControl.axaml:170,184`): skipped, already localized in open PR `#6085` (`avalonia-port/agy-s14-spiral-loc-library`).
- Video floating mini-game note lines (`VideoFeatureControl.axaml:232-320`, `.cs:234`): untouched to avoid conflicting with open PR `#6061` (`avalonia-port/agy-s15-video-minigame-float-note`).
- CB areas (Super, Brain Drain / Undertow, Readable Rows, Live Preview, presets door, pink comfort, PanelQuiet) and Deeper tab: skipped per rules.
- Wording parity skips: did not substitute existing keys whose `en.json` text diverges from WPF wording (`blink_trainer_consent_revoke_confirm_body`, `rf_palette_no_panic`, `audio_player_picker_filter`) or stylized sticker artwork (`LeashSelfCard.cs`, `LeashHelpSlip.cs`) and dev preview harnesses (`CompanionRoomPreviewWindow`, `WorkshopPreviewVm`, `CreatePreview`).

### Remaining Partial Follow-Up (Outside the Two-Branch 300-Line Budget)
All existing-key localization across both `CCP.Avalonia/Views/Features/` and `CCP.Avalonia/Views/Controls/` is complete in `-a` and `-b`. Remaining items all require new keys across the 10 language JSON files (10 lines per key) and can be split into follow-up branches if desired:
- `Views/Features/` remaining new-key strings: `BubblePopFeatureControl.axaml` (`SliderSpeed` tooltip, `Trigger chance` + tooltip, `Effect types` + tooltip, `Cascade`) and `.axaml.cs` (`your bimbo`, `your companion`); `SpiralFeatureControl.axaml` (`THE LOOM`, `CORNER GIFs`) and `.axaml.cs` (`Built-in spiral`, `Spiral Selected`, file-picker filters); `SchedulerFeatureControl.axaml` (7 weekday initials `M/T/W/T/F/S/S`); dialog titles/bodies in `AppInfoFeatureControl.axaml.cs`, `BouncingTextFeatureControl.axaml.cs`, `BubbleCountFeatureControl.axaml.cs`, `LockCardFeatureControl.axaml.cs`, `MindWipeFeatureControl.axaml.cs`, `SubliminalFeatureControl.axaml.cs`, `VideoFeatureControl.axaml.cs`.
- `Views/Controls/` remaining new-key strings: `WebHost.axaml.cs` (`LinuxOffReason`, `NoAudioSinkReason`), `DailyQuestCard.axaml.cs` (`done`, `to go`), `ProfilePrivacyPanel.axaml.cs` (`Discord Not Linked`), `AppSettings/DevicesSettingsSection.axaml` (`CAM`, `MON`, `Start tracking`, `Stop tracking`, webcam debug counters/log) and `.axaml.cs` (strict panic warning body, `Press any key...`, `(no cameras detected)`, diagnostic log lines), `AppSettings/DataSettingsSection.axaml.cs` (phrase export/import dialog titles and messages), `AppSettings/AudioSettingsBinder.cs` (audio diagnostics dialog and report), `AppSettings/GeneralSettingsSection.axaml.cs` (video file-picker filters), `Companion/WorkshopAccordion.PhrasePresets.cs` (preset prompt/delete body), `Companion/Runtime/Workshop{Library,Community,Roster}Cell.axaml.cs`, `Companion/V2/ConversationPageVm.cs` (`Leech: -3 XP/s`).

## Tests That Already Failed on agy/base (Environment)

- `SpiralFinishTests.Native_video_applies_gentle_rate_after_start_and_loop(True/False)` and `SpiralFinishTests.Native_video_keeps_delivering_frames_after_the_clip_duration` (3 failures when running `SpiralFinishTests`): throw `System.DllNotFoundException: Unable to load shared library 'libvlc'` because native `libvlc.so` is not installed on this headless VM. Unrelated to localization changes.
- `LockCardVoiceTests` (5 tests): skipped on this VM (no microphone / Vosk model).
