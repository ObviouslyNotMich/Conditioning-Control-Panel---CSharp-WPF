# Swarm Report: agy17-a11y-b

- Base branch (`agy/base`): `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`)
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- Date: 2026-12-05

## Row Summary

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s21-a11y-icons-b | agy/s21-a11y-icons-b | d5757aa19394013869257ba68180f63a7164aa00 | done | `CCP.Avalonia/Views/Chaos/ChaosHubWindow.axaml`, `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`, `Tests/CCP.Avalonia.Tests/IconButtonNameTests2.cs` (+99/-1, 100 lines) | `IconButtonNameTests2` (2 passed, 0 failed; red 0/2 before fix) | Added WPF-matched `AutomationProperties.Name` to 2 ChaosHub and 4 DeeperEditor icon buttons; audited all 4 target folders (`Views/Chaos`, `Views/Games`, `Views/Deeper`, `Views/Overlays`) with zero missed controls; verifier PASS after tightening `"it"` language-switch assertions. |

## Skipped Rows

None. All assigned rows (1 of 1) completed, verified, and pushed.

## Tests That Already Failed on agy/base

None observed. Only filtered test runs (`FullyQualifiedName~IconButtonNameTests2`) were executed per lane resource constraints; both tests failed before the production fix as expected under TDD and passed (2/2) after the fix.
