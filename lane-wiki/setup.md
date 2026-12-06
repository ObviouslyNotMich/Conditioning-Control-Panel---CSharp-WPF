# Setup and Baseline (2026-12-05)

- On 2026-12-05, checked out `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`) as local branch `agy/base`.
- Added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Checked `git ls-remote fork 'refs/heads/agy/s21-leaks-overlays*'`: empty (neither `-a` nor `-b` is taken).
- Extracted `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.
- Checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `CCP.Avalonia/Views/Overlays`, `CCP.Avalonia/Views/Chaos`, `CCP.Avalonia/Views/Controls`: none fix window/control lifetime leaks. PR #6272 (`avalonia-port/agy-s20-flake-chaos-timing`) only adds `StopTimerForTests()` in `ChaosRunHost.cs` and `MandatoryVideoOverlay.Floating` in `TestIsolation.cs`.
- Machine limits: 2 CPUs, 8 GB RAM. All `dotnet build` and `dotnet test` commands MUST be serialized with `flock -o /tmp/dotnet.lock` and pass `-p:UseSharedCompilation=false -nr:false` (learned 2026-12-05 from `worker-leaks-a`: prevents VBCSCompiler/MSBuild node reuse from inheriting the flock fd and hanging subsequent builds). Always run filtered tests (`--filter "FullyQualifiedName~OverlayLifetimeLeakTests"`).
- Swarm workspace mode: use `workspace: "inherit"` and create explicit git worktrees under `/home/antigravity/wt/<branch>`.
