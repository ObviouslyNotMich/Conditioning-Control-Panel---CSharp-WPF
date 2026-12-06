# Setup and Conventions (2026-12-05)

## Repository Baseline
- On 2026-12-05, checked out `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`) as local branch `agy/base`.
- Added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-05, `git ls-remote fork 'refs/heads/agy/s21-leaks-shell*'` returned empty (neither `-a` nor `-b` taken).
- On 2026-12-05, fetched skills from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`. Never commit `.agents/` into any `agy/*` branch.

## Stacked Branch Convention
- On 2026-12-05, inspected open PRs `#6293` / `#6297` (`agy-s21-loc-controls-a` -> `-b`), `#6276` / `#6286` (`agy-s21-loc-games-a` -> `-b`), and `#6264`..`#6296` (`agy-s20-static-brushes-a`..`-e`).
- Pattern: `-a` starts from `origin/sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`), and `-b` stacks on top of `agy/s21-leaks-shell-a` so both can add tests to `WindowLifetimeLeakTests.cs` without merge conflicts, with each branch keeping its own diff against its parent under 300 changed lines.

## Build and Test Serialization
- Machine has 2 CPUs / 8 GB RAM.
- Serialize every `dotnet build` and `dotnet test` with `flock -o /tmp/dotnet.lock` (on 2026-12-05, `worker-a` noted `-o` prevents background `VBCSCompiler` from inheriting the lock fd).
- Always filter tests: `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<Class>"`. Never run the full `CCP.Avalonia.Tests` suite.

## Open PR Overlap Watchlist (checked 2026-12-05)
- `#6129` (`avalonia-port/agy-s14-banner-timers-dispose`): disposes startup banner timers and guards closed shell in shell marquee.
- `#6052` (`avalonia-port/agy-s15-studio-haptics-timer-stop`): stops live-status timer on leaving Studio.
- `#6296` (`avalonia-port/agy-s20-static-brushes-e`): touches static brushes in Dialogs, Tabs and Windows.
- Workers must check open PRs touching each candidate file via `gh pr list` / `git fetch origin <branch>` before editing that file.
