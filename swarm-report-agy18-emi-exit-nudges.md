# Swarm Report: agy18-emi-exit-nudges

Base branch `agy/base` checked out at `304ba7c53a0bc4a73f7ff02d9ca8ad04712203b9` (`merge: sync/73-linux into agy-s12-emi-nudges`, PR #6009 head). WPF reference checked on `origin/main` at `19cf63a29d66d4f54285c4a4170502e4cf887481`.

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s20-emidesk-exit-nudges | agy/s20-emidesk-exit-nudges | none (skipped) | skipped | 0 | EmiDeskNudgesTests: 8 passed, 0 failed, 0 skipped (baseline on agy/base) | Already covered by open PR #6009 (StopNudges in UnwireAppEvents and PanicSilence) + open PR #6202 (Shutdown calls UnwireAppEvents and sets _shuttingDown / _summonGen). |

## Skipped Rows

### s20-emidesk-exit-nudges
- **Reason:** Covered by open PR #6009 (`avalonia-port/agy-s12-emi-nudges`, commit `304ba7c53a`) and open PR #6202 (`avalonia-port/agy-s17-emidesk-exit-wiring`, commit `ec65074e27`), verified under Rules #2 and #7.
- **WPF reference (`origin/main@19cf63a29d`):**
  - `ConditioningControlPanel/App.xaml.cs:5917` fires `appClosing` and `:5952` calls `EmiDesk?.Dispose()`.
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:2111-2133` (`Dispose()`) calls `UnwireAppEvents()` (`:2115`) and `StopNudges()` (`:2116`), then shuts down `_window`, clears `IsOut`, and calls `EmiState.SaveNow()`.
  - Panic sites (`ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:1692`, `ConditioningControlPanel/MainWindow/MainWindow.RemoteControl.cs:1475`) only call `App.EmiDesk?.Fire("panicPressed", null)` and do not call `StopNudges()` directly.
- **Open PR #6009 (`304ba7c53a`, START ref):**
  - `CCP.Avalonia/App.axaml.cs:2074` (`FlushEmiDeskOnExit()`) calls `UnwireAppEvents()`.
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:50-54` (`UnwireAppEvents()`) already calls `StopNudges()` before the `_eventsWired` early return, stopping and nulling both `_nudgeTimer` and `_pinNudgeTimer`, bumping `_nudgeGen`, and calling `_nudges?.NoteDismiss()` (`EmiDeskService.Nudges.cs:44-58`).
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:177` (`PanicSilence()`) already calls `StopNudges()`, stricter than WPF and already tested in `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs:97-121`.
  - Neither `EmiDeskService.Shutdown()` nor `_shuttingDown` exists on `304ba7c53a`.
- **Open PR #6202 (`ec65074e27`, stacked on #6008):**
  - Adds `private bool _shuttingDown` and `internal void Shutdown()` (`CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:287,352-362`), switching `App.FlushEmiDeskOnExit()` (`App.axaml.cs:2074`) to call `Shutdown()`.
  - `Shutdown()` sets `_shuttingDown = true`, increments `_summonGen`, and calls `UnwireAppEvents()`.
  - Read-only `git merge-tree --write-tree origin/avalonia-port/agy-s12-emi-nudges origin/avalonia-port/agy-s17-emidesk-exit-wiring` confirmed `EmiDeskService.AppMoments.cs`, `App.axaml.cs`, `EmiDeskService.Speech.cs`, and all code hunks in `EmiDeskService.cs` merge without conflict, preserving `FlushEmiDeskOnExit() -> Shutdown() -> UnwireAppEvents() -> StopNudges()`.
- **Other open PRs touching `EmiDeskService.cs` checked:** #6356 (`agy-s21-leaks-shell-a`, only detaches `main.Closed` in `HookShell`), #6255 (`agy-s18c-emi-arcademy-farewell`, farewell timer in `Speech.cs`), #6008 (`agy-s12-emi-summon-beats`, base of #6202). None touch `Shutdown` or `StopNudges`.
- **Why not implemented on `304ba7c53a`:** Adding `Shutdown()` / `_shuttingDown` on top of #6009 would duplicate PR #6202 (Rule #2) and conflict with it. Putting a permanent shutdown latch inside `UnwireAppEvents()` would break its re-wireable contract and singleton test cleanup in `Tests/CCP.Avalonia.Tests/LaunchMigrationsTests.cs:145`.
- **Post-merge follow-ups once both #6009 and #6202 land:**
  - Change PR #6202's `++_summonGen` in `Shutdown()` (`EmiDeskService.cs:356`) to `Interlocked.Increment(ref _summonGen)` to match #6009's atomic `_summonGen` usage.
  - Guard `StartNudges()` against `_shuttingDown` (for QA `ResetOnboarding()` after `Shutdown()` while `IsOut` remains true) and optionally call `StopNudges()` explicitly in `Shutdown()`.
  - Add an `exit` (`App.FlushEmiDeskOnExit()`, resetting `_shuttingDown` in `finally`) test case to `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs`.

## Tests That Already Failed on agy/base

None. Baseline filtered test run on `agy/base` (`304ba7c53a`):
- `flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~EmiDeskNudgesTests"`: 8 passed, 0 failed, 0 skipped.
