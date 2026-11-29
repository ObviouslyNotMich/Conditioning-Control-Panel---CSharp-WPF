# Setup & Scope — `agy3-scout3`

- **Date:** 2026-11-29
- **Target repo:** `CC-Labs-it/Conditioning-Control-Panel`
- **Base branch / commit:** `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`).
- **WPF spec ref:** `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36` (`origin/main`, checked out read-only at `/home/antigravity/wpf-main-ref`). Note: 22,352 files differ under `ConditioningControlPanel/` between `agy/base` and `origin/main`, so all WPF `file:line` citations must come from `/home/antigravity/wpf-main-ref`.
- **Mode:** Read-only scout lane. No product code, no tests, no ledger edits. Output: `swarm-report-agy3-scout3.md` + `lane-wiki/` pushed on orphan branch `agy/report-agy3-scout3` to `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`).

## Assigned Rows (16, in order)
1. `chaos-cursor-glow`
2. `chaos-hub-window`
3. `chaos-webview-host`
4. `feat-bubble-pop`
5. `feat-fyp-host`
6. `game-prize-counter`
7. `rt-linux-packaging`
8. `shell-dashboard-billboard`
9. `shell-main-window`
10. `shell-presets`
11. `shell-spiral-room`
12. `shell-windows-win32-gaps`
13. `views-companion-awareness-privacy`
14. `views-tab-assets`
15. `views-tab-leash`
16. `win-emi-desk`

## Owner Skip-Areas
Skip any gap in these owner areas:
- Super
- Brain Drain or Undertow
- installer, signing, release path
- presets door
- pink comfort

## Open PR Snapshot
- On 2026-11-29, fetched all 558 open PRs from `CC-Labs-it/Conditioning-Control-Panel` into `~/open-prs-cache/prs.json` (pages 1–6 via `gh api`).
- All 558 open PRs originate from `CC-Labs-it/Conditioning-Control-Panel`.
- Workers use `~/open-prs-cache/pr_search.py` to search titles/branches/bodies, list changed files, and grep PR diffs (cached under `~/open-prs-cache/diffs/` and `~/open-prs-cache/files/`).
- Note: PRs targeting both `sync/73-linux` (64 PRs), `port/7.2` (161 PRs), and stacked `avalonia-port/*` branches must be checked so TAKEN gaps are not missed.

## Candidate Requirements
- Every FREE gap must cite `file:line` on `origin/main` (WPF) AND `agy/base` (Avalonia/Core), checked via `git grep`/direct file reads.
- Include Avalonia files to change, estimated changed lines (including a test), and safety-adjacent flag (`panic`, `Lockdown`, `safeword`, `close`, `webcam`, `audio duck`, `Chaster`).
- Split any FREE gap estimated over 300 lines into independent self-contained parts.
- A verifier subagent spot-checks citations (both WPF `origin/main` and Avalonia `agy/base` line numbers and PR TAKEN/FREE claims).
