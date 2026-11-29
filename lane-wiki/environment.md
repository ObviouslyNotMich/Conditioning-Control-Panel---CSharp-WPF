# Environment and Lane Configuration (2026-11-29)

- Repo: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Base branch: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- WPF reference (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- Fork remote: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Worktrees directory: `/home/antigravity/worktrees/<row-name>`
- Fallback patches directory: `/home/antigravity/out/`
- Skills installed from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`
- .NET SDK: `10.0.115` (plus `8.0.134`)
- Machine limits: 2 CPUs, 8 GB RAM. Serialize all `dotnet build` / `dotnet test` commands using `flock /tmp/dotnet.lock`.
- Test filter command:
  `flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<YourTestClass>"`

## Rows Assigned to `agy2-browser` (as of 2026-11-29)

1. `s12-browser-iframe-media` (START `sync/73-linux`, check PRs #5905, #5888, #5653, #4280, #4051, #4028, #4048, #3907)
2. `s12-browser-domcontent-autoplay` (START `sync/73-linux`, check PRs #5905, #5888, #4051, #4662, #4621, #4609, #4048)
3. `s12-browser-avatarlink-claim` (START `sync/73-linux`, check PRs #4655, #4031, #4051)
4. `s12-browser-offline-chip` (START `sync/73-linux`, check PRs #4655, #4031)
5. `s12-browser-fullscreen-raise` (START `sync/73-linux`, check PRs #4423, #5905)

Note: As of 2026-11-29 `git ls-remote fork`, none of the five `agy/s12-browser-*` branches existed on `fork`.
