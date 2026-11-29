# End-of-Lane Retrospective: agy2-emi-beats (Row 2: s12-emi-nudges)

- Date: 2026-11-29
- Base commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Pass 1 commit (failed verification): `2263a0a232` (7 files changed, +267/-17, 284 changed lines)
- Final commit (passed verification): `d345ce1ab8` (`d345ce1ab8b516bd3da5c9379bf83301f541c02d`, 7 files changed, +269/-19, 288 changed lines)
- Target session: Row 2 Worker (`s12-emi-nudges`, conversation `9f3a9137f7c7eb81f95d676ec7fadf2c`), cross-referenced with Row 2 Verifier (`6952555aa601ab589f2346e91bbddb58`) and Row 1 Worker (`f6febc7ac06afafe68c24bd806ec9f1e`)

## Summary of Session Failure Modes

Row 2 took ~82 minutes end-to-end (16:28Z to 17:50Z) and required two verification passes. Three root causes drove the wasted time and Pass 1 rejection:

1. **Lock fd inheritance deadlock (`VBCSCompiler` holding `/tmp/dotnet.lock`).** Workers launched at 16:28Z used `flock /tmp/dotnet.lock dotnet test ...` without `-p:UseSharedCompilation=false` (the flag was added to `worker-rules.md` only at 17:17Z). Roslyn's persistent `VBCSCompiler` daemon inherited the open lock file descriptor and kept holding `/tmp/dotnet.lock` after `dotnet` exited, blocking parallel workers (Row 1 `task-83.log` at 16:34Z and `task-109.log` at 16:54Z are 0-byte stalled runs; Row 2 `task-83.log` at 16:43Z truncated mid-build and `task-98.log` at 17:01Z stalled before emitting test results) until Row 1 ran `dotnet build-server shutdown` in `task-122.log` at 17:05Z.
2. **Blocking Pass 1 defect: mixed atomic and plain `_summonGen` reads (`EmiDeskService.cs:235,237`).** To satisfy "stop wins over queued start" across threads, Pass 1 (`2263a0a232`) upgraded `_summonGen` writes and reads in `Summon` (`:83,84,93,98`), `Dismiss` (`:135,140`), `BeginPresentation` (`:180`), and `PanicSilence` (`EmiDeskService.Speech.cs:172`) to `Interlocked.Increment` and `Volatile.Read`, but left two plain reads inside `MaybeAskAboutMuting` (`EmiDeskService.cs:235,237`) untouched. Because C# compiles mixed atomic and plain accesses on a `long` field with zero diagnostics and no repo guard checks for it, the worker missed lines 235 and 237 further down the 350-line file. Verifier pass 1 rejected `2263a0a232`, forcing an amend, re-test, and second verifier pass (17:36Z to 17:50Z).
3. **Minor Pass 1 defect: off-by-one parity citation (`EmiDeskWindow.Ring.cs:64` vs `:65`).** On `docs/avalonia-parity.html:235`, Pass 1 appended `EmiDeskWindow.Ring.cs:64` (the `catch` handler for `ringOpen`) instead of `:65` (`EmiDeskService.Instance.NoteRingOpened()`). The exact same 17,020-character single-line HTML table row already contained `EmiDeskWindow.Ring.cs:65` earlier in the cell, and `task-56.log` had grepped line 65 directly; editing the tail of a 17 KB one-line HTML row with no mechanical citation check let the off-by-one slip through.

---

## Ranked Environment and Guardrail Improvements

Findings are ranked by severity (Critical, High, Medium, Low) and tagged with their `retro` skill category.

### 1. [Critical] Automated checks / Tooling: Replace raw `flock` prose with a locked `dotnet` wrapper that closes the lock fd and disables compiler servers

- **Category:** Automated checks (environment guardrail)
- **Evidence:** Row 1 `task-83.log` (0 bytes), `task-109.log` (0 bytes), `task-122.log` (`dotnet build-server shutdown`), Row 2 `task-83.log` (stopped after `CCP.Core.dll`), Row 2 `task-98.log` (892 lines, stalled before test summary). `setup.md` and `worker-rules.md` were patched at 17:17Z, ~49 minutes into the lane.
- **Root cause:** Relying on workers to type `-p:UseSharedCompilation=false` on every `dotnet` invocation turns a mechanical invariant into a fragile prose rule. Plain `flock /tmp/dotnet.lock <cmd>` also passes the open lock fd to every descendant daemon (`VBCSCompiler`, MSBuild node reuse).
- **Recommended fix:**
  - Install a single lane wrapper script (for example `/home/antigravity/bin/dotnet-locked`, placed on `PATH` during lane setup) that:
    1. Uses `flock -o /tmp/dotnet.lock` (`--close` prevents child daemons from inheriting the lock fd).
    2. Exports `UseSharedCompilation=false`, `MSBUILDDISABLENODEREUSE=1`, and `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` (MSBuild reads `UseSharedCompilation` from the environment, so no agent can forget the `-p:` flag).
    3. Adds a bounded wait timeout (for example `flock -o -w 180 /tmp/dotnet.lock`) so lock contention fails fast with a clear message instead of hanging silently with a 0-byte log.
  - Point `worker-rules.md` at `dotnet-locked` as the single source of truth instead of repeating the raw `flock` and `-p:` syntax.

### 2. [High] Automated checks: Add a deterministic source-scan guard for mixed `Interlocked`/`Volatile` and plain field access

- **Category:** Automated checks
- **Evidence:** Pass 1 commit `2263a0a232` had `Interlocked.Increment(ref _summonGen)` and `Volatile.Read(ref _summonGen)` at 8 sites across `EmiDeskService.cs` and `EmiDeskService.Speech.cs`, alongside 2 bare `_summonGen` reads at `EmiDeskService.cs:235,237`. Existing repo checks (`CCP.Avalonia.csproj` only elevates `CA1416` to error; `.github/scripts/core-guards.sh` only scans `CCP.Core/` forbidden APIs and WPF XAML `clr-namespace`; no `.editorconfig`, `Directory.Build.props`, or `.githooks/` exists) could not catch it.
- **Root cause:** Per the `retro` skill, mixing `Interlocked`/`Volatile` with bare access on the same field is a **mechanical** violation, not a judgement call. Relying on worker memory or human-style code review to audit every site across partial files is brittle.
- **Recommended fix:**
  - Add a deterministic check in `.github/scripts/core-guards.sh` (or an xUnit source-scan test alongside `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` and wired into CI `core-guards`) that:
    1. Finds every field identifier passed as `ref <field>` to `Interlocked.*` or `Volatile.*` under `CCP.Core/` and `CCP.Avalonia/`.
    2. Scans all partial files declaring the same enclosing type and fails if any non-declaration, non-comment reference to `<field>` appears outside `Interlocked.` or `Volatile.`.
  - Run this guard automatically before commit in the lane pre-commit check so workers catch missed sites before handing off to verification.

### 3. [High] Tool economy: Suppress 750 to 881 baseline build warnings during `dotnet test` and reuse `--no-build` on unchanged runs

- **Category:** Tool economy
- **Evidence:** Every full `dotnet test` run in Row 2 emitted 881 compiler and analyzer warnings (`task-98.log`, `task-115.log`, `task-133.log`, `task-150.log`, `task-159.log`, `task-175.log`: 317 to 319 KB each, ~1.9 MB total across 6 runs). Verifier runs (`task-38.log`, `task-91.log`) emitted 801 warnings (332 KB each, ~665 KB total). Top noise sources in `task-133.log`: `xUnit1051` (267), `CS0618` (194), `AVLN5001` (82), `xUnit2031` (81), `AVLN3001` (49), `xUnit1031` (41), `CS8604` (31), `CS0105` (25), `CS0108` (17), `CS8602` (11). Furthermore, Row 2 rebuilt from scratch on three back-to-back green runs (`task-133.log`, `task-150.log`, `task-159.log`), whereas Row 1 used `--no-build` (`task-142.log` and `task-165.log` were 623 and 626 bytes).
- **Root cause:** Neither `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` nor the lane command template controls MSBuild console verbosity or separates build from filtered test runs. In `task-115.log`, 2 real test failures sat below 881 warning lines.
- **Recommended fix:**
  - In `dotnet-locked`, default build steps to `-clp:ErrorsOnly;Summary --nologo` (plus a fast grep of full build output restricted to files in `git diff --name-only` so new warnings in touched files stay visible while the 881 baseline warnings stay quiet), and provide a `--no-build` subcommand for consecutive filtered test runs.
  - Long-term in the repo: add a root `.editorconfig` (or `<NoWarn>` scoping in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj`) to silence or address the 389 xUnit analyzer noise warnings (`xUnit1051`, `xUnit2031`, `xUnit1031`) so `dotnet test` output is clean by default.

### 4. [High] Automated checks: Add a pre-commit lane validator for parity `file:line` citations, diff cap, punctuation rules, and `.agents/` hygiene

- **Category:** Automated checks
- **Evidence:** Pass 1 cited `EmiDeskWindow.Ring.cs:64` (a `catch` line) instead of `:65` (`NoteRingOpened()`) in `docs/avalonia-parity.html:235`. Inspecting `.github/workflows/build.yml:612-627` and `.github/scripts/avalonia_docs.py` shows CI checks only single-line `<tr>` syntax (`bad_lines`) and main-sync row counts (`meta`), not whether cited `path:line` targets exist or point at real code. The repo also has no `.githooks/` or pre-commit check enforcing the lane's 300-line diff cap, plain-punctuation rule, or `.agents/` exclusion.
- **Root cause:** Line-number accuracy, diff-size limits, banned Unicode punctuation (U+2013, U+2014), and untracked `.agents/` checks are all deterministic mechanical checks currently enforced only by worker attention and verifier passes.
- **Recommended fix:**
  - Add a lane script (for example `/home/antigravity/bin/lane-check`) run by workers before commit and by verifiers as step 1:
    1. Extract every `<path>:<line>` token added in the diff (`docs/avalonia-parity.html` and code comments), verify `<path>` exists on `HEAD` (or `origin/main` when prefixed with `WPF`), verify `<line>` is in range, and print `<path>:<line>` alongside the actual source line (flagging blank, brace-only, or `catch` lines for immediate confirmation).
    2. Compute changed lines (`insertions + deletions`) from `git diff --numstat origin/sync/73-linux..HEAD` and fail over 300 lines.
    3. Scan added lines in docs, comments, and commit messages for em dashes (U+2014), en dashes (U+2013), and exclamation marks in prose.
    4. Fail if any path under `.agents/` is staged or tracked, and run `python3 .github/scripts/avalonia_docs.py` plus its `bad_lines` check on `docs/avalonia-parity.html`.

### 5. [Medium] Tool economy: Use word-diff commands for 17 KB single-line `docs/avalonia-parity.html` rows

- **Category:** Tool economy
- **Evidence:** Line 235 (`win-emi-desk`) of `docs/avalonia-parity.html` is 17,020 characters long because `.github/scripts/avalonia_docs.py:bad_lines()` requires every `<tr>...</tr>` on one line. Every standard `git diff` of that row dumps ~34 KB (the entire old and new 17 KB line) into context and obscures a 1-character typo like `:64` vs `:65`.
- **Root cause:** Standard line-based diff tools perform poorly on multi-kilobyte single-line HTML table cells.
- **Recommended fix:**
  - Include `git diff --word-diff=plain -U0 -- docs/avalonia-parity.html` in `worker-rules.md` and verifier prompts so both agents inspect only the exact inserted phrase (tens of bytes instead of 34 KB).
  - Long-term in the repo: update `.github/scripts/avalonia_docs.py` to parse multi-line `<tr>` blocks or move parity notes into per-row files/JSON so diffs stay line-granular.

### 6. [Medium] Coding standards: Separate review-time judgement rules into a concise verifier checklist / `CODING_STANDARDS.md`

- **Category:** Coding standards
- **Evidence:** The repository has no `CODING_STANDARDS.md`. All rules live in `worker-rules.md` (read by the implementation agent under maximum context pressure) and `CLAUDE.md`. Verifier pass 1 successfully caught `_summonGen` and `:64` vs `:65`, while Row 1 Verifier noted a judgement gap: new singleton fields (`_lastDismissUtc`, `_bedtimeSkips`, `MomentFired`) were not added to `TestIsolation.cs` / `EmiTestScope.cs`. Similarly, Row 2 manually saved/restored `EmiNudgeWorld.QuietProbe` and called `ResetNudgesForTest()` inside `EmiDeskNudgesTests.WithDesk()` rather than evaluating `EmiTestScope` coverage.
- **Root cause:** Mixing mechanical rules (diff cap, `flock`, punctuation) with judgement standards (cross-partial state ownership, `EmiTestScope` / `TestIsolation` snapshot coverage) in the implementation prompt increases worker load without giving the review agent a dedicated judgement rubric.
- **Recommended fix:**
  - Keep mechanical rules in `dotnet-locked` and `lane-check` (Findings 1, 2, 4).
  - Create a short review-only checklist (or `CODING_STANDARDS.md` for the repo) covering genuine judgement calls:
    1. When introducing or modifying static probes or singleton fields on `EmiDeskService` (or other singletons), verify whether `EmiTestScope` / `TestIsolation` should snapshot and restore them so other test classes stay isolated.
    2. When changing concurrency semantics of a field on a `partial` class, review every partial file and async resumption boundary (`await` before/after) for stale-generation races.
    3. Verify safety/teardown parity across all stop entry points (`Dismiss`, `PanicSilence`, `win.Closed`, `UnwireAppEvents`).

### 7. [Medium] Navigation: Add a compact `EmiDesk` partial-class and seam map to eliminate repeated multi-branch greps

- **Category:** Navigation
- **Evidence:** Row 2 Worker spent its first 5 tasks (`task-18.log` through `task-70.log`, 16:29Z to 16:31Z, ~26 KB of search output) tracing nudge symbols across `origin/main` WPF files, `Assets/emi/desk-lines.json`, `CCP.Core/Services/EmiDesk/EmiNudges.cs`, `EmiState.cs`, `Tests/CCP.Core.Tests/EmiNudgeWorldQuietProbeTests.cs`, and `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Ring.cs`. `EmiDeskService` spans 4 partial files (`EmiDeskService.cs`, `EmiDeskService.Speech.cs`, `EmiDeskService.AppMoments.cs`, `EmiDeskService.Nudges.cs`), and its WPF counterpart sits on `origin/main` rather than the checked-out `sync/73-linux` paths.
- **Root cause:** No short navigation pointer maps `EmiDesk` Avalonia partials to their `CCP.Core` seams and `origin/main` WPF reference files.
- **Recommended fix:**
  - Add a compact 10-line navigation table in `lane-wiki/setup.md` (or a disclosed repo doc `docs/emi-desk-map.md` referenced by a single context pointer from `CLAUDE.md`) listing:
    - Each `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.*.cs` partial and its owned state (`_summonGen`, `_window`, `LineEngine`, timers).
    - Core seams (`EmiNudgeWorld.QuietProbe`, `EmiLineEngine.AskSituationProbe`, `EmiLineEngine.EffectFeasibleProbe`, `EmiState`, `EmiTestScope`).
    - Corresponding `origin/main` WPF paths (`ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs`, `Windows/EmiDesk/EmiDeskWindow.Ring.cs`).

### 8. [Medium] Information access: Surface swallowed `Log.Debug`/`Log.Warning` output in headless tests and disclose EmiDesk test-harness invariants

- **Category:** Information access
- **Evidence:** After implementing nudges, Row 2 Worker hit an unexpected 2/8 test failure in `task-115.log` (17:13Z): `SummonArmsPollQuietGateAndPetRingFallbackLines` got `Actual: null` instead of `"ring test line"`, and `RingOpenOffersPinNudgeOncePerSummonAndCountsOpen` returned `False`. Diagnosis took ~6 minutes (`task-115.log` to `task-133.log`) because two non-obvious runtime constraints were invisible:
  1. `EmiLineEngine` enforces an internal real-clock 45-second floor independent of `desk.UtcNow`, requiring `desk.LineEngine = EmiLineEngine.FromJson(NudgeLines)` between summons (`EmiDeskNudgesTests.cs:62`).
  2. `EmiDeskWindow` stays `Transiting` until headless render ticks are pumped via `AvaloniaHeadlessPlatform.ForceRenderTimerTick()` and `CancelChain()` (`SettleQuiet`, `EmiDeskNudgesTests.cs:43-48`).
  Meanwhile, `EmiDeskService.Nudges.cs` wraps every helper in `try/catch { Log.Debug(...); }` (matching WPF resilience), which produces zero output in `dotnet test` logs when a probe or draw fails.
- **Root cause:** Headless tests lack an opt-in Serilog sink to stdout/test output, and Avalonia EmiDesk test-harness invariants are rediscovered by trial and error.
- **Recommended fix:**
  - Support an env var (for example `CCP_TEST_LOG=debug`) in `Tests/Shared/TestEnvironment.cs` that routes Serilog `Log.Logger` to console output during test debugging so swallowed exceptions and `[EmiDesk]` trace lines are immediately visible on failure.
  - Add a short disclosed reference (`docs/avalonia-test-harness.md`, pointed to when writing headless `EmiDesk` tests) documenting the 3 harness gotchas: `EmiTestScope`, `EmiLineEngine`'s real-clock 45 s floor, and `ForceRenderTimerTick()` + `CancelChain()` to settle `Transiting`.

### 9. [Low] Global `CLAUDE.md` and No-ops: Trim stale always-loaded context and prune no-op lines from steering docs

- **Category:** Global `AGENTS.md` / `CLAUDE.md` and No-ops
- **Evidence:**
  - Root `CLAUDE.md` (300 lines, 18.5 KB) and `ConditioningControlPanel/CLAUDE.md` (255 lines, 17.0 KB) total 554 lines (~35.5 KB) of always-loaded context. Root `CLAUDE.md:13-20` and `:68,:84` contain **stale cache** drift: they describe `CCP.Core`, `CCP.Avalonia`, `CCP.VR`, and `CCP.LinuxSmoke` as `net8.0` requiring `DOTNET_ROLL_FORWARD=Major`, whereas all four `.csproj` files now target `net10.0`. Lines 121 to 250 carry a 130-line XAML-porting tutorial and historical bucket LOC statistics that only matter on UI-porting branches.
  - In `lane-wiki/worker-rules.md`:
    - Rule 3 ("Open PR overlap checks ... were verified clear on 2026-11-29 (see `~/lane-wiki/pr-checks.md`)") is a **no-op** for workers because it requires zero worker action; it belongs only in `index.md` / coordinator state.
    - Rules 6 and 9 rely on prohibitions ("Never run the unfiltered ... suite", "no em dashes, no en dashes, no exclamation marks") instead of positive tool defaults (`dotnet-locked`, `lane-check`).
- **Root cause:** Steering files accumulated branch-specific prose and stale caches instead of using progressive disclosure behind context pointers (`writing-for-agents` ladder).
- **Recommended fix:**
  - Update root `CLAUDE.md` to reflect `net10.0` (removing the stale `net8.0` / `DOTNET_ROLL_FORWARD` cache) and disclose the 130-line XAML porting guide and bucket table behind a one-line context pointer (`docs/avalonia-porting.md`, triggered when porting `.xaml` views to `.axaml`).
  - In `lane-wiki/worker-rules.md`, delete Rule 3 (keep `pr-checks.md` linked from `index.md`), replace raw `flock` + `-p:UseSharedCompilation=false` instructions with `dotnet-locked`, and phrase Rule 9 positively ("use plain ASCII punctuation, verified by `lane-check`").

---

## Priority Action Order for Next Lane

1. Add `/home/antigravity/bin/dotnet-locked` (`flock -o -w 180` + `UseSharedCompilation=false` + `MSBUILDDISABLENODEREUSE=1` + quiet build logging + `--no-build` pass-through).
2. Add `/home/antigravity/bin/lane-check` (mixed `Interlocked`/`Volatile` field-access scan, parity `file:line` target verifier, 300-line diff cap, plain-punctuation check, `.agents/` guard, `avalonia_docs.py`).
3. Update `worker-rules.md` to use `dotnet-locked`, `lane-check`, and `git diff --word-diff=plain -U0 -- docs/avalonia-parity.html`, and split judgement checks into a short verifier checklist.
4. Upstream the mixed-atomic field guard, `.editorconfig` warning baseline, `CCP_TEST_LOG` debug sink, and `CLAUDE.md` `net10.0` + progressive-disclosure cleanup into the repo in a small tooling PR.
