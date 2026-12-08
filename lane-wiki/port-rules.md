# Port Rules Reference (2026-12-08)

These lane rules override any skill guidance when they conflict.

## Scope and Diff Budget
- Keep the row diff against `origin/lp/candidate-1207` (`fc80458e67`) under 300 changed lines, tests included.
- Do NOT touch `docs/avalonia-parity.html`, `ConditioningControlPanel/`, or `.agents/`.
- Reuse existing trunk seams (one lock, one hook, one cancel path); never add a duplicate seam.
- Check runtime WPF hooks (`ConditioningControlPanel/App.xaml.cs`, `Loaded` hooks, class handlers, code-set styles), not only XAML.
- For safety paths (panic, Lockdown, safeword, close, webcam, audio duck): a stop must win over a queued start, and the failing-before-fix test output must be shown in the worker report.

## Tests and Build Serialization
- Only one `dotnet` build or test process may run on this 2-CPU machine at a time. Wrap every `dotnet` invocation in `flock -o /tmp/dotnet.lock` with `--disable-build-servers` (or `-nr:false`) so MSBuild background nodes do not inherit and hold the lock fd (see [dotnet-flock.md](dotnet-flock.md), discovered 2026-12-08).
- Always run filtered tests in Release mode:
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~<YourTestClass>"`
- Never run the full `CCP.Avalonia.Tests` suite.
- Follow TDD: write a headless test that fails without the fix, capture the failing result, apply the fix, and verify the test passes.

## Copy, Commits, and Citations
- Plain punctuation only in docs, comments, commit messages, and user strings: no em dashes, no en dashes, no exclamation marks.
- Every new user-facing string must be added to all 10 language files.
- Commit messages stand on their own: `fix(<area>): ...` or `port(<area>): ...`.
- Cite WPF references as `file:line` verified on `origin/main` (e.g. `git show origin/main:ConditioningControlPanel/...`), never from memory.
- Workers commit locally in their worktree and report to `@coordinator`; coordinator runs the verifier and pushes to `fork`.
