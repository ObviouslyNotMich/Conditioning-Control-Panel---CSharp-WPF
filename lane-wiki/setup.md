# Setup and Environment (2026-11-29)

- **Date:** 2026-11-29
- **Repo:** `CC-Labs-it/Conditioning-Control-Panel` at `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- **Base commit (`agy/base` and `origin/sync/73-linux`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- **WPF spec ref (`origin/main`):** `3e548931e9b4a8315efaa509e1ff16026adb3c36` (`Merge pull request #5851 from CC-Labs-it/release/7.4.2`)
- **Fork remote:** `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Fork branch check (2026-11-29):** `git ls-remote fork` returned empty for all four `agy/s12-*` branches.
- **Toolchain:** `.NET SDK 10.0.115` at `/usr/lib/dotnet/dotnet`, 2 CPUs, 8 GB RAM.
- **Dotnet lock:** All `dotnet build` and `dotnet test` commands serialize via `flock /tmp/dotnet.lock`. Filtered test runs only (`--filter "FullyQualifiedName~<Class>"`).
- **Skills:** Extracted from `origin/chore/agents-skills-port` to `~/.agents/skills/` and copied to `~/.gemini/skills/`. Never committed to any `agy/*` branch.

## Initial Base Inspection (as of `ab1886865d`, 2026-11-29)
- **Row 1 (`s12-lockdown-dose-pulse`):** `CCP.Avalonia/Views/Windows/MainShellWindow.LockdownDose.cs` has only the 90-line engine-only keeper; `CCP.Core/Services/Haptics/LockdownDoseRules.cs` already holds `Catalog`, `DoseIsEmpty`, `KeysOn`, `WantedFor`, `DoseGraceFor`, `EngineGraceSeconds`, and `PickConscripts`; `CCP.Core/Services/Haptics/LockdownDoseRecovery.cs` holds `RecoverIfNeeded` and `ApplyFlipped`; `App.Possession` is installed at `App.axaml.cs:1174`. Open PRs `#4061` and `#5186` target an older `port/7.2` stack and do not call `PulseEdges`.
- **Row 2 (`s12-rt-engine-check`):** `packaging/linux/rt-engine-check.sh` exists on `ab1886865d`; `LinuxRaceHost.cs` lacks `ProbeEngineAsync` and `TryLaunch` / `StartRaceShell` do not invoke it. Open PR `#5128` adds `ProbeEngineAsync` and tests on `port/7.2` but nothing calls it.
- **Row 3 (`s12-exclusives-arcademy-card`):** `GameWindow.Arcademy.cs` on `ab1886865d` has only the heartbeat foundation and no `RegisterArcademy` body. Open PR `#5770` (listed in row check) adds `RegisterArcademy` gated by `ArcademyExposed => false`, and its stacked open PR `#5772` flips `ArcademyExposed => true` once class settlement lands. Worker must inspect via `git fetch origin` and confirm whether to skip as taken.
- **Row 4 (`s12-tutorial-monitor-card`):** `TutorialOverlay.axaml.cs` places the card inside the host's `OverlayLayer`. Open PRs `#4149`, `#3733`, `#3956`, `#4797` do not change monitor-level placement.
