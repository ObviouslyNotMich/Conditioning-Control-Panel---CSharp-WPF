# Localization Plan: s21-loc-controls

## 2026-12-02 (Audited at `ab1886865d` vs WPF `origin/main@5c1cbd82f`)

### Key Findings from Parallel Research Audits
- **44 files** in `CCP.Avalonia/Views/Features/`: 30 hardcoded strings with existing keys in `CCP.Core/Localization/Languages/{en,de}.json`, 42 needing new keys.
- **173 files** in `CCP.Avalonia/Views/Controls/`: 30 hardcoded strings with existing keys in `{en,de}.json`, 51 runtime strings needing new keys (+37 diagnostic log lines in `DevicesSettingsSection.axaml.cs` and `AudioSettingsBinder.cs`).
- **Avalonia localization mechanics** (as of `ab1886865d`):
  - `{loc:Str key}` and `{loc:StrBare key}` bind live to `LocalizationManager.Instance` and auto-update on `SetLanguage`.
  - `<Button>` should host `<TextBlock Text="{loc:Str key}"/>` or `<fx:IconLabel Key="key"/>` rather than `Content="{loc:Str key}"` to avoid Avalonia access-key `_` parsing.
  - `<fx:IconLabel Key="..."/>` subscribes to `LanguageChanged` on visual tree attach/detach; `<fx:IconLabel Text="..."/>` bypasses `Loc`.
  - C# code-behind calling `Loc.Get`/`Loc.GetF` does NOT auto-update on `SetLanguage` unless it subscribes to `LocalizationManager.Instance.LanguageChanged` and unsubscribes on detach/unload.
  - `InboxFlyout.axaml.cs:28-29` overwrites `TxtInboxTitle.Text` and `TxtInboxEmpty.Text` once in constructor, preventing live language updates.

### Exclusions Confirmed
- Codex Solid mode labels: `BubblePopFeatureControl.axaml:142,147` and `SubliminalFeatureControl.axaml:145,150`.
- Open PR `#6085` (`avalonia-port/agy-s14-spiral-loc-library`): `SpiralFeatureControl.axaml:170,184` (`tooltip_spiral_library`, `btn_spiral_open_folder`).
- CB areas: Super (`*.Super.cs`, `BubblePopFeatureControl.Froth.cs`), Brain Drain (`Studio/BrainDrainFeatureControl.*`), Pink Comfort, Deeper tab.
- Wording parity guard: never substitute an existing key whose `en.json` text differs from WPF wording (e.g. skip `blink_trainer_consent_revoke_confirm_body`, `rf_palette_no_panic`, `audio_player_picker_filter` where casing/text diverges from WPF).

### Stacking Strategy (Strictly < 300 changed lines per branch, tests included)
1. **Part A (`agy/s21-loc-controls-a`, START `origin/sync/73-linux`)**:
   - `CCP.Avalonia/Views/Features/` existing-key localization across `BouncingTextFeatureControl`, `BubblePopFeatureControl`, `FeatureCard`, `LockCardFeatureControl`, `MindWipeFeatureControl`, `SpiralFeatureControl`, `SubliminalFeatureControl`, `VideoFeatureControl`, with live `LanguageChanged` subscriptions where C# sets labels.
   - New headless test class `Tests/CCP.Avalonia.Tests/ControlsLocTests.cs`.
2. **Part B (`agy/s21-loc-controls-b`, START `agy/s21-loc-controls-a`)**:
   - `CCP.Avalonia/Views/Controls/` existing-key localization (`InboxFlyout`, `SeasonRecapWindow`, `AppSettings/DevicesSettingsSection`, `AppSettings/DataSettingsSection`, `AppSettings/UpdatesSettingsSection`, `Companion/WorkshopAccordion.PhrasePresets`, `Companion/Runtime/WorkshopAwarenessCell`, `Companion/Runtime/WorkshopLibraryCell`), plus highest-visibility new keys across all 10 language JSON files within the < 300 line budget.
   - Extend `Tests/CCP.Avalonia.Tests/ControlsLocTests.cs` for all Part B controls.
3. Remaining lower-priority new-key items (dialog error bodies, diagnostic logs, preview harnesses, weekday initials) documented as partial follow-up in the lane report if they exceed the two-branch 300-line budget.
