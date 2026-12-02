# Row 2: s14-webview-refocus-restore

- On 2026-12-01, implemented and verified `agy/s14-webview-refocus-restore` at `b62af9feca672a62706de4e8e2850243086008f8` based on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Diff: 7 files, 169 changed lines (147 insertions, 22 deletions).
- Scope implemented:
  - Shared `GameWindow.RestoreAndFocus(Window window, WebHost web)` seam restoring `WindowState.Minimized` to `WindowState.Normal` (preserving `Maximized`/`FullScreen`), calling `Activate()`, and calling `web.FocusPage()`.
  - Wired across `GameWindow.LaunchWindow`, `GameWindow.FocusJustDropPage`, `GameWindow.LaunchPrizeCounter`, and `GradedIntakeTabView` (`BtnStartIntake_Click` and `OpenIntake`).
  - Generalized `GameWindow.CenterDefaultFrame(Window target, bool onMain = false)` and applied it in `IntakeHostWindow` for 85% screen default frame matching WPF `ChaosWebViewHost.cs:286-287,397-411,460-505`.
- Tests: 3 new tests in `GameWindowTests.DefaultFrame.cs` fail-proven before fix; 25/25 passed across `GameWindowTests.DefaultFrame.cs`, `JustDropWindowTests.RefocusAndReplayDuckFocusThePage`, `IntakeHostWindowTests`, and `IntakeLifecycleTests`.
- Merge note for downstream integration with PR #6002: route `ICounterSurface.FocusWeb()` through `GameWindow.RestoreAndFocus` so Prize Counter retains minimized restore.
