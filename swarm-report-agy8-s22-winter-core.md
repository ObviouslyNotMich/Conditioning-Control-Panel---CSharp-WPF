# Swarm Report: `agy8-s22-winter-core`

- **Date:** 2026-12-02 UTC
- **Base (`agy/base`):** `8b0c6551575b0f2b648921354bc89ef9ef849ab4` (`avalonia-port/main-20261202-compat`)
- **Fork remote:** `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Open PR check:** No open PRs on `CC-Labs-it/Conditioning-Control-Panel` touch `CCP.Core/Services/Season/` or `WinterSettingsCard`.

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-winter-core` | `agy/s22-winter-core` | `cd0158e19f9963dd4d63a56455bd76003fd1c1e5` | done | 21 files (+553 / -20 = 573 lines): `CCP.Core/Services/Season/{WinterSeason,SeasonCues,WinterAudio}.cs` (`git mv` from WPF), `CCP.Avalonia/Views/Controls/AppSettings/{WinterSettingsCard.axaml(.cs),GeneralSettingsSection.axaml(.cs),PerformanceSettingsSection.axaml.cs}`, `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Windows/{PanicSurfaces,MainShellWindow.StartStop,MainShellWindow.BlinkStop}.cs`, `CCP.Avalonia/Platform/RemoteStopPass.cs`, `ConditioningControlPanel/App.xaml.cs`, `Tests/CCP.Core.Tests/WinterSeasonTests.cs`, `Tests/CCP.Avalonia.Tests/{WinterSettingsCardTests,PanicSurfacesTests,BlinkStopTests}.cs`, `docs/avalonia-{parity,main-sync-20261202,decisions}.html` | `WinterSeasonTests` (13 passed / 0 failed / 0 skipped); `WinterSettingsCardTests` + `PanicSurfacesTests` + `BlinkStopTests` + `RemoteStop` (26 passed / 0 failed / 0 skipped); `core-guards.sh` PASS | Moved `WinterSeason`, `SeasonCues`, and `WinterAudio` into `CCP.Core` with WPF-shaped API, ported `WinterSettingsCard` into `GeneralSettingsSection` (all 9 loc keys already present in all 10 languages), wired ambient/session stand-down and `"winter"` panic/blink/remote stop surfaces, and kept winter sounds off at launch per `5c5b420dbc`. |

## Skipped rows
None.

## Tests that already failed on `agy/base`
None observed (all filtered suites executed cleanly with 0 failures).
