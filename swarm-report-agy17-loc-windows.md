# Swarm Report: agy17-loc-windows

Base checkout: `CC-Labs-it/Conditioning-Control-Panel` commit `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`, local branch `agy/base`).
WPF reference: `origin/main` commit `19cf63a29d66d4f54285c4a4170502e4cf887481`.
Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| s21-loc-windows-a | `agy/s21-loc-windows-a` | `5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42` | done | 26 (+243/-54, 297 lines) | `WindowsLocTests` 3/3 pass; `IconGuardTests` 6/6 pass; `OfflineModeShellTests` 3/3 pass | Localized 12 standalone windows and 6 `MainShellWindow` partials using existing 10-language Loc keys (zero JSON edits); lowered `icon-emoji.count` 155 to 154; verified `Ship`. |
| s21-loc-windows-b | `agy/s21-loc-windows-b` | `f1eadb6eab4fa47aaa895caf2cde6b290e500371` | partial | 24 (+251/-32, 283 lines) | `WindowsLocTests` 5/5 pass; `IconGuardTests` 6/6 pass; `HelpVideoWindowTests` and `ModCreatorPanelsTests` 12/12 pass (2 libvlc skipped) | Stacked on `-a`; added 14 new keys across all 10 JSON files for 7 windows plus 14 existing keys in `ModCreatorWindow` partials; verified `Ship`. |

## Remaining Backlog (Why `s21-loc-windows-b` is Marked Partial)

Both pushed branches stayed strictly under the 300 changed-lines cap (`297` and `283` lines including tests and 10-language JSON additions). Remaining hard-coded English windows in `CCP.Avalonia/Views/Windows/` require additional stacked rows because each new key adds 10 JSON lines across `CCP.Core/Localization/Languages/*.json`:
- `LayeredAudioWindow` body copy and picker (9 keys)
- `CornerGifWindow` labels and picker (12 keys)
- `LockCardWindow` voice mode labels (9 keys)
- `BubbleCountResultWindow` feedback prompts (4 keys)
- `ProgramsIntroPopup` body bullets (6 keys)
- `FeatureSettingsPopup` labels and dialogs (13 keys)
- `SessionEditorWindow` feature tooltip descriptions (16 keys, excluding `brain_drain`)
- `Webcam*` windows (`WebcamCalibrationWindow`, `WebcamGazeTrackerWindow`, `WebcamLoadingSplash`, `WebcamQuickRecalWindow`, ~64 keys, skipping PR #6263 line `WebcamCalibrationWindow.axaml:110`)
- `Quiz*` windows (`QuizWindow`, `QuizCategoryEditorWindow`, `QuizReportWindow`, ~26 keys)
- `MainShellWindow` remaining dialogs and voice/takeover status strings (~55 keys)
- `FeatureIntroPopup` intro card prose (~114 keys)
- `ModCreatorWindow` remaining authoring UI (~180+ keys)

## Skipped Rows and Exclusions

No assigned rows were skipped. Within `CCP.Avalonia/Views/Windows/`, the following items were excluded per lane rules and open PR overlap checks:
- `MainShellWindow.axaml` title bar pills (Takeover, Mic, Camera): covered by open PR #6308 (`avalonia-port/agy-s20d-titlebar-pills-loc`) and excluded by brief.
- `MainShellWindow.axaml` chrome/action tooltips (`BtnMinimize`, `BtnMaximize`, `BtnClose`, `BtnInbox`, `BtnRemember`, `BtnStartMenu`, `BtnPauseSession`, `BtnTitleBarBugReport`, `BtnMainHelp`), `MainShellWindow.Inbox.cs`, `MainShellWindow.Remember.cs`, `MainShellWindow.SessionRun.cs`, and `WebcamCalibrationWindow.axaml:110`: covered by open PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`).
- CB excluded areas: `SessionEditorWindow.axaml.cs:260` (`brain_drain`), `ModCreatorWindow.axaml.cs:143` (`Brain Drain`), and all Super, Brain Drain/Undertow, Readable Rows, Live Preview, presets door, pink comfort, and PanelQuiet surfaces.
- Intentionally untranslated or non-user-visible items: `EasterEggWindow.axaml` personal letter, `GoonTestWindow` dev cockpit, `MainShellWindow.Possession.cs` `PossessionTree.Name` (marked untranslated by design in WPF `MainWindow.Possession.cs:603`), `SANDBOX` dev badge, stylized `MOD MANAGER` logo, `A/B/C/D` choice letters, single-character close glyphs, and design placeholders overwritten in constructors.

## Tests That Already Failed on `agy/base`

- `CCP.Avalonia.Tests.SplashStartupTests.StartupThatPumpsThenBlocksStillAcknowledgesRelaunches`: failed on clean `agy/base` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`) with `The acknowledged relaunch was never shown.` (`SplashStartupTests.cs:144`, duration 23 s). Unrelated `SingleInstance.Claim` IPC relaunch timing failure; does not instantiate `SplashScreen`.
- `HelpVideoWindowTests` (2 libvlc clip tests): skipped on this devbox because native `libvlc` is not installed.
