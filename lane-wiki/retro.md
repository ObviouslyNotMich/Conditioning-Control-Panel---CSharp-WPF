# Retrospective — Lane `agy3-scout6` (2026-11-30)

Conducted per `~/.agents/skills/retro/SKILL.md` and `~/.agents/skills/writing-for-agents/SKILL.md` on the worker session that required the most rework — **`views-deeper-enhancement-player` (`8179d7a218dcbf0bc391d35e9edae9c0`)**, where 6 of 8 FREE candidates had to be reclassified or narrowed during Wave 4 verification — alongside the recurring sandbox-termination friction that affected 7 worker launches across Waves 2–4 (most severely `views-tab-exclusives`, which took 3 attempts).

Primary sources consulted:
- `/tmp/scout6_prs/results/views-deeper-enhancement-player.md` (pre- and post-fix) and `/tmp/scout6_prs/verified/wave4.md`
- `/tmp/scout6_prs/verified/wave1.md`, `/tmp/scout6_prs/verified/wave2.md`, `/tmp/scout6_prs/verified/wave3.md`
- Coordinator subagent lifecycle messages from `agy3-scout6` on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/main@3e548931`)

---

## Improvement Candidates (Ordered by Severity)

### 1. **Information access & Standards — Unstated policy for stale mega-draft PRs (`#2224`, `#1463`)** *(High)*
- **What happened:** Open draft PR `#2224` (`avalonia-port/rows-companion-tab <- parity/trunk`, 2026-10-09, 1,925 files) appeared in `pr_tools.py grep` hits across multiple rows. Because `/tmp/scout6_prs/worker_guide.md` did not state how to classify open stale drafts, three workers invented three different rules: `feat-subliminal` marked `#2224` hits `TAKEN` (missing `FontPicker.Resolve`), `shell-nav-rail` marked one `#2224` hit FREE with a footnote and missed `#2224` on another, and `views-deeper-enhancement-player` deliberately ignored `#2224` on 6 of its 8 FREE candidates — causing 3 separate verifier `NEEDS-FIX` rounds.
- **Environment fix:**
  1. Add an explicit one-line rule to `worker_guide.md` before Wave 1: *"Any open PR (including stale drafts such as `#2224`) whose diff implements the symbol is marked `TAKEN (#<num>)` with a stale-draft caveat; never silently ignore open PRs."*
  2. Tag draft/mega PRs (`draft: true` or `len(files) > 200`) automatically in `/tmp/scout6_prs/pr_tools.py` output (`[DRAFT, 1925 files]`) so workers immediately distinguish active targeted PRs from legacy mega-drafts without guessing.

### 2. **Tool economy & Runtime limits — Concurrency cap on 2-CPU / 8 GB devboxes** *(High)*
- **What happened:** Launching 4–5 concurrent subagents while keeping completed Wave 1 subagents idle (9–10 live subagents total) triggered `generic::failed_precondition: sandbox is terminating` on 2 Wave 2 workers (`shell-inbox`, `shell-browser`). Even at 3 concurrent workers, `shell-session-io`, `views-tab-exclusives` (twice), and `views-tab-she-listening` hit transient sandbox recycles, whereas holding a strict cap of `<= 2` active subagents and killing completed workers immediately had near-zero failures (only 1 cold VM restart during `win-mod-creator`).
- **Environment fix:**
  1. Enforce a hard cap of **2 active subagents** (and immediately `manage_subagents kill` completed workers before spawning the next) on 2-CPU / 8 GB machines in coordinator setup docs.
  2. Persist scratch indices and per-row outputs under `~/scout6-work/` rather than `/tmp/scout6_prs/` so work survives cold VM restarts even if `/tmp` is tmpfs on another host.

### 3. **Automated checks — Mechanical 300-line estimate guardrail** *(Medium)*
- **What happened:** On `win-mod-creator`, the worker estimated `295` lines (including tests) for Draft autosave Part B (`ModCreatorWindow.Draft.cs` + `ModCreatorEditSignal` + `DraftStrip` XAML + 4 caller hooks + tests). Wave 4 verifier checked WPF `ModCreatorWindow.Draft.cs` alone (266 lines) plus 31+ lines of hooks/XAML + 80–120 lines of TDD tests = ~420–470 lines, forcing a split into Part B1 (215L) and Part B2 (175L).
- **Environment fix:** Add a 5-line mechanical rule in `worker_guide.md` (and a post-scout lint script over `results/*.md`): whenever a candidate ports an entire WPF file/partial, compute `wc -l <wpf_file>` and require `est_lines >= wpf_lines + 60` (for Avalonia glue + TDD tests). Any candidate whose WPF reference file alone exceeds 200 lines must be split before submission rather than squeezed to "295L".

### 4. **Navigation & Information access — Pre-built `origin/main` worktree & local unified-diff PR index** *(Medium — Keep & Standardize)*
- **What happened:** Two hidden traps existed on `agy/base@ab1886865d`: (a) `ConditioningControlPanel/` differed in 1,117 `.cs`/`.xaml` files vs `origin/main@3e548931`, and (b) open PR titles did not match net diffs (e.g., `#5871` was titled *"refresh ambient loops on auto performance changes"* while head commit `8dbd2ad6c0` reverted `RaiseMotionGateChanged()` to 0 prod lines; `#5800`, `#5897`, `#5909`, `#5142`, `#5758` were docs-only). Pre-building `/tmp/wpf-main` (`origin/main` worktree) and fetching all 558 open PR head/base refs locally into `/tmp/scout6_prs/pr_tools.py` prevented every single worker from citing stale WPF line numbers or getting fooled by PR titles.
- **Environment fix:** Promote `pr_tools.py` (extended to also show `draft` flag and net `+added/-deleted` prod vs docs line counts per PR so docs-only PRs and reverted PRs like `#5871` are flagged automatically) into standard scout-lane bootstrap tooling.

### 5. **Automated checks — XAML attribute parity sweep (`FocusVisualStyle`, `RecognizesAccessKey`, `FontFamily`)** *(Low)*
- **What happened:** Wave 3 verifier caught a missed FREE candidate on `shell-nav-rail` (`NavSectionButton` omitting `FocusAdorner="{x:Null}"` where WPF `MainWindow.xaml:68` sets `FocusVisualStyle="{x:Null}"`), mirroring the exact pattern found in `theme-controls` (`BarOutlineButton`, `RecognizesAccessKey`) and `views-tab-exclusives` (`FontFamily="Fredoka"`).
- **Environment fix:** Include a 1-line grep checklist in `worker_guide.md` for XAML/UI rows: compare WPF `FocusVisualStyle="{x:Null}"`, `RecognizesAccessKey`, `FontFamily`, and `ToolTip="{loc:Str ...}"` occurrences directly against the Avalonia `.axaml` twin.
