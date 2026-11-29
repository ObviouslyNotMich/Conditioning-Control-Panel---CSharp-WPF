# Row 2: `agy/add-5867` (`shell-deeper-tab`, PR #5867)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s12-shell-deeper-tab-1` (`b0637ead4`)
- **Final commit**: `a2058b8583bd0f7a33269ce9c9e7b4af9bf96b40` (`port(deeper): report library folder errors and harden browser webcam prompt`)
- **Diff vs merge-base `8e67dba1da`**: `11 files changed, 363 insertions(+), 35 deletions(-)` (398 changed lines)
- **Fork reference**: `fork/agy/shell-deeper-tab` (`ab9bd3361`)

## Key Decisions
- **Welcome card overlap**: On 2026-11-29 at `b0637ead4`, verified against WPF (`ConditioningControlPanel/Views/Tabs/DeeperTabView.xaml:462` has `Visibility="Collapsed"` with no `ShowWelcomeCard` binding; `MainWindow.TabNavigation.cs:469-492` does not call `UpdateDeeperWelcomeCardVisibility()`). Kept PR #5867's implementation rather than the fork's `RefreshWelcomeCard` + `ShowTab` sync.
- **Extras carried over**:
  1. `ExternalOpener.Open(string? target, out string? error)` + panic-closable `ShowDeeperWarningDialog` reusing existing `DeeperEditorErrors` / `"deeper-editor-error"` panic seam.
  2. Browser webcam prompt using Yes/No (`btn_yes`/`btn_no`), per-URL reload dedupe (`OrdinalIgnoreCase`), and immediate close on panic (`"browser-discovery"`) and `NavigationStarting`.

## Verification
- **Pre-fix RED**: Both folder-error tests failed (`Assert.Single()` empty) and both webcam prompt tests failed (`TimeoutException` on panic close; `Expected: "Yes", Actual: "OK"`).
- **Post-fix GREEN**: Worker ran 21/21 (`DeeperTabPartBTests`, `DeeperHubTests`, `BrowserDiscoveryTests`, `SandboxNetTests`); verifier independently confirmed 16/16 (`DeeperTabPartBTests` 4 + `DeeperHubTests` 12) and PASS.
- **Lesson**: `/tmp/dotnet.lock` contention caused two 10-minute background waits during full rebuilds; added `--no-restore`/`--no-build` lock-economy rule to [lane-conventions.md](lane-conventions.md).
