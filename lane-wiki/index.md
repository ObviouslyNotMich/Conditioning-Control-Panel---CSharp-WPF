# Lane Wiki: agy6-assets-quests-n2

Started: 2026-12-01 (UTC 2026-12-02)
Completed: 2026-12-01 (UTC 2026-12-02)
Base commit: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local `agy/base`)
Upstream: `CC-Labs-it/Conditioning-Control-Panel`
Fork: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`

## Rows
1. [row-1-packs-strip.md](row-1-packs-strip.md) - `agy/s14-assets-packs-strip` (`706e427957`, `partial` Part 1a, pushed, 15/15 filtered tests).
2. [row-2-packs-preview.md](row-2-packs-preview.md) - `agy/s14-assets-packs-preview` (`c6bdb7dd14`, `done`, pushed, 4/4 `AssetsTabPacksCatalogTests` + 23/23 `AssetsTabTests`).
3. [row-3-weekly-hover.md](row-3-weekly-hover.md) - `agy/s14-quests-weekly-hover` (`ce37157cfe`, `done`, pushed, 3/3 `WeeklyQuestHoverTests` + 10/10 quest regression).
4. [row-4-open-sfx.md](row-4-open-sfx.md) - `agy/s14-quests-open-sfx` (`96f750acff`, `done`, pushed, 8/8 `QuestSfxTests`).

## Decisions and Lessons
- [precheck-open-prs.md](precheck-open-prs.md) - Open PR and fork branch overlap audit on 2026-12-01.
- [dotnet-lock-fd-leak.md](dotnet-lock-fd-leak.md) - MSBuild/VBCSCompiler fd leak with plain `flock /tmp/dotnet.lock` and the `flock -o --disable-build-servers` fix.

## Retrospective
- [retro.md](retro.md) - End-of-lane retrospective on Row 1 worker session (`1da574842dc3f0af9e69d00af2ffcd07`).
