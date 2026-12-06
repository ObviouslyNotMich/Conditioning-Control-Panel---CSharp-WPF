# Swarm Report: agy18-loc-windows

Base checkout: `CC-Labs-it/Conditioning-Control-Panel` commit `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`, local branch `agy/base`).
WPF reference: `origin/main` commit `19cf63a29d66d4f54285c4a4170502e4cf887481`.
Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| s21-loc-windows-a | `agy/s21-loc-windows-a` | none (existing fork SHA `5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42`) | skipped | 0 | none run | Already taken on fork by lane `agy17-loc-windows` and open upstream PR #6357 (`avalonia-port/agy-s21-loc-windows-a`). |
| s21-loc-windows-b | `agy/s21-loc-windows-b` | none (existing fork SHA `f1eadb6eab4fa47aaa895caf2cde6b290e500371`) | skipped | 0 | none run | Already taken on fork by lane `agy17-loc-windows` (`agy/report-agy17-loc-windows` at `8ac3a7603dc7193bbbf2523381bd3443d2428c25`). |

## Skipped Rows and Reasons

- `s21-loc-windows-a` (`agy/s21-loc-windows-a`): Skipped as taken before coding per the pre-start `git ls-remote fork` check and open PR check.
  - `git ls-remote fork 'refs/heads/agy/s21-loc-windows-a'` returned `5aca52a4009c1dc0fbfacc722e5c78e45e3b9c42` (`port(loc): localize standalone windows and shell partials (part A)`).
  - Upstream open PR #6357 (`CC-Labs-it/Conditioning-Control-Panel#6357`, branch `avalonia-port/agy-s21-loc-windows-a`, base `sync/73-linux`, head `5d4196177efa59396d22171722eb79fa065a4be0`) already carries `5aca52a40` plus maintainer follow-up `5d4196177` and `Tests/CCP.Avalonia.Tests/WindowsLocTests.cs`.
- `s21-loc-windows-b` (`agy/s21-loc-windows-b`): Skipped as taken before coding per the pre-start `git ls-remote fork` check.
  - `git ls-remote fork 'refs/heads/agy/s21-loc-windows-b'` returned `f1eadb6eab4fa47aaa895caf2cde6b290e500371` (`port(loc): localize remaining standalone windows and mod creator (part B)`), reported by prior lane `agy17-loc-windows` on `fork` branch `agy/report-agy17-loc-windows` (`8ac3a7603dc7193bbbf2523381bd3443d2428c25`).
  - Related open PRs touching `CCP.Avalonia/Views/Windows` localization on 2026-12-06: PR #6308 (`avalonia-port/agy-s20d-titlebar-pills-loc`) and PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`).
  - No additional branches were created because lane rules restrict pushes to the assigned branch names (`agy/s21-loc-windows-a`, `agy/s21-loc-windows-b`) and `agy/report-agy18-loc-windows`.

## Tests That Already Failed on `agy/base`

No tests were executed in this lane because all assigned rows were skipped as taken before starting any worker or build.
