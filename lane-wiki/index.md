# Lane Wiki: agy2-flash

Historical record for lane `agy2-flash` (2026-11-29).

## Lane Scope

- [row-plan.md](row-plan.md): Planned rows, stacking order, and open PR overlap checks (2026-11-29).

## Decisions and Subsystems

- [row1-natasha-roll.md](row1-natasha-roll.md): Row 1 (`e70b900c10`) completed, verified, pushed, and seams left for Row 2 (2026-11-29).
- [row2-natasha-dodge.md](row2-natasha-dodge.md): Row 2 (`863ad3badb`) stacked on Row 1, verified, and pushed (2026-11-29).
- [dotnet-flock.md](dotnet-flock.md): Use `flock -o` and `--disable-build-servers` for serialized dotnet builds (2026-11-29).
- [wpf-line-offset.md](wpf-line-offset.md): `FlashService.cs` is 6 lines later on `sync/73-linux` than on `origin/main` after L1672 (2026-11-29).
- `docs/avalonia-parity.html` line 515 is the active `feat-flash` ledger row tracking Natasha gaps as of `ab1886865d` (2026-11-29).

## Retrospectives

- [retro.md](retro.md): Retrospective on Worker 1 (`s12-flash-natasha-roll`), covering `flock`/`VBCSCompiler` lock hang, `origin/main` citation drift, verbose build warnings, and duplicate parity rows (2026-11-29).
