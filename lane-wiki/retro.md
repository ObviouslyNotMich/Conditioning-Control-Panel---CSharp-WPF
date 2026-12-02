# Retrospective: s22-winter-sounds Worker Session (2026-12-02)

Session reviewed: `s22-winter-sounds` worker (`eca7331b21a44f17fdaa4c7f0d00d1e1`) on `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9` producing commits `fe8f79dc6` and `3d022dea4` (branch `agy/s22-winter-sounds`). Primary sources: worker reports (pass 1 and pass 2), verifier reports (`805d2e70cb61ec0d6c3397e59a866227`, pass 1 FAIL and pass 2 PASS), git history, and repo docs/scripts (`CLAUDE.md`, `.github/scripts/core-guards.sh`).

Candidates are ranked by severity.

## 1. High: Tool economy - `flock` without `-o` stalled builds via `VBCSCompiler`
- **What happened:** The worker ran `flock /tmp/dotnet.lock dotnet test ...` as suggested by the lane brief. The persistent Roslyn `VBCSCompiler` server inherited the lock file descriptor and held `/tmp/dotnet.lock` for its 10-minute idle lifetime, blocking subsequent builds until the worker switched to `flock -o /tmp/dotnet.lock`.
- **Environment improvement:** Always specify `flock -o /tmp/dotnet.lock` in lane templates and `.github/scripts/cloud-test-env.sh` (or provide a one-line wrapper script in the VM) so child compiler daemons never inherit the lock fd.

## 2. High: Planning / Navigation - Late split under the 300-line budget caused rework and a tautological test
- **What happened:** The worker spent ~51 minutes implementing the full row (including `CCP.Avalonia/Platform/WinterSounds.cs` and tests `CuesLevelsSnowSilenceAndIdleCloseMatchWpf` and `PanicBlinkRemoteExitAndQueuedStartRaceAreStopped`), discovered the full diff exceeded the 300-changed-lines budget, and trimmed back to Part 1 (`fe8f79dc6`, 273 lines). During the trim, a vestigial panic test (`PanicBlinkAndRemoteStopRouteWinterSurfaceToMixerSilence`) remained that manually wired `WinterSeason.Panic += mix.Silence` in the test body because Part 2 had been backed out, triggering Verifier Pass 1 FAIL.
- **Environment improvement:** When a row's WPF source files alone exceed the PR line budget (here `ConditioningControlPanel/Services/Season/WinterSounds.cs` is 360 lines at `a62a8e15f9`), the coordinator should decide and name the Part 1 / Part 2 cut in the worker brief before coding starts, or instruct workers to estimate line count and commit to the slice before writing the first test.

## 3. Medium: Automated checks - Unisolated static seasonal clock and save hook in Avalonia test helpers
- **What happened:** Wiring `LauncherWindow.Fx.cs:156` to suppress `"launcher-click"` during `WinterSeason.IsOn` and routing `LauncherWindow.Sound.cs` through `WinterAudio.Muted` exposed an existing test (`Tests/CCP.Avalonia.Tests/LauncherFxTests.cs:683-707`) whose `Run(...)` helper created `new SettingsService()` on the real user-data path without pinning `WinterSeason.Clock` or stubbing `WinterAudio.SaveAction`. It passed on 2026-12-02 but would have failed automatically on Dec 15 through Jan 6 and written to disk. Verifier Pass 1 caught this before push; fixed in `3d022dea4`.
- **Environment improvement:** Add a shared headless test scope helper (used by `LauncherFxTests.Run` and similar test harnesses) that pins `WinterSeason.Clock` to a fixed off-season date, stubs `WinterAudio.SaveAction`, and uses a temp `SettingsService(path)` by default.

## 4. Low: Information access - No Linux compile check for WPF edits
- **What happened:** Moving `WinterSoundsMixer.cs` to `CCP.Core` required a 5-line `MixProvider : ISampleProvider` adapter in WPF `ConditioningControlPanel/Services/Season/WinterSounds.cs:60-64, 275`. On Linux, `ConditioningControlPanel.csproj` (`net10.0-windows`) had no restored assets and could not be compiled offline, so WPF compatibility was verified by static inspection only.
- **Environment improvement:** Document the exact `RCHECK_WIN=1` CI gate (or `-p:EnableWindowsTargeting=true` restore/compile step where viable) in a short pointer doc for lanes that move files from `ConditioningControlPanel/` into `CCP.Core/`.
