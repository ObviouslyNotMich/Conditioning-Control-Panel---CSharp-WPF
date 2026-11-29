# Scout Protocol (`agy3-scout4`, 2026-11-29)

Read-only scout lane. Write **no** product code, **no** tests, **no** ledger edits, and **no** row branches.

## Environment & Refs
- Repo: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Avalonia target branch: `agy/base` (`ab1886865dc0654fd70e156242bf79562fd8ac83`, from `sync/73-linux`)
- WPF spec reference: `ConditioningControlPanel/` — cite `file:line` on `origin/main` (`3e548931`) using `git show origin/main:<path>` or `git grep -n <pat> origin/main -- ConditioningControlPanel/` when line numbers differ from `agy/base`.
- Parity ledger: `docs/avalonia-parity.html` on `agy/base`.
- Open PR helper (558 open PRs cached 2026-11-29):
  - `python3 ~/lane-cache/pr_helper.py search <term1> <term2> ...`
  - `python3 ~/lane-cache/pr_helper.py files <pr#>...`
  - `python3 ~/lane-cache/pr_helper.py diff <pr#> [grep_term]`
  - `python3 ~/lane-cache/pr_helper.py grep <term> <pr#>...`

## Steps (Complete Every Step)
1. **Read ALL occurrences of the ledger row** in `docs/avalonia-parity.html` on `agy/base` (pre-extracted in `~/lane-cache/ledger_rows.json`; several row IDs appear 2-3 times with complementary notes): record `row id`, `status`, `WPF reference`, and `notes`.
2. **Audit WPF behaviour (spec)** in `ConditioningControlPanel/` (verify line numbers on `origin/main`):
   - Read XAML, code-behind, ViewModels, Services, AND runtime hooks (`App.xaml.cs` class handlers, `Loaded`/`Unloaded`/`Closing` hooks, timers, styles/brushes set in code, MainWindow wiring, panic/lockdown hooks).
3. **Compare with Avalonia head** (`CCP.Avalonia/`, `CCP.Core/`) on `agy/base`:
   - Use `git grep -n` to locate every counterpart symbol and behaviour.
   - List every behaviour WPF has that Avalonia lacks or does differently, with verified `file:line` on BOTH sides.
4. **Filter owner-excluded areas** — mark `SKIPPED (owner area)` and do not create a FREE candidate for anything in:
   - Super
   - Brain Drain or Undertow
   - installer, signing, release path
   - presets door
   - pink comfort
5. **Check open PRs for every remaining gap**:
   - Search `~/lane-cache/pr_helper.py search ...` with row id, feature names, and key symbol names.
   - For every matching PR (including PRs targeting `sync/73-linux`, `port/7.2`, or stacked `avalonia-port/*` branches), inspect changed files and diff via `pr_helper.py files` / `diff` / `grep`.
   - If an open PR already implements the same symbol or behaviour, mark the gap `TAKEN (#<PR>)` and cite the PR number, branch, and matching file/symbol in its diff.
   - Otherwise mark it `FREE`.
6. **Produce FREE candidates**:
   - Apply `~/.agents/skills/ponytail/SKILL.md` lens: smallest complete change reusing existing Core/Avalonia helpers.
   - Split any candidate estimated over **300 changed lines** (including test) into independently shippable parts (Part 1, Part 2, ...), each <= 300 lines.
   - For each FREE candidate provide:
     - **Title**: concise one-line title
     - **WPF (`origin/main`)**: exact behaviour + `file:line`
     - **Avalonia (`agy/base`)**: exact current behaviour/gap + `file:line`
     - **Files to change**: concrete Avalonia/Core/test file paths
     - **Est. lines**: integer estimate of changed lines including a unit/UI test (<= 300)
     - **Safety-adjacent**: `yes (<reason>)` or `no` — safety-adjacent means touching panic, Lockdown, safeword, close, webcam, audio duck, or Chaster.

## Completion Criterion
Return a structured Markdown report for the row containing:
1. Ledger summary (`id`, `status`, `WPF ref`, `notes`)
2. Runtime hooks checked (`App.xaml.cs`, `Loaded`, code-set styles, `MainWindow` / panic wiring)
3. `TAKEN` gaps (each with `#PR`, diff evidence, WPF & Avalonia `file:line`)
4. `SKIPPED` owner-area gaps (if any, with reason)
5. `FREE` candidates (all 6 fields above, each <= 300 lines, verified `file:line` on `origin/main` and `agy/base`)
6. Save the row's full report to `~/lane-cache/rows/<row-id>.md` (and return a concise summary to coordinator).
