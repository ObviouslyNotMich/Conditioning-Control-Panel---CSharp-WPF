# Row 3: `s12-exclusives-arcademy-card` (2026-11-29)

- **Decision:** `SKIPPED` (taken by open PRs `#5770` and `#5772`).
- **Checked on 2026-11-29 against `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`):**
  - `#3178`: only toggles `ExclusiveFeature.ArcademyDoorProvider` in perf test setup; no registration or host.
  - `#4799`, `#5092`, `#5654`: no matches for `RegisterArcademy`, `ArcademyExposed`, or `ArcademyDoorProvider`.
  - `#5770` (`avalonia-port/s10-play-tab-split-a`, head `c11ea6d67`, OPEN): implements `RegisterArcademy`, `ArcademySpec`, `ArcademyGate`, `HandleArcademyPanic`, `WireArcademy`, and `ArcademyInit` in `CCP.Avalonia/Views/Games/GameWindow.Arcademy.cs`, and intentionally sets `ArcademyExposed => false` in commit `6bea9187b` until class settlement lands.
  - `#5772` (`avalonia-port/s10-play-tab-split-c`, head `a8d22c95c`, OPEN, stacked on `#5771` -> `#5770`): adds `GameWindow.ArcademyResults.cs` and flips `ArcademyExposed => true` in commit `71df0162b`, opening the Play door, Exclusives launcher card, and EMI ring.
- **Why not register on `ab1886865d` alone:** All Exclusives/Play wiring on `ab1886865d` already delegates to `GameWindow.Games.ContainsKey("arcademy")` (`App.axaml.cs:1671`, `ExclusivesTabView.axaml.cs:613`, `MainShellWindow.Exclusives.cs:84`), while `GameWindow.Arcademy.cs` has only the heartbeat foundation (no gate, no carrier/init, no panic ladder, no results settlement). Registering `"arcademy"` without `#5770` + `#5772` would expose a broken window and duplicate open PRs.
- **Related:** [setup.md](setup.md), [index.md](index.md).
