# Row 4: `s12-tutorial-monitor-card` (2026-11-29)

- **Status:** `DONE` and pushed to `fork` as `agy/s12-tutorial-monitor-card` (`e7a26bfae3025a6bdbcd1f63fee2f3d0a896c489`).
- **Base:** `origin/sync/73-linux` (`ab1886865d`).
- **Diff:** `5 files changed, 259 insertions(+), 12 deletions(-)` (271 changed lines, under 300).
- **Open PR check (2026-11-29):** `#3733`, `#3956`, `#4149`, `#4797` fetched and checked; none moved the tutorial card onto the monitor.
- **Implementation:** Added owned non-activating `MonitorCardWindow` in `CCP.Avalonia/Views/Windows/TutorialOverlay.Monitor.cs` on Windows and composited X11 (plus `ForceMonitorDimForTests` in headless), restacked above `_monitorDim`, clamping and flipping against monitor bounds and placing dialog `Center` steps 30 px above the monitor bottom (matching `origin/main:ConditioningControlPanel/Windows/TutorialOverlay.xaml:8-10` and `TutorialOverlay.xaml.cs:888-981`). Extracted shared `ComputeClampedPanelPosition` in `TutorialOverlay.axaml.cs`, wired `RemoveCardWindow` and `FadeOutCardWindow` in `TutorialOverlay.Stage.cs`, and kept native Wayland / non-composited X11 on the host `OverlayLayer` fallback.
- **Tests:** `Tutorial|NewEnhancementSourceTests`: 99 passed, 0 failed, 0 skipped (8 new tests in `TutorialMonitorDimTests.cs`, confirmed 8/8 red before fix and 99/99 green on full Release rebuild by independent verifier).
- **Ledger:** Updated only the `win-tutorial-overlay` row in `docs/avalonia-parity.html`; status kept `stub`.
- **Verifier non-blocking notes:** `_cardWindow` does not hook its own `Closed` event (same as `_monitorDim`), and tight sizing to `TextPanel.DesiredSize` clips the 20 px outer `BoxShadow` halo.
- **Related:** [setup.md](setup.md), [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md), [index.md](index.md).
