# Lane Wiki: agy16-loc-games

Coordinator memory for lane `agy16-loc-games` (started 2026-12-02).

## Setup and Environment
- [setup-and-constraints.md](setup-and-constraints.md) - Repo setup, fork remote, GitHub REST API rate-limit note, and `dotnet test` serialization.

## Decisions and Row Logs
- [audit-and-split.md](audit-and-split.md) - Audit of `Views/Games` and `Views/Overlays` at `ab1886865d` and decision to stack `agy/s21-loc-games-a` and `agy/s21-loc-games-b`.
- [row-s21-loc-games-a.md](row-s21-loc-games-a.md) - Part A (`Views/Games`, commit `d0a9e67f`): verified PASS and pushed.
- [row-s21-loc-games-b.md](row-s21-loc-games-b.md) - Part B (`Views/Overlays`, commit `fcedf72a`, stacked on part A): verified PASS and pushed.

## Lessons and Retro
- [retro.md](retro.md) - Retrospective on lane `agy16-loc-games` (2026-12-02): Worker A friction analysis (`6d65acd5c5`, `d0a9e67f59`) vs Worker B (`fcedf72abd`) and ranked environment improvements.
