# Verification Verdicts — `agy3-scout4` (2026-11-29)

All 16 rows audited on `agy/base` (`ab1886865d`) against `origin/main` (`3e548931`) and 558 open PRs, then independently spot-checked by `scout-verifier` across 4 waves.

| Wave | Row ID | Verdict | Changes Applied After Verification |
|---|---|---|---|
| 1 | `chaos-dvd-overlay` | **PASS** | None (2 FREE, 2 TAKEN) |
| 1 | `chaos-hud-window` | **NEEDS_FIX** | Dropped dead-code FREE #3 (`ChaosHudWindow.RaiseToTopmost()`, 0 callers on `agy/base`). Final: 2 FREE, 3 TAKEN. |
| 1 | `ctrl-ambient-fx-canvas` | **NEEDS_FIX** | Split FREE #3 (`PanelQuiet`) into Part 3A (additive properties/hooks) & Part 3B (migrate 12 non-panel/launcher callers + flip `AllowAmbientLoops`); added `s19-panel-quiet`/`#5671`/`#5871` notes. Final: 4 FREE, 1 TAKEN. |
| 1 | `feat-companion-ai-cloud-chat` | **PASS** | Added non-blocking `_avatarSetsClosed` guard tip on FREE #2. Final: 2 FREE, 6 TAKEN, 1 SKIPPED. |
| 2 | `feat-leash` | **PASS** | Deduplicated `MainShellWindow.TabHistory.cs` & `StartupLadder.IsModalUp` into `shell-tab-navigation` FREE #2 (Wave 3 verifier note). Final: 6 FREE, 4 TAKEN. |
| 2 | `game-race` | **NEEDS_FIX** | Omitted `mediaOrigin = "https://ccp.assets"` from FREE-4 (loopback `WebAssetServer` trap); noted `App.FireChaosPayload` missing `AudioPayload` runner in FREE-6 (incl. audio-duck safety note). Final: 10 FREE, 7 TAKEN. |
| 2 | `shell-ambient-fx` | **PASS** | None (0 FREE, 1 TAKEN `#5965`). |
| 2 | `shell-deeper-tab` | **NEEDS_FIX** | Retargeted dead `BtnDeeper_Click` (0 callers) in FREE #3 to live `MainShellWindow.TabNavigation.cs:324` (`case "deeper"`). Final: 3 FREE, 4 TAKEN, 1 SKIPPED. |
| 3 | `shell-marquee` | **PASS** | None (2 FREE, 4 TAKEN). |
| 3 | `shell-quests-tab` | **NEEDS_FIX** | Dropped dormant 0-caller FREE-3 (`ReportCommandIssued`, also corrected WPF citation `RemoteControlService.cs:35-47`) and compile-time-disabled FREE-4 (`UiEnabled = false`). Final: 2 FREE, 6 TAKEN. |
| 3 | `shell-tab-navigation` | **PASS** | Owns all 3 `TabHistoryStep` guards + `StartupLadder.IsModalUp` (deduplicated vs `feat-leash` FREE-1). Final: 2 FREE, 5 TAKEN. |
| 3 | `sparkles-claim` | **PASS** | None (1 FREE, 5 TAKEN). |
| 4 | `views-companion-chat-threshold` | **PASS** | None (0 FREE, 6 TAKEN; cross-row `V2/ConversationPageVm.OpenLink` owned by `feat-companion-ai-cloud-chat`). |
| 4 | `views-tab-available-subjects` | **PASS** | None (1 FREE, 5 TAKEN/upstream-blocked). |
| 4 | `views-tab-lockdown` | **PASS** | Added non-blocking `xmlns:rows` / `Width="160"` implementer notes on FREE #2. Final: 2 FREE, 8 TAKEN. |
| 4 | `win-feature-intro` | **PASS** | Added non-blocking capture-`shell`-before-`TryClose()` tip on FREE #1. Final: 2 FREE, 4 TAKEN, 1 SKIPPED. |

**Quality trend:** Wave 1 (2/4 PASS) -> Wave 2 (2/4 PASS) -> Wave 3 (3/4 PASS) -> Wave 4 (**4/4 PASS**) after ingesting verification lessons into [lessons.md](lessons.md).
**Total verified FREE candidates across all 16 rows:** **41** (all `<= 300` est. lines, deduplicated across rows, zero owner-area violations).
