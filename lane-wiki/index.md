# Lane Wiki: agy10-s22-winter-sounds

## Setup and Environment
- [setup.md](setup.md): Base commit, remote configuration, open PR check, and lane constraints.
- [flock-dotnet.md](flock-dotnet.md): Why `flock -o /tmp/dotnet.lock` is required to prevent `VBCSCompiler` from holding the build lock.

## Row Decisions
- [s22-winter-sounds-split.md](s22-winter-sounds-split.md): Part 1 (`fe8f79dc6` + `3d022dea4`, 267 lines, pushed) vs Part 2 split for `s22-winter-sounds` under the 300-line budget.

## Retrospectives
- [retro.md](retro.md): End-of-lane retrospective on the `s22-winter-sounds` worker session (flock leak, upfront budget split, seasonal test isolation, Linux WPF compile check).
