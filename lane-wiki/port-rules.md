# Port Rules for Lane agy18-bark-chaos (2026-12-06)

Port rules take precedence over all skills.

1. **Duplicate check before coding (Rule 7):** For every listed open PR and any open PR touching the row's target files (see `pr-map.md`), fetch `origin <headRefName>` and grep its diff for the same behaviour. If an open PR already implements it, stop and report skipped with that PR number.
2. **WPF is the spec (Rules 1, 8, 10):** Read the WPF reference in `ConditioningControlPanel/` and verify runtime hooks (including `App.xaml.cs`, `Loaded` handlers, class handlers, key `Handled` routing). Cite WPF as `file:line` checked on `origin/main` (`git show origin/main:<path>`).
3. **Minimal diff and fast-forward (Rules 2, 5):** Never rebase or squash commits already on START. Reuse existing locks, hooks, and cancel paths. Keep the row's own diff against `origin/<START>` under 300 changed lines including tests. If more is needed, implement the first self-contained part, mark partial, and state what remains.
4. **TDD and failing-before-fix proof (Rules 3, 9):** Follow `~/.agents/skills/tdd/SKILL.md`. Write a headless test that fails without the fix first, run it to confirm red, then apply the fix and confirm green. For safety paths (close, input/panic), record the exact failing test output before the fix in your report.
5. **Ledger hygiene (Rule 4):** Keep the PR's own ledger row in `docs/avalonia-parity.html` (if the START PR edits one) accurate to the code. Touch no other ledger rows. Never set status to `verified`.
6. **Skills to read:**
   - Workers: `~/.agents/skills/ponytail/SKILL.md` before coding; `~/.agents/skills/tdd/SKILL.md` for tests; `~/.agents/skills/diagnosing-bugs/SKILL.md` if a test fails unexpectedly.
   - Verifier: `~/.agents/skills/ponytail-review/SKILL.md` and `~/.agents/skills/code-review/SKILL.md` before passing a row.
   - Never commit `.agents/` into any branch.
7. **Text style and localization (Rule 10):** Plain punctuation only in docs, comments, commit messages, and strings: no em dashes, no en dashes, no exclamation marks. Any new user-facing string must be added to all ten language files.
8. **Commits (Rule 5):** Standalone commit messages using `fix(<area>): ...` or `port(<area>): ...`. Do not push directly; coordinator pushes after verifier passes the row.
