# Lane Retrospective: `agy-rescout-2`

- Date: 2026-11-29
- Base commit inspected: `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- Primary session audited: `shell-lab-tab` (worker `89c1e34fef45c8955d37ccef4197ec27`, worktree `/home/antigravity/worktrees/rescout-shell-lab-tab`, initial commit `8bfd6e588f` -> pushed commit `1843069929e13e810149991984bef9621c2b94b7`; see [row-shell-lab-tab.md](row-shell-lab-tab.md))
- Cross-lane synthesis: all 6 rows of `agy-rescout-2` ([lane-setup.md](lane-setup.md), [row-shell-audio-playback-devices.md](row-shell-audio-playback-devices.md), [row-shell-webcam.md](row-shell-webcam.md), [row-views-tab-discord.md](row-views-tab-discord.md), [row-views-tab-settings.md](row-views-tab-settings.md), [row-chaos-effect-banner.md](row-chaos-effect-banner.md))

## Outcome Summary (2026-11-29)

On 2026-11-29, 4 of the 6 rescout workers (67%) required an independent-verifier rework cycle before push:

| Row | Worker ID | Initial -> Pushed SHA | Rework cause (2026-11-29) | Violation class |
|---|---|---|---|---|
| `shell-lab-tab` (worst) | `89c1e34fef45c8955d37ccef4197ec27` | `8bfd6e588f` -> `1843069929` | 3 citation defects: out-of-bounds `GazeDebugCursorService.cs:33-542` on 541-line file; mid-method truncated WPF ranges (`MainWindow.xaml.cs:1286-1459` -> `:1286-1510`, `WebcamTrackingService.cs:1308-1450` -> `:1308-1486`); uncited "Play card dimming" (`PlayTabView.axaml.cs:96`). | 1 mechanical (bounds), 2 semi-mechanical / judgement (truncated read ranges, uncited claim) |
| `views-tab-settings` | `8fe818bd1e6eec12a6c2b80edafcbbb6` | `6b2ed05acf` -> `7cafafc377` | False-positive open gap: claimed `DailyFree.RefreshAsync()` missing on Home repaint after searching only `SettingsTabView*.cs` and `DashboardFx.cs`, missing `MainShellWindow.FavoritesRail.cs:105-106`. | Judgement / navigation (local search instead of repo-wide `git grep`) |
| `shell-audio-playback-devices` | `fa51aee09ecab921857599c6188c36bb` | `cbf646bca` -> `94d70af018` | Miscounted `CoreAudio.IsOutputSuppressed` call sites (8 vs 9 across 7 files, missing `CCP.Core/Services/Possession/PossessionAudio.cs:263`); over-generalized `ApplyPreferredDevice` timing as "before gain" across heterogeneous callers (`DeeperLocalAudio`, `RaceTrackPlayer`, `VlcPlaylistAudio`). | Judgement / verification discipline (counted by eye; summarized without checking every caller) |
| `chaos-effect-banner` | `b811cd20fb3d511ed48a7d7a592c2540` | `2301433627` -> `c348481d14` | Attributed WPF method name `SpankSweepFromDarter` to open PR `#5989` by reading the PR prose instead of `gh pr diff 5989` (which adds `AmbientBubble.Spank` / `BubbleOverlay.StepSweeperSweeps`); plus 2 citation refinements (`ChaosRunHost.cs:435-436`, WPF `BubbleService.cs:1814-1829`). | Judgement / primary-source discipline (PR description trusted over PR diff) |
| `shell-webcam` | control | `a140beb08d` (first pass) | Passed first review; 1 non-blocking nit (`WebcamCalibrationFit` delegated by `WebcamCalibrationWindow.xaml.cs:49,265,373`). | None blocking |
| `views-tab-discord` | control | `65ab36e2b4` (first pass) | Passed first review cleanly. | None |

## Existing Repo Guardrails Audited (as of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, 2026-11-29)

Before proposing new checks, we inspected the repo's existing verification commands and CI workflows at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`:

- `.github/workflows/build.yml:600-627` (`core-guards` job) ran:
  1. `bash .github/scripts/core-guards.sh` (forbidden Win32/WPF APIs in `CCP.Core/` with exact `file:line` baseline ratchet + WPF XAML `clr-namespace` tripwire).
  2. `python3 .github/scripts/test_avalonia_coverage.py`.
  3. `bash .github/scripts/test-plan-coverage.sh` (presence gate verifying every `wired`/`stub`/`improved`/`verified` row ID in `docs/avalonia-parity.html` appears in `docs/avalonia-test-plan.html`).
  4. `python3 .github/scripts/avalonia_docs.py` (self-check) plus inline Python checking `avalonia_docs.bad_lines(t)` (one `<tr>` per line), `main-sync` `ledger-meta` row counts, and `python3 .github/scripts/port-dashboard.py`.
- `.git/hooks/` contained only stock `.sample` scripts (no local pre-commit hook installed as of 2026-11-29).
- No script in `.github/scripts/` validated `file:line` citations, line bounds, 5-cell schema, plain punctuation, or open-PR state inside `docs/avalonia-parity.html`.
- No `CODING_STANDARDS.md` or parity-rescout guide existed in the repo at `ab1886865d`; `CLAUDE.md` (299 lines) and `ConditioningControlPanel/CLAUDE.md` (255 lines) did not mention `docs/avalonia-parity.html`, `.github/scripts/avalonia_docs.py`, or `.github/scripts/test-plan-coverage.sh`.

## Ranked Improvement Candidates (Ordered by Severity)

### 1. [Automated checks - High] Add a deterministic parity-row linter for mechanical citation and format defects

- **Evidence (2026-11-29)**: On `shell-lab-tab` (`8bfd6e588f`), `Services/Tracking/GazeDebugCursorService.cs:33-542` exceeded the file's 541-line length (`ConditioningControlPanel/Services/Tracking/GazeDebugCursorService.cs` at `ab1886865d` had 541 lines, ending with `}` on line 541). All 78 `file:line` references in that 10,271-char row had to be verified manually by a second agent, because `.github/scripts/avalonia_docs.py` (at `ab1886865d`) only checked single-line `<tr>` framing.
- **Root cause**: Mechanical invariants (path existence, line bounds `1 <= start <= end <= wc -l`, 5 `<td>` cells, valid status enum, plain punctuation with zero em/en dashes `U+2014`/`U+2013`/`&mdash;`/`&ndash;`/`&#8212;`/`&#8211;`) were enforced by human/LLM prose rules in `lane-setup.md` instead of code.
- **Proposed environment change**: Add a stdlib-only check script (e.g. `.github/scripts/parity-row-lint.py`, wired into `build.yml`'s `core-guards` job on modified parity rows and runnable locally by workers before commit) that validates changed `<tr>` lines in `docs/avalonia-parity.html`:
  1. **Hard fail**: single-line `<tr>`, exactly 5 `<td>` cells, allowed status token, zero em/en dashes or HTML dash entities.
  2. **Hard fail**: every `path:line` and `path:start-end` citation resolves unambiguously to an existing repo file (under `CCP.Avalonia/`, `CCP.Core/`, `ConditioningControlPanel/`, `Tests/`, or repo root) with `1 <= start <= end <= line_count`.
  3. **Advisory warning**: large line ranges (> 40 lines) whose start line begins a method/type header and whose end line sits at non-zero brace nesting depth (catches mid-method read truncations like `MainWindow.xaml.cs:1286-1459` vs `:1286-1510` and `WebcamTrackingService.cs:1308-1450` vs `:1308-1486` before verifier hand-off).
  4. **Optional `--check-prs <open-prs.json>` flag**: checks every `#NNNN` inside `Open gaps:` against a cached open-PR snapshot (or `gh pr view`) and fails if any cited tracker PR is `CLOSED` or `MERGED`.
- **Expected payoff**: Eliminates bounds, path, schema, punctuation, and closed-PR rework loops deterministically in < 1 s, matching the repo's existing `core-guards.sh` ratchet pattern at `ab1886865d`.

### 2. [Coding standards - High] Codify a disclosed reviewer checklist for the 4 recurring judgement-call failures

- **Evidence (2026-11-29)**: Even after removing mechanical bounds errors, 3 of the 4 reworks were investigative judgement failures that no static linter can prove:
  - `views-tab-settings` (`6b2ed05acf`): declared `DailyFree.RefreshAsync()` missing without a repo-wide `git grep` (missed `MainShellWindow.FavoritesRail.cs:105-106`, triggered via `MainShellWindow.TabNavigation.cs:238-239`).
  - `chaos-effect-banner` (`2301433627`): copied symbol name `SpankSweepFromDarter` from PR `#5989`'s description instead of reading `gh pr diff 5989` (`AmbientBubble.Spank`, `BubbleOverlay.StepSweeperSweeps`).
  - `shell-audio-playback-devices` (`cbf646bca`): counted `CoreAudio.IsOutputSuppressed` call sites by eye (8 vs 9 across 7 files, missing `CCP.Core/Services/Possession/PossessionAudio.cs:263`) and over-generalized `ApplyPreferredDevice` ordering across `DeeperLocalAudio.cs:59,68-69` and `RaceTrackPlayer.cs:185,188`.
  - `shell-lab-tab` (`8bfd6e588f`): claimed "Play card dimming" in prose without citing `PlayTabView.axaml.cs:96` and cited mid-method stop lines (`:1459`, `:1450`) from partial file reads.
- **Root cause**: The repo had no `CODING_STANDARDS.md` or parity-rescout review rubric at `ab1886865d`. Workers faced high exploration context pressure and hit premature completion on verification bounds; verifiers had to invent audit checks ad hoc.
- **Proposed environment change**: Create a short disclosed doc (`docs/agents/parity-rescout.md`, consulted during review and when running a rescout, not inlined into `CLAUDE.md`) stating four checkable, positive-phrased completion criteria:
  1. **Repo-wide negative proof**: Verify every "missing" claim with `git grep -n <symbol> CCP.Avalonia/ CCP.Core/` before recording it as an open gap.
  2. **Diff-backed PR attribution**: Verify every symbol name or behavior attributed to an open PR against `gh pr diff <N>` (never from PR title or body text).
  3. **Command-backed counts and per-site wording**: Derive every numeric caller/file count from a shell command (`git grep ... | wc -l` and unique-file count), and inspect every cited call site when summarizing ordering or guards.
  4. **Anchored claims and full-block ranges**: Attach a `file:line` anchor to every named UI behavior in the row prose, and check the closing brace of any cited method range rather than copying the last line of a partial view.
- **Why disclosed**: Follows `writing-for-agents` (keeps review standards out of always-loaded implementation context, uses checkable exhaustive demand criteria, and uses positive framing rather than prohibitions).

### 3. [Tool economy - Medium-High] Cache open PR metadata once per lane and add a row-scoped parity reader/differ

- **Evidence (2026-11-29)**:
  - Subagent task logs on disk showed repeated independent `gh pr list` sweeps across workers: `8fe818bd` dumped `task-10.log` (24.6 KB) + `task-18.log` (9.6 KB), `3bda8979` dumped `task-12.log` (4.9 KB), and `fa51aee0` dumped `task-20.log` (2.2 KB) just to discover which open PRs overlapped their row.
  - At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `docs/avalonia-parity.html` was 3,647,011 bytes across 894 lines, with individual `<tr>` lines up to 153,306 chars (`win-launcher` L250) and our 6 target rows between 2,227 and 11,129 chars on a single line. Plain `git diff` printed entire multi-KB lines (truncating terminal views and obscuring 1-token edits like `:542` -> `:541`), and verifiers wrote bespoke Python scripts per session to parse cells and check files (e.g. `2f813166/task-34.log`, `2156a3cc/task-19.log`).
- **Proposed environment change**:
  1. **Lane-level PR index**: During lane setup, fetch open PRs once into a read-only JSON file (e.g. `/home/antigravity/lane-wiki/open-prs.json`, including `number,state,title,headRefName,baseRefName,files`) matching the `--prs` input `.github/scripts/port-dashboard.py` already supports at `ab1886865d`. Workers query that local JSON by file path or keyword and only call `gh pr diff <N>` on the 1-3 PRs relevant to their row.
  2. **Row CLI on `avalonia_docs.py`**: Add `--row <id>` (pretty-prints the 5 cells) and `--diff-row <id> <rev1> [rev2]` (word-diff or per-cell diff) to `.github/scripts/avalonia_docs.py`, eliminating ad-hoc Python one-liners and multi-KB truncated diffs during implementation and review.

### 4. [Navigation - Medium] Add a context pointer from `CLAUDE.md` to parity tooling and document the `MainShellWindow.*.cs` partial split

- **Evidence (2026-11-29)**:
  - In `views-tab-settings` (`8fe818bd`), WPF housed Home repaint logic inside `MainWindow.Presets.cs:1172` and `SettingsTabView`, whereas Avalonia routed `DailyFree.RefreshAsync()` through `CCP.Avalonia/Views/Windows/MainShellWindow.FavoritesRail.cs:105-106` (called from `MainShellWindow.TabNavigation.cs:238-239`). Searching only `SettingsTabView*.cs` missed the live implementation.
  - In `shell-lab-tab` (`89c1e34f`), one WPF row fanned out across 9 Avalonia files (`MainShellWindow.LabTab.cs`, `.QuickRecal.cs`, `.BlinkStop.cs`, `.SafetyPills.cs`, `.WebcamSplash.cs`, `DevicesSettingsSection.axaml.cs`, `PlayTabView.axaml.cs`, `Platform/GazeFocus.cs`, `Platform/WebcamTracker.cs`).
  - At `ab1886865d`, `CLAUDE.md` had zero pointers to `docs/avalonia-parity.html`, `.github/scripts/avalonia_docs.py`, `.github/scripts/test-plan-coverage.sh`, or the WPF-to-Avalonia shell partial layout.
- **Proposed environment change**: Add a single front-loaded context pointer to `CLAUDE.md` (1 line):
  - `Parity ledger rescouts or edits to docs/avalonia-parity.html: read docs/agents/parity-rescout.md before editing.`
  - Inside `docs/agents/parity-rescout.md`, include a compact navigation note mapping WPF `MainWindow/*.cs` and `Views/Tabs/*` to Avalonia's split across `CCP.Avalonia/Views/Windows/MainShellWindow.*.cs`, `CCP.Avalonia/Views/Tabs/*`, `CCP.Avalonia/Platform/*`, and `CCP.Core/`.

### 5. [Global `CLAUDE.md` & No-ops - Medium-Low] Prune stale `net8.0` sediment and disclose branch-specific porting recipes out of always-loaded `CLAUDE.md`

- **Evidence (2026-11-29)**: At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, root `CLAUDE.md` (299 lines, 18.5 KB) plus `ConditioningControlPanel/CLAUDE.md` (255 lines) loaded 554 lines into every agent session regardless of task branch:
  - **Stale sediment contradicting the repo**: `CLAUDE.md:13-19,36,68,84` stated that `CCP.Core`, `CCP.Avalonia`, `ConditioningControlPanel`, `CCP.VR`, `CCP.LinuxSmoke`, and `Tests/CCP.Core.Tests` target `net8.0` / `net8.0-windows` and require `DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed. At `ab1886865d`, `CCP.Core/CCP.Core.csproj:16` (`net10.0`), `CCP.Avalonia/CCP.Avalonia.csproj:17` (`net10.0`), `ConditioningControlPanel/ConditioningControlPanel.csproj:8` (`net10.0-windows10.0.19041.0`), and `.github/workflows/build.yml:34-36` (`# 10.0 is what everything targets`) all target `.NET 10`.
  - **Sprawl / un-disclosed branches**: ~160 lines of `CLAUDE.md` (`## Porting a WPF view to Avalonia` L121-232, `## What actually remains in the UI` L233-250 with 2026-09-28 counts, `## Moving a file into Core` L251-264, `## Stacked PRs` L272-286) only fire on view-porting or Core-move branches, yet spent context load on every docs-only rescout turn. Historical anecdotes (`CCP.LinuxSmoke` exit-0 postmortem at L104-109, stub-count commentary at L225-231) add prose weight without changing default agent behavior on non-smoke tasks.
- **Proposed environment change**:
  1. Remove the stale `net8.0` / `DOTNET_ROLL_FORWARD=Major` claims from `CLAUDE.md` (leave exact TFMs to the `.csproj` environment source of truth).
  2. Move `## Porting a WPF view to Avalonia` and `## Moving a file into Core` into `docs/agents/porting-views.md` and `docs/agents/moving-to-core.md`, keeping 1-line front-loaded context pointers in `CLAUDE.md` (matching the concise pointer pattern already used in `CLAUDE.md:287-300` for `docs/agents/issue-tracker.md`, `triage-labels.md`, and `domain.md`).

### 6. [Information access - Low-Medium] Expose file-indexed open PRs and persist subagent transcripts for post-lane audits

- **Evidence (2026-11-29)**:
  - Workers had live `gh` access to `CC-Labs-it/Conditioning-Control-Panel`, so `gh pr diff` was technically available (the `chaos-effect-banner` mistake was process discipline, not blocked access). However, discovering which open PRs touched a given row's files required multi-call `gh pr list` + per-PR `gh pr view --json files` loops (seen in `89c1e34f/task-13.log` and `8fe818bd/task-10.log`).
  - During this retrospective on 2026-11-29, `/home/antigravity/.gemini/jetski/brain/<conversation-id>/` contained only `.system_generated/tasks/task-*.log` stdout captures from backgrounded commands and no `transcript.jsonl` files, preventing exact per-worker tool-call and token accounting.
- **Proposed environment change**:
  1. Include `files` in the lane's shared `open-prs.json` snapshot (fetched once at lane start) so any worker can map its row's file paths to touching open PRs in one local `jq` command.
  2. For future lanes where deep tool-economy retros are desired, record each worker's brief + command count / rework count in its `row-*.md` wiki page as it finishes, since full subagent JSONL transcripts were not retained in this VM layout on 2026-11-29.

## Recommended Next Actions (Priority Order)

1. **Build `.github/scripts/parity-row-lint.py`** (or extend `avalonia_docs.py`) for mechanical `file:line` bounds, 5-cell schema, plain punctuation, and optional `--check-prs` validation; wire changed-row checks into `.github/workflows/build.yml` (`core-guards`) and run it before committing in future rescout lanes.
2. **Add `docs/agents/parity-rescout.md`** with the 4 judgement-call review criteria and the `MainShellWindow.*.cs` navigation map, plus a 1-line context pointer in `CLAUDE.md`.
3. **Cache `open-prs.json` (with `files`) once per lane** in future rescout lanes and add `--row` / `--diff-row` helpers to `avalonia_docs.py`.
4. **Prune stale `net8.0` claims and progressively disclose view-porting/Core-move guides** out of `CLAUDE.md` in a separate housekeeping PR.
