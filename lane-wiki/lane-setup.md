# Lane Setup: agy2-billboard

- On 2026-11-29, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`) as local branch `agy/base`.
- On 2026-11-29, `origin/main` was at `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`.
- On 2026-11-29, verified `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`) had neither `refs/heads/agy/s12-billboard-live-card` nor `refs/heads/agy/s12-billboard-featured-match`.
- On 2026-11-29, checked open PRs against `sync/73-linux`:
  - PR #5268 (`avalonia-port/cloud-r72-row8-shell-dashboard-billboard--billboard-board-card`): wires `BoardProvider` and `BoardService` only; explicitly notes `Live waits on a Lobby service (none on this head)`. Does not cover `LiveProvider` or `FeaturedProvider`.
  - PR #3553 (`avalonia-port/cloud-r72-pb-ctrl-sparkle-wallet`): updates `OpenBillboardBackRoom` in `MainShellWindow.DashboardBillboard.cs` to launch `BackRoomId`. Does not cover `LiveProvider` or `FeaturedProvider`.
- On 2026-11-29, extracted skills from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.
- Resource constraint: 2 CPUs, 8 GB RAM. All `dotnet build` and `dotnet test` commands must run under `flock /tmp/dotnet.lock` and use `--filter "FullyQualifiedName~<TestClass>"`.
