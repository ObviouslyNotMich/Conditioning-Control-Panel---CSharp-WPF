# Lane Retrospective: s22-winter-snow-ledges-a (2026-12-02)

## Scope and Primary Sources

On 2026-12-02, this retrospective reviewed the worst-performing session in the `agy15-s22-snow-ledges-a` lane: Worker 2 (`6e65a70633c8cfaaa28f0916d23f96f8`, Part 2 Avalonia Snow Ledges), alongside lane-wide environment friction recorded during Part 1 and Part 2.

Primary sources inspected on 2026-12-02:
- Worker 2 task logs: `/home/antigravity/.gemini/jetski/brain/6e65a70633c8cfaaa28f0916d23f96f8/.system_generated/tasks/task-*.log` (11 logs, 2,846,448 bytes, 7,322 lines, 6,330 compiler/analyzer warnings).
- Repo steering and guardrail files at `CC-Labs-it/Conditioning-Control-Panel@4886f5ae20`: `CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`, `docs/agents/domain.md`, `.github/scripts/core-guards.sh`, `.github/scripts/avalonia_docs.py`, `.github/workflows/build.yml`, and `Tests/CCP.Avalonia.Tests/*GuardTests.cs`.
- Lane wiki pages: [lane-setup.md](lane-setup.md), [env-gotchas.md](env-gotchas.md), [part1-snowledge.md](part1-snowledge.md), and [part2-avalonia-ledges.md](part2-avalonia-ledges.md).
- Part 2 git history on `/home/antigravity/worktrees/s22-winter-snow-ledges-a-part2`: base `2f3ab430e7`, failed first pass `90acdfd634`, and passing commit `e8c504bf58` (6 files changed, 261 insertions, 15 deletions).

## Session Timeline Summary (2026-12-02)

- ~13:06 to 13:44: Worker 2 ran 7 `dotnet test` cycles and 1 guard check (`task-51.log` through `task-153.log`), committing `90acdfd634`.
- ~13:44 to 13:54: Verifier 2 (`36c5db3027b52cc61174e97a355c92b2`) rejected `90acdfd634` with 2 blockers (`Visual.IsVisible` vs `IsEffectivelyVisible` in `SnowEdges.BoundsIn`, `WinterLayer.StepLedges`, and `SnowSilhouette.MarkWords`; `_walkSoon = false` clobber at the end of `WinterLayer.Discover`) and 1 should-fix (unbounded `_mem` cache in `WinterLayer.Discover`).
- ~13:55 to 14:01: Worker 2 added failing hidden-parent assertions (`task-178.log`, 2 failed / 6 passed), applied all 3 fixes, ran guards (`task-186.log`) and final tests (`task-187.log`, 8/8 passed), and amended to `e8c504bf58`.
- Total elapsed worker wall time: ~42 minutes active (~54 minutes end-to-end across the rework loop), despite VSTest taking only 14 to 15 seconds per run.

---

## Findings (Ordered by Severity)

### 1. [Critical] Automated checks: `avalonia_docs.py --check` silently no-ops while real HTML ledger validation lives inline in `build.yml`

- **Observed on 2026-12-02**: As of `CC-Labs-it/Conditioning-Control-Panel@4886f5ae20` (unchanged at `2f3ab430e7`, `90acdfd634`, and `e8c504bf58`), `.github/scripts/avalonia_docs.py:80-87` ignores all command-line arguments and runs a 3-line hardcoded self-test on an inline dummy table string (`avalonia_docs self-check OK`). The real validation of `docs/avalonia-*.html` (`bad_lines`, `meta` total count, and `port-dashboard.py`) only exists as an inline Python heredoc inside `.github/workflows/build.yml:614-627`.
- **Impact**: On 2026-12-02, lane preflight ([lane-setup.md](lane-setup.md)), Verifier 1 ([part1-snowledge.md](part1-snowledge.md)), Worker 2 (`task-152.log`, `task-186.log`), and Verifier 2 ([part2-avalonia-ledges.md](part2-avalonia-ledges.md)) all ran `python3 .github/scripts/avalonia_docs.py --check` and logged `PASS` without reading `docs/avalonia-parity.html` or `docs/avalonia-main-sync-20261202.html`. Running the `build.yml:614-626` check manually against `e8c504bf58` on 2026-12-02 confirmed `port docs OK`, so no malformed row shipped, but the local check could never fail.
- **Mechanical vs judgement**: Strictly **mechanical** (HTML row formatting and `ledger-meta` row counts).
- **Environment fix**:
  1. Add a real `--check` CLI mode to `.github/scripts/avalonia_docs.py` that runs the `docs/avalonia-*.html` `bad_lines` and `ledger-meta` checks plus `port-dashboard.py --out /tmp/...` and exits non-zero on error.
  2. Replace the inline heredoc in `.github/workflows/build.yml:613-627` with `python3 .github/scripts/avalonia_docs.py --check` so CI and local agents share one source of truth.

### 2. [High] Automated checks: No mechanical guard for Avalonia `Visual.IsVisible` reads on non-root controls

- **Observed on 2026-12-02**: Worker 2 ported 3 WPF `FrameworkElement.IsVisible` reads (`ConditioningControlPanel/Services/Season/SnowEdges.cs:207`, `WinterLayer.cs:556`, `SnowSilhouette.cs:175`) literally to Avalonia `Visual.IsVisible` in `90acdfd634`. Because `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:194` (at `4886f5ae20`) hides inactive tabs via `panel.IsVisible = false`, local `IsVisible` remains `true` on all descendants. As of `4886f5ae20`, `CCP.Avalonia/` already called `IsEffectivelyVisible` 156 times across 90 files (for example `ExclusivesTabView.axaml.cs:507`), and `Tests/CCP.Avalonia.Tests/` already used ratcheted source-scan guards (`IconGuardTests.cs`, `FontGuardTests.cs`, `ChaosVideoGuardTests.cs`), yet no guard checked `.IsVisible` reads and `CLAUDE.md:133-193` omitted this trap from its 7 listed WPF-to-Avalonia traps.
- **Impact**: Caused 1 of the 2 blockers that failed Verifier 2 on `90acdfd634`, adding an extra rework and re-verification loop (~15 minutes, 13:44 to 14:00) before passing on `e8c504bf58`.
- **Mechanical vs judgement**: **Mechanical** for non-assignment `.IsVisible` reads on non-`Window` controls outside top-down root walks; **judgement** only for deciding whether an allowlisted top-down prune (`if (node.IsVisible == false) continue;` in `SnowEdges.Walk` and `SnowSilhouette.MarkWords`) is safe because every ancestor was already pruned.
- **Environment fix**:
  1. Add a ratcheted test guard `Tests/CCP.Avalonia.Tests/VisibilityGuardTests.cs` (with an allowlist file following `IconGuardTests.cs` at `4886f5ae20`) that flags new non-assignment `.IsVisible` reads under `CCP.Avalonia/` unless the receiver is a `Window`/`TopLevel` or the line is explicitly allowlisted as a top-down tree-walk prune.
  2. Document `Visual.IsVisible` vs `IsEffectivelyVisible` as trap #8 in a disclosed Avalonia porting reference (see Finding 6).

### 3. [High] Tool economy: Nine full `dotnet test -c Release` runs emitted 2.85 MB (6,330 warnings) and drove a 42-minute wall time

- **Observed on 2026-12-02**: Across Worker 2's 11 background tasks (`task-51.log` through `task-187.log`), the 9 `dotnet test` invocations produced **2,846,448 bytes (2.71 MiB / 2.85 MB), 7,322 lines, and 6,330 warnings**, with **0 warnings** from `Snow*` or `WinterLayer*`.
  - Six full rebuilds (`task-51`, `task-73`, `task-90`, `task-108`, `task-153`, `task-187`) each rebuilt `CCP.Core`, `CCP.Avalonia`, `CCP.SingleInstance.Probe`, and `CCP.Avalonia.Tests`, emitting **750 to 801 warnings** (157 in `CCP.Avalonia.csproj` plus 593 in `CCP.Avalonia.Tests.csproj`, ~346 to 363 KB per log).
  - Three test-only edits (`task-61`, `task-83`, `task-178`) still emitted **593 warnings** (~248 to 256 KB per log) from unrelated test files. Top warning codes across the session: `xUnit1051` (2,403), `CS0618` (1,471), `xUnit2031` (729), `xUnit1031` (369).
  - Two runs (`task-61.log` with 29 `CS0103` errors for `SnowEdges`, `task-83.log` with 5 `CS0103` errors for `SnowSilhouette`) ran full `dotnet test` just to verify a missing type failed to compile, spending ~4 minutes and ~503 KB of logs before VSTest could launch.
  - VSTest execution itself took only **14 to 15 seconds** per passing run, while each cycle took **2 to 4.5 minutes** wall time because every invocation ran restore plus full `-c Release` compilation with `--disable-build-servers -p:UseSharedCompilation=false` (the workaround from [env-gotchas.md](env-gotchas.md) for `VBCSCompiler` inheriting fd 3 under `flock /tmp/dotnet.lock`).
- **Impact**: Token waste reading/tailing 350 KB logs and ~25 to 30 minutes of avoidable cold-compiler rebuild time on a 276-line diff.
- **Mechanical vs judgement**: **Mechanical** build-invocation and harness issue.
- **Environment fix**:
  1. For inner-loop TDD runs, pass `--no-restore -v minimal -clp:ErrorsOnly` (shrinking each log from ~345 KB to ~2 KB) and use `-c Debug` (plus `--no-dependencies` when editing tests only), reserving a full `-c Release` build with warnings enabled for the final pre-commit verification.
  2. Fix the `flock /tmp/dotnet.lock` lock-inheritance root cause in the lane harness rather than forcing `UseSharedCompilation=false` globally: close the lock fd before `exec` or isolate `DOTNET_CLI_HOME` / `TMPDIR` per worktree so each worker can safely reuse a warm `VBCSCompiler` daemon without blocking sibling worktrees.
  3. Suppress or fix the 593 chronic analyzer warnings (`xUnit1051`, `xUnit2031`, `xUnit1031`) in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` (at `4886f5ae20`) so compiler output stays readable by default.

### 4. [High] Automated checks: Corrupted `~/.gitconfig` baked rate-limit JSON into Part 1 commit `fa4678db00` with no client git hook

- **Observed on 2026-12-02**: As recorded in [env-gotchas.md](env-gotchas.md) and [part1-snowledge.md](part1-snowledge.md), `/home/antigravity/.gitconfig` on VM boot contained a GitHub API rate-limit JSON payload in `user.name` and `user.email`. Worker 1 (`bf2d59e2a34302f7b879e19216bc24fc`) committed `fa4678db00` with that header; Verifier 1 (`9c320038adea2faac09271bbd88f75fc`) caught it manually, fixed global git config, and amended Part 1 to `2f3ab430e7`. At `4886f5ae20`, `.git/hooks/` contained only `.sample` files (zero active hooks).
- **Impact**: Without Verifier 1's manual header check, every commit across the stacked PR chain would have carried invalid author metadata.
- **Mechanical vs judgement**: Strictly **mechanical**.
- **Environment fix**: Add a preflight check in the lane bootstrap script and a local `pre-commit` hook that verifies `git config user.name` and `git config user.email` match a sane name and email format (rejecting `{`, `"message"`, or empty values) before any worker starts or commits.

### 5. [Medium] Coding standards: Reviewer judgement calls (`_walkSoon` reset order, `_mem` cache bound) and horizontal line-packing under the 300-line cap

- **Observed on 2026-12-02**: On `90acdfd634`, Verifier 2 caught two bugs that were fixed in `e8c504bf58`:
  1. `WinterLayer.Discover()` cleared `_walkSoon = false` at the bottom of the method instead of the top, wiping out `_walkSoon = true` set inside `Discover()` when the measurement time budget expired (`git diff 90acdfd634..e8c504bf58`, `WinterLayer.cs:141-144`).
  2. `_mem` (`Dictionary<string, float[]>`) in `WinterLayer.Discover()` grew without bound, whereas sibling caches `_ground` (`> 400`) and `_ids` (`> 600`) were bounded (`WinterLayer.cs:143`, capped at `> 800` in `e8c504bf58`).
  3. To fit the 300-line PR split budget ([lane-setup.md](lane-setup.md)), Worker 2 compressed multi-statement methods onto single 400-to-800-character lines in `e8c504bf58` (for example `SnowEdges.cs` is 51 lines / 6,120 bytes; `WinterLayer.cs:137` is 718 characters; `WinterLayer.cs:143` is 782 characters). Both the `_walkSoon = false` clobber and the missing `_mem.Count` bound sat inside those dense one-liners.
- **Mechanical vs judgement**:
  - **Mechanical**: Multi-statement single-line packing (at `4886f5ae20`, the repo has no `.editorconfig` and no formatting/line-length check). Enforce line-wrapping mechanically with `.editorconfig` plus `dotnet format style --verify-no-changes` (or a line-length guard on changed lines) and satisfy PR size caps by splitting files/concerns rather than compressing lines.
  - **Judgement calls** (belong in `CODING_STANDARDS.md`, read during review rather than implementation): (a) dirty/reschedule flags (`_walkSoon`, `_dirty`, `_retry`) must be cleared before work that can re-assert them; (b) long-lived UI dictionaries/caches added beside bounded caches must carry matching eviction bounds or an explicit bounded-key proof. As of `4886f5ae20`, no `CODING_STANDARDS.md` existed in the repo.
- **Environment fix**: Create a concise `CODING_STANDARDS.md` for verifier/reviewer agents containing only genuine judgement-call checks (dirty-flag reset ordering, sibling cache eviction parity, hidden-ancestor headless test coverage), and add a mechanical line-length or formatting guardrail to prevent diff-cap minification.

### 6. [Medium] Global `AGENTS.md` and No-ops: Root `CLAUDE.md` carries stale `net8.0` instructions and 130 lines of branch-specific reference in always-loaded context

- **Observed on 2026-12-02**: At `CC-Labs-it/Conditioning-Control-Panel@4886f5ae20`, there was no `AGENTS.md` at repo root or user scope; root `CLAUDE.md` was **299 lines (18,546 bytes)** and `ConditioningControlPanel/CLAUDE.md` was **255 lines (16,987 bytes)** (554 lines combined).
  - **No-op / stale cache**: `CLAUDE.md:13-19, 36, 68, 84-85` states that `CCP.Core`, `CCP.Avalonia`, and `Tests/CCP.Core.Tests` target `net8.0` and require `export DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed. At `4886f5ae20`, all five `.csproj` files (`CCP.Core`, `CCP.Avalonia`, `ConditioningControlPanel`, `CCP.Core.Tests`, `CCP.Avalonia.Tests`) already targeted `net10.0` (`net10.0-windows10.0.19041.0` for WPF). Setting `DOTNET_ROLL_FORWARD=Major` was a no-op.
  - **Information hierarchy sprawl**: `CLAUDE.md:121-250` (130 lines, 43% of the file) holds the WPF-to-Avalonia view-porting table, 7 traps, UI bucket counts, and `ponytail:` stub-restoration notes. Every agent session pays context load for those 130 lines regardless of branch, while the trap that actually broke Worker 2 (`IsVisible` vs `IsEffectivelyVisible`) was absent.
  - **Dangling pointer**: `CLAUDE.md:299` (and `docs/agents/domain.md:7`) points to `CONTEXT.md` at repo root, which did not exist at `4886f5ae20`.
- **Mechanical vs judgement**: Context-architecture cleanup following `writing-for-agents` (progressive disclosure and pruning).
- **Environment fix**:
  1. Delete stale `net8.0` and `DOTNET_ROLL_FORWARD=Major` claims from `CLAUDE.md`; leave TFM truth to the `.csproj` files.
  2. Disclose `CLAUDE.md:121-250` into `docs/agents/avalonia-porting.md` (adding trap #8 for `IsEffectivelyVisible`) and replace it in `CLAUDE.md` with one front-loaded context pointer: `Porting WPF views, overlays, or visual-tree walkers to Avalonia: read docs/agents/avalonia-porting.md.`
  3. Keep `CLAUDE.md` under ~100 lines of architecture invariants, verified check commands, and pointers.

### 7. [Low] Navigation and Information access: Hidden dependency on `MainShellWindow.TabNavigation.cs` and missing timing metadata in background task logs

- **Observed on 2026-12-02**:
  - **Navigation**: When porting `ConditioningControlPanel/Services/Season/SnowEdges.cs`, `SnowSilhouette.cs`, and `WinterLayer.cs` to `CCP.Avalonia/Views/Overlays/`, nothing pointed Worker 2 to `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:194` (where inactive tabs set `panel.IsVisible = false`, making descendant `.IsVisible` reads wrong in Avalonia).
  - **Information access**: Worker 2's 11 task logs in `.system_generated/tasks/` recorded neither the exact invoked command, nor start time, nor `flock` wait duration, nor MSBuild target timing (only file `mtime` and VSTest's internal 14 to 15 second test duration). Separating `flock` contention from Roslyn/XAML compile time required inferring intervals from consecutive file mtimes.
- **Mechanical vs judgement**: **Navigation pointer** plus **mechanical telemetry**.
- **Environment fix**:
  1. In `docs/agents/avalonia-porting.md` (under the `IsEffectivelyVisible` entry), add a direct pointer to `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs` so visual-tree walkers test hidden-parent containers from the start.
  2. Wrap lane `dotnet` invocations in a small helper script that logs the exact command, `flock` wait seconds, and total wall seconds at the end of each task log.

---

## Summary Table (2026-12-02)

| Severity | Category | Finding (commit / date) | Action Type |
|---|---|---|---|
| Critical | Automated checks | `avalonia_docs.py --check` ignores args and only runs dummy self-test (`4886f5ae20`, `e8c504bf58`) | Mechanical script + CI unification |
| High | Automated checks | No guard for Avalonia `.IsVisible` reads on non-root controls (`90acdfd634` blocker) | Mechanical ratcheted guard test + doc trap |
| High | Tool economy | 9 `dotnet test -c Release` runs emitted 2.85 MB / 6,330 unrelated warnings and ~42 min wall time | Mechanical build flags + flock/compiler fix |
| High | Automated checks | Corrupted `~/.gitconfig` baked JSON into `fa4678db00`; no active git hooks (`4886f5ae20`) | Mechanical preflight + `pre-commit` hook |
| Medium | Coding standards | `_walkSoon` clobber, unbounded `_mem`, and 700-char single-line packing (`90acdfd634`, `e8c504bf58`) | Mechanical formatting guard + reviewer `CODING_STANDARDS.md` |
| Medium | Global AGENTS.md / No-ops | 300-line `CLAUDE.md` has stale `net8.0`/`DOTNET_ROLL_FORWARD` no-ops and 130 inline porting lines (`4886f5ae20`) | Prune no-ops + disclose `docs/agents/avalonia-porting.md` |
| Low | Navigation / Information access | No pointer to `MainShellWindow.TabNavigation.cs:194`; task logs lack command and `flock`/compile timing | Navigation pointer + wrapper timing log |
