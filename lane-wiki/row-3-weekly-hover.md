# Row 3: s14-quests-weekly-hover (2026-12-01)

- Branch: `agy/s14-quests-weekly-hover`
- Base: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit: `ce37157cfe7cf5eef1775ade7ab6fff74bf10ed5`
- Status: `done` (verified PASS on 2026-12-01)
- Worker conversation: `02f9eefbd75b3c6bd89be54b16fa981a`
- Verifier conversation: `64f8b8de1dde74d1195e8a82c174df71`

## Summary
- Ported weekly quest card hover cue (`WeeklyGoHint` disc with Fluent `ArrowRight` glyph, `WeeklyHoverRim` gold border, and `1.02` hover lift) in `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml` and `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`, matching `origin/main` `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml:380-387,454-456`, `QuestsTabView.xaml.cs:37-38,64-108`, `QuestGoHint.cs:18-73`, `MotionFx.cs:136-147`, and `MainWindow.QuestsTab.cs:322`.
- Single finite `BeatLoop` owned by `WeeklyQuestCard`, with `MotionLevel.Off` snap, `GentleVisuals.RiseMs` floor, `OnParked` target snap, non-navigable suppression/clear, and detach reset.
- Added 3 headless UI tests in `Tests/CCP.Avalonia.Tests/WeeklyQuestHoverTests.cs` (3 passed, 0 failed, 0 skipped; 10/10 combined quest regression).
- Updated `docs/avalonia-parity.html` row `s19-quest-hover` only (status kept `stub`).
- Total diff: 4 files, +277/-3 (280 lines, under 300).
