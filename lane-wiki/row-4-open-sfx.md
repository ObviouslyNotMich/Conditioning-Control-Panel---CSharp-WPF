# Row 4: s14-quests-open-sfx (2026-12-01)

- Branch: `agy/s14-quests-open-sfx`
- Base: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit: `96f750acffb0f33edfc9cdd6bc11c39d239db364`
- Status: `done` (verified PASS on 2026-12-01)
- Worker conversation: `8d550b1a5715c90702ff7f4b907bb966`
- Verifier conversation: `be4264b41515a2bd467a5d026ad2b0f3`

## Summary
- Ported `Platform.QuestSfx.Open()`, `Level()`, `OpenCue` (`chaos/ui_click.mp3`), and `OpenScale` (`0.10f`) in `CCP.Avalonia/Platform/QuestSfx.cs` matching `origin/main` `ConditioningControlPanel/Services/Progression/QuestSfx.cs:19-56`.
- Wired `Platform.QuestSfx.Open()` in `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs` (`OpenQuestDestination`, shared by daily and weekly card navigation) before `SettingsPaletteWindow.Navigate`, matching WPF `QuestsTabView.xaml.cs:53,80`.
- Added 8 unit + headless UI tests in `Tests/CCP.Avalonia.Tests/QuestSfxTests.cs` (8 passed, 0 failed, 0 skipped).
- Updated `docs/avalonia-parity.html` row `s19-quest-hover` only (status kept `stub`).
- Total diff: 4 files, +263/-1 (264 lines, under 300).

## Friction
- Hit `/tmp/dotnet.lock` contention caused by sibling workers holding fd 3 in idle MSBuild/VBCSCompiler nodes; resolved via `flock -o` and `--disable-build-servers -p:UseSharedCompilation=false` (see [dotnet-lock-fd-leak.md](dotnet-lock-fd-leak.md)).
