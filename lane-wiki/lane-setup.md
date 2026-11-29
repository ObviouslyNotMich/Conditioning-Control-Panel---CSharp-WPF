# Lane Setup — agy-rescout

- **Date:** 2026-11-29
- **Repo:** `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` (`origin` = `https://github.com/CC-Labs-it/Conditioning-Control-Panel.git`)
- **Fork remote:** `fork` = `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Base commit (`agy/base`, `origin/sync/73-linux`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- **Budget:** Stop after 6 finished rows or 24 hours, whichever comes first.
- **Skills:** Extracted from `origin` `chore/agents-skills-port` into `~/.agents/skills/` and mirrored to `~/.gemini/skills/` on 2026-11-29. Never commit `.agents/` into any row branch.
- **Open PR snapshot:** `~/lane-wiki/open-prs.txt` (top 300 open PRs as of 2026-11-29). Always verify specific PR numbers live with `gh pr view <N> --repo CC-Labs-it/Conditioning-Control-Panel --json number,state,title,headRefName,baseRefName` and search open PRs with `gh pr list --repo CC-Labs-it/Conditioning-Control-Panel --state open --search "<query>"`.

## Deterministic Docs Validation (verified passing on `ab1886865d`, 2026-11-29)
Run in the row's worktree after editing `docs/avalonia-parity.html`:
```bash
python3 -c 'import sys; sys.path.insert(0, ".github/scripts"); import avalonia_docs; from pathlib import Path; t = Path("docs/avalonia-parity.html").read_text(encoding="utf-8"); bad = avalonia_docs.bad_lines(t); assert bad == [], f"bad_lines: {bad}"; print("avalonia_docs bad_lines OK")'
bash .github/scripts/test-plan-coverage.sh
```
Both checks must exit 0. Also verify `git diff --stat origin/sync/73-linux..HEAD` touches **only** `docs/avalonia-parity.html` and **only** the target row (`git diff origin/sync/73-linux..HEAD` shows `-<tr><td><row-id></td>...` and `+<tr><td><row-id></td>...` — 1 deleted line, 1 added line).
