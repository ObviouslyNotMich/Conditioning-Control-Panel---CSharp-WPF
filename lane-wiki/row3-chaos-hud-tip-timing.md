# Row 3: s14-chaos-hud-tip-timing

Date: 2026-12-01

## Outcome
- On 2026-12-01, `agy/s14-chaos-hud-tip-timing` was pushed to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@53bb8b0c11f1e8609555c7a59c55c5d0c9f72713` (branched from `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- Verifier verdict: PASS (0 must-fix, 0 should-fix).
- Tests: `ChaosHudTooltipTests` 6/6 failed before fix, 6/6 passed after fix (and 26/26 `ChaosHud*` + `OrdinaryHelpTooltipLifetime` regression tests passed).

## Technical Decision
- As of `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@53bb8b0c11`, `ChaosHudWindow.AttachTip` sets `ToolTip.SetShowDelay(target, 250)` and `ToolTipLifetime.SetDuration(target, 30000)` on all 24 hover cards wired in `AttachHudTips()` (6 strip, 18 panel), reusing trunk `CCP.Avalonia/Controls/ToolTipLifetime.cs` rather than introducing a second per-window timer seam.
- `ToolTipLifetime` handles stale-callback guarding on reopen, manual close, visual-tree detach on `hud.Close()`, and `PanicSurfaces.cs:203` (`ToolTipLifetime.CloseAll()`).
- WPF spec verified on `CC-Labs-it/Conditioning-Control-Panel@3e548931e9` (`origin/main`): `ConditioningControlPanel/Services/Chaos/ChaosTips.cs:57-58` and `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:142-190`. XAML boon-tile tooltips and `BtnCloseMode` stay on default timing, matching WPF `ChaosHudWindow.xaml:47-50,75-78,402-405,432-435,481`.

## Operational Finding
- Learned on 2026-12-01: plain `flock /tmp/dotnet.lock dotnet test` without `-o` can leak the lock fd to Roslyn's background `VBCSCompiler` daemon. Recorded in [setup-and-rules.md](setup-and-rules.md) to use `flock -o /tmp/dotnet.lock ... -p:UseSharedCompilation=false -nr:false`.
