# Verification Findings — agy3-scout5

Dated record of verifier spot-checks across batches and recurring citation traps.

## Batch 1 (2026-11-29) — `verify-batch1.md`
Rows checked against `origin/main` (`3e548931e9`) and `agy/base` (`ab1886865d`):
- `chaos-estim-overlay`: NEEDS-FIX -> fixed. All FREE/TAKEN/sizing/safety verified; Candidate 2 cited `BubbleService.cs:1500-1545` (`BeginChaosMode`) instead of `SpawnChaosBubble` (`:1615-1723`, `:1719`).
- `chaos-overlay-window`: PASS. All 9 FREE, 10 TAKEN, 2 Brain Drain exclusions, `<=300` caps, and safety flags verified. Minor note: `ChaosBubbleVariants.cs` full Echo range is `:390-444` (`BuildEcho` `:390-409`, `BuildEchoChild` `:416-444`).
- `ctrl-friends-drawer`: PASS. All 6 FREE, 7 TAKEN, `EscapeClaim`/`LauncherWindow` runtime trap, sizing, and safety tags verified with zero corrections.
- `feat-companion-brain`: NEEDS-FIX -> fixed. All 3 FREE, 7 TAKEN, owner exclusion verified; Candidate 1 used wrong method name `WarnIfOversize` (actual: `RaiseOversizeNoticeOnce`, guard at `PromptAssembler.cs:753-757`, method `:745-777`), and Candidate 2 cited shifted `CCP.Core` line range `:95-102` instead of `origin/main` `AwarenessRouting.cs:82-89`.

### Recurring trap discovered (2026-11-29)
- **Core vs `origin/main` line-shift confusion**: When a file has been moved to `CCP.Core/` on `agy/base` while still living in `ConditioningControlPanel/` on `origin/main`, workers occasionally copy line numbers from `CCP.Core` (or nearby method bodies) into the `origin/main` WPF citation. Prompt reinforcement added to subsequent worker briefs to double-check every `origin/main` line directly in `/home/antigravity/wpf-main`.
- **Stale parity ledger rows**: Multiple `docs/avalonia-parity.html` rows (`chaos-estim-overlay:641`, `chaos-overlay-window:585`, `feat-companion-brain:625,666,672`, `feat-spiral:528`) still list behaviours as missing that are already live on `agy/base` (`ab1886865d`) or duplicated across multiple `<tr>` rows. Always grep `CCP.Avalonia/` and `CCP.Core/` rather than trusting ledger prose.

## Batch 2 (2026-11-29) — `verify-batch2.md`
Rows checked against `origin/main` (`3e548931e9`) and `agy/base` (`ab1886865d`):
- `feat-spiral`: NEEDS-FIX -> fixed. Candidate 6 cited startup cleanup (`MainWindow.xaml.cs:554`) and `StopEngine()` (`MainWindow.StartStop.cs:550`) instead of close/shutdown disposal (`MainWindow.WindowChrome.cs:318-324`, `MainWindow.Launcher.cs:194`, `App.xaml.cs:6033`); Candidate 1 added `OverlayService.cs:259` (`RefreshPinkFilterZOrder`); TAKEN noted `#5979` beside `#5895`.
- `host-wallpaper-service`: PASS. All 3 FREE, 5 TAKEN, line citations, exclusions, sizing, and safety flags verified exact.
- `shell-autonomy`: NEEDS-FIX -> fixed. Candidate 3 misread `TriggerWallpaperChangeAsync` (it arms revert timer rather than re-applying after `ShuffleAsync`); corrected to actual synchronous panic-teardown bug (Pink Filter pulse restore + `TestAutonomy` when `Autonomy.IsEnabled == false` + `_bubblesPulse`/`_bouncingPulse`/`_wallpaperGen`/`_wallpaperStopGen`). Candidate 1 updated to note `git mv` of existing `ConditioningControlPanel/Services/Browser/BrowserFullscreenGate.cs` to avoid duplicating 131L + 230L tests.
- `shell-global-hotkeys`: NEEDS-FIX -> fixed. Candidate 5 modifies live global panic/Lockdown hooks (`Win32PanicKey.cs`, `Win32Input.cs`, `X11PanicKey.cs`) and was upgraded to `Safety-adjacent: yes (panic, Lockdown)`; noted producer-only scope vs `AchievementEngine.cs`.

### Additional recurring patterns (2026-11-29)
- **Safety-adjacent touches rule**: Any candidate that edits a safety-critical file (`Win32PanicKey`, `X11PanicKey`, `PanicSurfaces`, `App.OnDesktopExit`, `LockCardWindow`, `Chaster*`, `AudioDuck`) must be tagged `yes (...)` even if the feature itself is non-safety (like `Alt+Tab` achievement tracking).
- **Cross-row deduplication**: Both `shell-autonomy` (Candidate 1) and `shell-multi-monitor` (Candidate 3) surfaced `BrowserFullscreenGate` (`#1649`/`#1565`); cross-reference in final report so implementation lands once via `git mv`.
- **Subagent lifecycle hygiene**: Leaving >10 idle completed subagents alive coincided with a transient `sandbox is terminating` error on row 13 (`8df8e9d15fc02443f3bf5113bdb540cf`). Killing completed idle subagents immediately (preserving transcripts) prevents pool exhaustion.

## Batch 3 (2026-11-29) — `verify-batch3.md`
Rows checked against `origin/main` (`3e548931e9`) and `agy/base` (`ab1886865d`):
- `shell-multi-monitor`: NEEDS-FIX (initial check) -> fixed -> PASS. Open PR `#4423` (`4423.diff:10-16,152-172,502-533`) was reclassified from FREE to TAKEN (stale-branch re-cut caveat) for consistency with `shell-autonomy`; `BrowserFullscreenGate` cross-referenced with `shell-autonomy` Candidate 1 (`git mv`); `5905.diff:256` and `SpiralOverlay` 500 ms reconciler refined.
- `shell-remote-control`: NEEDS-FIX -> fixed. All 8 FREE, 3 TAKEN (`#5247`, `#5869`, `#5971`), and citations verified exact; Candidate 7 (`RemoteHudWindow` Win32 `WS_EX_NOACTIVATE`/topmost + `EasyChanged`) upgraded to `Safety-adjacent: yes (panic)` because it modifies Win32 mouse-activation/topmost on the window hosting `BtnHud_stop` and edits `RemoteCommands.cs`.
- `shell-takeaway`: NEEDS-FIX -> fixed. Both FREE candidates (including missing `[Fact]` on `TakeawayShelfTests.cs:255`), exclusions, sizing, and safety tags verified exact; TAKEN lines 32–34 fixed to distinguish `*.diff` line numbers from PR file line numbers (`#5645`, `#5749`, `#4048`).
- `svc-discord-rich-presence`: PASS. Both FREE, 3 TAKEN, exclusion, sizing, safety tags, and citations verified exact; minor header and `#4375` range (`4375.diff:38-215` + restack `b178` note) polished.

## Batch 4 (2026-11-29) — `verify-batch4.md`
Rows checked against `origin/main` (`3e548931e9`) and `agy/base` (`ab1886865d`):
- `views-deeper-editor-window`: PASS. All 7 FREE, 9 TAKEN (`#5892`, `#5891`, `#5879`), Brain Drain exclusion, citations, sizing (`<=155L`), and safety tags verified exact.
- `views-tab-chaster`: NEEDS-FIX -> fixed. All 6 FREE verified unclaimed; fixed `#4509` diff-line vs PR file-line confusion (`4509.diff:572-578` -> `ChasterTabView.axaml:584-590`, `ChasterTabView.Menu.cs:76-91`, `ChasterMenuTests.cs:113-135`), and added `ChasterTabView.Tag.cs` to Candidate 1 `Files to change`.
- `views-tab-play`: NEEDS-FIX -> fixed. Narrowed Candidate 9 cleanly to Goon Discord social verbs (`peer-card-req`, `discord-open-dm`, `discord-link-request`, `last-opponent`, `~170L`) cross-referencing `svc-discord-rich-presence` Candidate 1 (which owns `init` `discord` block + `rp-state` + `discord-prefs` + close/panic `SetGoonActivity("off")` teardown with `yes (panic, close)`); fixed `3553.diff` vs PR file lines on Candidates 6 & 7 and line 1 header.
- `win-launcher`: NEEDS-FIX -> fixed. Confirmed `#5986` does not touch `CounterSheetView`/`CounterSheetRules`/`LauncherWindow*`; fixed `CounterSheetView.cs` actual size (1,019 lines, not `:42-220`) and `CounterSheetRules.cs` `System.Windows.Size`/`Rect` non-compiling `git mv`, splitting Counter Sheet cleanly into 3 parts (`~160L`, `~260L`, `~220L`); added `PanicSurfaces.cs` note on Candidate 7 and fixed line 1 header.

### Final Cross-Row & Diff-Line Lesson (2026-11-29)
- **`*.diff` line numbers vs PR file line numbers**: Workers inspecting `pr_helper.py grep` output repeatedly pasted `L<diff_line>` onto source file paths (`shell-takeaway` `#5645/#5749/#4048`, `views-tab-chaster` `#4509`, `views-tab-play` `#3553`). `pr_helper.py grep` output format (`L<lineno> [diff --git ...]`) directly caused this confusion!
