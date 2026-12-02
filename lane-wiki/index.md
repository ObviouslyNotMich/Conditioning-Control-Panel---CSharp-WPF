# Lane Wiki: agy6-shell-nav-billboard-n2

## Setup and Environment
- [setup.md](setup.md) - Base repo state, remote refs, open PR pre-check, and dotnet serialization rules (2026-12-01).
- [dotnet-flock-deadlock.md](dotnet-flock-deadlock.md) - Roslyn VBCSCompiler FD inheritance deadlock on `flock /tmp/dotnet.lock` and the `flock -o ... -p:UseSharedCompilation=false` mitigation (2026-12-01).

## Row Decisions and Outcomes
- [row-s14-billboard-link-copy.md](row-s14-billboard-link-copy.md) - Pushed `74e90b5be8968ccea48283dac642f517eddd8677` to `fork` (`agy/s14-billboard-link-copy`), verified PASS, `DashboardFoldBillboardTests` 8/8 (2026-12-01).
- [row-s14-deeper-hub-stale.md](row-s14-deeper-hub-stale.md) - Pushed `135e614e6f068adf7aa987ce71e1f3675371a371` to `fork` (`agy/s14-deeper-hub-stale`), verified PASS, `DeeperHubTests` 14/14 (2026-12-01).
- [row-s14-deeper-tab-retire.md](row-s14-deeper-tab-retire.md) - Pushed `391e6d6d1085d3ef348b9226d66bfabb511864bf` to `fork` (`agy/s14-deeper-tab-retire`), verified PASS, `TabTransitionsTests` 20/20 (63/63 with Deeper tests) (2026-12-01).
- [row-s14-bark-playeyes-alias.md](row-s14-bark-playeyes-alias.md) - Pushed `1d9137f8f55a03871e6d7638effb9210c81657c0` to `fork` (`agy/s14-bark-playeyes-alias`), verified PASS, `TabNavigationTests` 1/1 (2026-12-01).

## Retrospectives
- [retro.md](retro.md) - Retrospective on worst worker session (`s14-deeper-tab-retire`) and swarm-wide `flock`/VBCSCompiler and test-flake findings (2026-12-01).
