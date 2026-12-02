# Swarm Report — `agy8-s22-radio-service`

- **Date:** 2026-12-01
- **Base (`agy/base`):** `8b0c6551575b0f2b648921354bc89ef9ef849ab4` (`avalonia-port/main-20261202-compat`)
- **Fork remote:** `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Open PRs touching `MediaHost.cs` or any Radio file:** None (checked on both `CC-Labs-it/Conditioning-Control-Panel` and `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`).

## Row Summary

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-radio-service` | `agy/s22-radio-service` | `563d9f2295b9bbe9c670a918327c2c253faa18a5` (2 commits: `1cf1769bc4` Core, `563d9f2295` Avalonia) | done | `CCP.Core/Services/Content/MediaHost.cs`, `CCP.Core/Services/Radio/RadioCatalog.cs` (`git mv` from WPF), `CCP.Avalonia/Platform/RadioService.cs`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Core.Tests/RadioCatalogTests.cs`, `Tests/CCP.Avalonia.Tests/RadioServiceTests.cs`, `Tests/CCP.Avalonia.Tests/PanicSurfacesTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-decisions.html` (10 files, +1028/-4) | `RadioCatalogTests`: 15 passed / 0 failed; `RadioServiceTests`: 7 passed / 0 failed; `PanicSurfacesTests`: 12 passed / 0 failed; `ExitBackstopTests`: 3 passed / 0 failed; `SandboxNetTests`: 28 passed / 0 failed; `core-guards.sh`: pass | Ported 7.4.3 `MediaHost`, `RadioCatalog`, and `RadioService` on LibVLC with `PanicSurfaces.StopAll` and `App.OnDesktopExit` stops (verified red before wiring); verifier caught & worker fixed Windows `.part` close-before-delete and `CoreMods.ModChanged` attach/teardown; `docs/avalonia-parity.html` set to `wired` and `WinterSeason` absence logged in `docs/avalonia-decisions.html`. |

## Skipped Rows

None. All rows assigned to this lane (`s22-radio-service`) were completed and pushed.

## Tests That Already Failed on `agy/base`

None observed in the filtered test suites run (`RadioCatalogTests`, `RadioServiceTests`, `PanicSurfacesTests`, `ExitBackstopTests`, `SandboxNetTests`, and `.github/scripts/core-guards.sh`). Per lane resource constraints, the full `CCP.Avalonia.Tests` suite was not run.

## Lane Wiki & Retrospective

- Wiki index: `lane-wiki/index.md`
- Retrospective on worker session (`2fe26985ed0854e1f354330ba44161b2`): `lane-wiki/retro.md`
- `dotnet` + `flock` build-server FD leak note: `lane-wiki/dotnet-flock-gotcha.md`
