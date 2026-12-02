# Swarm Report: agy6-chaos-hud-hub-n2

Base commit: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`, local `agy/base`)
WPF reference: `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
Date: 2026-12-01

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s14-tube-zorder-stand-down | agy/s14-tube-zorder-stand-down | 567656df4439fe307126ed4e1d8ee00211640566 | done | `CCP.Avalonia/Views/Games/GameActivity.cs`, `CCP.Avalonia/Platform/NativeWindowOwner.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.InputShape.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/GameActivityTests.cs`, `docs/avalonia-parity.html` (276 lines) | `GameActivityTests`: 7 passed, 0 failed (72/72 combined regression passed) | Verifier failed initial `aea52ed3d1` for missing `EmergencyExitWindow` and hidden-to-visible tube tests; adding them also caught and removed a double-sink before PASS on `567656df44`. |
| s14-chaos-hud-left-click | agy/s14-chaos-hud-left-click | fa6a5ab87ea0a424416535e2967edfa9ca9c759f | done | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/ChaosHudInputTests.cs`, `docs/avalonia-parity.html` (214 lines) | `ChaosHudInputTests`: 3 passed, 0 failed (18/18 `ChaosHud` regression passed) | Guards `Strip_Click`, `SideLeft_Click`, and `SideRight_Click` on `PointerUpdateKind.LeftButtonPressed` before mutating state or setting `e.Handled`; verifier PASS on first pass. |
| s14-chaos-hud-tip-timing | agy/s14-chaos-hud-tip-timing | 53bb8b0c11f1e8609555c7a59c55c5d0c9f72713 | done | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/ChaosHudTooltipTests.cs`, `docs/avalonia-parity.html` (210 lines) | `ChaosHudTooltipTests`: 6 passed, 0 failed (26/26 regression passed) | Applies 250 ms `ToolTip.SetShowDelay` and 30000 ms `ToolTipLifetime.SetDuration` in `ChaosHudWindow.AttachTip` across all 24 hover cards, keeping XAML boon and close tooltips at default timing; verifier PASS on first pass. |

## Skipped Rows
None. Fork check (`git ls-remote fork`) and full GraphQL + diff scan of open upstream PRs (`#5213`, `#5221`, `#5288`, `#5294`, `#5743`, `#5884`) confirmed none of the three rows were taken or implemented.

## Tests Already Failing on `agy/base`
None. `GameActivityTests` passed its existing baseline test on `agy/base` (1/1 before new assertions), and `ChaosHudInputTests` and `ChaosHudTooltipTests` are newly added test files whose assertions failed before their respective fixes and passed afterward.
