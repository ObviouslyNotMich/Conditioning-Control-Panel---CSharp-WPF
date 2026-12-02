# Lane Wiki: agy6-chaos-fx-n2

Base commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local branch `agy/base`, checked out 2026-12-02).

## Planning and Checks
- [open-prs.md](open-prs.md) - Open PR check for all four rows on 2026-12-02 (none taken).
- [ledger-rows.md](ledger-rows.md) - Active `docs/avalonia-parity.html` row line numbers for each lane task as of `ab1886865d`.
- [baseline-tests.md](baseline-tests.md) - Baseline filtered test run on `agy/base` (`ab1886865d`), noting pre-existing failure in `ChaosDvdVideoRestackTests` under combined run.

## Decisions and Lessons
- [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md) - 2026-12-02: `VBCSCompiler` inherits `flock` fd and stalls queued workers; always use `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false`.
- [skia-fallback-rules.md](skia-fallback-rules.md) - 2026-12-02: Never construct UI-thread `AvaloniaObject` brushes in `ICustomDrawOperation.Render`; wrap `PushPreTransform` inside `PushOpacity(..., Bounds)`.

## Retrospective
- [retro.md](retro.md) - 2026-12-02: Retro on Row 4 (`s14-ambient-vault-plus`, first-pass verifier FAIL) and lane-wide `flock` / `VBCSCompiler` stalls.
