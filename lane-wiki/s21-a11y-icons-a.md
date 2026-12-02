# Row s21-a11y-icons-a (2026-12-02)

- **Start ref**: `origin/sync/73-linux` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.
- **WPF spec ref**: `origin/main` at `CC-Labs-it/Conditioning-Control-Panel@5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a`.
- **Branch pushed**: `agy/s21-a11y-icons-a` on `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` at commit `fb3caac5e70a8fec3a56a003ddbca161fe3dbdb8`.
- **Status**: `done`.
- **Diff size**: 14 files changed, 222 insertions(+), 28 deletions(-) (250 changed lines, under the 300-line limit).

## Open PR Check
- On 2026-12-02, checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` (`#6207`, `#6219`, `#6222`, `#6153`, `#6202`, `#6196`) and searched for `a11y`, `s21`, `accessible`, and `AutomationProperties`. None implemented icon-only button accessible names for `Views/Windows` or `Views/Controls`.

## Changed Controls (22 controls across 13 production files)
- `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`: `BtnTitleBarBugReport` (`btn_report_bug`, WPF `MainWindow/MainWindow.xaml:384-386`), `BtnMinimize` (`titlebar_minimize_tip`, `:387-389`), `BtnMaximize` (`titlebar_maximize_tip`, `:390-392`), `BtnClose` (`titlebar_close_tip`, `:393-395`), `BtnInbox` (`inbox_tooltip`, WPF `MainWindow/MainWindow.Inbox.cs:70`), `BtnMainHelp` (`tooltip_how_to_use`, WPF `MainWindow/MainWindow.xaml:1472-1473`), `BtnRemember` (`tooltip_remember_save` / `tooltip_remember_recall`, WPF `MainWindow/MainWindow.xaml:2326-2329` and `MainWindow/MainWindow.Remember.cs:120-123`), `BtnStartMenu` (`tooltip_start_options`, WPF `MainWindow/MainWindow.xaml:2438-2442`), `BtnPauseSession` (`tooltip_pause_session_100_xp_penalty_per_pause` / `tooltip_resume_session` / `tooltip_pause_session_100_xp_penalty_per_pause_npause`, WPF `MainWindow/MainWindow.xaml:2453-2455`, `MainWindow.Presets.cs:2188`, `MainWindow.xaml.cs:2029`).
- `CCP.Avalonia/Views/Windows/MainShellWindow.Inbox.cs`: removed `LocalValue` `ToolTip.SetTip` in `RefreshInboxBadge()` so XAML `{loc:Str inbox_tooltip}` bindings remain live on language switch.
- `CCP.Avalonia/Views/Windows/MainShellWindow.Remember.cs`: bound both `ToolTip.TipProperty` and `AutomationProperties.NameProperty` via `StrExtension` and removed the redundant `LanguageChanged` handler.
- `CCP.Avalonia/Views/Windows/MainShellWindow.SessionRun.cs`: kept `AutomationProperties.Name` in sync with dynamic pause/resume tooltip updates.
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml`: `BtnClose` (`emi_desk_tip_close`), `BtnGear` (`emi_desk_tip_gear`), `BtnHelp` (`emi_desk_tip_help`) matching WPF `Windows/EmiDesk/EmiDeskWindow.xaml:188-270` and `EmiDeskWindow.xaml.cs:336-338`.
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiBookWindow.axaml`: `BtnClose` (`emi_book_close`) matching WPF `Windows/EmiDesk/EmiBookWindow.xaml:230-231` and `EmiBookWindow.xaml.cs:247`.
- `CCP.Avalonia/Views/Windows/ModCreatorWindow.axaml`: `BtnHelp` (`tooltip_mod_creator_tutorial`) matching WPF `Windows/ModCreatorWindow.xaml:140-143`.
- `CCP.Avalonia/Views/Windows/SessionEditorWindow.axaml`: `BtnHelp` (`tooltip_how_to_use_the_session_editor`) matching WPF `Windows/SessionEditorWindow.xaml:47-49`.
- `CCP.Avalonia/Views/Windows/WebcamCalibrationWindow.axaml`: `BtnCalibrationHelp` (literal `"Calibration help"`, matching WPF `Windows/WebcamCalibrationWindow.xaml:76-78`, which has no Loc key).
- `CCP.Avalonia/Views/Controls/Companion/AiPermissionsGrid.axaml`: Effects help button (`tooltip_lab_ai_effects`, WPF `Views/Controls/Companion/AiPermissionsGrid.xaml:160`) and Chat memory help button (`tooltip_lab_ai_memory`, `:243`).
- `CCP.Avalonia/Views/Controls/Companion/AwarenessPrivacyView.axaml`: PageTitles toggle (`{Binding PageTitlesLabel}`, WPF `Views/Controls/Companion/AwarenessPrivacyView.xaml:371-375`).
- `CCP.Avalonia/Views/Controls/Companion/MakeHerYoursView.axaml`: `SpiceToggle` (`{Binding SpiceSubtitle}`, WPF `Views/Controls/Companion/MakeHerYoursView.xaml:267-269`).
- `CCP.Avalonia/Views/Controls/AppSettings/DevicesSettingsSection.axaml`: `BtnWebcamDeviceRefresh` (`tooltip_devices_cam_refresh`, WPF `Views/Controls/AppSettings/DevicesSettingsSection.xaml:146-147`) and `BtnMicRefresh` (`tooltip_devices_mic_refresh`, `:346-350`), replacing hardcoded English `AutomationProperties.Name` values.

## Verification
- First verifier pass (`853e73a5`) on commit `4b4390cb89` failed because `MainShellWindow.Inbox.cs:76-78` wrote `LocalValue` strings that shadowed `{loc:Str inbox_tooltip}` on language switch, and flagged hardcoded English names on `DevicesSettingsSection.axaml`.
- Worker (`36ec65d1`) proved both bugs red in `IconButtonNameTests`, applied the fixes, and amended to `fb3caac5e7`.
- Second verifier pass (`853e73a5`) returned `PASS` with `IconButtonNameTests|ButtonAccessibleNameTests|RememberButtonTests`: 6 passed, 0 failed, 0 skipped.
