# Retrospective: `worker-b` (`agy/s21-ledger-stale-b`)

Dated 2026-12-05. Primary sources:
- Swarm board messages #13-#20 (coordinator brief, `worker-b` commit `9806a1f701` -> verifier FAIL -> fix `f31b8139e4` -> verifier PASS).
- `worker-b` script `/home/antigravity/.gemini/jetski/brain/ab49fd5c267f411b854a28abe2c706d8/scratch/update_parity_b.py`.
- Repo checker `.github/scripts/avalonia_docs.py` on `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085`.

`worker-b` was the only worker session in lane `agy17-ledger-stale` to fail first-pass verification (1 hard finding on `docs/avalonia-parity.html:79`, plus 6 scout citation drifts and 11 minutes of elapsed runtime across 51 IDs / 72 rows).

## Findings (Ordered by Severity)

### 1. Automated check gap: `avalonia_docs.bad_lines` does not check `<td>`/`</td>` balance or cell count
- **Category**: Automated checks (mechanical).
- **What happened**: `docs/avalonia-parity.html:79` (`shell-browser`) on `be9ccf902a` already contained a stray mid-note `</td>` at char 16780 (`...WebKitGTK 4.1 exists.</td> Remote video stop...`) and lacked a closing `</td>` before `</tr>`. In `update_parity_b.py`, `worker-b` used `(?:</td>)?</tr>$` to tolerate the missing trailing `</td>` and appended `</td></tr>`, leaving 5 `<td>` and 6 `</td>` tags. All five repo CI checks (`test_avalonia_coverage.py`, `test-plan-coverage.sh`, `avalonia_docs.py`, `bad_lines`, `port-dashboard.py`) exited 0 while `avalonia_docs.parse_row` silently dropped everything after char 16780 (including the new `Rescouted 2026-12-05` sentence).
- **Root cause**: `.github/scripts/avalonia_docs.py:73-77` (`bad_lines`) only checks `line.count("<tr") == 1`, `line.count("</tr>") == 1`, and single-line framing; it never verifies that `<td>` and `</td>` counts match or equal the table header column count.
- **Concrete improvement**: Extend `avalonia_docs.bad_lines` (or add a companion `bad_cells` check in `.github/workflows/build.yml:613-625`) to fail any `<tr>` whose `<td>`/`</td>` counts mismatch or differ from the table header count. In this lane, adding the assertion (`line.count("<td>") == 5 and line.count("</td>") == 5` plus `parse_row(line)[1][4]` round-trip check) to `~/lane-wiki/friction-html-tags.md` before launching `worker-c` prevented the same failure class on `agy/s21-ledger-stale-c` (60/60 rows passed on the first try).

### 2. Automated check gap: Scout citation drift and unverified status promotions before worker handoff
- **Category**: Automated checks + Tool economy.
- **What happened**: Both `worker-b` (6 line-number drifts in `scout-a-shell.md` / `scout-b-views.md` plus `rt-linux-host` held at `stub`) and `worker-c` (5 line-number drifts in `scout-c-features.md` plus both `theme-controls` and `feat-companion-ai-cloud-chat` held at `stub`) spent significant context re-verifying scout citations and downgrading optimistic `stub -> wired` scout recommendations.
- **Root cause**: Scouts checked citations ad hoc in prose rather than running a single deterministic citation-validator script over their markdown report before posting.
- **Concrete improvement**: Add a reusable 20-line Python script in `~/lane-wiki/` (or `.github/scripts/`) that parses every `path:line` citation in a scout report or diff and checks (a) the file exists on `HEAD` (for Avalonia/Core) or `origin/main` (for WPF), (b) the cited line range is within file length, and (c) prints the exact line snippet. Running that once at the end of a scout turn eliminates drift before editor workers ever see the report.

### 3. Batch sizing and context pressure on `worker-b`
- **Category**: Tool economy / Navigation.
- **What happened**: `worker-b` took ~11 minutes to re-verify 51 unique IDs / 72 rows (537 file:line citations) in a single turn, versus ~8.5 minutes for `worker-c` (30 IDs / 60 rows) and ~10.5 minutes for `worker-a` (24 IDs / 24 rows, done without pre-extracted WPF line numbers for `s20-quest-video-copy`). High context pressure on `worker-b` contributed to glossing over why L79 lacked a trailing `</td>` instead of inspecting the full line.
- **Concrete improvement**: When a branch combines two sections (Bucket A + Bucket B = 51 IDs), keep batch size around 25-35 unique IDs per worker turn (or split `shell-platform` vs `windows`/`views` into two sequential commits on the same worktree/branch, each handled by a fresh worker) so no single worker juggles >500 citations in one context window.

### 4. Information access: duplicate row topology in `docs/avalonia-parity.html`
- **Category**: Navigation / Information access.
- **What happened**: `docs/avalonia-parity.html` on `be9ccf902a` has 95 duplicate row IDs (649 rows for 507 unique IDs), including 5 IDs with mixed statuses (`shell-patreon`: 1 `stub` + 5 `wired`; `shell-windows-win32-gaps`: 1 `stub` + 1 `wired`). Scouts and workers had to repeatedly discover which sibling rows were stale versus already updated.
- **Concrete improvement**: Include a machine-generated per-ID table (line number, status, last rescout date, note length) in `/tmp/stub_buckets.txt` at coordinator setup time so scouts and workers can jump directly to stale duplicates without re-scanning the 4 MB HTML file.
