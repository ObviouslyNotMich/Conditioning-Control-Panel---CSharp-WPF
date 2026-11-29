# Lane Wiki — `agy-s20-free`

Historical log of decisions, recurring problems, and lessons for lane `agy-s20-free` (base `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` on `CC-Labs-it/Conditioning-Control-Panel`, run on 2026-11-29).

## Rows
- `s20-browser-fullscreen-screen` — START `avalonia-port/cloud-r72-s19-takeover-fullscreen` (PR #5905, base `sync/73-linux`, `dcd8b9836`), **done & pushed** `agy/s20-browser-fullscreen-screen` @ `37a1aef8b1b21b7d08f23621b1fa199d17fd5c5b` (6/6 Core + 21/21 Avalonia passed)
- `s20-lang-relabel` — START `avalonia-port/cloud-r72-s19-games-pill-lockdown` (PR #5674, base `sync/73-linux`, `6ff4dd4c5`), **done & pushed** `agy/s20-lang-relabel` @ `6f49683839c6503a1181f395e9fc00e9723bdbbb` (33/33 Avalonia passed)
- `s20-mod-creator-draft` — START `avalonia-port/cloud-r72-s11-win-mod-creator-2` (PR #5776, base `port/7.2`, `a1f9086e5`), **blocked** (see [row3-mod-creator-draft-blocked.md](row3-mod-creator-draft-blocked.md))

## Conventions, Decisions & Lessons
- [core-move-convention.md](core-move-convention.md) — `CCP.Core` `InternalsVisibleTo` and pure `git mv` pattern (observed at `9d2e36219`)
- [row3-mod-creator-draft-blocked.md](row3-mod-creator-draft-blocked.md) — Why `s20-mod-creator-draft` cannot fit on PR #5776 (`a1f9086e5`)
- [flock-dotnet-daemon-pitfall.md](flock-dotnet-daemon-pitfall.md) — `flock /tmp/dotnet.lock` deadlock via inherited `VBCSCompiler` fd; use `flock -o` + `--disable-build-servers`
- [retro.md](retro.md) — End-of-lane retrospective on worst worker session (`s20-lang-relabel`) and swarm environment friction

## References
- `refs/1769a45980.diff`, `refs/a24b6bd0c0.diff` — WPF commits for `s20-browser-fullscreen-screen`
- `refs/1d6b12dcdb.diff`, `refs/5c660cad5e.diff` — WPF commits for `s20-lang-relabel`
- `refs/58c7a0c945.diff`, `refs/2e3b2465c1.diff` — WPF commits for `s20-mod-creator-draft`
