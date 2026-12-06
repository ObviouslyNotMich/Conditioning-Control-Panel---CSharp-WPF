# Setup and Open PR Landscape

## Base Setup (2026-12-06)
- On 2026-12-06, `agy/base` was checked out at `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a0bc4a73f7ff02d9ca8ad04712203b9` (`merge: sync/73-linux into agy-s12-emi-nudges`, head of PR #6009).
- On 2026-12-06, `fork` remote was set to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-06, `git ls-remote fork 'refs/heads/agy/s20-emidesk-exit-nudges'` returned empty, confirming the target branch name was not taken on `fork`.
- On 2026-12-06, skills were extracted from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.
- On 2026-12-06, `origin/main` stood at `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d66d4f54285c4a4170502e4cf887481` and `origin/sync/73-linux` stood at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085`.

## WPF Reference on origin/main
- As of `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d`, `ConditioningControlPanel/App.xaml.cs:5917` fires `appClosing` and `ConditioningControlPanel/App.xaml.cs:5952` calls `EmiDesk?.Dispose()`.
- As of `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d`, `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:2111-2133` (`Dispose()`) sets `_disposed = true`, calls `UnwireAppEvents()` (`:2115`), calls `StopNudges()` (`:2116`), cancels farewell/summon/empty-library beats, unregisters the hotkey, calls `_window?.ShutDown()`, nulls `_window`, sets `IsOut = false`, and saves `EmiState.SaveNow()`.
- As of `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d`, `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:1206-1225` (`StopNudges` / `StopNudgeTimer`) calls `_nudges.NoteDismiss()` and stops/nulls `_nudgeTimer`; `OnNudgeTick` (`:1227-1242`) checks `HasShutdownStarted` and `IsOut`; `NoteRingOpened` (`:1250-1275`, timer scheduling at `:1255-1270`) schedules a 900 ms `DispatcherTimer` calling `SpeakNudge`.
- As of `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d`, WPF panic sites (`ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:1692` and `ConditioningControlPanel/MainWindow/MainWindow.RemoteControl.cs:1475`) only call `App.EmiDesk?.Fire("panicPressed", null)` and do not call `StopNudges()` directly.

## Open PR Survey (2026-12-06)
- PR #6009 (`avalonia-port/agy-s12-emi-nudges` -> `sync/73-linux`, commit `304ba7c53a`): adds `EmiDeskService.Nudges.cs` and `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs`. As of `304ba7c53a`, `EmiDeskService.AppMoments.cs:50-54` (`UnwireAppEvents()`) calls `StopNudges()` before `if (!_eventsWired) return;`; `App.axaml.cs:2074` (`FlushEmiDeskOnExit()`) calls `UnwireAppEvents()`; `EmiDeskService.Speech.cs:177` (`PanicSilence()`) calls `StopNudges()`; `EmiDeskService.cs:142` (`Dismiss`) and `:197` (`win.Closed`) call `StopNudges()`. Neither `Shutdown()` nor `_shuttingDown` existed on `304ba7c53a`.
- PR #6202 (`avalonia-port/agy-s17-emidesk-exit-wiring` -> `avalonia-port/agy-s12-emi-summon-beats`, commit `ec65074e27`): adds `private bool _shuttingDown` and `internal void Shutdown()` in `EmiDeskService.cs:287,352-362`, and updates `App.axaml.cs:2074` (`FlushEmiDeskOnExit()`) to call `Shutdown()`. As of `ec65074e27`, `Shutdown()` sets `_shuttingDown = true`, increments `++_summonGen`, and calls `UnwireAppEvents()`, `CancelGreeting()`, `_window?.StopDeskEquipment()`, `StopAvatarVoiceHold()`, and `Disarm()`. Its PR body noted nudges were not on its base branch (#6009).
- PR #6356 (`avalonia-port/agy-s21-leaks-shell-a` -> `sync/73-linux`): touches `EmiDeskService.cs` only in `HookShell` to detach `main.Closed` on `win.Closed`.
- PR #6255 (`avalonia-port/agy-s18c-emi-arcademy-farewell` -> `sync/73-linux`): touches `EmiDeskService.Speech.cs` for Arcademy farewell timer; no `Shutdown` or `StopNudges`.
- PR #6008 (`avalonia-port/agy-s12-emi-summon-beats` -> `sync/73-linux`): base of #6202; adds summon/dismiss beats; no `Shutdown` or `StopNudges`.
- Other EmiDesk PRs checked (#6196, #6316, #5978, #5979, #5276, #5993): none touch `Shutdown` or `StopNudges`.
