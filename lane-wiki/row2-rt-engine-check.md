# Row 2: `s12-rt-engine-check` (2026-11-29)

- **Status:** `DONE` and pushed to `fork` as `agy/s12-rt-engine-check` (`e356c2a7674f4804bbff937ece5c8ea037a88688`).
- **Base:** `origin/sync/73-linux` (`ab1886865d`).
- **Diff:** `7 files changed, 276 insertions(+), 20 deletions(-)` (296 changed lines, under 300).
- **Open PR check (2026-11-29):** `#5128` (`avalonia-port/cloud-r72-row8-rt-linux-packaging--rt-host-sandbox-probe`) fetched and diffed against `origin/port/7.2`; it only defines `ProbeEngineAsync` and standalone tests without calling it from `StartRaceShell` or `TryLaunch`.
- **Implementation:** Added bounded `LinuxRaceHost.ProbeEngineAsync` (4 s deadline, `/bin/bash`, process-tree kill on cancel, exit-code-0 check, allowlist of empty or `--no-sandbox`, stderr logging) and async `TryLaunchAsync` placing `--no-sandbox` before `main.js` in the `setsid` Electron argument list. Wired `GameWindow.FirstRace.cs` (`StartRaceShell` / `FinishRaceShellAsync` / `StartRaceShellAsync` / `DownloadRaceEngine`) and `GameWindow.cs` (`IsRaceLaunching` / `CancelRaceLaunch`) so probe failures map to `rt_engine_start_failed` and panic/close cancels in-flight probes without showing an error card. Verified against `origin/main:ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-122` and `packaging/linux/rt-engine-check.sh`.
- **Tests:** `LinuxRaceProbe|FirstRace|LinuxShell|LinuxRaceHostTests`: 50 passed, 0 failed, 0 skipped (red compile/test failure before fix and green pass after fix confirmed by worker and independent verifier).
- **Ledger:** Updated only the `rt-linux-packaging` row in `docs/avalonia-parity.html` (line 62); status kept `stub`.
- **Related:** [setup.md](setup.md), [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md), [index.md](index.md).
