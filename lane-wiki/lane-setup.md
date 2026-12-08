# Lane Setup (2026-12-08)

- On 2026-12-08, `CC-Labs-it/Conditioning-Control-Panel` local branch `agy/base` was checked out at `fc80458e67b2f28c710025826533ce9a6848c490` (`origin/lp/candidate-1207`).
- On 2026-12-08, `origin/main` (WPF reference spec) was at `e3a52b6931494a349cca36b875efedb5f8283f2b`.
- On 2026-12-08, remote `fork` was configured as `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git` (contains `agy/base-lp-candidate-1207-fc80458e67` at `fc80458e67b2f28c710025826533ce9a6848c490`).
- On 2026-12-08, `git ls-remote fork` confirmed neither `refs/heads/agy/1208-webcam-probe`, `refs/heads/agy/1208-first-show-x11`, nor `refs/heads/agy/report-agy19-webcam-firstshow` existed.
- On 2026-12-08, skills were extracted from `origin/chore/agents-skills-port` into `~/.agents/skills` and copied to `~/.gemini/skills`.
- Worktrees created from `origin/lp/candidate-1207` (`fc80458e67`):
  - `/home/antigravity/worktrees/n19-webcam-probe` on branch `agy/1208-webcam-probe`
  - `/home/antigravity/worktrees/n41-first-show-x11` on branch `agy/1208-first-show-x11`
- Machine resources: 2 CPUs, 8 GB RAM, .NET SDK 10.0.115. All `dotnet build` and `dotnet test` invocations are serialized via `flock /tmp/dotnet.lock` and always run filtered tests against `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release`.
