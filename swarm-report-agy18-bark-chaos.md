# Swarm Report: agy18-bark-chaos

- Date: 2026-12-06
- Base checkout (`agy/base`): `4e4439da962592d6ec9605fe71f19edbcde23a48` (`origin/avalonia-port/agy-s14-remote-bark-triggers`)
- WPF spec reference commit (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- Completed: 5 of 5 rows verified and pushed to `fork` (`https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`)

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| `s16-bark-video-sources` | `agy/s16-bark-video-sources` | `dc3cd35c0d6034464f93d6649cb37f52cc52b74b` | done | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs`, `docs/avalonia-parity.html` (+87/-1) | `CompanionBarkHeadTests` (52 passed / 0 failed) | Wired `CoreEngine.Video` `VideoAboutToStart`, `VideoStarted`, `VideoEnded` into `BarkHead.WireSources` and `EmiBarkBridge` (`BarkService.cs:690-699`). |
| `s16-bark-tutorial-completed` | `agy/s16-bark-tutorial-completed` | `c78b1312ffda96dbdd15f78a17b256cbdde12d53` | done | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs`, `docs/avalonia-parity.html` (+41/-1) | `CompanionBarkHeadTests` (53 passed / 0 failed) | Wired `TutorialHead.Service.TutorialCompleted` into `BarkHead.WireSources` (`BarkService.cs:939-941`); rebase after `s16-bark-video-sources`. |
| `s16-deeper-save-achievements` | `agy/s16-deeper-save-achievements` | `1f1d962e21e14e3670984a0e88f31784c84bb416` | done | `CCP.Core/Services/Progression/AchievementEngine.cs`, `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs`, `Tests/CCP.Core.Tests/AchievementEngineTests.cs`, `Tests/CCP.Avalonia.Tests/DeeperEditorParityTests.cs` (+87/-0) | `AchievementEngineTests` (31 passed / 0 failed); `DeeperEditorParityTests` (11 passed / 0 failed) | Wired `DeeperEditorWindow.SaveToAsync` to `TrackEnhancementSaved` for `not_a_video_editor` and `mad_scientist` (`GamificationBridge.cs:79,441-469`); rebase with `#6152`. |
| `s16-chaos-skia-shared-host` | `agy/s16-chaos-skia-shared-host` | `29037faea7f412c74329e1c283b14e7c43c3e254` | done | `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs`, `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs` (+265/-19) | `ChaosSkiaFxOverlayTests` (13 passed / 0 failed) | Hosted `ChaosSkiaFxOverlay` on `SharedOverlayHost` at `CompositorLayers.Fx` (120) with `EnsureCreated()` hide-if-visible; `SharedOverlayHost.cs` untouched. |
| `s16-chaos-keydown-fallback` | `agy/s16-chaos-keydown-fallback` | `85f610195282cf16c3c376577ba0afba6d37aed6` | done | `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs` (+223/-9) | `ChaosRunHostTests` (109 passed / 0 failed) | Added non-swallowing Tunnel `KeyDown` fallback when no global hook is active, with panic-key precedence (`ChaosModeService.cs:2523-2548,2656-2678`). |

## Safety Path Red-Before-Fix Proofs

- **Row 4 (`s16-chaos-skia-shared-host`, close safety path):**
  - Pre-fix run of `ChaosSkiaFxOverlayTests`: 3 failed, 10 passed, 13 total.
  - `ChaosStopReleasesFxLease` (`chaos-stop-releases-fx-lease`) failed with `Assert.Single() Failure: The collection was empty` at `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs:626`.
  - `EnsureCreatedHidesVisibleOverlayWithoutDroppingSharedStage` failed with `Assert.False() Failure / Expected: False / Actual: True` at `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs:747`.
  - `SharedHostRendersAtFxLayerAndFallsBackWhenUnifiedHostOffOrRefused` failed with `Assert.Empty() Failure: Collection was not empty` at `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs:688`.
  - Post-fix verified run: 13 passed, 0 failed, 13 total.
- **Row 5 (`s16-chaos-keydown-fallback`, input and panic safety path):**
  - Pre-fix run of `No_hook_keydown_fires_toy_and_panic_key_still_wins`: 1 failed, 0 passed, 1 total.
  - Failed with `Assert.Equal() Failure: Values differ / Expected: 20 / Actual: 0` at `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs:2537` (pressing `Key.Q` on `Overlay` without a global hook left `vibe.CooldownRemainingSec == 0`).
  - Intermediate run after adding `OnFallbackKeyDown` also caught a pre-existing `CoreSettings.HasProvider` guard bug at `ChaosRunHostTests.cs:2527` (`Expected: 0 / Actual: 20` on `PanicKey = "Q"` collision), fixed by reading `CoreSettings.Current` directly.
  - Post-fix verified run (`ChaosRunHostTests`): 109 passed, 0 failed, 109 total.

## Skipped Rows

None. All 5 assigned rows were free on `fork`, verified not already implemented in any open PR listed or touching the target files, implemented, independently verified, and pushed.

## Tests That Already Failed on `agy/base`

None observed in the filtered test classes run for this lane (`CompanionBarkHeadTests`, `AchievementEngineTests`, `DeeperEditorParityTests`, `ChaosSkiaFxOverlayTests`, `ChaosRunHostTests`). All pre-existing tests in these classes passed on their respective START refs.

## Lane Wiki and Retrospective

Full dated row logs, open PR snapshot, environment lessons (including `--disable-build-servers` with `flock /tmp/dotnet.lock`), and the session retrospective (`lane-wiki/retro.md`) are included alongside this report in `lane-wiki/`.
