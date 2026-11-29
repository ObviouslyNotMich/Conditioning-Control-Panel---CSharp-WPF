# Lane Wiki — `agy-1129-pc-hosts`

Created: 2026-11-29  
Base branch: `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@42848928e618de490f52fcd3ccf3a2f48c37085b` (`avalonia-port/agy-pc-1124-27`)  
Fork remote: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`

## Index

### Setup & Environment
- [environment.md](environment.md) — Tooling, repo state, `agy/base` baseline test results, WPF commit availability, and `/tmp/dotnet.lock` operational lessons.

### Architecture & Decisions
- [architecture.md](architecture.md) — Core move rules (`CounterSheetRules`, `ICounterSurface`), CI `core-guards.sh` constraints, `PrizeCounterHostTests.cs:86` and `LauncherWindow.axaml` `LockdownVeil` gotchas, row #42 `ICounterSheetView` seam, and wear routing design.

### Row Logs (all 6 verified & pushed to `fork`)
- [row-pc-1124-16.md](row-pc-1124-16.md) — Wallet doors drop 2D Prize Counter sheet (`agy/pc-1124-16` @ `155818d532`, `partial`).
- [row-pc-1124-40.md](row-pc-1124-40.md) — `ICounterSurface` transport seam (`agy/pc-1124-40` @ `d74ef8ee04`, `done` / `wired`).
- [row-pc-1124-43.md](row-pc-1124-43.md) — Launcher and panel hold their own sheet (`agy/pc-1124-43` @ `03378a6d31`, `partial`).
- [row-pc-1124-45.md](row-pc-1124-45.md) — Sheet insets 44/40 DIP in Core (`agy/pc-1124-45` @ `71fa51cecc`, `done` / `wired`).
- [row-pc-1124-57.md](row-pc-1124-57.md) — Game doors open 2D sheet inside game window via `GameCounterSheet` (`agy/pc-1124-57` @ `8ebcc01f4f`, `partial`).
- [row-pc-1124-76.md](row-pc-1124-76.md) — Five chess finishes & counter Wear routing (`agy/pc-1124-76` @ `8ea36210dc`, `done` / `wired`).

### Retro
- [retro.md](retro.md) — End-of-lane retrospective on `pc-1124-16` and `/tmp/dotnet.lock` / WPF-test environment improvements.
