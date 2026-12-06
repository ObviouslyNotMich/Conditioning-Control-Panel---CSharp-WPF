# Decision: s20-emidesk-exit-nudges (Skipped)

On 2026-12-06, the worker (`14beaf47c0c676c04131c7c658add043`) investigated row `s20-emidesk-exit-nudges` in `/home/antigravity/wt-s20-emidesk-exit-nudges` at `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a0bc4a73f7ff02d9ca8ad04712203b9` and returned verdict `skipped` under Rules #2 and #7.

## Baseline Tests (2026-12-06)
- At `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`, `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` filtered to `FullyQualifiedName~EmiDeskNudgesTests` ran 8 tests: 8 passed, 0 failed, 0 skipped.

## Why Skipped
- As of `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a` (PR #6009, `avalonia-port/agy-s12-emi-nudges`), `EmiDeskService.AppMoments.cs:50-54` (`UnwireAppEvents()`) already calls `StopNudges()` before `if (!_eventsWired) return;`, and `App.axaml.cs:2074` (`FlushEmiDeskOnExit()`) calls `UnwireAppEvents()`. `StopNudges()` (`EmiDeskService.Nudges.cs:44-58`) bumps `_nudgeGen`, calls `_nudges?.NoteDismiss()`, and stops/nulls both `_nudgeTimer` and `_pinNudgeTimer`.
- As of `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a` (PR #6009), `EmiDeskService.Speech.cs:177` (`PanicSilence()`) already calls `StopNudges()`, which is stricter than WPF `origin/main@19cf63a29d` (`ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:1692` and `MainWindow.RemoteControl.cs:1475` only fire `panicPressed`). `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs:97-121` already covers panic, dismiss, close, and queued-summon cancellation.
- As of `CC-Labs-it/Conditioning-Control-Panel@ec65074e27` (PR #6202, `avalonia-port/agy-s17-emidesk-exit-wiring` -> `#6008`), `EmiDeskService.cs:287,352-362` introduces `_shuttingDown` and `Shutdown()`, which sets `_shuttingDown = true`, increments `_summonGen`, and calls `UnwireAppEvents()`. Neither `Shutdown()` nor `_shuttingDown` exists on `304ba7c53a`.
- Combining PR #6009 and PR #6202 gives `FlushEmiDeskOnExit()` -> `Shutdown()` -> `UnwireAppEvents()` -> `StopNudges()` plus `_shuttingDown` / `_summonGen` summon guards. Adding `Shutdown()` / `_shuttingDown` on top of #6009 would duplicate PR #6202 (violating Rule #2), and adding a permanent shutdown latch inside `UnwireAppEvents()` would violate its re-wireable contract and break singleton cleanup in `LaunchMigrationsTests.cs:145` (and fresh-instance `UnwireAppEvents()` cleanup in `EmiDeskAppMomentsTests.cs:222,263` at `304ba7c53a`).

## Verifier Review (2026-12-06)
- On 2026-12-06, the verifier (`b62177b951a1cfd6074b5d80e563aa7f`) returned `PASS` on the `skipped` verdict after checking `/home/antigravity/wt-s20-emidesk-exit-nudges` (clean at `304ba7c53a`) and independently verifying all WPF, PR #6009, and PR #6202 citations.
- On 2026-12-06, `git merge-tree --write-tree origin/avalonia-port/agy-s12-emi-nudges origin/avalonia-port/agy-s17-emidesk-exit-wiring` confirmed `EmiDeskService.AppMoments.cs`, `App.axaml.cs`, `EmiDeskService.Speech.cs`, and all code hunks in `EmiDeskService.cs` merge cleanly, preserving `FlushEmiDeskOnExit()` -> `Shutdown()` -> `UnwireAppEvents()` -> `StopNudges()` automatically (the only conflicts are an XML-doc comment in `EmiDeskService.cs:20-26` and `docs/avalonia-parity.html`).

## Residual Follow-Ups After Both #6009 and #6202 Land
- Align PR #6202's `++_summonGen` in `Shutdown()` (`EmiDeskService.cs:356` at `ec65074e27`) to `Interlocked.Increment(ref _summonGen)` to match PR #6009's atomic `_summonGen` usage.
- Guard `StartNudges()` against `_shuttingDown` (for QA `ResetOnboarding()` called after `Shutdown()` while `IsOut` remains true, since #6202's `Shutdown()` does not clear `IsOut` or call `_window?.ShutDown()`, unlike WPF `Dispose()` at `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:2124-2126`), and consider an explicit `StopNudges()` call in `Shutdown()`.
- Add an `exit` case (`App.FlushEmiDeskOnExit()`, resetting `_shuttingDown` in `finally`) to `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs` once #6009 and #6202 share a branch.
