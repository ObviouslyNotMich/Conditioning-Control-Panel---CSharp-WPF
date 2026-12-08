# Lane Wiki: agy19-linux-platform

Historical index for lane `agy19-linux-platform`, started on 2026-12-08 against `CC-Labs-it/Conditioning-Control-Panel@fc80458e67` (`lp/candidate-1207`).

## Setup and Conventions
- [setup.md](setup.md) - Repo state, worktree layout, fork remote, and skill installation on 2026-12-08.
- [port-rules.md](port-rules.md) - Shared port rules, test serialization (`flock -o /tmp/dotnet.lock --disable-build-servers`), and punctuation/localization gates for all workers and verifiers.
- [dotnet-flock.md](dotnet-flock.md) - Friction log: MSBuild nodeReuse daemons inheriting `/tmp/dotnet.lock` and the `flock -o` + `--disable-build-servers` fix (2026-12-08).

## Row Notes
- [row-n14.md](row-n14.md) - N14 (`agy/1208-room-warp-restore`, `0e3d4b8292`): RoomWarpEffect `SizeToContent` content-sized restore and non-Normal `WindowState` fix (verified 2026-12-08).
- [row-n16.md](row-n16.md) - N16 (`agy/1208-x11-alttab`, `052d139763`): X11 Alt+Tab Gamer Girl detection; dropped sticky Alt bools in favor of gated `XQueryKeymap` (verified 2026-12-08).
- [row-n40.md](row-n40.md) - N40 (`agy/1208-awareness-portal-notice`, `a35f097bb6`): Linux-only one-shot Wayland portal refusal notice localized across all 10 languages (verified 2026-12-08).

## Retrospective
- [retro.md](retro.md) - Retrospective on `worker-n14` covering `flock -o` build-server deadlocks, `AVLN3001` log noise, Avalonia `SizeToContent` traps, stateful-vs-stateless parity review rule, and localization checks (2026-12-08).
