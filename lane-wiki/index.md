# Lane Wiki: agy2-emi-alive

Index of durable decisions, subsystem findings, and lessons for lane `agy2-emi-alive` (base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `origin/sync/73-linux`).

## Decisions
- [plan-split.md](plan-split.md) - PR overlap check (#5889, #3956, #5280, #5168) and 3-row split plan to keep every PR under 300 changed lines.

## Subsystems
- [emi-alive-spec.md](emi-alive-spec.md) - Verified WPF spec citations on `origin/main@3e548931` and Avalonia seams on `sync/73-linux@ab1886865d`.

## Retros and Lessons
- [lessons.md](lessons.md) - Build locking (`flock -o`), Wayland cursor speed continuity, clock domains, `Tween` cancellation, and panic teardown.
- [retro.md](retro.md) - Retrospective on Row 2 Worker (`34c4a50b`), covering automated checks, test log noise, coding standards, navigation, and `CLAUDE.md` pruning.
