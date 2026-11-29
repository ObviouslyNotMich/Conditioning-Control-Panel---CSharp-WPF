# Lane Setup (2026-11-29)

- On 2026-11-29, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`) to local branch `agy/base`.
- `origin/main` was at `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`.
- Added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Verified `git ls-remote fork 'refs/heads/agy/s12-leash-explain-art'` returned empty on 2026-11-29.
- Installed repo skills from `chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.
- Machine limits: 2 CPUs, 8 GB RAM, .NET SDK 10.0.115 installed. Serialize all `dotnet` commands with `flock /tmp/dotnet.lock` and run filtered tests only.

## Open PR Checks (2026-11-29)
Checked PRs listed for `s12-leash-explain-art` against `CC-Labs-it/Conditioning-Control-Panel`:
- PR #5719 (`avalonia-port/cloud-r72-s10-views-tab-leash-1`): touches `LeashTabView` offer look and gold button. Does not implement `LeashExplainArt` or entrance motion.
- PR #5988 (`avalonia-port/agy-ctrl-friends-drawer`): adds pill glow parameters to `LeashAskCard.cs` and `LeashExplainWindow.cs`. Does not implement `LeashExplainArt` or entrance motion.
- PR #4060 (`avalonia-port/cloud-r72-row4-views-tab-leash`): updates Wayland cut hint copy in `LeashAskCard.cs:210`. Does not implement `LeashExplainArt` or entrance motion.

Row `s12-leash-explain-art` is open and not taken.
