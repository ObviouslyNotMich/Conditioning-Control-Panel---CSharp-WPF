# Row `shell-lab` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-shell-lab` @ `8ef61dffae1dc60cdf7c86fe89c10ba0c075d004`
- **Status:** `stub` (verified PASS by `Verifier shell-lab` after 1 fix round)
- **Worker friction:** Initial commit (`82a541f162`) had past-EOF `BureauHostService.cs:31-556` (555-line file), truncated `PossessionDirector.cs:747-764` (`:770`), overshot `MainShellWindow.axaml.cs:162-164` (`:163` Dose), overlapping Ported/Open ranges, and blamed `MainShellWindow.PlayTab.cs` for `BtnStartArcademy_Click`'s uncalled WPF retry wrapper. Caught by verifier; fixed in `8ef61dffae`.

## Open Gaps Remaining on `ab1886865d`
1. Back Room host registration + wallet/billboard fallback (`GameWindow.cs:74,80`, `SparkleWallet.cs:73`, `DashboardBillboard.cs:190-194`) — open PR `#3553`.
2. Arcademy host registration (`GameWindow.cs:75,81`) — open PR `#5770` (`BtnStartArcademy_Click`'s retry/error wrapper at `MainWindow.Lab.cs:266-298` is also uncalled on WPF).
3. Inspection Bureau host (`BureauHostService.cs:31-554`; also uncalled on WPF `PlayTabView.xaml:22-27`, no open PR).
4. Lockdown dose-conscription consent line (`WPF MainWindow.Lab.cs:90-92` vs `LockdownTabView.axaml.cs:362-363`) — open PR `#4061`.
5. Dev-only `PreviewShowLockdownActivePanel` (`WPF MainWindow.Lab.cs:1063-1097`, no Avalonia preview CLI).
6. Platform & minor gaps: Windows live check for Win32 system-key suppression (`Win32Input.cs:114-119`), omitted Win32 hook teardown on deactivate (`MainWindow.Lab.cs:715-717` vs `Win32PanicKey.cs:133`), and omitted `OpenFypFeed` launch-failure dialog (`MainWindow.Lab.cs:250-255` at `MainShellWindow.TabNavigation.cs:171` and `EmiTargets.cs:88`).

## Free Code Gap Candidates (<200 LOC)
1. Catch unexpected `GameWindow.Launch(FypId)` exceptions and show `MessageDialog` at `MainShellWindow.TabNavigation.cs:171` (and `EmiTargets.cs:88`) — matches WPF `MainWindow.Lab.cs:250-255` (~15 LOC + test; unblocked).
2. Add end-to-end `LockdownService.RestartTimer` -> shell readout regression test on `PossessionShellTests` / `LockdownVeilTests` (~25 LOC; unblocked).
