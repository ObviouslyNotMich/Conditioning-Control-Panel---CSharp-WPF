# Lane Wiki: agy2-awareness

Dated index of decisions, subsystem findings, and lessons for lane `agy2-awareness`.

## Setup and Architecture

- [lane-setup.md](lane-setup.md) - Base commit, remotes, open PR checks, and worktree layout recorded on 2026-11-29.
- [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md) - Passing `-p:UseSharedCompilation=false` under `flock /tmp/dotnet.lock` avoids `VBCSCompiler` holding the lock fd (2026-11-29).

## Row Decisions and Findings

- [row1-media-watcher.md](row1-media-watcher.md) - Row 1 (`agy/s12-awareness-media-watcher`) wired Linux MPRIS factory and observer seam, verified and pushed at `0fab9c5b6b` on 2026-11-29.
- [row2-arbiter-speaker.md](row2-arbiter-speaker.md) - Row 2 (`agy/s12-awareness-arbiter-speaker`, stacked on Row 1) added panic-safe awareness cancellation and speech guards and wired arbiter speaker/line-source/routing, verified and pushed at `be81354fab` on 2026-11-29.
- [row3-older-band.md](row3-older-band.md) - Row 3 (`agy/s12-awareness-older-band`) switched `_isLegacyPipeline` to `AwarenessObserver.IsEnabled`, verified and pushed at `da20dadae2` on 2026-11-29.

## Retrospectives

- [retro.md](retro.md) - End-of-lane retrospective on Row 2 (`fd3f9a6127` vs `be81354fab`) and lane build-lock friction, recorded on 2026-11-29.
