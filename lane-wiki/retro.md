# Retrospective — `agy3-scout2` (Worst Worker Session: `feat-bubble-count`)

- **Date**: 2026-11-29
- **Primary session audited**: Scout Worker `feat-bubble-count` (Batch 1, `PASS_WITH_FIXES`, weakest of 16 workers; conversation `7d41696a629acc1893f10c5c9f9f0712`), corroborated against Batch 1–4 verifier reports (`batch-1.md`–`batch-4.md`) on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`agy/base`) vs `origin/main@3e548931`.
- **Secondary operational incident**: Scout Worker `shell-login` attempt #1 (`951907815df648a07e723a475dbdc51e`) hit `sandbox is terminating` / `sandbox is stopped` while 5 subagents were concurrently active.

## What Went Wrong on `feat-bubble-count`
1. **Four >300-line compressions**: Estimated 332–538 LOC WPF files (`InteractionQueueService.cs` 500L, `RowComboFit.cs` 371L, `EffectPreview.cs` 538L, `BubbleCountPreviewScene.cs` 332L) at 270–290 lines *including tests* to dodge splitting — disproved by open PR `#5801` in the same diff cache (where ported preview scenes ran 262–460 impl lines + ~108 test lines each). Verifier had to split all 4 into 8 standalone parts. (Same defect later recurred on Batch 2 `game-dtrh` and Batch 3 `shell-sparkle-wallet` before disappearing in Batch 4.)
2. **Unverified WPF internals claim**: Asserted WPF `BubbleCountPreviewScene.cs` drew bubbles directly in Skia without `CompositorEngine`/`BubbleLayer`, contradicting `BubbleCountPreviewScene.cs:66-68` (`_layer = new BubbleLayer(_engine); _fx = new ChaosFxLayer(_engine);`) and open PR `#5800`'s own diff.
3. **Shared-class side effect missed**: Proposed calling `BrowserUnsafeVideoCache.RegisterStableKey` in `PackMediaPool.Decrypt` (`PackMediaPool.cs:90-103`) without checking that `PackMediaPool` also serves `ContentPackStore.ImageType`, which would evict video keys from `BrowserUnsafeVideoCache._stableKeys`'s 512-entry ring (`BrowserUnsafeVideoCache.cs:37`).
4. **Two EOF off-by-1 citations**: Cited `InteractionQueueService.cs:12-501` (file has 500 lines) and `EffectPreview.cs:36-539` (file has 538 lines).
5. **Cross-row duplication**: Emitted full `RowComboFit` / `RowComboBoxStyle` / `PinkSlider` `RowHue.SliderFill` candidates already canonically owned by `theme-main-window` (same overlap repeated on `views-settings-performance`).

---

## Improvement Candidates (Ordered by Severity)

### 1. [Automated Check — Highest] Deterministic Scout-Report Linter Script
- **Defect caught**: Mechanical errors dominated Batches 1–3 — EOF off-by-1s (`feat-bubble-count`, `game-dtrh`, `rt-linux-host`, `shell-login`), nonexistent symbols (`DisplayChangeCoordinator.RenderQuiesced`, `OptionRow`), raw `.diff` line numbers cited as target-file lines (3 of 4 Batch 2 workers), missing path prefixes (`CaucusHostService.cs`), and >300-line compressions where cited WPF ranges exceeded 230 code lines.
- **Repo baseline (`ab1886865d`)**: `.github/scripts/` already has Python check scripts (`avalonia_docs.py`, `test_avalonia_coverage.py`, `port-dashboard.py`), plus `core-guards.sh`, but scout lanes had zero mechanical pre-verification script.
- **Concrete change**: Add a ~80-line Python script (`scratch/lint_scout_report.py`) run by every worker as a completion gate before returning:
  1. Parse every `` `path:start-end` `` citation in the report; verify file exists on `origin/main` (WPF) or `agy/base` (Avalonia) and `end <= wc -l(file)`.
  2. Flag any FREE candidate whose cited WPF source span exceeds `220` non-blank lines while estimating `<= 300` changed lines incl. tests (forces explicit justification or split).
  3. Flag any citation in `Gaps — TAKEN` whose line numbers fall outside the `@@ +c,d @@` hunk ranges of the referenced cached `<PR>.diff` (catches raw `.diff` line-number copying deterministically).
  4. Verify every `Files to change` path either exists on `agy/base` or is tagged `(new)` / `(from #NNNN)`.
- **Impact**: Eliminates ~75% of all Batch 1–4 verifier fixes mechanically before the verifier even starts, freeing the verifier to focus solely on judgement calls (Ponytail safety/reuse guards and cross-row ownership).

### 2. [Information Access — High] Pre-Extract PR Hunk Summaries (`file: +start..end`) Alongside Raw Diffs
- **Defect caught**: In Batch 2, 3 of 4 workers read raw `<PR>.diff` files with line-numbered viewers (`view_file`) and copied the `.diff` file's line numbers into TAKEN citations instead of computing target-file offsets from `@@` headers. On `feat-bubble-count`, `#5800` explicitly named `BubbleCountPreviewScene.cs:67` as using `BubbleLayer`, yet the worker missed it when skimming a raw diff.
- **Concrete change**: Extend `fetch_pr_diff.py` to emit a companion `<PR>.summary.txt` listing each modified file, its exact post-patch target line ranges parsed from `@@ -a,b +c,d @@`, and added/removed symbol signatures (`class`, `void`, `public`, `private`, `static`).
- **Impact**: Cuts token spend on large diffs (e.g., `#5715`, `#5890`, `#5662`) and prevents raw `.diff` line-number misattribution by construction.

### 3. [Information Access / Navigation — High] Shared Cross-Row Ownership Map in `lane-wiki` Before Batch Dispatch
- **Defect caught**: `feat-bubble-count`, `theme-main-window`, `views-settings-performance`, and `shell-companion-room` all independently scoped Readable Rows shared primitives (`RowComboFit`, `RowComboBoxStyle`, `PinkSlider`, `SettingsCardTitle`, `OptionRow`); `win-bubble-count` duplicated `BrowserVideoSurface.Map` `ccp.packs` already scoped by `shell-webview2-hosts`; `views-tab-graded-intake` overlapped `shell-webview2-hosts` on `IntakeHostWindow.ConfigureNative`.
- **Concrete change**: During coordinator setup (when extracting the 16 rows from `docs/avalonia-parity.html`), run a 1-command shared-file intersection check across the lane's row extracts and publish a 10-line "Canonical Shared-File Owners" table in `~/lane-wiki/setup-and-architecture.md` before dispatching Batch 1 (e.g., `Theme/Styles.xaml` & `Controls/Rows/RowComboFit.cs` -> `theme-main-window`; `BrowserVideoSurface.cs` -> `shell-webview2-hosts`).
- **Impact**: Prevents workers from spending exploration budget scoping and splitting duplicate shared-primitive candidates that later get dropped during verification.

### 4. [Coding Standards / Reviewer Rule — Medium] Explicit Large-File Split Heuristic & Shared-Class Caller Check in `WORKER_PROTOCOL.md` / `VERIFIER_PROTOCOL.md`
- **Defect caught**: `feat-bubble-count` (4 splits), `game-dtrh` (1 split), and `shell-sparkle-wallet` (1 split + swapped line ranges on 1,019-line `CounterSheetView.cs`) all under-estimated large WPF files; `feat-bubble-count` missed `PackMediaPool`'s image-pool callers; `views-settings-performance` missed 6 `PanelQuiet` call sites.
- **Concrete change**: Add two concrete completion criteria to `WORKER_PROTOCOL.md` (and verify in `VERIFIER_PROTOCOL.md`):
  - **Split rule**: Cite `wc -l` / non-blank code lines for every WPF file > 200 lines; if `wpf_code_lines + test_lines > 300`, split before drafting the candidate, and verify each part's line range against actual method boundaries (`rg -n '^\s*(public|private|internal)'`).
  - **Caller check**: For every modified existing method or shared class (`PackMediaPool`, `FlashClipPlayer`, `MotionFx`), `git grep` all call sites on BOTH `origin/main` and `agy/base` before scoping.

### 5. [Tool Economy / Runtime Stability — Medium] Subagent Concurrency Cap & Immediate Idle-Subagent Reaping
- **Defect caught**: Running 4 workers + 1 verifier concurrently (with 5 earlier finished workers left idle) triggered `generic::failed_precondition: sandbox is terminating` on `shell-login` attempt #1, wasting a full subagent invocation on a 2-CPU / 8 GB RAM host.
- **Concrete change**: Hard-cap active subagents at `3` on 2-CPU / 8 GB hosts and `manage_subagents(kill)` every subagent immediately upon receiving its completion message. (Applied mid-lane from Batch 2 onward; zero worker failures across the remaining 13 dispatches.)

### 6. [No-Op / Steering Hygiene — Low] Adapt Worker Brief Skill Pointers for Read-Only Scout Lanes
- **Observation**: The lane brief required pasting coding-oriented skill lines (`before coding a row: ponytail`, `write the failing test first: tdd`, `when a test fails: diagnosing-bugs`) into every read-only scout worker brief, followed by an override ("this is a read-only scout lane — write no code or tests"). Workers complied cleanly, and Batch 4 hit 0 citation/split defects, so this caused no harm — only minor context load (~40 tokens/brief). Keep the explicit override paired positively ("apply ponytail to scoping/reuse and tdd to test-line estimates") as done in `WORKER_PROTOCOL.md`.

## Observed Wiki-Loop Trajectory (`agy3-scout2`)
Updating `~/lane-wiki/recurring-patterns.md` after each verifier batch measurably improved subsequent batches:
- **Batch 1**: 1 `PASS`, 3 `PASS_WITH_FIXES` (4 >300L compressions, 2 EOF off-by-1s, 1 misread WPF, 1 nonexistent symbol)
- **Batch 2**: 0 `PASS`, 4 `PASS_WITH_FIXES` (3/4 raw `.diff`-line mistakes, 1 >300L compression, 3 EOF off-by-1s)
- **Batch 3** (after `.diff` + split wiki update): 1 `PASS` (`shell-possession`), 3 `PASS_WITH_FIXES` (**0** raw `.diff`-line mistakes, 1 >300L compression, 1 EOF off-by-1)
- **Batch 4** (after Batch 3 wiki update): 1 `PASS` (`views-tab-graded-intake`), 3 `PASS_WITH_FIXES` (**0** raw `.diff`-line mistakes, **0** EOF off-by-1s, **0** >300L compressions, **0** false-positive FREE candidates, **0** missed TAKEN PRs)
