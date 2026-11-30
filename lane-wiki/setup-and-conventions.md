# Setup & Conventions (`agy3-scout6`)

## Environment & Commits (2026-11-29)
- On 2026-11-29, `agy/base` was checked out at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, commit message: `Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`).
- On 2026-11-29, `origin/main` pointed to `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36` (`Merge pull request #5851 from CC-Labs-it/release/7.4.2`).
- On 2026-11-29, a diff between `agy/base` (`ab1886865d`) and `origin/main` (`3e548931`) showed 1,117 `.cs`/`.xaml` files under `ConditioningControlPanel/` differed. Because the brief specifies citing `file:line on origin/main` for WPF behaviour, we maintain a read-only detached worktree at `/tmp/wpf-main` on `origin/main@3e548931` so workers inspect both `agy/base` (`CCP.Avalonia/`, `CCP.Core/`, `docs/avalonia-parity.html`) and `origin/main` (`ConditioningControlPanel/`) with exact line numbers.
- On 2026-11-29, skills were unpacked from `origin/chore/agents-skills-port` into `~/.agents/skills` and copied to `~/.gemini/skills/`.
- On 2026-11-29, the `fork` remote was added pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.

## Open-PR Verification Strategy (2026-11-29)
- On 2026-11-29, `gh api --paginate 'repos/CC-Labs-it/Conditioning-Control-Panel/pulls?state=open&per_page=100'` returned 558 open PRs, all with head branches hosted in `CC-Labs-it/Conditioning-Control-Panel`.
- On 2026-11-29, the pre-cloned repo had a single-branch refspec (`+refs/heads/main:refs/remotes/origin/main`), so only 23 of 558 PR head commits were present locally initially. All open PR head refs and base refs were fetched into `refs/scout-prs/*` and indexed into `/tmp/scout6_prs/pr_files_index.json` via `/tmp/scout6_prs/pr_tools.py` so workers can grep actual unified diffs across all 558 open PRs without hitting GitHub API rate limits.

## Lane Rules & Exclusions (2026-11-29)
- Read-only scout lane: zero product code, zero tests, zero parity-ledger edits; only `swarm-report-agy3-scout6.md` and `lane-wiki/` are committed to orphan branch `agy/report-agy3-scout6` and pushed to `fork`.
- Owner-area exclusions (must be skipped, never emitted as FREE candidates): Super, Brain Drain or Undertow, installer, signing, release path, presets door, pink comfort.
- Safety-adjacent flag required on every candidate: panic, Lockdown, safeword, close, webcam, audio duck, Chaster.
- Any FREE candidate estimated over 300 changed lines (including tests) must be split into standalone working parts (each <= 300 lines).
