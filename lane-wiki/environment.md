# Environment & Baseline (`agy-1129-pc-hosts`)

Recorded: 2026-11-29.

- **Repo**: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- **Base commit**: `agy/base` at `42848928e618de490f52fcd3ccf3a2f48c37085b` (`avalonia-port/agy-pc-1124-27`)
- **Fork remote**: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **WPF reference commits**: Fetched from `origin/main` (`--depth=200`); all 6 commits (`d3579b2aad`, `8e9cbbc8b8`, `a49a1861ac`, `51850a9bb1`, `0736861476`, `fe48b7f959`) are available via `git show <sha>` in every worktree.
- **Toolchain**: .NET SDK `10.0.115` on Ubuntu 24.04, 2 CPUs, 8 GB RAM.
- **Skills**: Unpacked from `origin/chore/agents-skills-port` to `~/.agents/skills/` and `~/.gemini/skills/`.
- **Baseline tests on `agy/base` (`42848928e6`)**:
  - `CCP.Core.Tests` (`FullyQualifiedName~PrizeCounter`): passed (0 failed).
  - `CCP.Avalonia.Tests` (`FullyQualifiedName~GameWindowPrizeCounterTests|FullyQualifiedName~PrizeCounter|FullyQualifiedName~ShopPreviewAvaloniaTests`): Passed 10, Failed 0, Skipped 0 (duration 2m 16s on 2 CPUs).
- **Taken-row check (`2026-11-29`)**: `git ls-remote origin 'refs/heads/avalonia-port/*'` and `git ls-remote fork 'refs/heads/agy/*'` returned zero matches for `pc-1124-16`, `pc-1124-40`, `pc-1124-43`, `pc-1124-45`, `pc-1124-57`, `pc-1124-76`.

## Critical Operational Lessons
- **2026-11-29 (`pc-1124-40` worker finding)**: Running `dotnet build` / `dotnet test` under `flock /tmp/dotnet.lock` WITHOUT `-nr:false -p:UseSharedCompilation=false` can leave an idle MSBuild / VBCSCompiler node inheriting the lock FD indefinitely, starving other workers! Always pass `-nr:false -p:UseSharedCompilation=false` to every `dotnet build` / `dotnet test` command under `flock`, and consider `flock -w 300 /tmp/dotnet.lock ...`.
- **2026-11-29 (`pc-1124-40` worker finding)**: `Tests/CCP.Avalonia.Tests/GameWindowTests.PrizeCounter.cs` defines methods on partial class `GameWindowTests` (method names `PrizeCounter_*`), so `--filter "FullyQualifiedName~GameWindowPrizeCounterTests"` matches 0 tests; use `--filter "FullyQualifiedName~PrizeCounter"` to include them.
- **2026-11-29 (`pc-1124-45` verifier friction)**: NEVER run `dotnet build Tests/ConditioningControlPanel.Tests` on Linux (even with `-p:EnableWindowsTargeting=true`) under `/tmp/dotnet.lock` — it timed out after 600s and left an orphaned `dotnet`/MSBuild child process holding FD 3 on `/tmp/dotnet.lock`, starving all other workers. Verify WPF edits by code inspection + `core-guards.sh` on Linux; Windows CI builds WPF.
