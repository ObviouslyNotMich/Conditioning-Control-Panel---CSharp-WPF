# Lane Wiki — `agy8-s22-radio-service`

## Planning & Setup
- [setup-and-plan.md](setup-and-plan.md) — Base checkout (`8b0c655157`), remote/PR availability check, and row plan for `s22-radio-service`.

## Decisions & Subsystems
- [s22-radio-service.md](s22-radio-service.md) — Port architecture (`git mv` to Core, LibVLC backend, panic/exit wiring without `WinterSeason`) and pre-verification commit summary.

## Recurring Problems & Gotchas
- [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md) — `VBCSCompiler` inherits `flock /tmp/dotnet.lock` FD unless `--disable-build-servers` is passed.

## Retrospective
- [retro.md](retro.md) — Ranked environment-improvement candidates from `s22-radio-service` (`flock --close` wrapper, `CoreMods` mechanical guard, Windows `.part` delete check, reviewer `CODING_STANDARDS.md`, `CLAUDE.md` pruning/pointers).
