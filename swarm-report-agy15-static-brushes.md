# Swarm Report: agy15-static-brushes

Base commit: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local branch `agy/base`).
Stack: `sync/73-linux` -> `agy/s20-static-brushes-a` -> `agy/s20-static-brushes-b` -> `agy/s20-static-brushes-c` -> `agy/s20-static-brushes-d` -> `agy/s20-static-brushes-e`.

## Summary Table

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| s20-static-brushes-a | `agy/s20-static-brushes-a` | `dcdc122580d27ab0ae3c84d51598775fa6f74b3a` | done | 10 (`+187/-84`, 271 lines) | `StaticBrushThreadTests.PartA_ControlsAndSuper_StaticBrushesReadOffDispatcherThenRenderedOnDispatcher` (1/0; 14/0 with `SuperBoxTests` and `SuperCornerTileTests`) | Controls, Super, Billboard, Possession; also deferred `WheelArtView` static `Drawing`/`Geometry` to lazy UI-thread properties; 0 mutated static brushes left. |
| s20-static-brushes-b | `agy/s20-static-brushes-b` | `6b074a4feeb8963485f13f6cb11e7284c603b749` | done | 14 (`+117/-53`, 170 lines) | `StaticBrushThreadTests.PartB_HelpLoopsAndChaos_StaticBrushesReadOffDispatcherThenRenderedOnDispatcher` (2/0 cumulative) | HelpLoops scenes (7 files), `LoopPalette.Solid`/`Accent` narrowed to `IImmutableSolidColorBrush`, Chaos views (5 files), and lazy `IntensityRampLoop` `StreamGeometry` curves; 0 mutated static brushes left. |
| s20-static-brushes-c | `agy/s20-static-brushes-c` | `77da1869175b4d77f497942b07162b50286f4f32` | done | 17 (`+86/-40`, 126 lines) | `StaticBrushThreadTests.PartC_ViewsControls_StaticBrushesReadOffDispatcherThenRenderedOnDispatcher` (3/0 cumulative; 19/0 with `FriendsRequestParityTests` and `FriendsDrawerHoverTests`) | All 14 `Views/Controls/` files (56 static brushes) converted; widened 3 `Assert.IsType<SolidColorBrush>` assertions on `FriendsDrawer.Hover` to `ISolidColorBrush`; 0 mutated static brushes left. |
| s20-static-brushes-d | `agy/s20-static-brushes-d` | `62149baddcff95f52794f124d1f7ab81b08b4aff` | done | 7 (`+145/-53`, 198 lines) | `StaticBrushThreadTests.PartD_FeaturesAndOverlays_StaticBrushesReadOffDispatcherThenRenderedOnDispatcher` (4/0 cumulative; 45/0 with overlay suites) | All 6 `Views/Features/` and `Views/Overlays/` files including `BubbleOverlayWindow.TintCache`, `ShieldPen` (`ImmutableDashStyle`), `ChaosShine`, and `GazeDebugCursor.BloomColor` (`IRadialGradientBrush`); 0 mutated static brushes left. |
| s20-static-brushes-e | `agy/s20-static-brushes-e` | `617acf023ac9614c8496b88be51dea854628028b` | done | 16 (`+125/-77`, 202 lines) | `StaticBrushThreadTests.PartE_DialogsTabsAndWindows_StaticBrushesReadOffDispatcherThenRenderedOnDispatcher` (5/0 cumulative; 11/0 with `LobbyDepthSeamTests` and `EmiGlassBrowsingTests`) | Remaining 15 files in `Views/Dialogs/`, `Views/Tabs/`, and `Views/Windows/`; 0 mutated static brushes left; completes all 56 mutable-static files in `CCP.Avalonia`. |

## Skipped Rows

None. All 56 files in `CCP.Avalonia` containing mutable static `SolidColorBrush`, `Pen`, `LinearGradientBrush`, `RadialGradientBrush`, or `DashStyle` fields were converted across the 5 stacked branches.

Pre-checks and exclusions noted during scoping:
- Verified against `Avalonia 12.2.0` (`Avalonia.Base.dll`) that `Brush.Parse(...)`, `Brushes.*`, and `DashStyle.Dash` already return immutable instances (`ImmutableSolidColorBrush` / `ImmutableDashStyle`, not `AvaloniaObject`), so 8 files whose static brushes only call `Brush.Parse(...)` (`DisplayNameDialog.axaml.cs`, `PostCodeDialog.cs`, `ProfileCustomizeDialog.axaml.cs`, `WardrobeEditorDialog.axaml.cs`, `AchievementsTabView.axaml.cs`, `EmiChannels.Shop.cs`, `EmiChannels.Wrong.cs`, `FeatureSettingsPopup.axaml.cs`) required no edits.
- Checked PR #6218 (`avalonia-port/agy-s16-ci-shard3-thread`): test-side fix only (`SuperCornerTileTests.cs`, `SuperBoxTests.cs`), explicitly left static brushes mutable.
- Checked the 100 latest open PRs for file overlaps: PR #6149 (`FriendsDrawer.cs`, `FriendsDrawer.Feed.cs`) and PRs #6139/#6146 (`QuestsTabView.Quests.cs`) touch those files for unrelated UI features, not static brushes.
- No static brush or pen in the 56 converted files is mutated or animated after creation. Instance brushes that are mutated (`ChasterRailChip` instance brushes, `StudioTabView.ChipHueWashBrush` and `TilePlateBrush`) were left untouched.
- Existing static fields that already store immutable values via `.ToImmutable()` (`BillboardVectorArt.cs`, `LoopFrame.cs`, `ScreenOcrLoop.cs`, `LockTitle.cs`, `TakeoverAnnouncerOverlay.cs`, `EmiFace.cs`) were left untouched as already immutable.

## Tests That Already Failed on `agy/base`

No pre-existing test failures were observed on `agy/base` in the filtered suites we ran (`SuperBoxTests`, `SuperCornerTileTests`, `FriendsRequestParityTests`, `FriendsDrawerHoverTests`, `GazeDebugCursorLockTintTests`, `BubbleChaosShineTests`, `ChasterBookedPopTests`, `KnockCardTests`, `SpeakCueOverlayTests`, `LobbyDepthSeamTests`, `EmiGlassBrowsingTests`). As documented in PR #6218, `SuperBoxTests` and `StudioRackFxTests` fail intermittently on `agy/base` when `SuperCornerTileTests` runs before them on the xUnit worker thread because `SuperBox.StarOn`/`StarOff` and `SuperCorner` static brushes were mutable; that failure mode is reproduced deterministically by `StaticBrushThreadTests` before each row's fix and passes after.
