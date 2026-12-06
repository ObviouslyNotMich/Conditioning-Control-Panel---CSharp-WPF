# Window and MainShellWindow Lifetime Leak Audit (2026-12-05)

## Scope and Baseline
- Repository: `CC-Labs-it/Conditioning-Control-Panel`
- Baseline commit: `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`, local branch `agy/base`)
- Scanned files: 287 `.cs` files total
  - 128 files under `CCP.Avalonia/Views/Windows/` (including `EmiDesk/` and `WelcomeShow/`, excluding `MainShellWindow*.cs`)
  - 159 `MainShellWindow*.cs` partial files under `CCP.Avalonia/Views/Windows/`
- Audit criteria:
  - Event subscriptions (`+=`) to long-lived sources (static events, singletons, `Application.Current`, `Dispatcher`, `Screens`, owner/parent windows that outlive the subscriber) lacking a matching `-=` in `Closed` / `OnClosed` / `DetachedFromVisualTree` / `Dispose`.
  - `DispatcherTimer`, `System.Timers.Timer`, `System.Threading.Timer`, `ITimer`, or `DispatcherTimer.RunOnce` timers started by windows or controls that are not stopped or disposed on `Closed` / `OnClosed` / `DetachedFromVisualTree`.
- Open PR check: verified against all open PRs on `CC-Labs-it/Conditioning-Control-Panel` as of 2026-12-05 (73 open PRs touching `CCP.Avalonia/Views/Windows/`).

## Summary Counts
- Batch A (`agy/s21-leaks-shell-a`, base `sync/73-linux`): 7 confirmed unfixed leaks (7 non-`MainShellWindow` files)
- Batch B (`agy/s21-leaks-shell-b`, stacked on `agy/s21-leaks-shell-a`): 6 confirmed unfixed leaks (6 `MainShellWindow` partials, zero open-PR overlap)
- Skipped due to open PRs: 3 leaks already fixed by open PRs (`#6129`, `#6018`, `#6202`)
- Overflow (beyond `-a` and `-b`): 5 lower-severity or high-PR-overlap items (row is partial if overflow remains unaddressed, though all high-impact singleton subscription and live repeating/debounce timer leaks are covered by `-a` and `-b`)

---

## Batch A: `agy/s21-leaks-shell-a` (base `sync/73-linux`)

Target diff budget: ~210 to 235 changed lines total (~75 production lines + ~145 test lines in `Tests/CCP.Avalonia.Tests/WindowLifetimeLeakTests.cs`). All 7 items are non-`MainShellWindow` windows/hosts with clean, deterministic headless test seams.

### A1. `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs:203`
- Kind: Event subscription leak on long-lived `MainShellWindow.Closed`.
- Details: `Link(MainShellWindow panel)` attaches an anonymous lambda `panel.Closed += (_, _) => Close();` when `!ReferenceEquals(_panel, panel)`. The `Closed` handler at `LauncherWindow.axaml.cs:114-124` never unsubscribes `_panel.Closed` and never clears `_panel`, and re-linking to a different panel never detaches the previous `_panel`. Every closed `LauncherWindow` stays rooted by `MainShellWindow.Closed` until the shell exits.
- Open PR check: PRs `#6018`, `#6024`, `#6201`, `#6216`, `#6219` touch `LauncherWindow.axaml.cs`, none touch `Link` (`L199-206`) or `panel.Closed`. Note that `#6018` modifies `L120` inside the `Closed` handler, so place `UnhookPanel()` at `L124` right after `UnhookEngine()` to minimize merge conflict surface.
- Recommended fix: Store a named handler `OnPanelClosed(object? sender, EventArgs e) => Close();` and add `UnhookPanel()` called both before assigning `_panel` in `Link` and inside `Closed`.
- Headless test: Link a `LauncherWindow` to a `MainShellWindow`, show and close the `LauncherWindow`, and verify `MainShellWindow.Closed` no longer retains a delegate targeting the closed `LauncherWindow`.

### A2. `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:212`
- Kind: Event subscription leak on long-lived `MainShellWindow.Closed`.
- Details: `HookShell(Window? main, EmiDeskWindow win)` executes `if (main != null) main.Closed += (_, _) => win.ShutDown();` with no matching unsubscribe when `win` closes (`EmiDeskService.cs:188-195`). Each `EmiDeskWindow` instance created and closed during a session remains rooted by `main.Closed` until `main` closes.
- Open PR check: PR `#6202` (`avalonia-port/agy-s17-emidesk-exit-wiring`) touches `EmiDeskService.cs` (`L73`, `L284`, `L304`, `L334`, `L349`) and does not touch `HookShell` (`L210-213`).
- Recommended fix: In `HookShell`, use a named local handler `void OnMainClosed(object? _, EventArgs __) => win.ShutDown();`, subscribe `main.Closed += OnMainClosed`, and subscribe `win.Closed += (_, _) => main.Closed -= OnMainClosed;`.
- Headless test: Call `EmiDeskService.HookShell(main, win)` with a plain `Window` and an `EmiDeskWindow`, show and close `win`, and verify `main.Closed` no longer holds the `OnMainClosed` delegate.

### A3. `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs:2582, 2779-2837`
- Kind: Unstopped `DispatcherTimer` (`_fxSweepTimer`).
- Details: `SpawnBurst` creates and starts `_fxSweepTimer` (`EmiDeskWindow.axaml.cs:2582-2589`, interval `FxLifeMs`). `_fxSweepTimer?.Stop()` is only called inside `OnFxSweepDue` (`L2601`). Neither `ShutDown()` (`L2779-2810`) nor `OnClosedCleanup()` (`L2812-2837`) stops `_fxSweepTimer` (note that `SweepFx` at `L2608` does not stop `_fxSweepTimer`).
- Open PR check: PR `#6016` (`avalonia-port/agy-s12-emi-alive-wave-a`) touches `EmiDeskWindow.axaml.cs` at `L1017`, `L2024`, `L2202`, `L2708`, and does not touch `CancelFxTimers()` (`L2675-2679`) or `_fxSweepTimer`.
- Recommended fix: Stop and clear `_fxSweepTimer` (`_fxSweepTimer?.Stop(); _fxSweepTimer = null;`) inside `CancelFxTimers()`, which is already called by both `ShutDown()` and `OnClosedCleanup()`.
- Headless test: Show `EmiDeskWindow`, trigger `SpawnBurst` (or start `_fxSweepTimer`), close `EmiDeskWindow`, and assert `_fxSweepTimer` is stopped/null.

### A4. `CCP.Avalonia/Views/Windows/CornerGifWindow.axaml.cs:46, 58-65`
- Kind: Unstopped `DispatcherTimer` (`_applyDebounce`).
- Details: `_applyDebounce` (150 ms) is started by `ApplyLiveDebounced` (`L348-355`). `CornerGifWindow` has no `OnClosed` override or `Closed` handler, so closing the window during a slider/toggle debounce leaves `_applyDebounce` running and invokes `ApplyLive(slot)` on the closed window.
- Open PR check: Zero open PRs touch `CornerGifWindow.axaml.cs`.
- Recommended fix: Override `OnClosed(EventArgs e)` to call `_applyDebounce.Stop(); _pendingSlot = null; base.OnClosed(e);`.
- Headless test: Show `CornerGifWindow`, trigger a debounced change so `_applyDebounce.IsEnabled` is true, close the window, and assert `_applyDebounce.IsEnabled` is false.

### A5. `CCP.Avalonia/Views/Windows/LayeredAudioWindow.axaml.cs:47, 67-68, 371-375`
- Kind: Unstopped `DispatcherTimer` (`_saveDebounce`).
- Details: `_saveDebounce` (250 ms) is started by `SaveDebounced()` (`L371-375`). `LayeredAudioWindow` has no `OnClosed` override or `Closed` handler, leaving `_saveDebounce` active after the window closes.
- Open PR check: Zero open PRs touch `LayeredAudioWindow.axaml.cs`.
- Recommended fix: Override `OnClosed(EventArgs e)` to check `if (_saveDebounce.IsEnabled) { _saveDebounce.Stop(); CoreSettings.Save(); }` (stopping the timer while preserving the pending settings write) before `base.OnClosed(e)`.
- Headless test: Show `LayeredAudioWindow`, trigger `SaveDebounced()` so `_saveDebounce.IsEnabled` is true, close the window, and assert `_saveDebounce.IsEnabled` is false.

### A6. `CCP.Avalonia/Views/Windows/WebcamLoadingSplash.axaml.cs:94-96`
- Kind: Untracked local `DispatcherTimer` (`hold`).
- Details: `ShowErrorAndClose(string message)` creates a local `var hold = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2800) };` and starts it without storing it in a field or stopping it on close. Closing the splash early (or calling `ShowErrorAndClose` twice) leaves `hold` running for up to 2.8 s, rooting the closed window.
- Open PR check: Zero open PRs touch `WebcamLoadingSplash.axaml.cs`.
- Recommended fix: Store `private DispatcherTimer? _errorHoldTimer;`, stop any previous timer before starting a new one, and stop/clear `_errorHoldTimer` in `CloseSplash()` and `protected override void OnClosed(EventArgs e)`.
- Headless test: Show `WebcamLoadingSplash`, call `ShowErrorAndClose("camera error")`, close the window immediately, and assert `_errorHoldTimer` is stopped/null.

### A7. `CCP.Avalonia/Views/Windows/BubbleCountResultWindow.axaml.cs:313-319, 435-455, 485-495`
- Kind: Two untracked local `DispatcherTimer` instances.
- Details:
  - `L313-319`: On a correct answer, a local 2 s `DispatcherTimer` is started and calls `CompleteAll(true)` on tick without being stopped in `OnClosed` (`L485-495`) and without checking `_isCompleted` or whether the window is already closed.
  - `L435-455`: In the mercy lock-card path, a local 500 ms `DispatcherTimer` polls `LockCardWindow.IsAnyOpen()` and is never stored or stopped in `OnClosed`.
- Open PR check: PR `#6309` (`avalonia-port/agy-s20e-bubblecount-strict-lockdown-keys`) only edits `OnKeyDown` (`L230-245`), with zero conflict with `L313`, `L435`, or `L485`.
- Recommended fix: Store `_completeDelayTimer` and `_lockCardPollTimer` fields, stop/clear any prior instance before starting, stop/clear both in `OnClosed`, and guard the `L313` tick with `if (_isCompleted) return;`.
- Headless test: Show a primary `BubbleCountResultWindow`, submit the correct answer so `_completeDelayTimer` starts, close the window early, and assert `_completeDelayTimer` is stopped/null.

---

## Batch B: `agy/s21-leaks-shell-b` (stacked on `agy/s21-leaks-shell-a`)

Target diff budget vs `-a`: ~185 to 220 changed lines total (~64 production lines + ~120 test lines appended to `Tests/CCP.Avalonia.Tests/WindowLifetimeLeakTests.cs`). All 6 items are `MainShellWindow` partials with zero open-PR overlap.

### B1. `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs:91, 148-165`
- Kind: Event subscription leak on process-wide singleton `LeashTaskHost.Runner`.
- Details: `BindLeashRunner()` subscribes `_leashRunner.Progress += OnLeashProgress`, `_leashRunner.Completed += OnLeashCompleted`, and `_leashRunner.Stopped += OnLeashStopped` (`L161-163`). `LeashTaskHost.Runner` is a static singleton (`CCP.Avalonia/Platform/LeashTaskHost.cs:26`). `Closed` at `MainShellWindow.LeashGate.cs:91` only stops `timer` (`Closed += (_, _) => timer.Stop();`) and never unsubscribes or clears `_leashRunner`, retaining the closed `MainShellWindow` forever.
- Open PR check: Zero open PRs touch `MainShellWindow.LeashGate.cs`.
- Recommended fix: Extract `UnbindLeashRunner()` (unsubscribing `Progress`, `Completed`, `Stopped` and setting `_leashRunner = null`) and call it both in `BindLeashRunner()` and inside `Closed` at `L91`.
- Headless test: Seed `LeashTaskHost.Runner` with a minimal fake `ILeashTaskRunner`, show `MainShellWindow`, invoke `CheckLeashGate()` (or `BindLeashRunner()`), close `MainShellWindow`, and assert the fake runner has zero remaining subscribers on `Progress`, `Completed`, and `Stopped`.

### B2. `CCP.Avalonia/Views/Windows/MainShellWindow.TakeoverUi.cs:70, 125-132`
- Kind: Unstopped `DispatcherTimer` (`_voicePanelHideTimer`).
- Details: `ShowVoiceVerdict` creates and starts `_voicePanelHideTimer` (2.6 s) at `L125-132`. Neither `HideVoicePanel()` (`L167-171`) nor any `Closed` handler stops `_voicePanelHideTimer`. Closing `MainShellWindow` within 2.6 s of a voice verdict leaves the timer running and invokes `HideVoicePanel()` and `SetTakeoverActiveUi(...)` on the closed shell.
- Open PR check: Zero open PRs touch `MainShellWindow.TakeoverUi.cs`. (Avoid editing `MainShellWindow.Autonomy.cs`, which is touched by open PR `#6190`.)
- Recommended fix: Guard `ShowVoiceVerdict` with `if (_windowClosed) return;`, stop `_voicePanelHideTimer` in `HideVoicePanel()`, and register a one-time `Closed` hook in `TakeoverUi.cs` to stop and null `_voicePanelHideTimer`.
- Headless test: Show `MainShellWindow`, call `ShowVoiceVerdict(...)`, verify `_voicePanelHideTimer.IsEnabled` is true, close `MainShellWindow`, and assert `_voicePanelHideTimer` is stopped/null.

### B3. `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileBubble.cs:52-53, 67-72, 343-350`
- Kind: Unstopped `DispatcherTimer` instances (`_profileBubbleOpenTimer`, `_profileBubbleCloseTimer`).
- Details: `EnsureProfileBubbleTimers()` creates `_profileBubbleOpenTimer` (180 ms) and `_profileBubbleCloseTimer` (250 ms), started by hover/leave handlers (`L77-101`). The `Closed` handler at `L343-350` unsubscribes external events (`ProgressionBank`, `FlashOverlay`, `SubliminalOverlay`, `App.Achievements`), but never stops `_profileBubbleOpenTimer` or `_profileBubbleCloseTimer` and never calls `CloseProfileBubbleMenu()` or `UnsubscribeProfileBubbleWatchers()`. If the shell closes while either hover timer is armed, the timer stays enabled and fires `OpenProfileBubbleMenu()` / `CloseProfileBubbleMenu()` on a closed window.
- Open PR check: Zero open PRs touch `MainShellWindow.ProfileBubble.cs`.
- Recommended fix: In the `Closed` handler at `L343-350`, stop `_profileBubbleOpenTimer?.Stop(); _profileBubbleCloseTimer?.Stop();`, call `UnsubscribeProfileBubbleWatchers()`, and call `CloseProfileBubbleMenu()`.
- Headless test: Show `MainShellWindow`, start `_profileBubbleOpenTimer` (e.g., via `EnsureProfileBubbleTimers` or raising pointer-enter on the profile bubble), close `MainShellWindow`, and assert both timers are stopped.

### B4. `CCP.Avalonia/Views/Windows/MainShellWindow.ChasterBill.cs:29, 77-105`
- Kind: Unstopped `DispatcherTimer` (`ExitBillTimer`).
- Details: `TryShowExitBill(Action continueExit)` starts a 1 s repeating `DispatcherTimer` (`ExitBillTimer`) and attaches `overlay.PointerReleased`. If `MainShellWindow` is closed externally while the exit bill countdown is active, `ExitBillTimer` is never stopped on `Closed`, keeps ticking every second until `left <= 0`, and then calls `continueExit()` on the closed shell.
- Open PR check: Zero open PRs touch `MainShellWindow.ChasterBill.cs`.
- Recommended fix: Subscribe a `Closed` handler (detached inside `Finish()`) that sets `finished = true; timer.Stop();` without invoking `continueExit()`.
- Headless test: Follow `Tests/CCP.Avalonia.Tests/ChasterBillTests.cs` to trigger `TryShowExitBill`, verify `ExitBillTimer.IsEnabled` is true, close `MainShellWindow`, and assert `ExitBillTimer.IsEnabled` is false and `continueExit` is not invoked.

### B5. `CCP.Avalonia/Views/Windows/MainShellWindow.JustDrop.cs:43-47`
- Kind: Undisposed `DispatcherTimer.RunOnce` timer (9 s).
- Details: `InitializeJustDropDoor()` calls `DispatcherTimer.RunOnce(..., JustDropCheckDelay)` (9000 ms) and discards the returned `IDisposable`. Closing `MainShellWindow` before 9 s leaves the timer armed, causing `JustDropAvailabilityCheck` to run on a background task after close.
- Open PR check: Zero open PRs touch `MainShellWindow.JustDrop.cs`.
- Recommended fix: Store `private IDisposable? _justDropDelay;`, dispose and null it inside `Closed` (`L38`), and guard the callback with `if (_windowClosed) return;`.
- Headless test: Seed `MainShellWindow.JustDropAvailabilityCheck`, show and immediately close `MainShellWindow`, and assert `_justDropDelay` is disposed/cleared.

### B6. `CCP.Avalonia/Views/Windows/MainShellWindow.InviteTicket.cs:47-52, 59, 157`
- Kind: Two undisposed `DispatcherTimer.RunOnce` timers + missing closed guard.
- Details:
  - `L59`: `OnInviteTicketIdentityChanged` calls `DispatcherTimer.RunOnce(() => _ = RefreshInviteTicketAsync(), TimeSpan.FromSeconds(3));` without storing/disposing the returned `IDisposable` on `Closed` (`L47-52`) or guarding on `_windowClosed`.
  - `L157`: `OpenInvitesCard` calls `DispatcherTimer.RunOnce(async () => ..., InvitesCardSettle)` without storing/disposing the returned `IDisposable` on `Closed`.
- Open PR check: Zero open PRs touch `MainShellWindow.InviteTicket.cs`.
- Recommended fix: Store `_inviteTicketIdentityDelay` and `_invitesCardDelay` (`IDisposable?`) fields, dispose any previous handle before scheduling, dispose both (and complete any pending `OpenInvitesCard` TCS cleanly) in `Closed` (`L47-52`), and guard `OnInviteTicketIdentityChanged` and `RefreshInviteTicketAsync` with `if (_windowClosed) return;`.
- Headless test: Trigger identity-change scheduling and `OpenInvitesCard` on a shown `MainShellWindow`, close the window immediately, and assert both delayed timer handles are disposed/null and `InviteTicketApi` is not invoked after close.

---

## Skipped Due to Open PRs

### S1. `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs:32-33`
- Finding: Startup `DispatcherTimer.RunOnce` timers (3 s marquee refresh, 5 s server update banner check) were discarded and not disposed on `Closed`, and async callbacks lacked closed-shell guards.
- Status: SKIPPED. Already fixed by open PR `#6129` (`avalonia-port/agy-s14-banner-timers-dispose`: "fix(shell-marquee): dispose startup banner timers and guard closed shell").

### S2. `CCP.Avalonia/Views/Windows/LauncherWindow.Lobby.cs:45` and `LauncherWindow.axaml.cs:120`
- Finding: `_lobby.Changed += PaintLobby` had no matching `_lobby.Changed -= PaintLobby` on `LauncherWindow.Closed`. (Becomes a real leak once `LobbyPoll` is shared via `App.Lobby`.)
- Status: SKIPPED. Already fixed by open PR `#6018` (`avalonia-port/agy-s12-billboard-live-card`: "port(billboard): LIVE card over the shared lobby"), which adds `if (_lobby != null) _lobby.Changed -= PaintLobby;` in `LauncherWindow.axaml.cs`.

### S3. `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:115` and `EmiDeskService.AppMoments.cs:43-46`
- Finding: `_avatarHoldTimer` (1 s `DispatcherTimer`) and `AppMoments` service subscriptions (`ProgressionBank.XPAwarded`, `autonomy.EnabledChanged`, `speech.ListeningChanged`, `dailyFree.TodayChanged`, `_clockTimer`) needed unified teardown on app exit.
- Status: SKIPPED. Already fixed by open PR `#6202` (`avalonia-port/agy-s17-emidesk-exit-wiring`: "port(emi-desk): wire exit and app moments"), which adds `EmiDeskService.Shutdown()` calling `UnwireAppEvents()`, `CancelGreeting()`, `StopAvatarVoiceHold()`, and `Disarm()`.

---

## Overflow (Confirmed Lower-Severity or High-PR-Overlap Items Beyond Batch A and Batch B)

### O1. `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs:116-130, 188-189`
- Details: `AttachTray()` registers `tray` on `Application.Current` via `TrayIcon.SetIcons(Application.Current!, new TrayIcons { tray })`, wiring `Tray.Clicked += (_, _) => ShowFromTray()` and `menu.Opening`/`menu.NeedsUpdate` handlers capturing `this`. `Closed` only sets `_trayListed = false` and stops the 2 s refresh timer; `Tray.Dispose()` is only called in `App.axaml.cs:2120` on desktop exit, not on `MainShellWindow.Closed`.
- Why overflow: 4 open PRs currently modify `MainShellWindow.Tray.cs` (`#6346`, `#6202`, `#6186`, `#6167`), and production desktop exits already dispose `Tray` via `App.axaml.cs:2120`.

### O2. `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserPopout.cs:84-94` and `MainShellWindow.Browser.cs:179, 232-233`
- Details: `CloseBrowserSurfaces()` (invoked on `Closed` at `MainShellWindow.BrowserPopout.cs:23`) calls `DisposeBrowserAudioSync()` and `DisposeBrowserFullscreen()`, navigates `BrowserView` to `about:blank`, and closes `_browserPopoutWindow`, but does not call `CancelVideoAutoPlay()` to detach `_pendingVideoAutoPlay` (`NavigationFinished`) and `_cutMessage`/`_cutNavigation` (`WebMessage`/`NavigationBeginning`) before navigating.
- Why overflow: `BrowserView` is owned by `MainShellWindow` (no singleton retention), making this a minor close-race edge case rather than a persistent root leak.

### O3. `CCP.Avalonia/Views/Windows/MantraWindow.axaml.cs:226-233`
- Details: `UpdateMantraHighlight` creates a local 80 ms `DispatcherTimer` per matched character to fade the highlight flash back; it is not tracked or stopped in `Cleanup()` / `OnClosed()`.
- Why overflow: Self-stops after 80 ms on first tick and does not subscribe to any external singleton.

### O4. `CCP.Avalonia/Views/Windows/MainShellWindow.PanicKey.cs:302, 573`
- Details: `static DispatcherTimer? _portalWatch` (2 s poll) is stopped by `ReleasePortalWhenUnused`, `SyncPanicEnabled`, and `RebindPortalAsync`, not directly on `MainShellWindow.Closed`.
- Why overflow: Static timer (does not root a closed `MainShellWindow` instance), and 3 open PRs modify `MainShellWindow.PanicKey.cs` (`#6329`, `#6301`, `#6299`).

### O5. Short-lived `DispatcherTimer.RunOnce` calls without stored `IDisposable`
- Details:
  - 200 ms fade-to-close helpers calling `try { Close(); } catch { }`: `AchievementPopup.axaml.cs:158`, `AnnouncementPopup.axaml.cs:397`, `ItemUnlockedPopup.axaml.cs:165`, `PinkRushPopup.axaml.cs:99`, `QuestCompletePopup.axaml.cs:133`, `DescentFuseWindow.axaml.cs:441`.
  - Short-lived feedback/watchdog one-shots: `IntakeHostWindow.cs:163` (`ExitWatchdog` calling `Close`), `MediaHistoryWindow.axaml.cs:586` (1.5 s copy-link button text reset).
- Why overflow: Bounded short-lived one-shot timers that do not retain windows indefinitely.

---

## Verified Clean (False Positives Ruled Out During Audit)
- `BeatLoop` (used across `MainShellWindow.*Fx.cs`, `RemoteHudWindow.cs`, etc.): `CCP.Avalonia/Helpers/BeatLoop.cs:117-126` subscribes to `TopLevel.Closed` and calls `Stop()` automatically on window close.
- `MainShellWindow.Autonomy.cs:93, 101`: `Autonomy` is a per-window `new AutonomyScheduler()` field (not a singleton), and `Closed` (`L113-117`) calls `Autonomy.Stop()`, `_takeoverQuestTick?.Stop()`, `CoreMods.ModChanged -= OnModChanged`, and clears `RemoteCommands.*`.
- `MainShellWindow.ModSwitch.cs:57`: `_hookedMods` is a `private static` field and its handler calls static `ApplyPendingModChoice` without capturing `this`.
- `MainShellWindow.Roadmap.cs:47`: `_roadmap` is a `private static` field and `OnRoadmapStepCompleted` is `internal static` without capturing `this`.
- `MainShellWindow.Lockdown.cs:36`: `s_runSource` and `s_run` are static with no instance capture; `_lockdownFlashTimer` is stopped in `Closed` via `PaintLockdownFlash(double.MaxValue)` (`L105`, `L213`).
- `MainShellWindow.DashboardBillboard.cs:50, 104`: `HouseProvider.OpenBackRoom` and provider `Changed` handlers hold `MainShellWindow` via `WeakReference<MainShellWindow>`, and `Closed += ReleaseBillboard` (`L59`, `L73-77`) detaches all providers.
- `MainShellWindow.DeeperHub.cs:254`: `_deeperDeleteTimer` is stopped in `CommitPendingDeeperDeletesOnExit()` called from `MainShellWindow.Tray.cs:308` (`OnClosing`).
- `MainShellWindow.EngineRamp.cs:22`: `_rampTimer` is stopped by `StopEngineRamp()` called from `MainShellWindow.axaml.cs:198` (`Closed`).
- `MainShellWindow.ConversionRows.cs:37`: `_capWatch` (`ITimer`) is disposed by `StopCapWatch()` called from `MainShellWindow.Inbox.cs:33` (`Closed`).
- `MainShellWindow.ProfileCosmetics.cs:222`: `_pinCapNoticeTimer` is stopped in `Closed` (`L48`).
- `MainShellWindow.QuickRecal.cs:67` & `MainShellWindow.CameraHotkey.cs:76`: `_quickRecalBindingWatch`, `_quickRecalRegistration`, `_cameraHotkeyRegistration`, `_portalCameraHotkey`, and `WebcamQuickRecalWindow.HotkeyHint` are all cleaned up in `StopQuickRecalHotkey()` called from `Closed` (`L70`).
- `MainShellWindow.PauseKey.cs:47, 50`: `_pauseKeyWatch` and `_pauseKeyScheduler.VideoEnded` are cleaned up in `StopPauseKeyPortal()` called from `Closed` (`L52`).
- `MainShellWindow.UiUpdates.cs:172, 175`: `_statPillTimer`, `_conditioningTimeTimer`, and `_conditioningTimeSyncTimer` are all stopped in `Closed` (`L134`) via `StopConditioningTimeTracker()`.
- All other scanned windows (`AchievementPopup`, `BugReportWindow`, `BubbleCountWindow`, `DescentFuseWindow`, `EmergencyExitWindow`, `EmiBookWindow`, `EmiOptionsWindow`, `EmiRingWindow`, `FirstRunWizard`, `FirstShowStageWindow`, `HelpVideoWindow`, `IntakeHostWindow`, `ItemUnlockedPopup`, `LockCardWindow`, `MediaHistoryWindow`, `MiniPlayerWindow`, `PinkRushPopup`, `PopQuizWindow`, `QuestCompletePopup`, `QuizWindow`, `RemoteHudWindow`, `SplashScreen`, `TutorialOverlay`, `WebcamCalibrationWindow`, `WebcamGazeTrackerWindow`, `WebcamQuickRecalWindow`) properly stop their owned field timers and unsubscribe their external event hooks on `Closed`/`OnClosed`.
