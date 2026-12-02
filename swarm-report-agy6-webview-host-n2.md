# Swarm Report: agy6-webview-host-n2

- Date: 2026-12-01
- Base commit (`agy/base`, `sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`
- WPF reference (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s14-webview-main-owner` | `agy/s14-webview-main-owner` | `ff669cb8948bf34112a9515dfb52a98f6946b21b` | done | `GameWindow.cs`, `GameWindow.JustDropOwner.cs`, `GameWindow.PrizeCounter.cs`, `GameWindow.FypGhost.cs`, `JustDropOwnerTests.cs`, `FypPanicLadderTests.cs`, `docs/avalonia-parity.html` (+275/-19, 294 lines) | `JustDropOwnerTests` + `FypPanicLadderTests`: 52 passed, 0 failed | Native main-window ownership for remaining WPF owned games (leaving JustDrop/Dtrh/Pbp to PR #5749) plus FYP `SuspendMainWindowGlue` and panic/close teardown; 3 new tests failed red before fix. |
| `s14-webview-refocus-restore` | `agy/s14-webview-refocus-restore` | `b62af9feca672a62706de4e8e2850243086008f8` | done | `GameWindow.cs`, `GameWindow.JustDrop.cs`, `GameWindow.PrizeCounter.cs`, `GradedIntakeTabView.axaml.cs`, `IntakeHostWindow.cs`, `GameWindowTests.DefaultFrame.cs`, `docs/avalonia-parity.html` (+147/-22, 169 lines) | `GameWindowTests` (DefaultFrame + refocus) + `JustDropWindowTests` + `IntakeHostWindowTests` + `IntakeLifecycleTests`: 25 passed, 0 failed | Shared `RestoreAndFocus` restores minimized game/counter/intake windows and focuses web surface, and `IntakeHostWindow` uses shared 85% screen `CenterDefaultFrame`; 3 new tests failed red before fix. |
| `s14-fyp-ghost-render-kick` | `agy/s14-fyp-ghost-render-kick` | `7ac123cebd752d0c19c00eb8fe9c5d82ac4cc096` | done | `GameWindow.FypGhost.cs`, `GameWindow.JustDropOwner.cs`, `GameWindow.cs`, `FypPanicLadderTests.cs`, `docs/avalonia-parity.html` (+155/-7, 162 lines) | `FypPanicLadderTests` + `JustDropOwnerTests`: 42 passed, 0 failed | Un-minimizes before restoring bounds on ghost exit, kicks `ResyncWebRender` on exit and heal before thumbnail refresh, and guards `_closing` on panic/close (leaving entry wake to PR #5960); 4 test cases failed red before fix. |
| `s14-fyp-ghost-offscreen` | `agy/s14-fyp-ghost-offscreen` | `d0f32490b6f5dac3843c72dddbda5ed697d94d4b` | done | `GameWindow.FypGhost.cs`, `Win32GhostMirror.cs`, `FypPanicLadderTests.cs`, `docs/avalonia-parity.html` (+258/-24, 282 lines) | `FypPanicLadderTests`: 25 passed, 0 failed | Parks Windows ghost off-screen atomically via `SetWindowPos` without home-screen flash or stripped chrome, and logs 5 s native diagnostics in `Win32GhostMirror.Tick` with clean teardown on exit/close/panic; 2 new tests failed red before fix. |

## Safety and Panic Red-Before-Fix Proof

- `s14-webview-main-owner`: `ClosingOrPanicClearsNativeOwnerAndStopsQueuedRepair` failed before fix (`Expected: 1`, `Actual: 0` unlinks on `GameWindow.CloseAllForPanic()`), and `GhostModeSuspendsMainWindowOwnerAndPanicCloseLeavesNoStaleHook` failed before fix (`Expected: False`, `Actual: True` for `JustDropOwnerLinked` in ghost mode).
- `s14-fyp-ghost-render-kick`: `PanicCloseWinsOverQueuedGhostHealAndSkipsRenderKick` failed before fix (`Expected: False`, `Actual: True` because `FypGhostWndProc` vetoed closing `WM_SHOWWINDOW` without checking `_closing`), and `WindowsGhostUnminimizesBeforeRestoreAndKicksRenderOnExit` (`Normal`, `Maximized`) + `WindowsGhostHealKicksRenderBeforeThumbnailRefresh` failed before fix.
- `s14-fyp-ghost-offscreen`: `WindowsGhostParksOffScreenWithoutFullscreenFlashOrChromeStrip` failed before fix (`Expected: Full`, `Actual: None` on `WindowDecorations`), and `WindowsGhostLogsNativeDiagnosticsAndStopsOnExitCloseAndPanic` failed before fix (`The collection was empty` on diagnostics logs).

## Skipped Rows

None. All 4 assigned rows were verified and pushed to `fork`.

## Tests Already Failing on agy/base

None observed in the targeted test suites run for this lane (`JustDropOwnerTests`, `FypPanicLadderTests`, `GameWindowTests.DefaultFrame`, `JustDropWindowTests.RefocusAndReplayDuckFocusThePage`, `IntakeHostWindowTests`, `IntakeLifecycleTests`).
