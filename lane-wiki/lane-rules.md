# Lane Rules: agy6-misc-core-n2

Date: 2026-12-01

## Environment and Base
- Main repo: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Local base branch: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (checked out on 2026-12-01 from `sync/73-linux`).
- Fork remote: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Worktrees live under `/home/antigravity/worktrees/<row-name>`.

## Non-Negotiable Port Rules
1. WPF (`ConditioningControlPanel/` on `origin/main`) is the spec for behaviour, layout, copy, and timing. Cite WPF as `file:line` verified on `origin/main` (`git show origin/main:<path>`), never from memory.
2. Smallest complete change (`~/.agents/skills/ponytail/SKILL.md`). Reuse existing seams (one lock, one hook, one cancel path); never add a second.
3. TDD (`~/.agents/skills/tdd/SKILL.md`): write a headless test that fails without the change first, prove it fails, then implement the fix and prove it passes. For panic, Lockdown, or safety paths, capture the exact pre-fix failure output.
4. Diff budget: under 300 changed lines (tests included) against the row's START ref.
5. Ledger: only update the PR's own ledger row in `docs/avalonia-parity.html` (or the main-sync ledger row it already edits) if applicable; touch no other rows; never set "verified".
6. Plain punctuation in all text written (docs, comments, commit messages, strings): no em dashes, no en dashes, no exclamation marks. Every new user string goes into all ten language files.
7. Never commit `.agents/` into any `agy/<name>` branch. Never rebase or squash commits already on an open PR.
8. Build serialization (2 CPUs, 8 GB RAM): wrap every `dotnet build` and `dotnet test` command with `flock /tmp/dotnet.lock ...`. Always run filtered tests (`--filter "FullyQualifiedName~<TestClass>"`). Never run the full `CCP.Avalonia.Tests` suite.
9. Commit messages stand on their own (`fix(<area>): ...` or `port(<area>): ...`).
10. Push only verified rows to `fork` (`git push fork HEAD:refs/heads/agy/<name>`). If push fails, save patch to `~/out/<name>.patch` and record the exact error.
