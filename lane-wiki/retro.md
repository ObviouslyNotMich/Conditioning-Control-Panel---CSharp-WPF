# Retrospective: Worker Session for s22-winter-hats

Date: 2026-12-02
Session reviewed: `Winter Hats Port Worker` (`484ec4902b55a65d08c3a4205b21cd41`) on `CC-Labs-it/Conditioning-Control-Panel@b087c1f214d4060d2c286965258105ed3efb95b1` (base `a62a8e15f9`).
Outcome: Row completed cleanly and passed independent verification on first review (`295` changed lines, `4/4` `WinterHatsTests`, `65/65` targeted regression tests), but elapsed wall time was ~87 minutes (`08:03Z` to `09:30Z`) due to preventable build-lock stalls and tool-output noise.

## Candidates for Improvement (Ordered by Severity)

### 1. Tool Economy / Build Lock Hang (High Severity)
- **Evidence**: Worker task logs `task-51.log` (`08:12:30Z`), `task-57.log` (`08:23:14Z`), `task-69.log` (`08:35:16Z`), `task-88.log` (`08:47:39Z`), `task-106.log` (`08:59:55Z`), and `task-122.log` (`09:13:54Z`) show five consecutive 11 to 13 minute gaps between `dotnet` invocations. Once the worker switched to `flock -o /tmp/dotnet.lock` around `09:18Z` (`task-155.log`, `task-159.log`, `task-165.log`), build/test turns dropped to 1 to 2 minutes.
- **Root cause**: Plain `flock /tmp/dotnet.lock dotnet ...` leaves the lock file descriptor open across `exec`. `dotnet` spawns persistent background `MSBuild` and `VBCSCompiler` server daemons that inherit that open fd and keep `/tmp/dotnet.lock` locked until their 10-minute idle timeout expires.
- **Recommendation**: Update worker briefs and `CLAUDE.md` / lane runner guidance to always invoke serialized dotnet commands with `flock -o /tmp/dotnet.lock dotnet ... -nr:false /p:UseSharedCompilation=false` (or `flock -o` at minimum) so child compiler servers never hold the lock fd after `dotnet` exits. This would have cut the session from ~87 minutes to ~20 minutes.

### 2. Automated Checks / Test Scope Hygiene (Medium Severity)
- **Evidence**: Verifier noted that `Tests/CCP.Avalonia.Tests/WinterHatsTests.cs` (`Scope.Dispose()`) calls `App.SeedWinter()` without restoring `WinterSeason.AllowAmbientLoopsProvider` or unsubscribing `AmbientFxCanvas.Env.MotionGateChanged -= WinterSeason.RaiseChanged` (unlike `WinterSettingsCardTests`, fixed in base commit `a62a8e15f9`).
- **Root cause**: `App.SeedWinter()` mutates two process-wide statics, and there is no shared test helper or analyzer enforcing symmetric cleanup across winter tests.
- **Recommendation**: Add an internal `IDisposable` helper (e.g. `WinterTestScope`) in `Tests/Shared/` or `Tests/CCP.Avalonia.Tests/` that snapshots and restores `WinterSeason.Clock`, `WinterSeason.AllowAmbientLoopsProvider`, `CoreSettings.ServiceProvider`, `BeatLoop.Time`, and `MotionGateChanged` subscription in one place, so future `s22-winter-*` lanes cannot drift on cleanup.

### 3. Navigation / Headless Skia Rendering Pointer (Medium Severity)
- **Evidence**: `task-122.log` failed `SparkleWallet_CroupierWearsSmoothedPixelHat_CoversVisorAndFollowsSeason` with `visor green 0 of 0`, and `task-159.log` hit `CS1061` for missing `using Avalonia.Headless;` during the refactor.
- **Root cause**: Avalonia headless tests default to `UseHeadlessDrawing = true` (which produces empty bitmaps on `RenderTargetBitmap.Render`). Pixel-readback tests require `.UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })` plus `using Avalonia.Headless;`.
- **Recommendation**: Add a short one-line navigation pointer in `CLAUDE.md` pointing to an existing Skia pixel-readback test pattern so headless rendering lanes do not lose a build cycle discovering `UseHeadlessDrawing = false`.

### 4. Tool Economy / Build Warning Noise and Over-Broad Regression Filter (Low-Medium Severity)
- **Evidence**: `task-51.log` (335 KB), `task-69.log` (232 KB), `task-106.log` (178 KB), and `task-155.log` (178 KB) were dominated by hundreds of pre-existing `AVLN3001`, `CA1416`, `xUnit1051`, and `CS0105` warnings from untouched files. Separately, `task-171.log` ran `EmiDeskEquipmentTests|LauncherWindowTests` (53 tests), which took `6 m 19 s` on 2 CPUs even though `LauncherWindow.axaml` was untouched.
- **Recommendation**: Pass `-clp:ErrorsOnly` (or `-p:WarningLevel=0` only during rapid red-green loops, with full warnings checked once before commit) to cut tool output tokens by >95%, and keep post-change regression filters tightly scoped to files actually modified plus direct wiring tests.

### 5. Information Access / Line-Citation Base Clarity (Low Severity)
- **Evidence**: Verifier noted that local `origin/main` in this clone sits at 7.4.2 (`3e548931e`) while the 7.4.3 WPF files cited in `docs/avalonia-parity.html` (`WinterHats.cs:26`, `SparkleWallet.xaml:38`, `App.xaml.cs:2977`) live on the synced 7.4.3 base branch `avalonia-port/agy-s22-winter-core` (`a62a8e15f9`).
- **Recommendation**: In future main-sync lane briefs, explicitly name the synced WPF base ref (`avalonia-port/agy-s22-winter-core` / `release/7.4.3`) when `origin/main` predates the sync.
