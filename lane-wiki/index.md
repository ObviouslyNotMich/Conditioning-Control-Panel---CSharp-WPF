# Lane Wiki: agy15-tube-window

## Overview
- [lane-overview.md](lane-overview.md) - Setup commit, fork remote, open PR checks, worktrees, and dotnet lock protocol.
- [dotnet-lock-protocol.md](dotnet-lock-protocol.md) - Why `flock -o` and `-p:UseSharedCompilation=false` prevent `VBCSCompiler` FD lock leaks.
- [git-author-config.md](git-author-config.md) - Corrupted `~/.gitconfig` author incident and fix to match `agy-s15` commits.

## Rows
- [row-1-service-reactions.md](row-1-service-reactions.md) - Row 1 (`agy/s16-tube-service-reactions`, commit `06f021ab9`) verified PASS after 1 fix cycle and pushed.
- [row-2-generation-pill.md](row-2-generation-pill.md) - Row 2 (`agy/s16-tube-generation-pill`, commit `045bd6183`) verified PASS and pushed.
- [row-3-legacy-gif.md](row-3-legacy-gif.md) - Row 3 (`agy/s16-tube-legacy-gif`, commit `f89cd326c`) verified PASS and pushed.
- [row-4-note-clip.md](row-4-note-clip.md) - Row 4 (`agy/s16-tube-note-clip`, commit `534581740`) verified PASS after 1 fix cycle and pushed.

## Retrospective
- [retro.md](retro.md) - Retrospective on Row 1 (`s16-tube-service-reactions`) and lane-wide friction (lock FD leak, gitconfig corruption, Spec bubble miss parity, headless timer determinism, API rate limit).
