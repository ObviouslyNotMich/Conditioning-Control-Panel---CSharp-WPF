# Lane Wiki: agy17-leaks-shell

## Setup and Conventions
- [setup-and-conventions.md](setup-and-conventions.md): Repo HEAD, remote setup, stacked branch convention (`-a` then `-b`), build serialization, and open-PR overlap notes.

## Audit and Row Decisions
- [leak-audit.md](leak-audit.md): Full audit of 287 files in `CCP.Avalonia/Views/Windows` and `MainShellWindow*.cs` at `be9ccf902a08f0beaad164fef369ffb3eee2e085`, open-PR overlap check, and Batch A/B split.
- [row-outcomes.md](row-outcomes.md): Dated outcomes, pushed SHAs, diff sizes, and test counts for `agy/s21-leaks-shell-a` and `agy/s21-leaks-shell-b`.

## Retrospective
- [retro.md](retro.md): Retrospective on `worker-b` (`670386773522eb5c6f77038c8e6aa0e2`), covering VSTest blame-hang timeouts, `flock -o`, redundant worktree builds, and static leak guardrails.
