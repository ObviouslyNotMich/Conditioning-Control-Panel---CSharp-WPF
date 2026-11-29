# Row `shell-keyword-triggers` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-shell-keyword-triggers` @ `bcc76322097bb874ecef545bd280d5e49f7d8041`
- **Status:** `stub` (verified PASS by `Verifier shell-keyword-triggers` after 1 fix round)
- **Worker friction:** Initial commit (`301473b396`) omitted `:532-552` in `KeywordTriggerHead.cs` (where `QuestCredit`/`Haptic`/`AddXp`/`ChasterBook` live), swept ported OCR logic into Open (2) `:431-474`, and missed 2 real unblocked WPF gaps (voice `keyword_on` OCR resume bug & missing `KeywordTriggerFired` bark subscription). Caught by verifier; fixed in `bcc7632209`.

## Key Stale Claims & Non-Gaps Retired
- **Clipboard scanner:** Not a gap — WPF `KeywordTriggerService.cs:981` (`CheckTextForMatches`) has zero callers repo-wide.
- **`ExtendSessionAction`:** Not a gap — WPF `KeywordTriggerService.cs:1507-1509` stubs it to a log line (`"session API pending"`).
- **Ported on `ab1886865d`:** X11/XWayland keyboard input + active window (`#5420` merged), WinRT OCR helper, per-monitor highlight overlay, tutorial `FireDemo`, legacy `DuckBriefly`, and `+ Add Trigger` reveal/focus.

## Open Gaps Remaining on `ab1886865d`
1. Cross-platform Linux/Core OCR engine (`KeywordTriggerHead.OcrSource` null in prod; `ScreenFrameSourceFactory.Create` unused) + native Windows validation of `CCP.Ocr.Windows.exe` / `Win32PanicKey` — open PR `#5288` (stacked on `#5231`, decision `2026-11-15-screen-ocr-engine-rapidocrnet`).
2. `CheckOcrWords` fires all matched triggers instead of only triggers with new highlights (`KeywordTriggerHead.cs:432,440,473` vs WPF `KeywordTriggerService.cs:954-959,1105-1121`) — open PR `#5805`.
3. `CheckOcrWords` lacks paused-session `ShouldListen` gate (`KeywordTriggerHead.cs:424` vs `:352` and WPF `KeywordTriggerService.cs:55-67,745`) — free candidate below.
4. `KeywordAvatarComment.TryShowLine` missing `unprompted: true` (open PR `#5359`) and v2 arbiter reporting (open PR `#5948`, blocked on v2 routing activation in `App.axaml.cs:126-141`).
5. `BrainDrainMeltPayload` fired by `KeywordTriggerHead.cs:666-671` falls through to `"no effect runner on this head yet"` in `App.FireChaosPayload` (`App.axaml.cs:603-665,1153`), despite `BubblePayloadHost.BrainDrainMelt` (`:38-74,133`) existing — free candidate below.
6. Voice `keyword_on` fails to restart OCR after `keyword_off` calls `KeywordTriggerHead.Stop()` (`MainShellWindow.VoiceCommands.cs:151-158`, `KeywordTriggerHead.cs:78` vs WPF `AutonomyService.VoiceCommandHost.cs:95-96`) — free candidate below.
7. `KeywordTriggerFired` bark source not subscribed (`BarkHead.cs:57-130` wires only the reverse 8 s echo mute at `:44-46` vs WPF `BarkService.cs:757-761`) — free candidate below.

## Free Code Gap Candidates (<200 LOC)
1. Wire `BrainDrainMeltPayload` in `CCP.Avalonia/App.axaml.cs:603-665` (`FireChaosPayload`) -> `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:38-74,133` (~10 LOC + ~25 LOC test; WPF `EffectPayloadFiring.cs:20,71-102`).
2. Gate `KeywordAudioRuntime.CheckOcrWords` (`CCP.Avalonia/Platform/KeywordTriggerHead.cs:424`) on `ShouldListen(IsActive, false, CoreSession.IsSessionRunning && CoreSession.IsSessionPaused)` (~3 LOC + ~20 LOC test; WPF `KeywordTriggerService.cs:55-67,745`).
3. Fix voice `keyword_on` (`CCP.Avalonia/Views/Windows/MainShellWindow.VoiceCommands.cs:154-158`) to call `SyncOcr()` and not drop OCR behind `HasKeyboardInput` (~2-5 LOC + test; WPF `AutonomyService.VoiceCommandHost.cs:95-96`).
4. Subscribe `KeywordTriggerHead.Engine.TriggerFired` in `CCP.Avalonia/Platform/BarkHead.cs:57-130` to raise `"KeywordTriggerFired"` (`keyword`, `kw_effect`) (~5-10 LOC + test; WPF `BarkService.cs:757-761`).
