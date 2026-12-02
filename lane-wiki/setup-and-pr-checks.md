# Setup and Open PR Checks

- On 2026-12-01, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, commit `Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`) as local branch `agy/base`.
- On 2026-12-01, `origin/sync/73-linux` resolved to `ab1886865dc0654fd70e156242bf79562fd8ac83` and `origin/main` resolved to `3e548931e9b4a8315efaa509e1ff16026adb3c36`.
- On 2026-12-01, added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-01, `git ls-remote fork 'refs/heads/agy/s14-*'` returned empty; none of the four assigned branches are taken on `fork`.
- On 2026-12-01, installed skills from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.

## Open PR Overlap Audit (2026-12-01)

- PR #5749 (`port/7.2 <- avalonia-port/cloud-r72-s11-chaos-webview-host-1`): adds `AttachEligibleGameOwner` for `JustDropId`, `DtrhId`, and `PbpId` plus X11 restack loop. Does not cover remaining `OwnedByMainWindow` games (`FypId`, `PrizeCounterId`, `GlassroadId`, `CaucusId`, `BackRoomId`, `GoonId`, `ArcademyId`) or FYP `SuspendMainWindowGlue`. Row 1 (`s14-webview-main-owner`) must not redo `JustDropId`/`DtrhId`/`PbpId`.
- PR #5881 (`port/7.2 <- avalonia-port/cloud-r72-s12-views-tab-graded-intake-1`): vetoes owner cascade hide on `IntakeHostWindow.Owner.cs`. Does not cover refocus restore or 85% default frame for `IntakeHostWindow`.
- PR #5960 (`avalonia-port/s21-fyp-standdown <- avalonia-port/s21-fyp-ghost-wake`): wakes parked feed WebView2 before opening ghost mirror (`EnterFypGhost`, WPF `:543`) and renames `ResyncJustDropRender` to `ResyncWebRender`. Does not cover exit/heal render-visibility kicks, un-minimize-before-restore (Row 3), off-screen parking without fullscreen flash/chrome strip, or 5 s native diagnostics (Row 4).
- PR #6002 (`avalonia-port/agy-pc-1124-40a <- avalonia-port/agy-pc-1124-40b`) and PR #6004 (`avalonia-port/agy-pc-1124-76a <- avalonia-port/agy-pc-1124-76b`): refactor PrizeCounter around `ICounterSurface` and wear routing. `ICounterSurface.FocusWeb()` calls `Activate()` and `Web.Focus()` without minimized restore, and does not cover `GameWindow.cs`, `GradedIntakeTabView.axaml.cs`, or `IntakeHostWindow.cs`.
- PR #6037 (`sync/73-linux <- avalonia-port/agy-s14-webview-chromium-policy`): sets Chromium switches and disables DevTools on `GameWindow.cs` and `IntakeHostWindow.cs`. No overlap with ownership, refocus restore, default frame, or ghost mode.
