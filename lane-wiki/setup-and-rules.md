# Setup and Rules: agy6-chaos-hud-hub-n2

Date: 2026-12-01

## Repository State
- On 2026-12-01, `agy/base` was created from `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`, PR #5926).
- As of 2026-12-01, `origin/main` is `3e548931e9b4a8315efaa509e1ff16026adb3c36`. Always verify WPF `file:line` citations against `origin/main` (via `git show origin/main:<path>` or line-checked copy).
- Remote `fork` points to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Skills were extracted from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.

## Fork and Open PR Checks (2026-12-01)
- `git ls-remote fork` returned nothing for `agy/s14-tube-zorder-stand-down`, `agy/s14-chaos-hud-left-click`, and `agy/s14-chaos-hud-tip-timing`.
- Full GraphQL scan of open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `GameActivity.cs`, `NativeWindowOwner.cs`, `AvatarTubeWindow.InputShape.cs`, or `ChaosHudWindow.axaml.cs`:
  - `#5213` (`avalonia-port/cloud-r72-flake-chaos-hud-grace-timer`), `#5884` (`avalonia-port/cloud-r72-s12-chaos-hud-window-1`): diff against `origin/sync/73-linux` had no matches for strip/side left-click restriction or tooltip 250 ms / 30 s timing.
  - `#5221`, `#5288`, `#5294`, `#5743`: touched `NativeWindowOwner.cs`, none touched `GameActivity.cs` or `AvatarTubeWindow.InputShape.cs`, and none implemented `AnyHostActive` or tube Z-order stand-down.
- All three rows are clear to implement.

## Worktrees
- `/home/antigravity/worktrees/s14-tube-zorder-stand-down` (`agy/s14-tube-zorder-stand-down`)
- `/home/antigravity/worktrees/s14-chaos-hud-left-click` (`agy/s14-chaos-hud-left-click`)
- `/home/antigravity/worktrees/s14-chaos-hud-tip-timing` (`agy/s14-chaos-hud-tip-timing`)

## Resource and Port Guardrails
- Machine has 2 CPUs and 8 GB RAM. Serialize every `dotnet` build/test call across all worktrees with `flock -o /tmp/dotnet.lock` and `-p:UseSharedCompilation=false -nr:false` (learned 2026-12-01 during Row 3: plain `flock` without `-o` lets Roslyn's background `VBCSCompiler` daemon inherit and hold `/tmp/dotnet.lock` after `dotnet` exits).
- Always run filtered Release tests:
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false -nr:false --filter "FullyQualifiedName~<TestClass>"`
- Keep each row diff against `origin/sync/73-linux` under 300 changed lines (tests included).
- Plain punctuation in docs, comments, commit messages, and strings: no em or en dashes, no exclamation marks.
- Update only the matching ledger row in `docs/avalonia-parity.html` (`avatar-tube-window` / `chaos-webview-host` or `chaos-hud-window`), never setting `verified`.
