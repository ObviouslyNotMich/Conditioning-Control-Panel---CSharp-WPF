# Swarm Report: agy10-s22-radio-pill

Base checkout (`agy/base`): `4bd90587cd1380494ed74e6ed5e97b37aea19e5f` (`avalonia-port/agy-s22-radio-service-b`).

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-radio-pill` | `agy/s22-radio-pill` | `a2c7c9ff615ae8dae18d2d1d1ecf72415711309d` | done | `CCP.Avalonia/Views/Controls/RadioPill.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`, `CCP.Avalonia/Platform/RadioService.cs`, `Tests/CCP.Avalonia.Tests/RadioPillTests.cs`, `docs/avalonia-parity.html` (294+, 3-; 297 changed lines) | `RadioPillTests` 2/2 pass, `RadioServiceTests` 7/7 pass, `IconGuardTests` 6/6 pass, `OnlineMeterSurfaceTests` 27/27 pass (0 fail) | Ported 7.4.3 `RadioPill` and `WinterTopBarSlot` into `MainShellWindow.axaml`, fixed `RadioService.CheckSession` pause-flag order caught by TDD, updated `s22-radio-service` and `s22-radio-pill` rows to `wired`, verified with 0 warnings and pushed to `fork`. |

## Skipped Rows
None. Pre-flight check confirmed `refs/heads/agy/s22-radio-pill` was absent on `fork` and no open PR on `CC-Labs-it/Conditioning-Control-Panel` ported `RadioPill` or `WinterTopBarSlot` (PRs `#6168`, `#6169`, `#6170` are the radio base stack).

## Tests That Already Failed on `agy/base`
None observed in the filtered test classes run (`RadioServiceTests` 7/7 pass, `IconGuardTests` 6/6 pass, `OnlineMeterSurfaceTests` 27/27 pass). The full `CCP.Avalonia.Tests` suite was not run per lane resource rules.
