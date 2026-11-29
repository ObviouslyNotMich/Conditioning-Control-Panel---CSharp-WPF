# Lane `agy-add-a` Conventions

Recorded 2026-11-29 at `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`).

## Core Rules
- **Spec**: `ConditioningControlPanel/` (WPF) is the source of truth for behaviour, layout, copy, and timing. Target is Avalonia 12 on `net10.0` (`CCP.Avalonia/`, `CCP.Core/`).
- **No rebase / no squash**: Start every row's worktree directly from `origin/<START>`. Result must be a fast-forward of `origin/<START>`.
- **Port by hand from fork**: Never `git merge` the fork branch (`agy/...`); it was cut from an older base. Inspect `fork/agy/...` diffs and port only what the open PR lacks.
- **Conflict rule**: Where the PR and fork differ, keep the PR's version unless WPF (`ConditioningControlPanel/`) proves the fork right.
- **Smallest change**: Reuse existing seams (one lock, one hook, one cancel path). Keep the PR's total diff under ~600 changed lines against `git merge-base origin/port/7.2 HEAD`. If it cannot fit, stop and report.
- **TDD**: Write a failing headless test first, confirm it fails without the change, then implement the fix and confirm it passes. For panic/Lockdown/safety paths, capture the pre-fix failure output for the report.
- **Ledger**: Keep only the PR's own row in `docs/avalonia-parity.html` (or the ledger row it already edits) accurate to the code. Touch no other rows. Never set status to `"verified"`.
- **Commits**: Self-contained commit messages (`fix(<area>): ...` / `port(<area>): ...`). Never commit `.agents/` into any branch.

## Build & Test Serialization (2 CPUs / 8 GB RAM)
Only one `dotnet` build/test may run at a time machine-wide. Wrap every `dotnet` invocation with:
```bash
flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false -nr:false --filter "FullyQualifiedName~<TestClass>"
```
Never run the unfiltered `CCP.Avalonia.Tests` suite.
**Lock economy & deadlock prevention (learned 2026-11-29 on `agy/add-5867` & `agy/add-5892`; see [dotnet-flock-deadlock.md](dotnet-flock-deadlock.md))**:
- ALWAYS pass `-p:UseSharedCompilation=false -nr:false` on every `dotnet build`/`dotnet test` command; otherwise `VBCSCompiler` inherits `/tmp/dotnet.lock` and deadlocks other workers for 10 minutes after your command exits!
- After the first restore/build in a worktree, pass `--no-restore` on rebuilds and `--no-build` when re-running/filtering tests without code changes.
