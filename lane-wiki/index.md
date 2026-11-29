# Lane agy2-misc Wiki Index

Dated log of setup, row decisions, lessons, and retro for lane `agy2-misc` (started 2026-11-29).

## Setup and Environment
- [setup.md](setup.md): Base commit `ab1886865d` (`sync/73-linux`), remotes (`origin`, `fork`), toolchain (`net10.0`), dotnet build lock (`/tmp/dotnet.lock`), and initial PR pre-scan.
- [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md): Why `flock -o /tmp/dotnet.lock ... --disable-build-servers` (and `dotnet build-server shutdown`) is needed so detached `VBCSCompiler` processes do not hold `/tmp/dotnet.lock`.

## Row Decisions
- [row1-lockdown-dose-pulse.md](row1-lockdown-dose-pulse.md): Done and pushed (`7fbf6e3e99`, 293 changed lines, 19/19 `LockdownDoseEngineTests` passing) on 2026-11-29.
- [row2-rt-engine-check.md](row2-rt-engine-check.md): Done and pushed (`e356c2a767`, 296 changed lines, 50/50 race tests passing) on 2026-11-29.
- [row3-exclusives-arcademy-card.md](row3-exclusives-arcademy-card.md): Skipped on 2026-11-29 as taken by open PRs `#5770` (`RegisterArcademy` + host foundation) and `#5772` (`ArcademyExposed => true` with class settlement).
- [row4-tutorial-monitor-card.md](row4-tutorial-monitor-card.md): Done and pushed (`e7a26bfae3`, 271 changed lines, 99/99 tutorial tests passing) on 2026-11-29.

## Retrospective
- [retro.md](retro.md): Retrospective on Row 4 worker session (`d60c5455d0fd6de3914308cbb1090c05`, 2026-11-29) covering `flock`/`VBCSCompiler` lock starvation, mechanical pre-verify checks, compiler warning flood, Avalonia test threading, and pre-flight PR checks.
