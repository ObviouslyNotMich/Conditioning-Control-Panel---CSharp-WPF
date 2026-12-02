# Row `s22-winter-core` Implementation & Review Notes

- **2026-12-02 UTC** (`agy/s22-winter-core@a8951ccb2f5d65339a1e860dc58db63a28971d30`): Worker `c2dfd8e8db1220c4861c29ac960c6805` completed initial port of `s22-winter-core`.
  - Moved `WinterSeason.cs`, `SeasonCues.cs`, `WinterAudio.cs` from `ConditioningControlPanel/Services/Season/` to `CCP.Core/Services/Season/` via `git mv` (keeping namespace `ConditioningControlPanel.Services.Season`) to avoid duplicate types since `ConditioningControlPanel.csproj` references `CCP.Core.csproj`.
  - Added `WinterSeason.AllowAmbientLoopsProvider` (seeded in WPF `App.xaml.cs` and Avalonia `App.axaml.cs`), plus `"winter"` panic registration in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`.
  - Ported `WinterSettingsCard.axaml(.cs)` into `CCP.Avalonia/Views/Controls/AppSettings/` and hosted it in `GeneralSettingsSection.axaml`.
  - Total diff at `a8951ccb2f`: 18 files changed, 751 insertions, 17 deletions (exceeded ~600-line cap due to 546 lines of tests).
- **2026-12-02 UTC** (Verifier `74a6cf7c7e9302bfe90c7c903d3c4d6d` review of `a8951ccb2f`): **REQUEST CHANGES**. WPF static compile check and `core-guards.sh` passed; 4 concrete fixes requested:
  1. Replace empty `catch { }` in `WinterSettingsCard.axaml.cs:66` with `Diag.Swallowed(ex, "WinterSettingsCard.Refresh")` (per `ConditioningControlPanel/CLAUDE.md` logging policy).
  2. Add `"winter"` to `BlinkStopIds` (`MainShellWindow.BlinkStop.cs:35`) and `RemoteStopIds` (`RemoteStopPass.cs:12`) to match WPF `App.KillAllAudio()` parity.
  3. Subscribe `Sessions.Started` / `Sessions.Stopped` to `WinterSeason.RaiseChanged` in `CCP.Avalonia/App.axaml.cs`.
  4. Deduplicate state-reset boilerplate (`IDisposable` scope) in `WinterSettingsCardTests.cs` and tighten `WinterSeasonTests.cs` so total diff is cleanly `< 600` changed lines without dropping assertions.
- **2026-12-02 UTC** (`agy/s22-winter-core@cd0158e19f9963dd4d63a56455bd76003fd1c1e5`, supersedes `a8951ccb2f`): Worker applied all 4 fixes and amended commit to `cd0158e19f` (`21 files changed, 553 insertions(+), 20 deletions(-)` = 573 changed lines).
- **2026-12-02 UTC** (Verifier `74a6cf7c7e9302bfe90c7c903d3c4d6d` final review of `cd0158e19f`): **PASS**. Fresh-build verification results:
  - `bash .github/scripts/core-guards.sh`: PASS (623 XAML refs checked).
  - `WinterSeasonTests`: 13/13 passed (0 failed, 0 skipped).
  - `WinterSettingsCardTests | PanicSurfacesTests | BlinkStop | RemoteStop`: 26/26 passed (0 failed, 0 skipped).
- **2026-12-02 UTC**: Pushed `agy/s22-winter-core` (`cd0158e19f9963dd4d63a56455bd76003fd1c1e5`) to `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`).
- **2026-12-02 UTC** (Environment / Tooling friction): Running `flock /tmp/dotnet.lock dotnet ...` without `--disable-build-servers` (or `flock -o`) can cause `VBCSCompiler` to inherit the lock file descriptor and stall subsequent builds for up to 10 minutes. Always pass `flock -o /tmp/dotnet.lock` and `--disable-build-servers`.
- **2026-12-02 UTC** (Downstream note for `s22-winter-sounds` / `s22-winter-snowfall`): Avalonia `OnDesktopExit` does not yet call `WinterSeason.RaisePanic()`; wire it once winter audio/overlays exist.
