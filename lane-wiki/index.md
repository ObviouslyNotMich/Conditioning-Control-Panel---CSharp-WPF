# Lane Wiki: agy2-browser

Started: 2026-11-29
Base commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local `agy/base`)
WPF reference (`origin/main`): `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`

## Setup and Environment
- [environment.md](environment.md) -- Repo refs, build/test lock, NuGet/dotnet setup, and PR check map.
- [pr-checks.md](pr-checks.md) -- Overlap check of all 14 listed open PRs against `sync/73-linux`.
- [dotnet-lock-friction.md](dotnet-lock-friction.md) -- `VBCSCompiler` inheriting `/tmp/dotnet.lock` fd; fix with `flock -o` and `-p:UseSharedCompilation=false`.

## Row Decisions and Findings
- [row-results.md](row-results.md) -- Dated log of completed, verified, and pushed rows with commits, tests, and friction notes.
- [offline-chip-decision.md](offline-chip-decision.md) -- Row 4 (`s12-browser-offline-chip`) strict WPF parity decision vs inaccurate comment in `f979d6a55`.

## Retrospectives
- [retro.md](retro.md) -- Retrospective on Row 4 (`aee7c217eaae33640be5a30c320fbd0a`) and lane-wide friction (`VBCSCompiler` flock leak, stale `r72` PR list, `SandboxNet.Allows`).
