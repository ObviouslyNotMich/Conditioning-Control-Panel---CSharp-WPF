# Row 5: s16-chaos-keydown-fallback (2026-12-06)

- **Status:** done, verified, pushed to `fork` as `agy/s16-chaos-keydown-fallback`
- **Commit:** `85f610195282cf16c3c376577ba0afba6d37aed6` (`port(chaos): add in-app KeyDown fallback for toy keybinds when no global hook is active`)
- **START ref:** `origin/avalonia-port/agy-s14-chaos-run-lifecycle` (`330185a07880ad67332f497f9eb8b97e9c39d047`)
- **Diff stat vs START:** 2 files changed, 223 insertions(+), 9 deletions(-) (232 total changed lines, under 300)
  - `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs` (+44/-9)
  - `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs` (+179)
  - `docs/avalonia-parity.html` untouched (START PR #6111 only edited `chaos-overlay-window`)
- **WPF reference checked on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:484-485,2523-2548,2654-2678,3176,3227,3320`
  - `ConditioningControlPanel/Services/Input/GlobalKeyboardHook.cs:112-174`
- **Safety path (input) proof:**
  - Red before fix (`No_hook_keydown_fires_toy_and_panic_key_still_wins`): 1 failed / 0 passed / 1 total (`Assert.Equal() Failure: Expected: 20 / Actual: 0` at `ChaosRunHostTests.cs:2537` when pressing `Key.Q` without global hook).
  - Second red catch mid-implementation: `Expected: 0 / Actual: 20` on `PanicKey = "Q"` collision at line 2527 exposed a pre-existing `CoreSettings.HasProvider` guard in `StartToys`/`OnToyKey` that silently dropped `PanicKey`, `PanicKeyEnabled`, and custom toy keys whenever `ServiceProvider` was unseeded. Fixed by reading `CoreSettings.Current` directly (matching `MainShellWindow.PanicKey.cs`, `ChaosIntroWindow.cs`, and `X11PanicKey.cs`).
  - Green after fix (worker and verifier): `ChaosRunHostTests` 109 passed / 0 failed / 109 total (7 m 13 s).
- **Design notes (2026-12-06):** Subscribes `InputElement.KeyDownEvent.AddClassHandler<Window>(OnFallbackKeyDown, RoutingStrategies.Tunnel)` in `StartToys()` and disposes `_keyFallback` in `StopToys()` (covering `EndRun`, `ForceShutdown`, `OnOverlayClosed`, and panic). Fires only when `!GlobalKeyHookActive()`, never sets `e.Handled = true`, and enforces panic-key precedence including `Enter`/`Return` aliases and skipping leading digits in `Enum.TryParse` so `"1"` never matches `Key.Cancel`.
- **Duplicate PR check:** Verified none of #6111, #6116, #6104, #6080, #5989, #5981, #5976, #6223, #6225, #6272, #6294, #6363, #6365, #6367, #5884, #6373, #6320 implemented the in-app `KeyDown` fallback for Chaos toy keybinds.
- **Merge note:** Touches `ChaosRunHost.cs` (same file referenced by Row 4, though Row 4 left `ChaosRunHost.cs` untouched); will rebase cleanly if needed.
