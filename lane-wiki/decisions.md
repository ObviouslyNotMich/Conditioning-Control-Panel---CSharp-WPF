# Lane Decisions (agy17-ledger-stale)

## 2026-12-05: Stacked 3-branch split (`-a`, `-b`, `-c`)
- Context: Prompt names `agy/s21-ledger-stale-a (then -b, -c stacked)` and restricts fork pushes to named row branches plus `agy/report-agy17-ledger-stale`, with under 300 changed lines per branch.
- Decision: Partition all confirmed stale non-CB `stub` rows on `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` across three stacked branches:
  1. `agy/s21-ledger-stale-a` (base `sync/73-linux@be9ccf902a`): `main-sync-19` and `main-sync-20` (24 rows, 48 changed lines). Committed as `bc43cecf18484cb1e742003b20d5fd0909af6d46`, verified PASS.
  2. `agy/s21-ledger-stale-b` (stacked on `-a`): `shell-platform` (29 IDs) + `windows` and `views` (22 IDs), keeping under 300 changed lines.
  3. `agy/s21-ledger-stale-c` (stacked on `-b`): `features-controls` and `main-sync-2` (30 IDs), keeping under 300 changed lines.

## 2026-12-05: CB exclusions and `s20-invite-dates` / `s20-quest-video-copy`
- As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085`, `docs/avalonia-parity.html:447,821,858` marks Brain Drain and Super/V2 as CB-owned. All 10 Brain Drain and Super/V2 stub rows are excluded.
- `docs/avalonia-main-sync-20261124.html:62` noted CB's open WPF 7.4 PRs on `main` (#5582, #5584, #5560, #5608), not CB-owned Avalonia areas. Both `s20-invite-dates` (PR #5792, `a23042e2f9`) and `s20-quest-video-copy` (PR #5802, `5d94d5b52d` + quest half of `c637ddcb9d`) were ported by Avalonia port lanes already merged into `sync/73-linux@be9ccf902a` and marked `ported` in `docs/avalonia-main-sync-20261125.html:93,185`, so both were included in `agy/s21-ledger-stale-a`.

## 2026-12-05: Core-only lanes stay `stub` until hosted in `CCP.Avalonia`
- On `agy/s21-ledger-stale-a` (`bc43cecf18`), `worker-a` and `verifier` held `s19-deeper-heatmap` and `s19-dares-rules` at `stub` (despite all Core rules/controls being ported) because `docs/avalonia-parity.html:30-31` states that a surface nothing in the Avalonia head opens or hosts stays `stub`. Apply the same strict rule on `-b` and `-c`.
