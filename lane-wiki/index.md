# Lane Wiki: agy17-leaks-overlays

## Setup and Environment
- [setup.md](setup.md) - Base commit (`be9ccf902a`), remotes, open PR conflict check, and `flock -o` / `UseSharedCompilation=false` rules as of 2026-12-05.

## Audits and Decisions
- [audit.md](audit.md) - Exhaustive lifetime leak audit of all 214 `.cs` files across `Views/Overlays`, `Views/Chaos`, and `Views/Controls`, plus `-a` / `-b` branch split plan (2026-12-05).

## Branch Logs
- [branch-a.md](branch-a.md) - `agy/s21-leaks-overlays-a` (`fd62d1e147`, pushed, PASS, 11 types, 270 lines) (2026-12-05).
- [branch-b.md](branch-b.md) - `agy/s21-leaks-overlays-b` (`4dea0c540e`, pushed, PASS after fixup, 10 items / 11 types, 279 lines) (2026-12-06).

## Retrospective
- [retro.md](retro.md) - Post-run retrospective on `worker-leaks-b` (verifier fail on `FriendsDrawer.Unsubscribe()`) and `worker-leaks-a` (build lock stall) (2026-12-06).
