# Swarm Report — `agy-rescout`

- **Date:** 2026-11-29
- **Base (`agy/base` / `origin/sync/73-linux`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- **Fork:** `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Budget:** Stopped after 6/6 finished, verified, pushed rows.
- **Lane Wiki:** `lane-wiki/` (including `lane-wiki/retro.md` on the worst worker session, `Worker shell-lab`).

## Row Results

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
|---|---|---|---|---|---|---|
| `barks-wpf-b` | `agy/rescout-barks-wpf-b` | `a16bd4076e55fd43b784459a4cb1c42afaaeecf7` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub`; retired closed `#3272/#3998/#4011/#4312/#5375/#5448`, kept WPF delegation, Chaos narrator gate, v2 routing (`#5715/#5974`), DtRH (`#5132`), and 2 free Core candidates. |
| `shell-awareness` | `agy/rescout-shell-awareness` | `4df67177d4149991279f1e7fdd062f4ec2de774c` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub`; retired closed `#5326/#3554/#3707/#3906/#4029/#5207/#5219`, tracked OCR (`#5288/#5231/#5294`), highlight filter (`#5805`), avatar comments (`#5359/#5948`), v2 wiring (`#5715/#4300/#5974`), and 1 free `KeywordPanel` sync candidate. |
| `shell-app-startup` | `agy/rescout-shell-app-startup` | `d9179bd7b5244507e1f9e75c39307f530d54857c` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub`; retired stale EMI Desk bus, launch migrations (`#5632`), crash net (`#4540`), haptics/descent (`#3288`), Vosk, 8/12 `CoreModsHooks`; kept 6 real open groups (`#5949/#5108/#5432/#5770-#5773/#5181/#5221/#5715/#4300/#5911/#5912`) and 5 free candidates. |
| `shell-exclusives` | `agy/rescout-shell-exclusives` | `d5b7e892a7fe68032d673f4dc8f929d4d2bcfac5` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub`; retired all stale vault chrome/flair/PlansMode claims (`RetintVaultChrome`, `VaultMotes`, `PremiumSpark`, 14/17 doors landed); only Back Room (`#3553`), Goon (`#5489/#5947`), and Arcademy (`#5770`+) hosts remain open; 0 free candidates. |
| `shell-keyword-triggers` | `agy/rescout-shell-keyword-triggers` | `bcc76322097bb874ecef545bd280d5e49f7d8041` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub`; confirmed clipboard (`CheckTextForMatches` uncalled in WPF) and `ExtendSessionAction` are non-gaps; kept OCR (`#5288/#5231`), `#5805`, `#5359/#5948`, plus 4 free unblocked candidates. |
| `shell-lab` | `agy/rescout-shell-lab` | `8ef61dffae1dc60cdf7c86fe89c10ba0c075d004` | done | `docs/avalonia-parity.html` (1 line) | `avalonia_docs.bad_lines` (1/1 pass), `test-plan-coverage.sh` (494/494 pass) | Row stays `stub` after 21-method WPF `MainWindow.Lab.cs` audit; open items are Back Room (`#3553`), Arcademy (`#5770`), Bureau, dose consent (`#4061`), dev preview, Win32 live check/hook teardown, and 2 free candidates. |
| `shell-lab-tab` | `agy/rescout-shell-lab-tab` | — | skipped | — | — | Skipped: 6-row lane budget reached. |
| `shell-audio-playback-devices` | `agy/rescout-shell-audio-playback-devices` | — | skipped | — | — | Skipped: 6-row lane budget reached. |
| `shell-webcam` | `agy/rescout-shell-webcam` | — | skipped | — | — | Skipped: 6-row lane budget reached. |
| `views-tab-discord` | `agy/rescout-views-tab-discord` | — | skipped | — | — | Skipped: 6-row lane budget reached. |
| `views-tab-settings` | `agy/rescout-views-tab-settings` | — | skipped | — | — | Skipped: 6-row lane budget reached. |
| `chaos-effect-banner` | `agy/rescout-chaos-effect-banner` | — | skipped | — | — | Skipped: 6-row lane budget reached. |

## Free Code Gap Candidates (<200 LOC, Unblocked, No Open PR)

Found during rescouting and intentionally left uncoded per docs-only task rules:

1. **`barks-wpf-b` — Add `"LockdownConscript"` to `BarkEngine.WhisperExemptTriggers` (~15 LOC + test):** WPF `ConditioningControlPanel/Services/Companion/BarkService.cs:114,1668` exempts `LockdownConscript` from the whisper gate; `CCP.Core/Services/Bark/BarkEngine.cs:37` exempts it from global gap but `:42-46` omits it from `WhisperExemptTriggers`.
2. **`barks-wpf-b` — Allow `DispatchIdleCore` dry-run commit without a mouth (~20 LOC + test):** `CCP.Core/Services/Bark/BarkEngine.cs:274` guards `if (!fire || Speak == null)` instead of `(!DryRun && Speak == null)` as in `Raise` (`:233`) and WPF `BarkService.cs:1165,1196`.
3. **`shell-awareness` — Sync `KeywordPanel` inside `AwarenessTabView.SyncAwarenessTabUi()` (~10–30 LOC + test):** WPF `ConditioningControlPanel/MainWindow/MainWindow.Awareness.cs:107` calls `SyncKeywordRescuePanelUi()`; `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml.cs:125-184` omits `KeywordPanel?.SyncFromSettings()`, leaving `HasAccess`-gated OCR detail stale on tab re-show (`:115`) and entitlement change (`MainShellWindow.Patreon.cs:108`).
4. **`shell-app-startup` — Seed `CoreModsHooks.RefreshVoiceLineIndex` (~15 LOC + test):** WPF `ConditioningControlPanel/App.xaml.cs:370` (`CompanionPhraseService.cs:408`); unseeded in `CCP.Avalonia/App.axaml.cs:552-580` despite `CCP.Core/Services/Companion/CompanionVoiceLines.cs:38,58` already existing.
5. **`shell-app-startup` — Seed `HapticService.EmiDeskFire` before `AutoConnectOnStartupAsync` (~10 LOC + test):** WPF `ConditioningControlPanel/App.xaml.cs:3376` runs before `:3434`; Avalonia wires it at `CCP.Avalonia/App.axaml.cs:1757` (`EmiDeskService.AppMoments.cs:39`) after `:1281`.
6. **`shell-app-startup` — Call `ChaosCrashSentinel.Clear()` in `App.OnDesktopExit` (~5 LOC + test):** WPF `ConditioningControlPanel/App.xaml.cs:6571` clears both crash sentinels; `CCP.Avalonia/App.axaml.cs:2103` clears only `EngineCrashSentinel` while `:1067` consumes `ChaosCrashSentinel`.
7. **`shell-app-startup` — Defer Vosk `CoreSpeech.IsAvailable` warm-up off UI thread at `ApplicationIdle` (~20 LOC + test):** WPF `ConditioningControlPanel/App.xaml.cs:4191-4205`; `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs:119` probes synchronously on `Opened`.
8. **`shell-app-startup` — Seed `EmiNames.TargetLabelProbe` and clear `SecretStore._cache` on exit (~10 LOC + test):** WPF `ConditioningControlPanel/App.xaml.cs:398,6785-6786`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiTargets.cs:33` and `CCP.Avalonia/Platform/SecretStore.cs:23`.
9. **`shell-keyword-triggers` — Wire `BrainDrainMeltPayload` in `App.FireChaosPayload` (~10 LOC + ~25 LOC test):** `CCP.Avalonia/Platform/KeywordTriggerHead.cs:666-671` fires `new BrainDrainMeltPayload().Fire()`, which falls through to `"no effect runner on this head yet"` in `CCP.Avalonia/App.axaml.cs:603-665,1153` even though `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:38-74,133` already renders `BrainDrainMelt` (WPF `EffectPayloadFiring.cs:20,71-102`).
10. **`shell-keyword-triggers` — Gate `CheckOcrWords` on paused sessions via `ShouldListen` (~3 LOC + ~20 LOC test):** `CCP.Avalonia/Platform/KeywordTriggerHead.cs:424` checks only `!IsActive || !HasAccess`, missing the `ShouldListen` paused-session gate used at `:352` and WPF `KeywordTriggerService.cs:55-67,745`.
11. **`shell-keyword-triggers` — Fix voice `keyword_on` to resume OCR after `keyword_off` (~5 LOC + test):** `CCP.Avalonia/Views/Windows/MainShellWindow.VoiceCommands.cs:151-158` stops `_ocr` via `KeywordTriggerHead.Stop()` (`:78`) on `keyword_off` but `keyword_on` gates on `HasKeyboardInput` and omits `SyncOcr()` (WPF `AutonomyService.VoiceCommandHost.cs:95-96`).
12. **`shell-keyword-triggers` — Subscribe `KeywordTriggerFired` in `BarkHead.WireSources` (~5–10 LOC + test):** `CCP.Avalonia/Platform/BarkHead.cs:57-130` wires only the reverse 8 s echo mute (`:44-46`), never raising `"KeywordTriggerFired"` (`keyword`, `kw_effect`) like WPF `BarkService.cs:757-761`.
13. **`shell-lab` — Catch `GameWindow.Launch(FypId)` exceptions with `MessageDialog` (~15 LOC + test):** WPF `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs:250-255`; `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:171` and `CCP.Avalonia/Views/Windows/EmiDesk/EmiTargets.cs:88` leave unexpected launch exceptions uncaught.
14. **`shell-lab` — End-to-end `LockdownService.RestartTimer` -> shell readout regression test (~25 LOC):** Hooks exist (`LockdownTabView.axaml.cs:94`, `MainShellWindow.Lockdown.cs:88,95`, `PossessionDirector.cs:747-770` -> `MainShellWindow.Possession.cs:562-567`), but zero tests in `Tests/CCP.Avalonia.Tests/` currently invoke `RestartTimer`.

*(Row `shell-exclusives` yielded 0 free <200 LOC candidates; its only 3 open gaps are the full WebView hosts for Back Room `#3553`, Goon `#5489/#5947`, and Arcademy `#5770`+.)*

## Skipped Rows

All 6 remaining rows were skipped because the lane reached its budget of **6 finished rows**:
- `shell-lab-tab` (`agy/rescout-shell-lab-tab`) — budget reached (6/6 finished).
- `shell-audio-playback-devices` (`agy/rescout-shell-audio-playback-devices`) — budget reached (6/6 finished).
- `shell-webcam` (`agy/rescout-shell-webcam`) — budget reached (6/6 finished).
- `views-tab-discord` (`agy/rescout-views-tab-discord`) — budget reached (6/6 finished).
- `views-tab-settings` (`agy/rescout-views-tab-settings`) — budget reached (6/6 finished).
- `chaos-effect-banner` (`agy/rescout-chaos-effect-banner`) — budget reached (6/6 finished).

## Tests That Already Failed on `agy/base`

- **Deterministic docs validators run on `agy/base` (`ab1886865d`):**
  - `avalonia_docs.bad_lines`: **0 failures** (`avalonia_docs bad_lines OK`).
  - `bash .github/scripts/test-plan-coverage.sh`: **0 failures** (`Test plan coverage: 494 distinct ledger IDs have steps or render-only notes.`).
- **`dotnet test`:** Not executed because all 6 finished rows were docs-only (`docs/avalonia-parity.html`, zero C# files modified).

## Retrospective Highlight (`lane-wiki/retro.md`)

Retrospective ran on `Worker shell-lab` (worst session: 7 first-pass verifier findings on `82a541f162` -> `8ef61dffae`) and across all 6 rows. Key finding: prose PR-verification rules (`gh pr view --json ...,body,files`) dropped PR misattributions from **2/3** in Wave 1 to **0/3** in Wave 2, whereas prose line-range rules failed (**6/6** rows needed a fix round, including a `view_file` EOF+1 trap on `BureauHostService.cs:31-556`). Top recommendation (P0): add a `--check-citations` mechanical check to `.github/scripts/avalonia_docs.py` (missing paths, bare ambiguous basenames, EOF bounds, blank-line endpoints, WPF Ported-vs-Open overlaps, closed PRs).
