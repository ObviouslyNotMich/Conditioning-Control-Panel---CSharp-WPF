# Rescout Rules — Docs-Only Parity Audit (2026-11-29)

Applies to every `agy/rescout-*` row evaluated against `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`).

## Audit Contract
1. **Verify every existing claim:** Read the full existing `<tr><td><id></td>...</tr>` row in `docs/avalonia-parity.html`. Extract every claim of "missing", "blocked", "stub", "not yet", "dormant", "in-flight", or open PR ownership.
2. **Prove against both trees with `git grep` + file reads:**
   - Check Avalonia (`CCP.Avalonia/`, `CCP.Core/`) on this base (`ab1886865d`) and cite exact `file:line`.
   - Check WPF (`ConditioningControlPanel/`) as the behavioral spec and cite exact `file:line`.
   - Also scan the WPF files listed in column 2 (and their close helpers) for any genuine open parity gap that the stale row omitted or misdescribed.
3. **Verify every PR number with `gh` (state AND body/files):**
   - Run `gh pr view <N> --repo CC-Labs-it/Conditioning-Control-Panel --json number,state,title,headRefName,baseRefName,body,files` for every PR mentioned in the old row or considered for citation. Never infer scope from the PR title alone — confirm the PR body/files actually close the specific gap you pair it with (Wave 1 lesson 2026-11-29: `#5974` sounded like awareness wiring from its title, but its body deferred speaker/lineSource/media/routing to `#5715`/`#4300`).
   - Search for live open PRs touching the same area via `gh pr list --repo CC-Labs-it/Conditioning-Control-Panel --state open --search "<keyword>" --json number,title,headRefName,baseRefName`.
   - **Hard rule:** Keep only `OPEN` PRs when citing a PR as tracking or blocking an open gap. Drop closed/merged PRs from open-gap tracking.

## Rewrite Contract
1. **Single-line HTML row:** Keep `<tr><td><id></td><td>...</td><td>...</td><td><status></td><td>...</td></tr>` on exactly one line. Escape `&` as `&amp;`, `<` as `&lt;`, `>` as `&gt;`. Wrap every file and symbol reference in `<code>...</code>`.
2. **Column 2 (WPF reference) & Column 3 (Avalonia counterpart):** Keep accurate to `ab1886865d` (update `-` or stale paths if real counterparts exist on trunk).
3. **Column 4 (status):**
   - Keep `stub` if ANY real gap remains open (including blocked items, live-only hardware checks, or WPF-head edits).
   - Set `wired` ONLY when EVERY real gap against WPF is proven closed on `ab1886865d` and something in the Avalonia head opens/hosts it.
   - Never set `verified`.
4. **Column 5 (notes / evidence):**
   - Replace stale append-only history with a crisp, current statement of what is **ported/present on `sync/73-linux` (`ab1886865d`)** (with `file:line` and existing tests) and what is **actually open** (each open item paired with exact WPF `file:line`, Avalonia `file:line` or absence, and either an **OPEN** PR `#N` whose body/files match that gap, or the concrete blocker reason).
   - **Line-range discipline (Wave 1 lesson 2026-11-29):** Never carry over a `file:line` from the old row without reading those exact lines. Check BOTH endpoints of every `:A-B` range so no already-ported line is swept into a "missing" range and no claimed member falls past `:B`. Keep symbol listing order 1:1 with line-number order. Disambiguate shared WPF/Avalonia basenames with their directory prefix (e.g., `Platform/ScreenOcrService.cs`, `CCP.Avalonia/Views/...`).
5. **Scope:** Edit ONLY `docs/avalonia-parity.html` and ONLY the single target row. Never modify code files. Never commit `.agents/`.

## Candidate Code Gaps
- If you find a **real, unblocked** Avalonia/Core code gap under ~200 lines, do NOT code it. Return it clearly under a `## Free Code Gap Candidates (<200 LOC)` section in your report with WPF `file:line`, Avalonia `file:line`, scope estimate, and why it is unblocked.

## Commit Convention
- Commit in the worktree on `agy/rescout-<id>` with message: `docs(parity): rescout <id> on sync/73-linux`
