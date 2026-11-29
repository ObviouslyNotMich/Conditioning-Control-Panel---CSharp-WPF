# Environment & Setup Log — `agy3-scout4` (2026-11-29)

- **Repository**: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- **Local branch `agy/base`**: `ab1886865dc0654fd70e156242bf79562fd8ac83` (from `origin/sync/73-linux`, verified via `git rev-parse HEAD` on 2026-11-29).
- **`origin/main`**: `3e548931` (`Merge pull request #5851 from CC-Labs-it/release/7.4.2`).
- **Fork remote**: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- **Skills**: Extracted `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills` and copied to `~/.gemini/skills` (outside the git working tree).
- **Open PR snapshot (2026-11-29)**: 558 open PRs fetched via `gh api --paginate` into `~/lane-cache/open-prs/pulls.json`, queried/cached via `~/lane-cache/pr_helper.py`.
- **Ledger snapshot**: All 16 target rows extracted from `docs/avalonia-parity.html` on `agy/base` (`ab1886865d`) into `~/lane-cache/ledger_rows.json`.
- **Key environment observations (2026-11-29)**:
  1. `docs/avalonia-parity.html` on `agy/base` (`ab1886865d`) contains duplicate `<tr>` entries for 7 of our 16 row IDs (`chaos-dvd-overlay`, `chaos-hud-window`, `ctrl-ambient-fx-canvas`, `feat-companion-ai-cloud-chat`, `views-companion-chat-threshold`, `views-tab-available-subjects`, `views-tab-lockdown`). Workers read ALL occurrences in `~/lane-cache/ledger_rows.json`.
  2. `ConditioningControlPanel/` on `origin/main` (`3e548931`, v7.4.2) differs from `agy/base` (`ab1886865d`, `sync/73-linux`) across many files. Workers inspect `origin/main` for WPF `file:line` citations (`git show origin/main:<path>` / `git grep -n ... origin/main`) and compare against `CCP.Avalonia/` & `CCP.Core/` on `agy/base`.
  3. This lane is read-only: no dotnet builds/tests, no product edits, no row branches. Only `agy/report-agy3-scout4` (orphan branch with `swarm-report-agy3-scout4.md` and `lane-wiki/`) will be pushed to `fork`.
