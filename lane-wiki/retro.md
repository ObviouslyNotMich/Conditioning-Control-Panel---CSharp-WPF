# Retrospective — Lane `agy-rescout` & `Worker shell-lab` (2026-11-29)

- **Date:** 2026-11-29
- **Base commit audited:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`ab1886865dc0654fd70e156242bf79562fd8ac83`, `origin/sync/73-linux`)
- **Primary session audited (worst performer):** `Worker shell-lab` on `agy/rescout-shell-lab` — initial commit `82a541f162` (2026-11-29 11:08:39Z) -> amended `8ef61dffae` (2026-11-29 11:19:31Z) in `/home/antigravity/wt/shell-lab`
- **Cross-row dataset:** All 6 rows of lane `agy-rescout` (`barks-wpf-b`, `shell-awareness`, `shell-app-startup`, `shell-exclusives`, `shell-keyword-triggers`, `shell-lab`)
- **Related wiki pages:** [index.md](index.md), [lane-setup.md](lane-setup.md), [rescout-rules.md](rescout-rules.md), [row-shell-lab.md](row-shell-lab.md), [row-barks-wpf-b.md](row-barks-wpf-b.md), [row-shell-awareness.md](row-shell-awareness.md), [row-shell-app-startup.md](row-shell-app-startup.md), [row-shell-exclusives.md](row-shell-exclusives.md), [row-shell-keyword-triggers.md](row-shell-keyword-triggers.md)

---

## Executive Summary (2026-11-29)

Across all 6 rows executed on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, **0 of 6 workers passed first-pass verification** (100% first-pass rejection rate; every row required a full verifier-reject -> worker-amend -> verifier-recheck round-trip lasting 5m43s to 14m43s).

Two Wave 1 lessons were added to [rescout-rules.md](rescout-rules.md) at 2026-11-29 11:00Z, producing a clean natural experiment in Wave 2:

| Wave 1 rule added to `rescout-rules.md` (11:00Z) | Cardinality & nature | Wave 1 failures (rows 1–3) | Wave 2 failures (rows 4–6) | Takeaway |
|---|---|---:|---:|---|
| Run `gh pr view --json ...,body,files` for every cited PR (`rescout-rules.md:12`) | Low-cardinality (2–6 PRs/row), binary procedural step | **2 / 3** (`shell-awareness`, `shell-app-startup`) | **0 / 3** | **Prose worked:** a single concrete command with a checkable output reliably changed worker behavior. |
| Line-range / endpoint / disambiguation discipline (`rescout-rules.md:25`) | High-cardinality (30–60 `file:A-B` citations/row), mechanical invariant phrased with negations | **3 / 3** | **3 / 3** (peaked at **7 findings** in `Worker shell-lab`) | **Prose failed:** high-cardinality mechanical invariants cannot be held by worker attention under exploration context pressure. They require a deterministic linter. |

### `Worker shell-lab` Failure Breakdown (`82a541f162` -> `8ef61dffae`, 2026-11-29)

On `82a541f162`, `Verifier shell-lab` rejected 7 distinct defects despite `rescout-rules.md:25` already sitting in the worker's prompt:

1. **Past-EOF citation:** Cited `ConditioningControlPanel/Services/Bureau/BureauHostService.cs:31-556` on a 555-line file at `ab1886865d` (`splitlines()` = 555; class closed at `:554`, namespace closed at `:555`). Triggered by a tool-output off-by-one: on 2026-11-29 `view_file` printed `Total Lines: 556` on a 555-line file ending with `\n`.
2. **Blank-line / mid-method truncation:** Cited `CCP.Core/Services/Possession/PossessionDirector.cs:747-764`, stopping on blank line `:764` inside `OnTimerRestarted` (which closed at `:770` on `ab1886865d`).
3. **Overshot init range:** Cited `CCP.Avalonia/Views/Windows/MainShellWindow.axaml.cs:162-164` under Possession init, sweeping in `:162` (`InitializeLockdownGreys`) and `:163` (`InitializeLockdownDoseEngine`) alongside `:164` (`InitializePossessionHost`).
4. **Overlapping Ported vs Open WPF ranges:** In `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs` (`ab1886865d`), Ported `:51-114` overlapped Open `:90-92` (dose-conscription consent line); Ported `:234-256` overlapped Open `:250-255` (`OpenFypFeed` error dialog); Ported `:605-789` and `:712-718` swept in unported `:715-717` (`StopKeyboardHookUnlessLeashed()`). In Avalonia, Ported `LockdownTabView.axaml.cs:335-391` also overlapped Open `:362-363`.
5. **Uncalled WPF method blamed on Avalonia:** Blamed `CCP.Avalonia/Views/Windows/MainShellWindow.PlayTab.cs:45-54` for omitting `BtnStartArcademy_Click`'s retry prompt (`MainWindow.Lab.cs:266-298`) without grepping WPF callers of `BtnStartArcademy_Click` — on `ab1886865d`, WPF Play/Exclusives doors (`MainWindow.PlayTab.cs:80`, `MainWindow.Exclusives.cs:209,217-223`) routed via `LauncherCatalogue.TryLaunch`, leaving `BtnStartArcademy_Click` uncalled on WPF too.
6. **Missed second Avalonia caller:** Omitted `CCP.Avalonia/Views/Windows/EmiDesk/EmiTargets.cs:88` alongside `MainShellWindow.TabNavigation.cs:171` for the missing `OpenFypFeed` launch-failure dialog (`MainWindow.Lab.cs:250-255`).
7. **Omitted teardown parity gap:** Missed that at `ab1886865d`, WPF `MainWindow.Lab.cs:715-717` called `StopKeyboardHookUnlessLeashed()` on Lockdown deactivate whereas `CCP.Avalonia/Platform/Win32PanicKey.cs:133` kept the hook for process lifetime.

### Cross-Row First-Pass Friction Summary (2026-11-29)

| Wave | Row | Initial -> Final SHA | Fix-Round Delta | Mechanical Citation Errors on Initial Commit | Semantic / Judgement Errors on Initial Commit | Residual Mechanical Leaks Still Present in Final Commit |
|---:|---|---|---:|---|---|---|
| 1 | `barks-wpf-b` | `c7db32399b` -> `a16bd4076e` | +5m43s | Stale line carryover (`ChaosNarrator.cs:25` vs `:37`); swapped `Seed`/`Stop` order | None | None detected |
| 1 | `shell-awareness` | `0b132785b9` -> `4df67177d4` | +10m34s | Blank end (`MainWindow.Awareness.cs:41-1215`); bare ambiguous basenames (`ScreenOcrService.cs`, `AvatarTubeWindow.Reactions.cs`); truncated `AwarenessProbes.cs:454-470`; mid-method `Reactions.cs:56-180` | PR `#5974` misattributed to observer wiring from title | Blank end `MainWindow.Awareness.cs:41-1215`; bare `AvatarTubeWindow.Reactions.cs:173-186` (2 repo files) |
| 1 | `shell-app-startup` | `19112099cc` -> `d9179bd7b5` | +7m03s | Bare ambiguous basenames (`AvatarPortraitLoader.cs:21`, `Program.cs`, `NativeBundleGuard.cs`, `EmiDeskWindow.Ring.cs`); overshot `App.xaml.cs:455-462` (`:462` ported) | PRs `#5948, #5974` misattributed from titles | Bare `Program.cs:63,78,301-347` (6 files), `NativeBundleGuard.cs:19,79` (2 files), `EmiDeskWindow.Ring.cs:14` (2 files) |
| 2 | `shell-exclusives` | `b40b7e651a` -> `d5b7e892a7` | +11m44s | 4x nonexistent shorthand `Flair.cs:...`; 4 blank/mid-method endpoints (`ExclusivesTabView.xaml.cs:133-180`, etc.); swapped `TabNavigation.cs:128,133` | None | None detected |
| 2 | `shell-keyword-triggers` | `301473b396` -> `bcc7632209` | +14m43s | Omitted `KeywordTriggerHead.cs:532-552`; Ported/Open overlap on `KeywordTriggerHead.cs:431-474` | Missed 2 unblocked WPF gaps (`keyword_on` OCR resume, `KeywordTriggerFired` bark subscription) | None (Avalonia overlaps reflect partial-gap callsites) |
| 2 | `shell-lab` | `82a541f162` -> `8ef61dffae` | +10m52s | Past-EOF `BureauHostService.cs:31-556`; blank end `PossessionDirector.cs:747-764`; overshot `MainShellWindow.axaml.cs:162-164`; 3 WPF Ported-vs-Open overlaps (`Lab.cs:51-114` vs `90-92`, `234-256` vs `250-255`, `605-789`/`712-718` vs `715-717`) | Uncalled WPF `BtnStartArcademy_Click` blamed on Avalonia; missed `EmiTargets.cs:88`; omitted hook teardown gap | None (Avalonia single-line overlaps at `:171`/`:88` are happy-path vs missing-catch callsites) |

---

## Improvement Candidates (Ranked by Severity)

### 1. [P0 — Automated Checks] Add a Deterministic Parity-Citation Linter to `.github/scripts/avalonia_docs.py` and Wire It Into CI + Local Check

- **What existed at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (2026-11-29):**
  - `.github/workflows/build.yml:600-628` (`core-guards` job) ran only three docs checks: `.github/scripts/test-plan-coverage.sh` (presence of row IDs in `docs/avalonia-test-plan.html`), `avalonia_docs.py` self-test + `bad_lines(t)` (one `<tr>...</tr>` per line), and `port-dashboard.py`.
  - `.git/hooks/` contained only stock `.sample` templates; no `.githooks/` or pre-commit hook existed in the repo.
  - Zero automated checks validated file paths, line bounds, blank-line endpoints, range overlaps, or open-PR state inside `docs/avalonia-parity.html`.
- **Empirical proof from this lane (2026-11-29):** A 35-line prototype scan run against the 6 initial commits caught mechanical defects on **5 of 6 rows** immediately — including `BureauHostService.cs:31-556` (past EOF), `PossessionDirector.cs:747-764` (blank endpoint), 4x nonexistent `Flair.cs:...` in `shell-exclusives @ b40b7e651a`, 3 WPF Ported-vs-Open overlaps in `shell-lab @ 82a541f162`, and 8 ambiguous bare basenames across `shell-awareness @ 0b132785b9` and `shell-app-startup @ 19112099cc`. It also caught residual mechanical leaks that slipped past **both** workers and verifiers in `4df67177d4` (`MainWindow.Awareness.cs:41-1215` blank end; bare `AvatarTubeWindow.Reactions.cs:173-186`) and `d9179bd7b5` (bare `Program.cs`, `NativeBundleGuard.cs`, `EmiDeskWindow.Ring.cs`).
- **Concrete change:** Extend `.github/scripts/avalonia_docs.py` (88 lines at `ab1886865d`, stdlib-only) with a `check_citations(text, repo_root, row_ids=None, open_pr_numbers=None)` function and CLI flags (`--check-citations docs/avalonia-parity.html --diff-base origin/sync/73-linux [--open-prs-json ...]`) that fails non-zero on:
  1. **Nonexistent file paths** (catches fabricated shorthand like `Flair.cs:...`).
  2. **Ambiguous bare basenames** matching >1 file in the repo (catches `Program.cs`, `ScreenOcrService.cs`, `AvatarTubeWindow.Reactions.cs`, `AvatarPortraitLoader.cs`, `NativeBundleGuard.cs`, `EmiDeskWindow.Ring.cs`).
  3. **Out-of-bounds or inverted line numbers** (`a < 1`, `b > len(splitlines())`, `a > b` — catches `BureauHostService.cs:31-556` regardless of `view_file`'s `Total Lines` off-by-one).
  4. **Blank-line endpoints** (`lines[a-1].strip() == ""` or `lines[b-1].strip() == ""` — catches `PossessionDirector.cs:747-764`, `ExclusivesTabView.xaml.cs:133-180`, `MainWindow.Awareness.cs:41-1215`).
  5. **WPF Ported-vs-Open range overlaps** (any `ConditioningControlPanel/...` line appearing in both the `Ported:` and `Open:` clauses of the same row — catches `MainWindow.Lab.cs:51-114` vs `90-92`, `:234-256` vs `250-255`, while allowing Avalonia happy-path callsites like `MainShellWindow.TabNavigation.cs:171` to appear in both).
  6. **Unordered comma lists inside a single citation** (e.g., `:133,128` -> catches `TabNavigation.cs:128,133` swap when paired with monotonic line ordering) and **closed/merged `#N` PR citations inside `Open:`** when `--open-prs-json` (or live `gh` opt-in) is supplied.
  7. **Ratchet via `--diff-base`:** Checking only rows modified since the base ref lets CI (`build.yml:612-627`) and local workers enforce the gate immediately without breaking on pre-rescout legacy rows, matching the repo's ratchet philosophy in `.github/scripts/core-guards.sh:42-67` and `Tests/CCP.Avalonia.Tests/IconGuardTests`.
- **Why this ranks P0:** Eliminates the dominant root cause of 100% first-pass verification failure mechanically, frees verifier attention for genuine semantic/behavioral review, and catches defects verifiers themselves missed.

---

### 2. [P1 — Coding Standards & Review Split] Separate Mechanical Rules From Judgement Calls and Give Verifiers a Targeted Semantic Checklist

- **What happened on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (2026-11-29):**
  - No `CODING_STANDARDS.md` existed in the repo at `ab1886865d`.
  - [rescout-rules.md](rescout-rules.md) mixed mechanical formatting/citation checks with semantic auditing rules in one flat list read by the context-pressured worker.
  - Even after mechanical errors are removed, **4 genuine judgement-call mistakes** occurred across the 6 rows that no syntactic linter could catch:
    1. **Blaming Avalonia for dead/uncalled WPF code:** `Worker shell-lab` (`82a541f162`) blamed Avalonia for omitting `BtnStartArcademy_Click`'s retry prompt without grepping WPF callers (whereas `Worker shell-keyword-triggers` caught that WPF `CheckTextForMatches` at `KeywordTriggerService.cs:981` had zero callers).
    2. **Partial caller enumeration:** `Worker shell-lab` (`82a541f162`) cited `MainShellWindow.TabNavigation.cs:171` for `GameWindow.Launch(FypId)` and missed the second caller `EmiTargets.cs:88`.
    3. **Symmetric lifecycle omission:** `Worker shell-lab` (`82a541f162`) audited Lockdown activate (Win32 key suppression) and missed the deactivate teardown counterpart (`MainWindow.Lab.cs:715-717` `StopKeyboardHookUnlessLeashed()` vs `Win32PanicKey.cs:133`).
    4. **Adjacent-subsystem hook omissions:** `Worker shell-keyword-triggers` (`301473b396`) audited `KeywordTriggerHead.cs` in isolation and missed incoming voice command (`MainShellWindow.VoiceCommands.cs:151-158`) and outgoing bark (`BarkHead.cs:57-130`) integrations.
- **Concrete change:**
  - Move all mechanical citation/format checks out of prose into the `avalonia_docs.py --check-citations` gate (Candidate #1).
  - Keep a crisp **4-point semantic review checklist** for the **verifier** (or a `docs/agents/parity-review-standards.md` disclosed reference) focused strictly on judgement calls:
    1. **WPF caller proof:** Every WPF method claimed as an open gap has a live caller grep proving it is reachable on WPF (if uncalled on WPF, record it as a non-gap or footnote, never an Avalonia fault).
    2. **All-caller parity on Avalonia:** For any omitted guard/dialog/handler at an Avalonia callsite, grep all callers of the shared target (e.g., `GameWindow.Launch(FypId)`) so secondary doors (`EmiDesk`, `VoiceCommands`, `BarkHead`) are included.
    3. **Lifecycle pair check:** Every audited `Start`/`Enable`/`Attach`/`Activate` path is checked alongside its `Stop`/`Disable`/`Detach`/`Deactivate`/`Exit` counterpart.
    4. **Method-boundary & symbol-accuracy spot-check:** Confirm cited `:A-B` spans cover the full named method/branch and exclude adjacent unrelated helpers (e.g., `MainShellWindow.axaml.cs:162-164` sweeping in LockdownDose at `:163`).

---

### 3. [P1 — Information Access] Fix Two Data-Fidelity Footguns (`view_file` EOF+1 Trap and Stale `open-prs.json` / `lane-setup.md` PR Command)

- **Footgun A — `view_file` reports `Total Lines: N+1` on trailing-newline files:**
  - Verified on 2026-11-29 against `ConditioningControlPanel/Services/Bureau/BureauHostService.cs` (`ab1886865d`): the file was 24,158 bytes, ended with `\n`, and had `wc -l` = 555 and `len(splitlines())` = 555 (last line `555: }`), yet `view_file` printed `Total Lines: 556` in its header.
  - `Worker shell-lab` copied `556` into `BureauHostService.cs:31-556`, producing an out-of-bounds citation.
  - **Fix:** Candidate #1's citation checker catches this mechanically on `splitlines()`; additionally, instruct workers in one positive line to read the last printed `<line_number>:` (or closing `}` line), never the `Total Lines:` header.
- **Footgun B — `open-prs.json` omitted `body` & `files`, and `lane-setup.md:9` contradicted `rescout-rules.md:12`:**
  - As of 2026-11-29, `~/lane-wiki/open-prs.json` (300 open PRs) stored only `['baseRefName', 'headRefName', 'number', 'title']` — no `body`, no `files`.
  - Meanwhile, [lane-setup.md](lane-setup.md) line 9 still prescribed `gh pr view <N> ... --json number,state,title,headRefName,baseRefName` (omitting `body,files`), even after [rescout-rules.md](rescout-rules.md) line 12 was updated at 11:00Z to require `body,files`.
  - **Fix:** Single source of truth — delete the duplicate `gh pr view` command from `lane-setup.md:9` and point to `rescout-rules.md`. When generating `open-prs.json` for a lane, either include a compact `files` path list (via GraphQL `files(first: 20)`) or drop `open-prs.txt` from worker prompts in favor of targeted `gh pr list --search` + `gh pr view --json ...,body,files` so title-only snapshots cannot tempt workers into title-only attribution.

---

### 4. [P2 — Tool Economy] Eliminate 6 Full Reject/Amend Round-Trips and Replace the Inline Validation One-Liner With a Single CLI Command

- **What happened on 2026-11-29:**
  - **100% rework cost:** All 6 rows burned a complete second worker turn + second verifier turn (`+5m43s` to `+14m43s` per row; ~61 minutes of cumulative fix-round wall-clock across the 6 rows). On 4 of the 6 rows (`barks-wpf-b`, `shell-awareness`, `shell-app-startup`, `shell-exclusives`), mechanical citation defects were either the sole cause or a primary driver of the rejection; on `shell-lab`, 4 of 7 findings were purely mechanical.
  - **Clunky validation command:** [lane-setup.md](lane-setup.md) line 14 required workers to paste a 230-character inline `python3 -c 'import sys; sys.path.insert(...)'` snippet just to run `avalonia_docs.bad_lines`, separate from `bash .github/scripts/test-plan-coverage.sh` and `git diff --stat`.
- **Concrete change:**
  - Provide a single repo script command (e.g., `python3 .github/scripts/avalonia_docs.py --check-parity --diff-base origin/sync/73-linux` or a wrapper `.github/scripts/check-parity-docs.sh`) that runs `bad_lines`, `test-plan-coverage.sh`, and `check_citations` in one ~1-second invocation before a worker commits. Workers self-heal mechanical bugs in seconds instead of burning a full verifier-agent dispatch.
  - In lane setup, avoid passing a 38 KB `open-prs.txt` title list when workers must run live `gh pr view --json ...,body,files` anyway; reserve the JSON snapshot for the automated closed-PR check.

---

### 5. [P2 — Navigation] Add Parity-Docs Pointers and Address WPF-to-Avalonia Partial Fan-Out

- **What existed at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (2026-11-29):**
  - `CLAUDE.md` (299 lines) contained **zero** pointers to `docs/avalonia-parity.html`, `.github/scripts/avalonia_docs.py`, `.github/scripts/test-plan-coverage.sh`, or `.github/workflows/build.yml` (`core-guards`). Only `docs/avalonia-decisions.html` was mentioned once (`CLAUDE.md:145`). An agent working outside this lane's custom wiki would not discover the parity ledger format or validation scripts from `CLAUDE.md`.
  - A single WPF partial like `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs` fanned out across **7 Avalonia partials/views** (`MainShellWindow.Lab.cs`, `MainShellWindow.Lockdown.cs`, `LockdownTabView.axaml.cs`, `MainShellWindow.Possession.cs`, `GradedIntakeTabView.axaml.cs`, `MainShellWindow.TabNavigation.cs`, `MainShellWindow.PlayTab.cs`) plus secondary callers (`EmiTargets.cs`, `Win32PanicKey.cs`, `Win32Input.cs`, `GameWindow.*.cs`). Additionally, multiple WPF and Avalonia files share identical basenames (`Program.cs` x6, `ScreenOcrService.cs` x2, `AvatarTubeWindow.Reactions.cs` x2, `AvatarPortraitLoader.cs` x2, `NativeBundleGuard.cs` x2, `EmiDeskWindow.Ring.cs` x2).
- **Concrete change:**
  - Add a compact 1-line **context pointer** in `CLAUDE.md` under Build/Docs: *"When editing `docs/avalonia-*.html`, run `python3 .github/scripts/avalonia_docs.py --check-parity` and `bash .github/scripts/test-plan-coverage.sh` (mirrors `build.yml:core-guards`)."*
  - Require repo-relative paths (enforced mechanically by Candidate #1's ambiguous-basename check) rather than relying on prose disambiguation rules.

---

### 6. [P3 — Global `CLAUDE.md` / Steering Files] Trim Always-Loaded Context Load in `CLAUDE.md` via Progressive Disclosure

- **What existed at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (2026-11-29):**
  - Root `CLAUDE.md` was **299 lines / 18.5 KB** (plus 255 lines in `ConditioningControlPanel/CLAUDE.md`), loaded on every turn for every agent regardless of task branch.
  - Roughly **175 lines** of `CLAUDE.md` (`lines 121-263`) were detailed Avalonia XAML porting gotchas, icon-guard rules, stale `ponytail:` note history, bucket tables, and file-move dry-run anecdotes — pure **disclosed reference** per `writing-for-agents` that was irrelevant to docs-only rescout runs (and to Core-only or WPF-only work), yet taxed worker context pressure on every turn.
- **Concrete change:**
  - Move `CLAUDE.md:121-263` ("Porting a WPF view to Avalonia", "What actually remains in the UI", "Moving a file into Core") into a disclosed reference file (e.g., `docs/agents/avalonia-porting.md`) behind two sharp 1-line context pointers in `CLAUDE.md` naming the exact trigger branches ("When porting a WPF `.xaml`/code-behind view or restoring `// ponytail:` stubs, read `docs/agents/avalonia-porting.md`"; "When moving a file into `CCP.Core/`, read `docs/agents/core-moves.md`").
  - Keep root `CLAUDE.md` under ~100 lines: architecture map, build/guard commands, and branch-keyed context pointers.

---

### 7. [P3 — No-Ops & Steering Hygiene] Prune Ineffective Negated Prose Rules and Deduplicate `rescout-rules.md` / `lane-setup.md`

- **Observed no-ops & anti-patterns (2026-11-29):**
  - **`rescout-rules.md:25` ("Line-range discipline"):** Functioned as a near-no-op in Wave 2 (3/3 Wave 2 workers still produced past-EOF, blank-line, mid-method, nonexistent-shorthand, or overlapping citations; `Worker shell-lab` produced 4 mechanical citation defects). Compounded by **negation steering** (*"Never carry over...", "no already-ported line is swept...", "no claimed member falls past `:B`"*) and uncheckable completion criteria (the worker had no mechanical command to tell done from not-done on 40+ citations).
  - **Duplicated PR-check instruction across `lane-setup.md:9` and `rescout-rules.md:12`:** Updating only `rescout-rules.md:12` after Wave 1 left `lane-setup.md:9` teaching the superseded title-only `gh pr view` command (classic sediment / broken single source of truth).
- **Concrete change:**
  - Once Candidate #1 (`avalonia_docs.py --check-citations`) exists, **delete** the prose enforcement sentences in `rescout-rules.md:25` and replace them with one positive, checkable completion criterion: *"Run `python3 .github/scripts/avalonia_docs.py --check-citations --diff-base origin/sync/73-linux` and confirm exit 0 before committing."*
  - Remove the duplicate `gh pr view` command from `lane-setup.md:9` so `rescout-rules.md:11-14` is the single source of truth for PR verification.
  - Keep `rescout-rules.md:12` (`gh pr view --json ...,body,files`) intact — empirical Wave 2 data (2/3 -> 0/3 PR misattributions) proved it is a high-leverage positive step, not a no-op.
