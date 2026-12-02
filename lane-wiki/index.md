# Lane Wiki: agy15-s22-snow-ledges-a

## Setup and State
- [lane-setup.md](lane-setup.md): Base commit, PR check, SkiaSharp pins, and Part 1/Part 2 split plan.
- [env-gotchas.md](env-gotchas.md): `~/.gitconfig` rate-limit corruption fix, `flock -o` / `--disable-build-servers` for `VBCSCompiler`, Linux WPF cross-compile check, and Avalonia `IsVisible` vs `IsEffectivelyVisible`.

## Delivered Parts
- [part1-snowledge.md](part1-snowledge.md): Part 1 (`agy/s22-winter-snow-ledges-a`, commit `2f3ab430e7`) moving `SnowLedge` to Core with unit tests.
- [part2-avalonia-ledges.md](part2-avalonia-ledges.md): Part 2 (`agy/s22-winter-snow-ledges-a-part2`, commit `e8c504bf58`) porting `SnowEdges`, `SnowSilhouette`, `WinterLayer` ledges + cap rendering + panic clear, and Avalonia tests.

## Retrospective
- [retro.md](retro.md): Retrospective on Worker 2 (`6e65a70633c8cfaaa28f0916d23f96f8`) and lane-wide environment friction.
