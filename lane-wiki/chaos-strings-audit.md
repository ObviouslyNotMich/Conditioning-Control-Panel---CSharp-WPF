# Chaos Views String Audit and Split Plan (2026-12-05)

Audited at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`) against WPF reference `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d66d4f54285c4a4170502e4cf887481` (`origin/main`).

## Summary
- 43 files in `CCP.Avalonia/Views/Chaos`: 29 have no user-visible localizable strings (art/asset helpers, logs, render-proof samples, debug strip, or already localized `ChaosRunHost.BodyBuzz.cs`); 14 files contain user-visible hardcoded English strings.
- On `origin/main`, WPF hard-codes all of these Chaos UI strings without `Loc.Get` or `{loc:Str}`.
- None of the 43 Avalonia Chaos files subscribe to `LocalizationManager.Instance.LanguageChanged` as of `be9ccf902a08`.
- Key traps verified on 2026-12-05:
  1. `IconGuardTests` checks `Tests/CCP.Avalonia.Tests/Baselines/icon-emoji.count` (155), `icon-prefixed-loc.count` (62), and `Tests/CCP.Avalonia.Tests/IconGuard.allow.txt` (17 Chaos literals).
  2. `ChaosOverlayWindow.axaml.cs:341,343` compares `text == "SINK"` at runtime; localizing `"SINK"` requires updating that comparison.
  3. Existing tests (`ChaosCountdownInputTests`, `ChaosHubStateTests`, `ChaosIntroWindowTests`, `ChaosLoadoutSidebarTests`, `ChaosPlayIconsTests`, `ChaosPopTextTests`, `ChaosRunHostTests`, `ChaosThoughtCallerTests`) assert exact WPF English strings; `en.json` must preserve WPF English verbatim and `ChaosLocTests` must restore the previous language in `finally`.
  4. Open PR #6137 touches `AttachTip` in `ChaosHudWindow.axaml.cs`; #6225 and #6223 touch `ChaosRunHost.cs` and insert keys near top/line 161 of the 10 JSON files. New JSON keys should be appended near the end (before `brain_drain_capture_failed`) to minimize conflicts.

## Planned Stacked Branches (Each < 300 Changed Lines)

### Part A: `agy/s21-loc-chaos-a` (START `origin/sync/73-linux`)
Reuses existing `Loc` keys already present in all 10 language JSONs (zero JSON edits):
- `ChaosSlotPickerWindow.axaml`: `Window.Title` and header `IconLabel` (`launcher_game_dtrh_title`), `BtnClose` Tip/Name (`btn_cancel`), `BtnOpenFolder` (`btn_spiral_open_folder`), `BtnCancel` (`btn_cancel`).
- `ChaosOverlayWindow.axaml` / `.axaml.cs`: `Window.Title` (`launcher_game_dtrh_title`), `BuildBoonCard` curse CTA `"GIVE IN"` (`chaos_thought_fallback`), `ShowResults` `"XP"` (`label_xp`).
- `ChaosHudWindow.axaml` / `.axaml.cs`: `TxtStreakLbl` (`label_streak`), pause `continue` button (`recap_btn_continue`), `AttachHudTips` streak tip title (`leash_fig_streak_label`).
- `ChaosHubWindow.axaml` / `.axaml.cs`: `RANK` x2 (`label_rank`), `Settings` (`tab_settings`), `Accessories` (`shop_sheet_tab_accessories`), `Difficulty` (`setting_difficulty`), `Gentle` (`chaster_preset_gentle`), `Motion` (`setting_bubble_motion`), `Mixed` (`launcher_media_src_mixed`), `Rain` (`bubble_motion_rain`), `Flash` (`label_allow_flash`), `Subliminal` (`label_allow_subliminal`), `Pink Filter` (`label_pink_filter_2`), `Spiral` (`label_spiral`), `Video` (`label_allow_video`), `Balanced` (`btn_density_balanced`), `Tease` (`haptics_temperament_tease`), `Randomize` (`tooltip_randomize`), `Emotes` (`label_remote_emotes`), `Time under` (`launcher_stat_time`), `Fullscreen` (`btn_fullscreen`), `HowToClose` Tip/Name (`btn_close` / `titlebar_close_tip`), `BtnMin` Tip (`titlebar_minimize_tip`), `BtnCloseWin` Tip/Name (`titlebar_close_tip`), empty pocket titles in `ChaosHubWindow.axaml.cs:1330` (`chaos_sidebar_empty_toy` / `chaos_sidebar_empty_accessory`).
- Test: `Tests/CCP.Avalonia.Tests/ChaosLocTests.cs`.

### Part B: `agy/s21-loc-chaos-b` (START `agy/s21-loc-chaos-a`, stacked)
Adds new `Loc` keys to all 10 language JSON files (one key per line before `brain_drain_capture_failed`) to 100% localize 4 standalone Chaos files:
- `ChaosIntroWindow.cs` (14 keys: title, subtitle, 3 action verbs, 4 rule heads + 4 rule bodies, enter button).
- `ChaosUnlockCardOverlay.cs` (1 key: `chaos_unlock_click_continue`).
- `ChaosToyButtonWindow.cs` and `ChaosRunHost.Sidebar.cs` (1 shared key: `chaos_capstone_prefix` = `"max: {0}"`).
- Extends `Tests/CCP.Avalonia.Tests/ChaosLocTests.cs`.

### Deferred Follow-up (Reported as Remaining on Partial Row)
New-key localization for remaining hardcoded strings in:
- `ChaosSlotPickerWindow.axaml` / `.axaml.cs` (save slot cards, lock hints, erase dialog; note `IconGuard.allow.txt` entry for `Descend  ↓`)
- `ChaosOverlayWindow.axaml` / `.axaml.cs` (countdown including `"SINK"` comparison update, draft UI, results chips/breakdown, speaker names)
- `ChaosHudWindow.axaml` / `.axaml.cs` (sidebar headers, pause UI, 15 hover tip titles/bodies; note `♥` in `icon-emoji.count` and `✦` in `IconGuard.allow.txt`)
- `ChaosHubWindow.axaml` / `.axaml.cs` (menu, dollhouse tabs, settings options, bench, diary verbs/codex, how-to cards; note 5 emoji hits in `icon-emoji.count`)
- `ChaosRunHost.cs` and `ChaosRunHost.Toys.cs` (feed/announcer strings and toy banners; note 15 `IconGuard.allow.txt` entries and 3 emoji hits in `icon-emoji.count`)
