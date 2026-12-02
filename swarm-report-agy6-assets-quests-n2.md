# Swarm Report: agy6-assets-quests-n2

Base commit: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local `agy/base`)
Upstream: `CC-Labs-it/Conditioning-Control-Panel`
Fork: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`
Date: 2026-12-01 (UTC 2026-12-02)

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s14-assets-packs-strip` | `agy/s14-assets-packs-strip` | `706e427957e3784fde28c8e42e69b84c6463f0d3` | partial | `CCP.Core/Services/Content/ContentPackService.cs`, `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml`, `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml.cs`, `CCP.Avalonia/Views/Tabs/AssetsTabView.Packs.cs`, `Tests/CCP.Avalonia.Tests/AssetsTabPacksCatalogTests.cs`, `docs/avalonia-parity.html` (297 lines) | `AssetsTabPacksCatalogTests` (2/0; 15/0 combined with `ContentPacksWireTests` and `AssetsTabTests` pack cases) | Part 1a complete (splitter row Auto, wheel pan, Discord CTA, service binding, refresh, activate/deactivate, delete-all, detach cleanup); Part 1b `BtnPackDownload_Click` deferred to stay under 300 lines. |
| `s14-assets-packs-preview` | `agy/s14-assets-packs-preview` | `c6bdb7dd145bf172d732f6ccf2dfb942d69fdd21` | done | `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml.cs`, `CCP.Avalonia/Views/Tabs/AssetsTabView.Packs.cs`, `Tests/CCP.Avalonia.Tests/AssetsTabPacksCatalogTests.cs`, `docs/avalonia-parity.html` (290 lines) | `AssetsTabPacksCatalogTests` (4/0; 23/0 `AssetsTabTests`) | Self-contained on `sync/73-linux`: static fallbacks, decrypted installed previews, Core URL disk cache, 1 s rotation timer with hide/resume/unload cleanup, and post-install reload. |
| `s14-quests-weekly-hover` | `agy/s14-quests-weekly-hover` | `ce37157cfe7cf5eef1775ade7ab6fff74bf10ed5` | done | `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml`, `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`, `Tests/CCP.Avalonia.Tests/WeeklyQuestHoverTests.cs`, `docs/avalonia-parity.html` (280 lines) | `WeeklyQuestHoverTests` (3/0; 10/0 combined quest regression) | Ported `WeeklyGoHint`, `WeeklyHoverRim`, and 1.02 hover lift on one finite `BeatLoop` with `MotionLevel.Off` snap, `GentleVisuals` rise floor, `OnParked`, and detach cleanup. |
| `s14-quests-open-sfx` | `agy/s14-quests-open-sfx` | `96f750acffb0f33edfc9cdd6bc11c39d239db364` | done | `CCP.Avalonia/Platform/QuestSfx.cs`, `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`, `Tests/CCP.Avalonia.Tests/QuestSfxTests.cs`, `docs/avalonia-parity.html` (264 lines) | `QuestSfxTests` (8/0) | Ported `QuestSfx.Open()` (`chaos/ui_click.mp3`, `OpenScale` 0.10f, session halving, audio suppression/video/Emi hold/mute gates) on daily and weekly quest card clicks. |

## Skipped Rows
None. All four rows were unclaimed on `fork` and not implemented by any open PR on `CC-Labs-it/Conditioning-Control-Panel` (checked PRs #5802, #5902, #5980, #6040, #3653).

## Tests Already Failing on agy/base
None observed across the filtered test classes run on `agy/base` (`AssetsTabTests`, `ContentPacksWireTests`, `QuestsDepthTests`, `QuestCardNavigationTests`, `QuestsTabFxTests`, `TextLineCapTests`). All new TDD tests (`AssetsTabPacksCatalogTests`, `WeeklyQuestHoverTests`, `QuestSfxTests`) failed as expected on `agy/base` before each row's implementation and passed after.
