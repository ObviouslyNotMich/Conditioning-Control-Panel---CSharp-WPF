# Swarm Report: agy16-loc-games

- Base branch (`agy/base`): `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- WPF reference (`origin/main`): `5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a`
- Date: 2026-12-02

## Results

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s21-loc-games-a | `agy/s21-loc-games-a` | `d0a9e67f595989f573273ee0f22086dee664b3e2` | done | 16 files (`Views/Games/GameWindow.cs`, `GameWindow.JustDrop.cs`, `GameWindow.RaceTracks.cs`, `RaceTrackPlayer.cs`, `RaceCloudWindow.cs`, 10 `CCP.Core/Localization/Languages/*.json`, `Tests/CCP.Avalonia.Tests/GamesLocTests.cs`; +221/-20 = 241 lines) | `GamesLocTests`: 5/0; `IconGuardTests`: 6/0; `TakeawayShelfTests`: 13/0; `RaceCloudWindowTests`: 14/0; impacted `GameWindowTests` + `RaceTrackPlayerTests`: 62/0 (5 LibVLC-gated skipped); `EveryLanguageFileParsesStrictlyAndIsOffered`: 1/0 | Localized all non-CB user-visible strings in `Views/Games` and added missing `br_word_*` and `race_*` keys across all 10 languages; verified PASS. |
| s21-loc-games-b | `agy/s21-loc-games-b` | `fcedf72abd82609e9a157a2a86f8f190ba3fd960` | done | 15 files (`Views/Overlays/MandatoryVideoOverlay.cs`, `TakeoverAnnouncerOverlay.cs`, `SpeakCueOverlay.cs`, 10 `CCP.Core/Localization/Languages/*.json`, `Tests/CCP.Avalonia.Tests/Baselines/icon-emoji.count`, `Tests/CCP.Avalonia.Tests/GamesLocTests.cs`; +114/-8 = 122 lines against part a) | `GamesLocTests`: 11/0; `IconGuardTests`: 6/0; `SpeakCueOverlayTests`: 6/0; `TakeoverTests`: 18/0; `AttentionCheck*` + `MandatoryVideoToyInputTests`: 13/0; `MandatoryVideoOverlayTests`: 4/0 (2 ffmpeg/LibVLC-gated skipped); `EveryLanguageFileParsesStrictlyAndIsOffered`: 1/0 | Stacked on part a; localized remaining non-CB user-visible strings in `Views/Overlays`, kept exact WPF English wording, lowered emoji ratchet `155 -> 154`, extended `GamesLocTests`; verified PASS. |

## Skipped Rows

None. Both stacked parts (`agy/s21-loc-games-a` and `agy/s21-loc-games-b`) were not taken on `fork`, had no conflicting open localization PRs on `CC-Labs-it/Conditioning-Control-Panel`, and were completed, verified, and pushed.

Items intentionally skipped within scope per task rules:
- CB areas: `AfterglowLineOverlay`, `BouncingTextOverlay.Scrawl`, `BrainDrain*`, `LightsDown*`, `UndertowOverlay`, `WhirlpoolOverlay`, `PinkFilterOverlay`, `SteamOverlay`, `TintOverlayWindow`, `FlashOverlay*.Deck`.
- Borderless `ShowInTaskbar = false` hidden window titles (`"CCP Video"`, `"BlinkTrainerOverlay"`), `--render-all` proof constructors, and `SubliminalWhisperShow.cs:199,232` (mod fallback text also used as audio trigger lookup key).

## Tests That Already Failed on `agy/base`

None observed across the filtered test classes run in this lane (`GamesLocTests`, `IconGuardTests`, `TakeawayShelfTests`, `RaceCloudWindowTests`, impacted `GameWindowTests`, `RaceTrackPlayerTests`, `SpeakCueOverlayTests`, `TakeoverTests`, `MandatoryVideoOverlayTests`, `AttentionCheckControlTests`, `AttentionCheckGlowTests`, `AttentionCheckParityScanTests`, `MandatoryVideoToyInputTests`, `EveryLanguageFileParsesStrictlyAndIsOffered`). Only pre-existing LibVLC/ffmpeg-gated tests were skipped in headless Linux CI (5 in `RaceTrackPlayerTests`, 2 in `MandatoryVideoOverlayTests`).
