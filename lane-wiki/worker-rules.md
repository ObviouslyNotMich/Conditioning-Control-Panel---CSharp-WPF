# Worker Rules (Lane agy2-emi-beats)

Single source of truth for row workers in lane `agy2-emi-beats`. Port rules win over any skill.

## Workflow
1. Read `~/.agents/skills/ponytail/SKILL.md` (smallest complete change, reuse existing code) and `~/.agents/skills/tdd/SKILL.md` (write failing test first, verify red, then implement, verify green). Use `~/.agents/skills/diagnosing-bugs/SKILL.md` if a test fails for an unclear reason.
2. Read the WPF reference on `origin/main` (`git show origin/main:<path> | nl -ba`) and the Avalonia target files in your worktree. Also inspect `ConditioningControlPanel/App.xaml.cs` or related WPF services for runtime hooks before copying values.
3. Open PR overlap checks (`#5889`, `#3956`, `#5276`, `#4645`, `#4373`) were verified clear on 2026-11-29 (see `~/lane-wiki/pr-checks.md`).
4. Reuse trunk seams: one lock, one hook, one cancel path. For safety paths (dismiss, panic, Lockdown, safeword, close), stop must win over any queued start.
5. Prove TDD red before fixing: run the new filtered headless test without the production fix (or with the fix reverted) and record the exact failing assertion/output. For safety/dismiss/panic/close paths, include that red failure in your report.
6. Serialise all `dotnet` commands with `flock /tmp/dotnet.lock` and always pass `-p:UseSharedCompilation=false` (prevents orphaned `VBCSCompiler` from holding the lock fd) with a filter:
   `flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false --filter "FullyQualifiedName~<TestClass>"`
   Never run the unfiltered `CCP.Avalonia.Tests` suite.
7. Keep the total diff against `origin/sync/73-linux` under 300 changed lines (insertions + deletions, tests included). Check with `git diff --stat origin/sync/73-linux..HEAD` and `git diff --numstat origin/sync/73-linux..HEAD`. If a row needs more than 300 lines, implement the first self-contained slice under 300 lines, mark it `partial`, and list what remains.
8. Update only the `win-emi-desk` row in `docs/avalonia-parity.html` to keep it true to the code (touch no other rows, never set status to `verified`). Keep the ledger edit concise so it respects the 300-line diff cap.
9. Text rules (docs, comments, commit messages, user strings): plain punctuation only; no em dashes, no en dashes, no exclamation marks. Any new user-facing localization key must be added to all 10 files in `CCP.Core/Localization/Languages/`. Cite WPF as `file:line` checked on `origin/main`.
10. Commit cleanly on your worktree branch (`port(emi-desk): ...` or `fix(emi-desk): ...`). Never commit `.agents/` or untracked scratch files. Do not push to `fork` (the coordinator pushes after verification).

## Required Report Back to Coordinator
- Status: `done` or `partial` (if partial, list what remains)
- Commit SHA and `git diff --shortstat origin/sync/73-linux..HEAD`
- Files changed
- Red test proof (exact test name and failure before the fix)
- Green test proof (exact test class and pass/fail counts)
- Any caveats, assumptions, or WPF line citations checked on `origin/main`
