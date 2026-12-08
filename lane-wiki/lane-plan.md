# Lane Plan: agy19-small-hosts

## Setup (2026-12-08)
- Base repo: `CC-Labs-it/Conditioning-Control-Panel` at `fc80458e67b2f28c710025826533ce9a6848c490` (`lp/candidate-1207`, local branch `agy/base`).
- Fork remote: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-08, `git ls-remote fork` confirmed none of `agy/1208-webview-post-queue`, `agy/1208-arcademy-bag`, `agy/1208-launcher-dot`, or `agy/report-agy19-small-hosts` existed on `fork`.
- Skills extracted on 2026-12-08 from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills` (kept outside all patches).
- Worktrees created under `/home/antigravity/worktrees/` from `origin/lp/candidate-1207`.

## Assigned Rows (2026-12-08)
1. **N29** (`chaos-webview-host`) -> `agy/1208-webview-post-queue` in `/home/antigravity/worktrees/1208-webview-post-queue`
   - Scope: message post queue until page ready in `CCP.Avalonia/Views/Games/GameWindow.cs` (:732-740) per WPF `ChaosWebViewHost.cs` (:201, 809, 1757). Leave `ccp.content` out.
   - Forbidden files: `GameWindow.Race.cs`, `docs/avalonia-parity.html`, `ConditioningControlPanel/`.
2. **N13** (`shell-play-tab`) -> `agy/1208-arcademy-bag` in `/home/antigravity/worktrees/1208-arcademy-bag`
   - Scope: missing Arcademy init settings bag keys (`loomSpirals`, `remoteCatalog`, `subLibrary`, `remoteMediaEnabled`, `remoteConsent`, `mediaSource`) in `CCP.Avalonia/Views/Games/GameWindow.ArcademyBridge.cs` (:56-62) per WPF `ArcademyHostService.cs` (:1512-1531, 1545+). Remote consent is read only, never granted.
   - Forbidden files: `docs/avalonia-parity.html`, `ConditioningControlPanel/`.
3. **N2** (`win-launcher`) -> `agy/1208-launcher-dot` in `/home/antigravity/worktrees/1208-launcher-dot`
   - Scope: running-dot breath in `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs` (:7) per WPF `LauncherWindow.Fx.cs` (:108-112). Breathes only while running with Full motion, stays still otherwise, stops on close/panic.
   - Forbidden files: `docs/avalonia-parity.html`, `ConditioningControlPanel/`.

## Environment and Constraints (2026-12-08)
- Hardware: 2 CPUs, 7.8 GiB RAM, .NET SDK 10.0.115.
- All `dotnet build` and `dotnet test` commands across the machine must be serialized via `flock /tmp/dotnet.lock`.
- Always run filtered tests: `dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<YourTestClass>"`.
- Text rule: plain punctuation only (no em dashes, no en dashes, no exclamation marks).
- Diff budget: under 300 changed lines per row (tests included) against `origin/lp/candidate-1207`.
- WPF citations must be checked as `file:line` on `origin/main` (note: also check whether `origin/main` matches `agy/base` for `ConditioningControlPanel/`).
