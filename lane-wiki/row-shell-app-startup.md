# Row `shell-app-startup` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-shell-app-startup` @ `d9179bd7b5244507e1f9e75c39307f530d54857c`
- **Status:** `stub` (verified PASS by `Verifier shell-app-startup` after 1 fix round)
- **Worker friction:** Initial commit (`19112099cc`) cited `#5948, #5974` instead of `#5715, #4300` for AwarenessV2 observer wiring, swept already-ported `WPF App.xaml.cs:462` (`BugReportService.SessionLogFile`) into `:455-462`, and used bare `AvatarPortraitLoader.cs:21`. Caught by verifier; fixed in `d9179bd7b5`.

## Key Stale Claims Retired
- EMI Desk moment bus (`EmiDeskService.Speech.cs:39`, `MainShellWindow.StartStop.cs:27`, `EmiDeskService.AppMoments.cs:35-48`), launch migrations (`#5632` merged), haptics playback-time/audio-sync (`#3288` merged), descent speech, Vosk speech (`PulseMicSource.Seed`), crash net (`#4540` merged), 8/12 `CoreModsHooks`, and hotkeys are all landed on `ab1886865d`.

## Open Gaps Remaining on `ab1886865d`
1. Legacy personality migration (`PersonalityService.MigrateFromLegacy` — open `#5949`, `#5108`).
2. EMI `premiumTeaseSeen` on tier denial (open `#5432`), `HapticService.EmiDeskFire` startup-order race, unseeded `EmiNames.TargetLabelProbe` / `EmiNudgeWorld.QuietProbe`.
3. Remaining `CoreModsHooks`: `RefreshVoiceLineIndex` (free) and `CloseArcademyHost` (blocked on Arcademy `#5770`–`#5773`).
4. Sherpa-ONNX wake-word host (open `#5181`, `#5221`) + off-UI `ApplicationIdle` Vosk warm-up.
5. Crash flight recorder / `VideoDiag` / `UiHangWatchdog` (`WPF App.xaml.cs:455-461,2469,2479-2493,6172,6209`).
6. Awareness v2 routing/media watcher (`#5715`, `#4300`), Dares wiring (`#5911`, `#5912`), `ChaosCrashSentinel.Clear()` on clean exit, plus `ProgramRewardService`, `RainPackStore.Sweep`, Arcademy/BackRoom exit flushes, Windows-only update/asset/session-ending hooks.

## Free Code Gap Candidates (<200 LOC)
1. Seed `CoreModsHooks.RefreshVoiceLineIndex` in `CCP.Avalonia/App.axaml.cs:552-580` (~15 LOC + test; WPF `App.xaml.cs:370`, `CompanionPhraseService.cs:408`).
2. Seed `HapticService.EmiDeskFire` before `AutoConnectOnStartupAsync` (`App.axaml.cs:1276-1281` vs `:1757`; ~10 LOC + test; WPF `App.xaml.cs:3376,3434`).
3. Call `ChaosCrashSentinel.Clear()` in `App.OnDesktopExit` (`App.axaml.cs:2103`; ~5 LOC + test; WPF `App.xaml.cs:6571`).
4. Defer Vosk `CoreSpeech.IsAvailable` warm-up off UI thread at `ApplicationIdle` before `RefreshVoiceInputModes()` (`MainShellWindow.Autonomy.cs:119`; ~20 LOC + test; WPF `App.xaml.cs:4191-4205`).
5. Seed `EmiNames.TargetLabelProbe` & clear `Platform/SecretStore.cs:23` `_cache` on exit (~10 LOC + test; WPF `App.xaml.cs:398,6785-6786`).
