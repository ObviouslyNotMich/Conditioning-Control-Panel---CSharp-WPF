# Lane Retrospective: agy18-loc-windows

Date: 2026-12-06

## Scope Reviewed

No coding worker or verifier session ran in lane `agy18-loc-windows` because the sole assigned row (`s21-loc-windows-a` and stacked `s21-loc-windows-b`) failed the pre-start taken check against `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` and upstream PR #6357. See [taken-check-s21-loc-windows.md](taken-check-s21-loc-windows.md).

## What Worked

- Running `git ls-remote fork 'refs/heads/agy/s21-loc-windows*'` during initial setup immediately surfaced `agy/s21-loc-windows-a` (`5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42`) and `agy/s21-loc-windows-b` (`f1eadb6eab4fa47aaa895caf2cde6b290e500371`) before any worktree creation, worker spawn, or `dotnet` build ran.
- Fetching `origin` branch `avalonia-port/agy-s21-loc-windows-a` (`5d4196177efa59396d22171722eb79fa065a4be0`, PR #6357) and inspecting `fork/agy/report-agy17-loc-windows` (`8ac3a7603dc7193bbbf2523381bd3443d2428c25`) confirmed the duplicate assignment cleanly.

## Friction Observed

- Running two `git fetch` commands in parallel in the same clone (`sync/73-linux` and `chore/agents-skills-port`) risked `FETCH_HEAD` contention, and a single-branch clone did not create a `refs/remotes/origin/sync/73-linux` ref on `git fetch origin sync/73-linux`.

## Takeaways for Future Lanes

- Run `git ls-remote fork` for all assigned branch names before fetching large branches or unpacking skills so a fully taken lane finishes in seconds.
- Serialize `git fetch` calls within the same repository and use explicit refspecs or `agy/base` rather than assuming `origin/<branch>` tracking refs exist on single-branch clones.

See [index.md](index.md).
