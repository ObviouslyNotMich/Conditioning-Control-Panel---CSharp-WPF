# Setup and Environment

- On 2026-11-29, checked out `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`).
- On 2026-11-29, `origin/main` is at `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`. Note: WPF references for citations must be checked against `origin/main` (`git show origin/main:<path>`), because `sync/73-linux` moved/changed several `ConditioningControlPanel/Services/EmiDesk/` files relative to `origin/main`.
- On 2026-11-29, added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`. Verified `git ls-remote fork 'refs/heads/agy/s12-emi-summon-beats' 'refs/heads/agy/s12-emi-nudges'` returned empty (neither row taken).
- On 2026-11-29, extracted skills from `origin` branch `chore/agents-skills-port` into `~/.agents/skills/` and copied to `~/.gemini/skills/`.
- On 2026-11-29, noted that `remote.origin.fetch` in the pre-cloned repo did not create `origin/sync/73-linux` on a bare `git fetch origin sync/73-linux`; explicit refspec `git fetch origin refs/heads/sync/73-linux:refs/remotes/origin/sync/73-linux` created it cleanly.
- Machine resources: 2 CPUs, 7.8 GiB RAM, .NET SDK 10.0.115. All `dotnet build` and `dotnet test` commands must be serialised with `flock /tmp/dotnet.lock` and filtered with `--filter "FullyQualifiedName~<ClassName>"`.
- Worktrees created on 2026-11-29 from `origin/sync/73-linux` (`ab1886865d`):
  - `/home/antigravity/worktrees/s12-emi-summon-beats` on branch `agy/s12-emi-summon-beats`
  - `/home/antigravity/worktrees/s12-emi-nudges` on branch `agy/s12-emi-nudges`
- Baseline test check on 2026-11-29 at `agy/base` (`ab1886865d`): `EmiDeskSummonBeatsTests` passed 4/4 (0 failed, 0 skipped, 8 s). No baseline failures observed.
- Operational gotcha found on 2026-11-29 (via Row 1 worker `f6febc7a`): running `dotnet test` under `flock /tmp/dotnet.lock` without `-p:UseSharedCompilation=false` can leave an orphaned `VBCSCompiler` inheriting the open lock fd and blocking subsequent `flock` callers until `dotnet build-server shutdown`. Always pass `-p:UseSharedCompilation=false` to `dotnet build`/`dotnet test` under `flock`.
