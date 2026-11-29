# Swarm Report: `agy-rescout-2`

- Date: 2026-11-29
- Base commit (`agy/base`, `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- Remote fork: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Scope: 6 docs-only rescout rows in `docs/avalonia-parity.html` (all 6 verified independently by separate verifier agents and pushed to `fork`; lane wiki + retro included in `lane-wiki/`).

## Row Summary

| row id | branch | pushed commit SHA | status | files changed | test name (pass/fail) | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `shell-lab-tab` | `agy/rescout-shell-lab-tab` | `1843069929e13e810149991984bef9621c2b94b7` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; gaze-lock attractor, drift hook lifecycle, zoom refine, and Wayland Quick Recal closed; 5 open gaps (`#5646`, `#5804`, `#5904`, `WebcamActivePill_Click` `GazeFocus.Stop()`, six-blink missing hosts, Wayland/live hardware). |
| `shell-audio-playback-devices` | `agy/rescout-shell-audio-playback-devices` | `94d70af018b5f16f7c33c703b8db81db003474e2` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; browser-video-session forced exclusion OR and core audio trace closed; 3 open gaps (output-failure breaker / endpoint recovery, `duck`/`quiz-drone`/startup diagnostics, Windows-desk verification; `#5903` noted). |
| `shell-webcam` | `agy/rescout-shell-webcam` | `a140beb08d7a3fe6603f83c816cfee5e8f119e43` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; Windows MF fallback, capture ladder, debug cursor lock tint, tongue bark, and false sensitivity claim closed; 5 open gaps (`#5804`, `#5904`, `#5646`, ONNX ETW init latch, live camera/Windows desktop). |
| `views-tab-discord` | `agy/rescout-views-tab-discord` | `65ab36e2b4bd99507e28ad5104978ad2b54f1d18` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; vat, faucet, wardrobe, cosmetics, spiral plate, and customize closed; 4 open gaps (`#5958` Link Discord + 3 unblocked UI/data gaps). |
| `views-tab-settings` | `agy/rescout-views-tab-settings` | `7cafafc377816959754c284c6599afc215fe57df` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; vague premium/mod/live remainder resolved and closed; 6 concrete open gaps (BrainDrain blur overlays, `BrowserDiscovery` dropped `Speak` + webcam dedupe, zoom `#5874`, Deeper layout `#5735`, latent New Year note hook, 4 depth accents + `haptics` tier-1 badge). |
| `chaos-effect-banner` | `agy/rescout-chaos-effect-banner` | `c348481d1418dc876ee9abfdb7426d770ef56b5b` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.py` + `test-plan-coverage.sh` (2 pass, 0 fail; docs-only) | Ledger stays `stub`; all 17 WPF banner callers, `RaiseActive` video re-stacking, throb, darter motion, and Tail-Plug trails closed; 5 open gaps (`#5989` quick-catch + bark, telegraph flare/glow/burst, Pull homing, Spanker darter smack, live desktop). |

## Skipped Rows

None. All 6 assigned rows were unclaimed on `fork`, rescouted, independently verified, and pushed.

## Tests That Already Failed on `agy/base`

None observed. All 6 rows were docs-only (`docs/avalonia-parity.html`), so no `dotnet test` suites were executed; every row passed `.github/scripts/avalonia_docs.py` (`bad_lines == []`, 5 cells, balanced HTML, pure ASCII / zero em or en dashes) and `bash .github/scripts/test-plan-coverage.sh docs/avalonia-parity.html docs/avalonia-test-plan.html` (494 distinct ledger IDs).

## Candidate Free Unblocked Code Gaps (< ~200 lines, not coded)

All candidates below are verified open on `sync/73-linux` (`ab1886865d`), have no open PR, and have no external hardware blocker:

1. **`shell-lab-tab` - Immediate `GazeFocus.Instance.Stop()` on `WebcamActivePill_Click`** (~5 lines + test in `BlinkStopTests.cs`): `CCP.Avalonia/Views/Windows/MainShellWindow.SafetyPills.cs:48-54` vs WPF `ConditioningControlPanel/MainWindow/MainWindow.LabTab.cs:474`. Stops Focus Gaze immediately when clicking the title-bar camera privacy pill instead of waiting on `WebcamTracker.StopAsync()`.
2. **`shell-audio-playback-devices` - Audio diagnostics parity** (~60-100 lines + tests): record `"duck"` caller in `LibVlcAudio.Duck` (`:587`) / `WindowsDucker.Duck` (`:78`) and `"quiz-drone"` in `QuizWindow.StartDrone` (`:1140-1151`) into `RecentSounds.Shared`, plus port `DescribeLibVlcAudioRouting` and `RunStartupDiagnostics` (WPF `AudioService.cs:286-300,490-552,976,1013`, `QuizWindow.xaml.cs:1211`, `App.xaml.cs:2780`).
3. **`shell-audio-playback-devices` - Output-failure circuit breaker + `CoreAudio.IsOutputSuppressedProvider` + `MaxConcurrentOneShots`** (~100-160 lines + pure unit tests): add 5-failure / 30 s circuit breaker and one-shot cap in `LibVlcAudio.cs` and seed `CoreAudio.IsOutputSuppressedProvider` (`CCP.Core/CoreAudio.cs:71-72`, checked at 9 call sites across 7 files; WPF `AudioService.Playback.cs:103-159,203-220,357-394`, `App.xaml.cs:469`). Note: native Windows `IMMNotificationClient` endpoint watcher still needs Windows-desk validation.
4. **`shell-webcam` - Permanent ONNX ETW init failure latch** (~15-25 lines + test in `WebcamTrackerTests.cs`): latch `_modelInitPermanentlyFailed` on `ETW`/`etw_sink` ONNX Runtime init failures in `CCP.Avalonia/Platform/WebcamTracker.cs:379-391` (WPF `WebcamTrackingService.cs:305,824-831,1537-1545`).
5. **`views-tab-discord` - `BtnProfileShare` disabled tooltip** (~1 line + test): add `ToolTip.ShowOnDisabled="True"` to `BtnProfileShare` in `CCP.Avalonia/Views/Tabs/DiscordTabView.axaml:580-591` (WPF `DiscordTabView.xaml:690`).
6. **`views-tab-discord` - `TxtProfileEquippedTitle` down-scaling `Viewbox` + tooltip** (~8 lines + test): wrap `TxtProfileEquippedTitle` in `CCP.Avalonia/Views/Tabs/DiscordTabView.axaml:484-486` with a `StretchDirection="DownOnly"` `Viewbox` and tooltip (WPF `DiscordTabView.xaml:571-578`).
7. **`views-tab-discord` - `TxtProfileNextUp` / `FindNextAchievementName`** (~15 lines + test): populate `TxtProfileNextUp` in `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileCard.cs:166-175` using `CCP.Core/Models/Achievement.cs:68` (WPF `MainWindow.ProfileCard.cs:328-341,357-367`).
8. **`views-tab-settings` - `BrowserDiscovery` `SpeakActionDispatcher` + per-URL webcam prompt dedupe** (~30-60 lines + test in `BrowserDiscoveryTests.cs`): wrap `new BrowserEnhancementDispatcher()` in `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs:109` with `SpeakActionDispatcher` (matching `SettingsTabView.BrowserEnhance.cs:125`) so auto-discovered pages do not silently drop `Speak` effects, and add `_browserWebcamPromptShownForUrl` dedupe (WPF `MainWindow.DeeperTab.cs:218`).
9. **`views-tab-settings` - Mystery tile `"haptics"` tier-1 cleanup** (~5-15 lines + test): remove `"haptics"` from tier 1 in `CCP.Avalonia/Views/Tabs/SettingsTabView.DashboardFx.cs:101-102` (WPF `MainWindow.Presets.cs:1265-1270`).
10. **`views-tab-settings` - Decorative depth accents** (~30 lines XAML): port `BrowserLip`, `BrowserBezel`, `AccountLedgeUp`, and `AccountStripSheen` from WPF `SettingsTabView.xaml:1228,1614,1929,1946` to `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml`.
11. **`chaos-effect-banner` - Darter telegraph flare ring + soft tint glow + darter pop burst** (~60-90 lines + tests): expose telegraph fraction on `AmbientBubble` (`CCP.Core/Services/AmbientBubbles.cs:119,466-467,534`) and render blur-26 tint glow + shrinking telegraph ring in `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:1456-1471,1507-1609` plus `+0.07` / `-0.030` darter pop rates (WPF `BubbleService.cs:3941-3946,4017-4024,5279-5294`). Zero overlap with `#5989`.
12. **`chaos-effect-banner` - The Pull rabbit cursor homing** (~40-60 lines + tests): steer darters toward cursor DIPs when `CursorPullStrength > 0` in `CCP.Core/Services/AmbientBubbles.cs:535-558` and `BubbleOverlay.cs` (WPF `BubbleService.cs:4034-4050`).
13. **`chaos-effect-banner` - The Spanker darter smack wiring** (~80-120 lines after `#5989` lands, or ~150 lines standalone): wire `SpankerActive` / `SpankGrowFactor` (`ChaosRunEffects.cs:60`, `ChaosRunHost.cs:566-573`) so clicking/sweeping a darter smacks it instead of calling `OnDarterCaught` (WPF `BubbleService.cs:4082-4083,4838,4899-4926`). Best sequenced after `#5989` to reuse its `AmbientBubble.Spank` / `BubbleOverlay.StepSweeperSweeps`.

## Notes on Concurrent Open PRs

- `#5958` (`s21-discord-tab-a` -> `sync/73-linux`) edits `views-tab-discord` in `docs/avalonia-parity.html` and proposes flipping it to `wired`; merging both will need a 1-line conflict resolution keeping the 3 unblocked gaps (candidates 5-7 above) until they land.
- `#5989` (`agy-chaos-field-fx` -> `sync/73-linux`) closes `chaos-effect-banner` open gap (1) (darter quick-catch active clock + `ChaosDarterCaught` bark) and adds `AmbientBubble.Spank` / `BubbleOverlay.StepSweeperSweeps` for GG sweepers.
- `#5646`, `#5804`, `#5904` track shared webcam/lab-tab gaps (`CameraHeldOff`, post-shutdown start guard, off-UI-thread device scan).
- See `lane-wiki/retro.md` for the full retrospective on the worst worker session (`shell-lab-tab`) and cross-lane verification friction (4 of 6 rows caught by independent verifiers and fixed prior to push).
