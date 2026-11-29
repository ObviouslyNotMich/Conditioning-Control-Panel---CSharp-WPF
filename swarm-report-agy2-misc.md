# Swarm Report: `agy2-misc`

- **Date:** 2026-11-29
- **Base (`agy/base` / `origin/sync/73-linux`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- **WPF Spec (`origin/main`):** `3e548931e9b4a8315efaa509e1ff16026adb3c36` (`Merge pull request #5851 from CC-Labs-it/release/7.4.2`)
- **Fork Remote:** `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-lockdown-dose-pulse` | `agy/s12-lockdown-dose-pulse` | `7fbf6e3e99b9763f4708f5ee6c3b88654944466f` | `done` | `CCP.Avalonia/Views/Windows/MainShellWindow.LockdownDose.cs`, `Tests/CCP.Avalonia.Tests/LockdownDoseEngineTests.cs`, `docs/avalonia-parity.html` (293 lines) | `LockdownDoseEngineTests` (19 passed, 0 failed, 0 skipped; 2 new tests red before fix) | Wired conscription reusing Core `LockdownDoseRules` and shared recovery journal plus `PulseEdges(0.8)` after picks (WPF `LockdownDoseKeeper.cs:383-385`); verifier PASS. |
| `s12-rt-engine-check` | `agy/s12-rt-engine-check` | `e356c2a7674f4804bbff937ece5c8ea037a88688` | `done` | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs`, `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRaceProbe.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.FirstRace.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRace.cs`, `docs/avalonia-parity.html` (296 lines) | `LinuxRaceProbe\|FirstRace\|LinuxShell\|LinuxRaceHostTests` (50 passed, 0 failed, 0 skipped; red before fix) | Added bounded `ProbeEngineAsync` and async `TryLaunchAsync`/`StartRaceShell` passing `--no-sandbox` before `main.js`, mapping failures to `rt_engine_start_failed` and cancelling cleanly on panic/close; verifier PASS. |
| `s12-exclusives-arcademy-card` | `agy/s12-exclusives-arcademy-card` | none | `skipped` | none | N/A | Taken by open PRs `#5770` (`RegisterArcademy` + host foundation, `ArcademyExposed => false`) and `#5772` (`ArcademyExposed => true` with class settlement). |
| `s12-tutorial-monitor-card` | `agy/s12-tutorial-monitor-card` | `e7a26bfae3025a6bdbcd1f63fee2f3d0a896c489` | `done` | `CCP.Avalonia/Views/Windows/TutorialOverlay.Monitor.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs`, `Tests/CCP.Avalonia.Tests/TutorialMonitorDimTests.cs`, `docs/avalonia-parity.html` (271 lines) | `Tutorial\|NewEnhancementSourceTests` (99 passed, 0 failed, 0 skipped; 8 new tests red before fix) | Added owned non-activating `MonitorCardWindow` on Windows/composited X11 clamping/flipping on monitor bounds and placing dialog Center steps 30 px above monitor bottom (WPF `TutorialOverlay.xaml.cs:888-981`); verifier PASS. |

## Skipped Rows

- **`s12-exclusives-arcademy-card`** (skipped as taken by open PRs `#5770` and `#5772`):
  - Checked open PRs `#3178`, `#4799`, `#5092`, `#5654`, `#5770`, and stacked `#5772` via `git fetch origin` and diff grep.
  - `#5770` (`avalonia-port/s10-play-tab-split-a`, head `c11ea6d67`) already implements `RegisterArcademy`, `ArcademySpec`, `ArcademyGate`, `HandleArcademyPanic`, `WireArcademy`, and `ArcademyInit` in `CCP.Avalonia/Views/Games/GameWindow.Arcademy.cs`, and intentionally gates `ArcademyExposed => false` (commit `6bea9187b`) until class-ended settlement lands.
  - `#5772` (`avalonia-port/s10-play-tab-split-c`, head `a8d22c95c`, stacked on `#5771` -> `#5770`) adds `GameWindow.ArcademyResults.cs` and flips `ArcademyExposed => true` (commit `71df0162b`), opening the Play door, Exclusives launcher card, and EMI ring.
  - Registering `"arcademy"` on `sync/73-linux` (`ab1886865d`) without `#5770` + `#5772` would expose an uninitialized, ungated, non-settling window and duplicate those open PRs.

## Tests That Already Failed on `agy/base`

- None observed across the targeted filtered suites run for this lane (`LockdownDoseEngineTests`, `LinuxRaceProbe|FirstRace|LinuxShell|LinuxRaceHostTests`, `Tutorial|NewEnhancementSourceTests`). All pre-existing tests in those filters passed.

## Lane Wiki and Retrospective

- Included under `lane-wiki/` on this branch (`index.md`, `setup.md`, `dotnet-flock-build-servers.md`, per-row decision pages, and `retro.md` on the Row 4 worker session).
