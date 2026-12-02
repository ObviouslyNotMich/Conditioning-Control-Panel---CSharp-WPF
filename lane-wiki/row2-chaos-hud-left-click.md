# Row 2: s14-chaos-hud-left-click

Date: 2026-12-01

## Outcome
- On 2026-12-01, `agy/s14-chaos-hud-left-click` was pushed to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@fa6a5ab87ea0a424416535e2967edfa9ca9c759f` (branched from `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- Verifier verdict: PASS (0 must-fix, 0 should-fix).
- Tests: `ChaosHudInputTests` 3/3 failed before fix, 3/3 passed after fix (and 18/18 `ChaosHud` tests passed).

## Technical Decision
- As of `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@fa6a5ab87e`, `Strip_Click`, `SideLeft_Click`, and `SideRight_Click` in `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs` require `e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed` before mutating state or setting `e.Handled = true`.
- Using `PointerUpdateKind.LeftButtonPressed` (reusing the pattern in `AvatarTubeWindow.axaml.cs:1828` and `MainShellWindow.NavRail.cs:264`) rejects chorded non-left presses while left is held, whereas `IsLeftButtonPressed` would admit them.
- WPF spec verified on `CC-Labs-it/Conditioning-Control-Panel@3e548931e9` (`origin/main`): `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml:151,162,167,303,308` and `ChaosHudWindow.xaml.cs:244-248,434-448`.
- `Tests/CCP.Avalonia.Tests/TestIsolation.cs` provides assembly-level `[assembly: IsolateProcessState]` that snapshots and restores `CoreSettings.Current` per test.
