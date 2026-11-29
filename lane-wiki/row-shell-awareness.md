# Row `shell-awareness` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-shell-awareness` @ `4df67177d4149991279f1e7fdd062f4ec2de774c`
- **Status:** `stub` (verified PASS by `Verifier shell-awareness` after 1 fix round)
- **Worker friction:** Initial commit (`0b132785b9`) truncated WPF `AwarenessProbes.cs:454-470` before `:473-474,487-494`, grouped `#5974` into observer wiring (instead of separating panic-safe cancel/queued-speech drop), and cut `AvatarTubeWindow.Reactions.cs:56-180` mid-method (`:56-169` legacy vs `:173-186` v2). Caught by verifier; fixed in `4df67177d4`.

## Key Stale Claims Retired
- Awareness tab UI (5-row pulse feed, OCR/keyboard toggles, app scope, presets, highlights), Win32+X11 keyboard hook, WinRT OCR, screen-frame capture (`#5207` merged), v2 observer+arbiter construction + v2 mouth seeding (`#5326` closed/landed) are all present on `ab1886865d`.

## Open Gaps Remaining on `ab1886865d`
1. Cross-platform Core OCR engine + Awareness tab refusal copy (`KeywordTriggerHead.OcrSource` null in prod; `ScreenFrameSourceFactory.Create` / `PortalScreenFrames.Refused` unused) — open PRs `#5288` (stacked on `#5231`; WPF `#5294`).
2. `CheckOcrWords` fires all matched triggers instead of only triggers with newly highlighted words (`KeywordTriggerHead.cs:431-473` vs WPF `KeywordTriggerService.cs:958`) — open PR `#5805`.
3. `KeywordAvatarComment.TryShowLine` missing `unprompted: true` and v2 arbiter notification (`KeywordAvatarComment.cs:69-70` vs WPF `KeywordTriggerService.cs:1719,1730-1731`) — open PRs `#5359`, `#5948`.
4. v2 `ReactionArbiter` `speaker`/`lineSource`, `IMediaSessionWatcher`, `AwarenessV2Routing.Attach`, and `AwarenessAppStateProbe` achievement/blocking-surface state (`App.axaml.cs:129-155` vs WPF `App.xaml.cs:3183-3198,3246`, `AwarenessProbes.cs:454-475,487-494`) — open PRs `#5715`, `#4300` (panic-safe cancel & queued-speech drop in open PR `#5974`).
5. Rescued `KeywordPanel` not re-synced inside `AwarenessTabView.SyncAwarenessTabUi()` (free candidate below).

## Free Code Gap Candidates (<200 LOC)
1. Call `KeywordPanel?.SyncFromSettings()` inside `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml.cs:125-184` (`SyncAwarenessTabUi`) — matches WPF `MainWindow.Awareness.cs:107` (`SyncKeywordRescuePanelUi()`); fixes stale `HasAccess`-gated OCR detail on tab re-show and entitlement change (~10-30 LOC + headless test; unblocked).
