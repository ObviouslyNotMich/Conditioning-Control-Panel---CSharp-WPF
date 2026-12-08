# Lane Setup (2026-12-08)

- On 2026-12-08, `agy/base` was checked out at `CC-Labs-it/Conditioning-Control-Panel@fc80458e67b2f28c710025826533ce9a6848c490` (`lp/candidate-1207`).
- Remote `fork` points to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-08, `git ls-remote fork` confirmed neither `refs/heads/agy/1208-chaster-bursts` nor `refs/heads/agy/1208-year-one-card` existed on `fork`.
- Skills were unpacked from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.
- Build and test serialization: this VM has 2 CPUs and 8 GB RAM. Every `dotnet build` and `dotnet test` command runs under `flock /tmp/dotnet.lock` and uses `--filter "FullyQualifiedName~<TestClass>"`.
- Worktrees:
  - N24 (`agy/1208-chaster-bursts`): `/home/antigravity/worktrees/n24-chaster-bursts`
  - N37 (`agy/1208-year-one-card`): `/home/antigravity/worktrees/n37-year-one-card`
