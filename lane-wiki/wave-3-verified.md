# Wave 3 Verified Summary (Rows 9–12)

- **Date:** 2026-11-29
- **Refs:** `agy/base` (`CC-Labs-it/Conditioning-Control-Panel@ab1886865d`) vs `origin/main` (`3e548931e`)
- **Verification log:** `/home/antigravity/scout-results/verify-wave-3.md` (status: **PASS with minor corrections**, 16 FREE candidates, 0 false positives, 0 owner skip-area leaks).

| Row | FREE | TAKEN | SKIPPED | Notes |
|---|---:|---:|---:|---|
| `shell-main-window` | 6 | 10 | 2 | `HelpPopover.CloseActive()` on panic, `CounterClosesBeforeHandOff` (overlaps `feat-fyp-host` #7; `#5770` covers Arcademy only), Notification History bell/popup (depends on `#5937`), Alt+Tab `player_2_disconnected`, Assets Nudge Parts 1 & 2 (overlaps `views-tab-assets` #2/#3; `#5898` brings `AppSettings.AssetsNudgeShown` & loc keys; safety updated to `Yes (Lockdown)`). |
| `shell-presets` | 4 | 2 | 2 | Natural-completion cloud profile sync, `CoreEngine.Reconcile()` Chaos guard on `CoreBubbles.Stop`, `SessionRunner.ResumeAfterEngineStart()` Mind Wipe restart + deferred video/bubble-count holdback, `PresetsTabView` restore `CurrentPresetName`. Presets door & Brain Drain live FX properly SKIPPED. |
| `shell-spiral-room` | 1 | 1 | 0 | `MainShellWindow.ProfileSpiral.cs:71` held live migration offer (depends on `#4045`). |
| `shell-windows-win32-gaps` | 5 | 7 | 0 | `WindowChromeHelper.RestoreOwnerOnClose`, floating video `WM_MOUSEACTIVATE`, browser `LiftControls` no-activate, `BubbleCountWindow` `WS_EX_TOOLWINDOW`, `MainShellWindow` DWM rounded corners (all missed by docs-only `#5963`). |
