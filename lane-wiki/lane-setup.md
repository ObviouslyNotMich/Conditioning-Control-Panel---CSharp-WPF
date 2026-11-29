# Lane Setup (`agy-rescout-2`)

- On 2026-11-29, base repository `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` was checked out to local branch `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (matching `origin/sync/73-linux` tip on 2026-11-29).
- On 2026-11-29, remote `fork` was added pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-11-29, skills from `origin/chore/agents-skills-port` were extracted into `~/.agents/skills/` and copied to `~/.gemini/skills/`.
- On 2026-11-29, `git ls-remote fork` showed none of the 6 `agy-rescout-2` branches taken.
- All 6 rows in `agy-rescout-2` are docs-only rescouts of single rows in `docs/avalonia-parity.html` starting from `origin/sync/73-linux` (`ab1886865d`):
  1. `shell-lab-tab` (line 111) -> `agy/rescout-shell-lab-tab`
  2. `shell-audio-playback-devices` (line 193) -> `agy/rescout-shell-audio-playback-devices`
  3. `shell-webcam` (line 196) -> `agy/rescout-shell-webcam`
  4. `views-tab-discord` (line 404) -> `agy/rescout-views-tab-discord`
  5. `views-tab-settings` (line 425) -> `agy/rescout-views-tab-settings`
  6. `chaos-effect-banner` (line 595) -> `agy/rescout-chaos-effect-banner`

## Verification & Format Rules (as of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, 2026-11-29)
- Each row in `docs/avalonia-parity.html` must remain a single line (`<tr><td>id</td><td>wpf</td><td>avalonia</td><td>status</td><td>notes</td></tr>`), verified via `.github/scripts/avalonia_docs.py` (`bad_lines(text) == []`, 5 cells, valid HTML entities) and `bash .github/scripts/test-plan-coverage.sh docs/avalonia-parity.html docs/avalonia-test-plan.html`.
- Touch ONLY the assigned row in `docs/avalonia-parity.html`. Do not touch other files, do not commit `.agents/`.
- Plain punctuation only: zero em dashes (`—`, `&mdash;`, `&#8212;`) or en dashes (`–`, `&ndash;`, `&#8211;`) in the rewritten row.
- Status stays `stub` unless every gap is closed (never set `verified`).
- Every 'missing' or 'blocked' claim in the original row must be verified with `git grep` (citing `file:line`) against both Avalonia/Core on `ab1886865d` and WPF (`ConditioningControlPanel/`).
- Every PR cited as tracking an open gap must be checked with `gh pr view <N> -R CC-Labs-it/Conditioning-Control-Panel --json state,title,headRefName,baseRefName` and MUST be `OPEN`; never cite a closed/merged PR as tracking a gap.
- Sibling reference style: PR `#5991` on `CC-Labs-it/Conditioning-Control-Panel` (`docs(parity): rescout six stale shell and bark rows`, inspected 2026-11-29).
- If a real code gap is free (no open PR, no external/hardware blocker) and under ~200 lines, DO NOT code it: return it in the worker report as a candidate for the lane report.
