# Swarm Report: agy17-loc-chaos

- Date: 2026-12-06
- Base (`agy/base`, `origin/sync/73-linux`): `be9ccf902a08f0beaad164fef369ffb3eee2e085`
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| s21-loc-chaos-a | `agy/s21-loc-chaos-a` | `1bffe567002af8fa7d3b603bf9962647371ef402` | done | 8 files (`+231/-37`, 268 lines): `ChaosHubWindow.axaml`, `ChaosHubWindow.axaml.cs`, `ChaosHudWindow.axaml`, `ChaosHudWindow.axaml.cs`, `ChaosOverlayWindow.axaml`, `ChaosOverlayWindow.axaml.cs`, `ChaosSlotPickerWindow.axaml`, `Tests/CCP.Avalonia.Tests/ChaosLocTests.cs` | `ChaosLocTests` 4/0 (red 0/4 before fix); `IconGuardTests` 6/0; related Chaos regression subset 172/0 | Localized 32 strings across 4 Chaos windows using existing `Loc` keys (zero JSON edits); `fx:IconLabel` bound via `Text="{loc:Str ...}"` so collapsed controls update live. |
| s21-loc-chaos-b | `agy/s21-loc-chaos-b` | `f9aee29dc604bd96501a4ab12c8e935809d56801` | partial | 17 files (`+275/-13`, 288 lines vs `-a`): `ChaosIntroWindow.cs`, `ChaosUnlockCardOverlay.cs`, `ChaosToyButtonWindow.cs`, `ChaosRunHost.Sidebar.cs`, `ChaosHubWindow.axaml`, `ChaosHubWindow.axaml.cs`, 10 files in `CCP.Core/Localization/Languages/*.json`, `Tests/CCP.Avalonia.Tests/ChaosLocTests.cs` | `ChaosLocTests` 7/0 (red 3/4 before view edits); `IconGuardTests` 6/0; `ChaosIntroWindowTests` 8/0; `LanguageSelectorTests` 2/0; related Chaos subset 161/0 (excluding 4 pre-existing VM livelock tests) | Stacked on `-a`; added 16 new keys across all 10 language JSON files, 100% localizing `ChaosIntroWindow.cs`, `ChaosUnlockCardOverlay.cs`, `ChaosToyButtonWindow.cs`, and `ChaosRunHost.Sidebar.cs` plus 2 reuses in `ChaosHubWindow`; remaining new-key Chaos strings documented below. |

## Skipped Rows

None.

Open PR check on `CC-Labs-it/Conditioning-Control-Panel` (2026-12-05): open PRs touching `CCP.Avalonia/Views/Chaos` (#6320, #6294, #6285, #6272, #6225, #6223, #6215, #6154, #6141, #6137) did not localize Chaos views. `ChaosHudWindow.AttachTip` signature was left untouched to stay clean against #6137, and new JSON keys in Part B were appended before `brain_drain_capture_failed` to avoid conflicts with #6225 and #6223. `git ls-remote fork 'refs/heads/agy/s21-loc-chaos*'` was empty before starting.

## Tests That Already Failed or Hung on agy/base

Four existing tests in `Tests/CCP.Avalonia.Tests` hung on this 2-CPU software-Skia VM (reproduced identically on the parent `agy/s21-loc-chaos-a` binary before Part B edits; root cause is pre-existing `CCP.Avalonia/Views/Chaos/ChaosBackdropWindow.cs:226,237,272` on `be9ccf902a08`, where 30 fps `BeatLoop` software bicubic drawing under `SKFilterQuality.High` exceeds 33 ms per frame and livelocks `Dispatcher.UIThread.RunJobs()` inside `WindowExtensions.MouseDown()`):

- `ChaosUnlockCardOverlayTests.Draft_lessons_wait_for_go_and_shower_waits_for_both_cards`
- `ChaosUnlockCardOverlayTests.Lesson_pause_survives_queued_cards_and_cannot_be_lifted_by_manual_pause`
- `ChaosRunHostTests.Bubble_right_click_casts_then_denies_at_scaled_click_and_stops_on_teardown`
- `ChaosRunHostTests.Toy_button_fires_on_click_counts_down_and_panic_closes_it`

All other 161 tests across `IconGuardTests`, `ChaosIntroWindowTests`, `ChaosUnlockCardOverlayTests` (18/20), `ChaosLoadoutSidebarTests` (21/21), `ChaosHubStateTests` (3/3), and `ChaosRunHostTests` (105/107) passed. Full details and fix proposals are in `lane-wiki/retro.md`.

## Left Open for Follow-Up (Partial Row Details)

Because each new `Loc` key adds 10 lines across the 10 language files and each branch is capped under 300 changed lines, the remaining new-key strings in `CCP.Avalonia/Views/Chaos` are left for follow-up branches (full inventory in `lane-wiki/chaos-strings-audit.md`):

- `ChaosSlotPickerWindow.axaml` and `.axaml.cs`: save slot card labels, lock hints, erase confirmation dialog, and `"Descend  ↓"` (requires removing its stale entry in `Tests/CCP.Avalonia.Tests/IconGuard.allow.txt`).
- `ChaosOverlayWindow.axaml` and `.axaml.cs`: countdown (`"SINK"` requires updating the `text == "SINK"` comparison at `ChaosOverlayWindow.axaml.cs:341,343`), draft UI, results chips/breakdown, and speaker names.
- `ChaosHudWindow.axaml` and `.axaml.cs`: sidebar headers, pause UI, and 15 hover-tip titles/bodies (moving `♥` at line 337 updates `Tests/CCP.Avalonia.Tests/Baselines/icon-emoji.count`, and moving `✦` at line 329 removes its entry in `IconGuard.allow.txt`).
- `ChaosHubWindow.axaml` and `.axaml.cs`: menu copy, dollhouse tabs, settings checkboxes/tooltips, seamstress bench, diary verbs/codex, and how-to cards (5 emoji hits affect `icon-emoji.count`).
- `ChaosRunHost.cs` and `ChaosRunHost.Toys.cs`: runtime feed/announcer lines and 3 toy banners (15 `IconGuard.allow.txt` entries and 3 `icon-emoji.count` hits; keep leading glyphs outside raw `Loc.Get` calls or use `IconLabel.ForKey` to respect `icon-prefixed-loc.count`).

## Lane Wiki

Copied into `lane-wiki/` on this branch:
- `lane-wiki/index.md`
- `lane-wiki/setup-and-conventions.md`
- `lane-wiki/chaos-strings-audit.md`
- `lane-wiki/retro.md`
