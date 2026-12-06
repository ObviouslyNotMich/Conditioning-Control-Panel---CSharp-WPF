# Taken Check: s21-loc-windows-a and s21-loc-windows-b

Date: 2026-12-06

## Context

Lane `agy18-loc-windows` had a single assigned row covering `CCP.Avalonia/Views/Windows` localization on `sync/73-linux` (`CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085`), targeting fork branches `agy/s21-loc-windows-a` and stacked `agy/s21-loc-windows-b`.

## Findings on 2026-12-06

1. Running `git ls-remote fork 'refs/heads/agy/s21-loc-windows*'` on `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` returned both assigned branch names already present:
   - `refs/heads/agy/s21-loc-windows-a` at `5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42` (`port(loc): localize standalone windows and shell partials (part A)`).
   - `refs/heads/agy/s21-loc-windows-b` at `f1eadb6eab4fa47aaa895caf2cde6b290e500371` (`port(loc): localize remaining standalone windows and mod creator (part B)`).
2. `git ls-remote fork 'refs/heads/agy/*windows*'` also showed `refs/heads/agy/report-agy17-loc-windows` at `8ac3a7603dc7193bbbf2523381bd3443d2428c25`, confirming prior lane `agy17-loc-windows` had already executed and reported both branches.
3. Checking open PRs touching `CCP.Avalonia/Views/Windows` on `CC-Labs-it/Conditioning-Control-Panel` showed PR #6357 (`avalonia-port/agy-s21-loc-windows-a` targeting `sync/73-linux`, head `5d4196177efa59396d22171722eb79fa065a4be0`) already open with commit `5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42` plus maintainer follow-up `5d4196177efa59396d22171722eb79fa065a4be0`, including `Tests/CCP.Avalonia.Tests/WindowsLocTests.cs`.
4. Related open PRs touching `CCP.Avalonia/Views/Windows` localization on 2026-12-06 also included PR #6308 (`avalonia-port/agy-s20d-titlebar-pills-loc`) and PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`).

## Decision

On 2026-12-06, the coordinator skipped `s21-loc-windows-a` and `s21-loc-windows-b` as taken without spawning workers, creating worktrees, or pushing any code branches. Lane rules forbid pushing branch names not listed in the assigned rows (such as an unrequested `-c` branch) and require skipping any row whose `refs/heads/agy/<name>` already exists on `fork` or whose work is already covered by an open PR.

See [index.md](index.md) and [retro.md](retro.md).
