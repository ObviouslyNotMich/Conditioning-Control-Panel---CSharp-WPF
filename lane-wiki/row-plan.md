# Row Plan and Pre-Checks

Recorded on 2026-12-02 against `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).

## Open PR and Fork Audit

- `git ls-remote fork 'refs/heads/agy/s20-static-brushes*'` returned empty on 2026-12-02.
- PR #6218 (`avalonia-port/agy-s16-ci-shard3-thread`) only fixes `Tests/CCP.Avalonia.Tests/SuperCornerTileTests.cs` and `SuperBoxTests.cs` on the test side; its description explicitly notes it did not make static brushes immutable.
- Across the 100 latest open PRs, only 3 touch any target file: PR #6149 (`FriendsDrawer.cs`, `FriendsDrawer.Feed.cs`), PR #6146 and PR #6139 (`QuestsTabView.Quests.cs`). None convert static brushes.
- No matching ledger row exists in `docs/avalonia-parity.html`; do not touch `docs/avalonia-parity.html`.

## Mutation Audit

On 2026-12-02, an exhaustive scan of `CCP.Avalonia/` at `ab1886865d` found 56 files with mutable static brush/pen/gradient/dashstyle fields (plus 8 files that only use `Brush.Parse(...)`, which already returns `ImmutableSolidColorBrush` and needs no edits). Zero static brush/pen/gradient fields are mutated or animated after creation.

## Stacked Row Split (Each Under 300 Changed Lines, Tests Included)

1. **`agy/s20-static-brushes-a`** (START `sync/73-linux`): 9 files in `Controls/Super/`, `Controls/`, `Controls/Billboard/`, `Possession/`:
   - `CCP.Avalonia/Controls/Super/SuperBox.cs`
   - `CCP.Avalonia/Controls/Super/SuperCorner.cs`
   - `CCP.Avalonia/Controls/ChasterRailChip.cs`
   - `CCP.Avalonia/Controls/ChasterReceiptView.cs`
   - `CCP.Avalonia/Controls/GazeCursorTrailControl.cs`
   - `CCP.Avalonia/Controls/LanguageFlag.cs`
   - `CCP.Avalonia/Controls/Billboard/HouseScenesA.cs`
   - `CCP.Avalonia/Controls/Billboard/WheelArtView.cs`
   - `CCP.Avalonia/Possession/EmberAttribution.cs`
2. **`agy/s20-static-brushes-b`** (START `agy/s20-static-brushes-a`): 13 files in `Controls/HelpLoops/` + `Views/Chaos/`:
   - `CCP.Avalonia/Controls/HelpLoops/LoopPalette.cs` (`Solid` return type `IImmutableSolidColorBrush`)
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/BubbleCountLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/GazeMinigameLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/IntensityRampLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/LockCardLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/PresetsLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/SubliminalsLoop.cs`
   - `CCP.Avalonia/Controls/HelpLoops/Scenes/WebcamCalibrationLoop.cs`
   - `CCP.Avalonia/Views/Chaos/ChaosHubWindow.axaml.cs`
   - `CCP.Avalonia/Views/Chaos/ChaosPopText.cs`
   - `CCP.Avalonia/Views/Chaos/ChaosSlotPickerWindow.axaml.cs`
   - `CCP.Avalonia/Views/Chaos/ChaosToyButtonWindow.cs`
   - `CCP.Avalonia/Views/Chaos/ChaosWaveTimerWindow.cs`
3. **`agy/s20-static-brushes-c`** (START `agy/s20-static-brushes-b`): 14 files in `Views/Controls/`:
   - `CCP.Avalonia/Views/Controls/AppSettings/AccountSettingsSection.axaml.cs`
   - `CCP.Avalonia/Views/Controls/Companion/Runtime/WorkshopLibraryCell.axaml.cs`
   - `CCP.Avalonia/Views/Controls/DailyQuestCard.axaml.cs`
   - `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs`
   - `CCP.Avalonia/Views/Controls/FriendsDrawer.Pickers.cs`
   - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`
   - `CCP.Avalonia/Views/Controls/Invites/InvitePanel.cs`
   - `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`
   - `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs`
   - `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs`
   - `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs`
   - `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs`
   - `CCP.Avalonia/Views/Controls/SectionTabStrip.Help.cs`
   - `CCP.Avalonia/Views/Controls/SectionTabStrip.cs`
4. **`agy/s20-static-brushes-d`** (START `agy/s20-static-brushes-c`): 6 files in `Views/Features/` + `Views/Overlays/`:
   - `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs`
   - `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`
   - `CCP.Avalonia/Views/Overlays/ChasterBookedPop.cs`
   - `CCP.Avalonia/Views/Overlays/GazeDebugCursor.cs`
   - `CCP.Avalonia/Views/Overlays/KnockCard.cs`
   - `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs`
5. **`agy/s20-static-brushes-e`** (START `agy/s20-static-brushes-d`): 15 files in `Views/Dialogs/`, `Views/Tabs/`, `Views/Windows/`:
   - `CCP.Avalonia/Views/Dialogs/VaultGateDialog.cs`
   - `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml.cs`
   - `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml.cs`
   - `CCP.Avalonia/Views/Tabs/BlinkTrainerTabView.axaml.cs`
   - `CCP.Avalonia/Views/Tabs/ChasterTabView.Calendar.cs`
   - `CCP.Avalonia/Views/Tabs/ChasterTabView.Ladder.cs`
   - `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`
   - `CCP.Avalonia/Views/Tabs/QuestsTabView.StreakFix.cs`
   - `CCP.Avalonia/Views/Tabs/RemoteControlTabView.axaml.cs`
   - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`
   - `CCP.Avalonia/Views/Windows/EmiCodexWindow.axaml.cs`
   - `CCP.Avalonia/Views/Windows/EmiDesk/EmiChannels.Browsing.cs`
   - `CCP.Avalonia/Views/Windows/LauncherMediaDialog.cs`
   - `CCP.Avalonia/Views/Windows/MainShellWindow.DescentFuse.cs`
   - `CCP.Avalonia/Views/Windows/WelcomeShow/FirstShowEffects.cs`
