# Worker and Verifier Rules (agy19-small-hosts)

Recorded 2026-12-08 against `CC-Labs-it/Conditioning-Control-Panel@fc80458e67` (`origin/lp/candidate-1207`). Port rules win over any skill.

## Skills
- Before coding a row: read `/home/antigravity/.agents/skills/ponytail/SKILL.md` and follow it (smallest complete change, reuse existing seams).
- For tests: follow `/home/antigravity/.agents/skills/tdd/SKILL.md` (write failing test first, run it red, then implement fix, run it green).
- On unclear test failures or bugs: follow `/home/antigravity/.agents/skills/diagnosing-bugs/SKILL.md`.
- Verifier, before passing a row: review the diff with `/home/antigravity/.agents/skills/ponytail-review/SKILL.md` and `/home/antigravity/.agents/skills/code-review/SKILL.md`.

## Build and Test Serialization
- This VM has 2 CPUs and 8 GB RAM. Wrap every `dotnet` command in `flock /tmp/dotnet.lock` and pass `--disable-build-servers` (so `VBCSCompiler` does not inherit and hold the lock fd):
  `flock /tmp/dotnet.lock dotnet test --disable-build-servers Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<YourTestClass>"`
- Never run the unfiltered `CCP.Avalonia.Tests` suite.

## Port and Diff Discipline
- WPF (`ConditioningControlPanel/`) is the spec for behaviour, layout, copy, and timing, including runtime changes after load (check `ConditioningControlPanel/App.xaml.cs` and services, not only XAML).
- Cite WPF as `file:line` checked on `origin/main` (verify with `git show origin/main:...`), never from memory.
- Reuse trunk seams (one lock, one hook, one cancel path). On safety paths (panic, Lockdown, safeword, close), stop must win over a queued start; report the red test failure before the fix.
- Keep `git diff --stat origin/lp/candidate-1207..HEAD` under 300 changed lines total (tests included).
- Leave `ConditioningControlPanel/`, `docs/avalonia-parity.html`, and `.agents/` untouched.
- Text (comments, commit messages, docs, strings): plain punctuation only, no em dashes, no en dashes, no exclamation marks. Any new user string must be added to all ten language files.
- Commit locally with a standalone message (`port(<area>): ...` or `fix(<area>): ...`). Do not push to `fork`; the coordinator pushes after verification.
