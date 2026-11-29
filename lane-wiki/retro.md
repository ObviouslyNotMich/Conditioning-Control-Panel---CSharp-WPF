# Lane Retrospective: Row 2 Worker (2026-11-29)

## Session Summary
- **Lane**: `agy2-emi-alive` on `CC-Labs-it/Conditioning-Control-Panel` (base `origin/sync/73-linux@ab1886865d`, stacked on Row 1 `84833994`).
- **Target session**: Row 2 Worker (`34c4a50bf47557601edf44931021c36a`, 17:19 to 17:50 UTC, 31 min wall time) and Row 2 Verifier (`8a57bce2b5ffdaafa51c2ba06f6e5f53`, 17:40 to 17:54 UTC).
- **Commits**: initial commit `850aeaf3` (17:39:44 UTC) failed verification on two defects and was amended to `7baa674d` (17:50:10 UTC; 6 files, 271 insertions, 15 deletions).
- **Why this was the worst-performing worker session**:
  - Longest implementation-to-green loop in the lane (31 min worker time plus a second verification cycle) and largest task-log footprint: 7 task logs totaling 4.2 MB (`task-70.log` 371 KB, `task-85.log` 3.0 MB / 9,009 lines / 3 min 20 s, `task-124.log` 346 KB, `task-133.log` 2.9 KB, `task-138.log` 104 B, `task-146.log` 246 KB, `task-164.log` 344 KB), plus 716 KB in the verifier (`task-13.log` 359 KB, `task-73.log` 359 KB).
  - Required 4 test/build iterations before committing `850aeaf3` (26 `CS1061` compile errors in `task-70.log`, `PropAndScreenFidgetsNudgeRetryOnDeclineAndHonorGlassGates` failure at line 123 in `task-85.log`, `FidgetWheelGatesKindsRetriesAndNullCursor` failure at line 91 in `task-124.log`, then green in `task-146.log`), followed by a verifier rejection and a fifth test run (`task-164.log`) for `7baa674d`.
- **Source note**: Compact `transcript.jsonl` files were not persisted under `/home/antigravity/.gemini/jetski/brain/` for any subagent on this VM; all evidence below comes from primary `.system_generated/tasks/*.log` files, `git diff 850aeaf3..7baa674d`, `git show 7baa674d`, `/home/antigravity/lane-wiki/lessons.md`, and the repo's steering and CI files on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.

---

## Findings by Severity

### 1. High - Automated checks

**Evidence**
- Row 2's initial commit `850aeaf3` passed all 16 headless tests (`task-146.log`) with two defects that only manual review caught:
  1. **Sibling `Tween` race on `_wobbleRotate`**: `RunWeightShift()` in `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Alive.cs:316` cancelled `_weightShiftAnim` (`CancelWeightShift()`) but did not cancel `_wobbleSettle` (`CancelWobbleSettle()`), leaving two 16 ms `DispatcherTimer` loops writing `_wobbleRotate.Angle` concurrently (fixed in `7baa674d`).
  2. **Tautological test assertion**: `Tests/CCP.Avalonia.Tests/EmiDeskAliveFidgetTests.cs:73` asserted `Math.Abs(desk.AliveGazeX) < EmiAlive.GazeMaxDip * EmiAlive.GazeScale(desk.BodyWidth)` after nudge expiry. Because one ease step never reaches the cap, the assertion passed even if the nudge never expired (fixed in `7baa674d` by comparing against the captured pre-expiry `nudged` value).
- **Existing checks and gaps**:
  - `.github/workflows/build.yml` runs strong Linux and Windows suites (`core-linux`, `windows`, 5-shard `avalonia-linux` and `avalonia-windows`, `avalonia-coverage`, and `core-guards`), and `CCP.Avalonia/CCP.Avalonia.csproj:22` promotes `CA1416` to an error.
  - However, the repo has **no local pre-commit hook** (`.git/hooks/` contains only `.sample` files), **no `.editorconfig` or `Directory.Build.props`**, and **no warning ratchet**. `CONTRIBUTING.md:78` asks for "No new build warnings beyond the existing CA1416 platform warnings", yet `CCP.Core`, `CCP.Avalonia`, and `Tests/CCP.Avalonia.Tests` emit **750 to 881 compiler/analyzer warnings** on every build (`CS0618`, `CS8604`, `AVLN5001`, `AVLN3001`, `xUnit1051`, `xUnit2031`, `CA1416` in tests), drowning out new warnings.
  - `.github/scripts/core-guards.sh` only scans `CCP.Core/` and WPF `ConditioningControlPanel/*.xaml`. It has no Avalonia-head guard at all.

**Environment improvements**
1. **Single-owner `Tween` slot helper plus a mechanical guard in `core-guards.sh` (or a new `avalonia-guards.sh` wired into the `core-guards` CI job)**:
   - Refactor `EmiDeskWindow`'s transform animations so each transform target (`_wobbleRotate`, `_crtScale`, `_squashScale`, `_moveShift`) owns exactly one `CancellationTokenSource` slot (matching how `EmiDeskWindow.Toss.cs:94` shares `_squashAnim` and `RunStretch` shares `_crtAnim`), eliminating the two-CTS pattern (`_wobbleSettle` plus `_weightShiftAnim`) by construction.
   - Add a deterministic grep check in `.github/scripts/core-guards.sh` (or sibling script invoked by `build.yml`'s `core-guards` job) that flags any new `Tween(` caller in `CCP.Avalonia/Views/Windows/EmiDesk/` writing to a shared transform field (`_wobbleRotate`, `_crtScale`, `_moveShift`, `_squashScale`) without going through its single slot cancel helper.
2. **Warning ratchet on touched projects and a local pre-commit hook**:
   - Add a ratchet script (matching the exact-count ratchet pattern already used by `Tests/CCP.Avalonia.Tests/IconGuardTests` and `core-guards.sh`) or `<TreatWarningsAsErrors>` on new/clean test files so new warnings fail locally and in CI instead of vanishing into 800-warning logs.
   - Ship a tracked `.githooks/pre-commit` (activated via `git config core.hooksPath .githooks`) running `bash .github/scripts/core-guards.sh` and checking `docs/avalonia-parity.html` single-line table formatting (`avalonia_docs.py`, currently CI-only in `build.yml:613-625`), which catches mechanical mistakes before push.

---

### 2. High - Tool economy

**Evidence**
- Every `dotnet test` run in Row 2 rebuilt and printed **593 to 1,500 warning lines** directly into stdout/task logs:
  - `task-70.log`: 371 KB (cold restore plus 26 `CS1061` errors buried beneath hundreds of warnings).
  - `task-85.log`: **3.0 MB, 9,009 lines, 1,500 warning lines (881 warnings reported twice by MSBuild), 3 min 20 s elapsed** for a 21.7 s test run because MSBuild ran with verbose/detailed console output (`1>Project ...`, every skipped target, and full warning replay at summary).
  - `task-124.log` (346 KB, 750 warnings), `task-146.log` (246 KB, 593 warnings), `task-164.log` (344 KB, 750 warnings), and Verifier `task-13.log` / `task-73.log` (359 KB each, 801 warnings each).
  - Across Row 2 Worker and Verifier alone, **4.9 MB of build/test output** was mostly unchanged pre-existing compiler warnings, forcing multiple grep/tail passes to read a single 10-line xUnit failure stack.
- Furthermore, Row 2 Worker ran `dotnet test` in `task-70.log` before the production test seams existed on `EmiDeskWindow`, burning a full restore/build cycle on 26 `CS1061` errors.

**Environment improvements**
1. **Provide a quiet, single-purpose local test wrapper script (for example, `.github/scripts/test-avalonia-filter.sh <filter>`)**:
   - Wraps `flock -o /tmp/dotnet.lock` (preventing the Roslyn `VBCSCompiler` lock-FD inheritance documented in `/home/antigravity/lane-wiki/lessons.md`), `bash .github/scripts/cloud-test-env.sh`, and `dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -v:q --nologo /p:WarningLevel=0 --filter "$1"` (or separates `dotnet build -v:q -clp:ErrorsOnly` from `dotnet test --no-build --logger "console;verbosity=minimal"`).
   - Cuts each test invocation log from ~350 KB (and 3 MB worst case) down to under 2 KB containing only errors and xUnit pass/fail lines, saving both wall time and context tokens.
2. **Reuse `--no-build` on repeated filter runs** (as `build.yml:52,112,345,363,480` already does in CI) and build `CCP.Avalonia.csproj` with `-clp:ErrorsOnly` before running test projects after editing seams.

---

### 3. High - Coding standards

**Evidence**
- Row 2 Verifier (`8a57bce2b5ffdaafa51c2ba06f6e5f53`) caught both the `CancelWobbleSettle()` omission and the tautological `< cap` gaze-nudge assertion in `850aeaf3`. Neither rule is written down anywhere for a reviewer agent, because **the repo has no `CODING_STANDARDS.md`** (`git ls-files '*CODING_STANDARDS*'` is empty; `CONTRIBUTING.md:83-90` only has an 8-line WPF-era style section).
- `CLAUDE.md:107-109` already records the principle "a proof that cannot fail is not a proof" for `CCP.LinuxSmoke`, but buries it inside the Build section of `CLAUDE.md` (read by implementers under context pressure, not by reviewers as a review checklist).
- Classifying Row 2's two verifier catches per `retro/SKILL.md`:
  - **Mechanical** (gets a deterministic check, not a prose rule): shared-transform `Tween` slot ownership (single CTS per transform target, checked in `core-guards.sh` or enforced by a typed slot wrapper).
  - **Judgement call** (belongs in `CODING_STANDARDS.md`, read at review time):
    1. **Fail-first assertion strength**: every new test assertion must bound the state change relative to the pre-action or un-mutated baseline (never only an invariant cap like `val < max` that holds even if the code under test is deleted). Reviewers verify by mentally mutating the tested branch and checking that an assertion goes red.
    2. **WPF-to-Avalonia semantic deltas**: when porting a WPF mechanism whose runtime semantics differ in Avalonia (`BeginAnimation` replacement vs manual `Tween` timers, `CommandManager.RequerySuggested` vs `CanExecuteChanged`, `Dispatcher` timers vs synthetic clocks), reviewers check every cancel/teardown path (`StopGaze`, `BeginWobble`, `TearDownReactions`, `StopChainForPanic`).

**Environment improvements**
1. **Create `CODING_STANDARDS.md` at the repo root**, loaded only by review/verifier agents (not implementers), holding genuine judgement rules:
   - Test assertion non-tautology (relative delta or mutation-verified bounds, extending `CLAUDE.md:107`'s rule to xUnit suites).
   - Porting semantic-delta review checklist (animation lifetime/cancellation across sibling partials, synthetic clock isolation across tests, panic/hide teardown parity).
   - Move the review-oriented UI-porting rules currently sitting in `CLAUDE.md:121-203` into `CODING_STANDARDS.md` (with mechanical ones like `IconGlyph` and `AvaloniaXamlLoader` kept in `IconGuardTests` / guards).

---

### 4. Medium - Navigation

**Evidence**
- **Hidden side effects in `EmiDeskWindow.Bubble.cs` and `EmiDeskWindow.Glass.cs`**:
  - In `task-124.log` (17:36:19 UTC), `FidgetWheelGatesKindsRetriesAndNullCursor` failed at `EmiDeskAliveFidgetTests.cs:91` (`Assert.True(desk.GlassIsLive)`).
  - Row 2 Worker had to run two repo-wide greps (`task-133.log`, `task-138.log` at 17:37:07 UTC) across WPF `EmiDeskWindow.Bubble.cs`, `ConditioningControlPanel/docs/emi-desk/MOMENTS.md`, `LINES-SCHEMA.md`, `Assets/emi/desk-lines.json`, and Avalonia `EmiDeskWindow.Bubble.cs` to trace two hidden cross-partial interactions:
    1. `ShowAsk()` (`EmiDeskWindow.Bubble.cs:65`) calls `CloseGlass()` (`EmiDeskWindow.Glass.cs:400`), which stamps `_glassActivity = DateTime.UtcNow` on wall time even when the test drives a synthetic `AliveUtcNow` clock.
    2. `CancelAsk()` (`EmiDeskWindow.Bubble.cs:123`) fires `EmiDeskService.Instance.Fire("askIgnored", ...)`, which arms `EmiLineEngine.Instance.HoldActive` for 1400 ms and blocks `CanPerk()` and `GlassMayFlip()`.
  - Ironically, WPF's `ConditioningControlPanel/docs/emi-desk/SEAMS.md:225` already documented `CancelAsk` ("any non-chip ending; counts as an ignore"), but no pointer in `CLAUDE.md` or `CCP.Avalonia/Views/Windows/EmiDesk/` linked to `ConditioningControlPanel/docs/emi-desk/`.
- **Hidden timer coupling in `StartGaze()` across test files**:
  - Adding `FidgetDue` (25 to 50 s) and `StretchDue` (20 to 40 min) scheduling inside `StartGaze()` (`EmiDeskWindow.Alive.cs:86-87`) interacted with Row 1's synthetic-clock `+31 s` approach cooldown test (`Tests/CCP.Avalonia.Tests/EmiDeskAliveTests.cs:120,148`), which calls `Show()` and `Hide(); Show()` and therefore re-arms `FidgetDue` on each `Show()`. There was no pointer noting that `EmiDeskWindow` tests using synthetic clocks must pin `FidgetDue`/`StretchDue` after every `Show()`.

**Environment improvements**
1. **Add a compact `CCP.Avalonia/Views/Windows/EmiDesk/README.md` (disclosed reference)** co-locating the EmiDesk partial-class invariants:
   - Transform-slot owners (`_wobbleRotate`, `_crtScale`, `_moveShift`, `_squashScale`, `_gazeShift`) and their cancel helpers.
   - Clock domains (`AliveUtcNow` synthetic clock vs `_glassActivity` wall clock vs `EmiLineEngine.Instance.HoldActive` 1400 ms hold from `CancelAsk` -> `askIgnored`).
   - Pointer to WPF reference specs (`ConditioningControlPanel/docs/emi-desk/SEAMS.md`, `MOMENTS.md`, `ALIVE-PLAN.md`).
2. **Add a one-line context pointer in `CLAUDE.md`** (front-loaded with the leading word, one trigger):
   - `EmiDesk partials (Alive, Glass, Bubble, Props, Ring): read CCP.Avalonia/Views/Windows/EmiDesk/README.md before editing transforms, timers, or Ask/Glass tests.`
3. **Add a shared `EmiDeskTestFixture` helper in `Tests/CCP.Avalonia.Tests/`** (similar to `EmiTestScope`) that sets up headless Avalonia, pins `FidgetDue = StretchDue = DateTime.MaxValue` on `Show()`, and resets `EmiLineEngine.Instance`, removing copy-pasted `WithDesk` / `ShowDesk` boilerplate across `EmiDeskAliveTests.cs` and `EmiDeskAliveFidgetTests.cs`.

---

### 5. Medium - Global AGENTS.md (`CLAUDE.md` and `ConditioningControlPanel/CLAUDE.md`)

**Evidence**
- No global `/home/antigravity/AGENTS.md` exists on the VM, so all always-loaded steering load sits in the repo's root `CLAUDE.md` (**300 lines, 18.5 KB**) plus `ConditioningControlPanel/CLAUDE.md` (**255 lines**).
- Applying `writing-for-agents/SKILL.md` reveals concrete **sprawl, stale caches, and dead context pointers** in root `CLAUDE.md`:
  1. **Stale TFM cache**: `CLAUDE.md:13-19,36,68,84-85` still states that `CCP.Core`, `CCP.Avalonia`, `CCP.VR`, `CCP.LinuxSmoke`, and `Tests/CCP.Core.Tests` target `net8.0` and instructs agents to `export DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed. All 20 `.csproj` files in the repo now target `net10.0` (or `net10.0-windows10.0.19041.0`), confirmed by `.github/workflows/build.yml:34`.
  2. **Dead context pointers**: `CLAUDE.md:297-300` points agents to `CONTEXT.md` at the repo root and `docs/adr/`, neither of which exists on disk.
  3. **Stale census cache**: `CLAUDE.md:233-249` ("What actually remains in the UI") hardcodes a point-in-time table of 183 `.xaml` files (Bucket A 62 files, etc.) that duplicates live status in `docs/avalonia-parity.html` and burns context load on every turn.
  4. **Un-disclosed branch reference**: `CLAUDE.md:121-203` inlines 82 lines of Avalonia XAML-porting gotchas (`Button` access keys, `IconGlyph`, `ControlTheme`, `ContentPresenter`, `AvaloniaXamlLoader`, `ponytail:` stub counts) that only apply when porting XAML views, not when working on Core, CI, or EmiDesk code-behind.
  5. **Negation-heavy steering**: Multiple rules in `CLAUDE.md` lead with prohibitions ("Do not propose a fork", "Do not add NoWarn", "Do not fix that by editing a csproj", "Never put an IconGlyph instance in a Setter") instead of front-loading the positive target behaviour.

**Environment improvements**
1. **Prune root `CLAUDE.md` down to under 100 lines of high-signal navigation pointers and hard invariants**:
   - Update TFM notes from `net8.0` to `net10.0` and delete the obsolete `DOTNET_ROLL_FORWARD=Major` instruction.
   - Delete the dead `CONTEXT.md` and `docs/adr/` pointer until those files actually exist, and delete the static 183-file UI census table (point to `docs/avalonia-parity.html` instead).
   - Disclose `CLAUDE.md:121-232` (XAML porting checklist and `ponytail:` restoration) into `docs/agents/avalonia-porting.md` (with review rules in `CODING_STANDARDS.md`) behind a single branch-triggered pointer.
   - Add a pointer to the quiet local test runner (`test-avalonia-filter.sh`) and `flock -o` build locking for concurrent agent worktrees.

---

### 6. Medium - Information access

**Evidence**
- **Missing session transcripts on disk**: Neither Row 2 Worker (`34c4a50bf47557601edf44931021c36a`) nor Row 2 Verifier (`8a57bce2b5ffdaafa51c2ba06f6e5f53`) nor any other subagent in `/home/antigravity/.gemini/jetski/brain/` had a `transcript.jsonl` file written to `.system_generated/logs/`. Only raw shell task logs (`.system_generated/tasks/*.log`) existed, so diagnosing why the worker triggered `task-70.log`'s 26 `CS1061` errors or how many file-edit turns were spent shrinking tests under the 300-line cap required inference from git reflog and task timestamps rather than direct tool-call inspection.
- **Opaque runtime state in headless Avalonia tests**: When `Assert.True(desk.GlassIsLive)` failed in `task-124.log` (line 91), xUnit printed only `Expected: True / Actual: False` with zero visibility into which of the 15 boolean gates inside `GlassMayFlip()` (`EmiDeskWindow.Glass.cs:114-124`) or `CanPerk()` (`EmiDeskWindow.Alive.cs:120-126`) rejected the flip (it was `HoldActive` from `CancelAsk` plus `_glassActivity` from `ShowAsk`). That lack of diagnostic output forced the worker into two full-repo grep cycles (`task-133.log`, `task-138.log`) and an extra rebuild-test loop.

**Environment improvements**
1. **Persist compact `transcript.jsonl` logs for subagents** (or verify harness configuration writes `.system_generated/logs/transcript.jsonl` as documented in the runtime prompt) so post-lane retros can measure exact tool-call counts, retry causes, and read-vs-edit ratios without blind spots.
2. **Expose a diagnostic blocker helper on `EmiDeskWindow` for tests** (for example, `internal string? ExplainGlassBlock(DateTime now)` or `ExplainCanPerk()` returning the first false gate name, such as `"HoldActive"` or `"GlassRestedFor"`), and use `Assert.True(desk.GlassIsLive, desk.ExplainGlassBlock(now))` in tests so a gate failure names the blocking condition on the first red run instead of triggering a grep hunt.

---

### 7. Low - No-ops

**Evidence**
- `CLAUDE.md:68,84-85` (`export DOTNET_ROLL_FORWARD=Major # SDK 10 host, net8.0 projects`) is now a pure no-op because every project targets `net10.0` on a .NET 10 SDK host.
- `CONTRIBUTING.md:78` ("No new build warnings beyond the existing CA1416 platform warnings") and `CONTRIBUTING.md:79` ("Follows the surrounding code style") are functional no-ops in agent sessions: agents obey surrounding style by default, and the warning bullet cannot modify behavior while the baseline build emits 750+ non-`CA1416` warnings with no diff-based warning check.
- `CLAUDE.md:233-249` (the static 183-file UI bucket breakdown) and `CLAUDE.md:22-24` ("A previous cross-platform attempt failed as a separate fork... Do not propose a fork") provide historical exposition that does not alter worker decisions on scoped tasks; per `writing-for-agents/SKILL.md`, delete entire no-op sentences/blocks rather than trimming words from them.

**Environment improvements**
1. Delete the `DOTNET_ROLL_FORWARD=Major` instruction and the historical 183-file census block from `CLAUDE.md`.
2. Replace `CONTRIBUTING.md:78`'s unenforced warning bullet with an automated warning-count ratchet (see Finding 1) and remove generic default-behavior reminders ("Follows the surrounding code style") from agent-facing docs.

---

## Priority Action Plan (Cheapest First)
1. **Add `.github/scripts/test-avalonia-filter.sh`** (`flock -o` + `cloud-test-env.sh` + quiet `-v:q` build/test) to eliminate 350 KB to 3.0 MB warning dumps per run and prevent Roslyn lock stalls.
2. **Create `CODING_STANDARDS.md`** with the review-only non-tautological assertion rule and WPF-to-Avalonia semantic-delta checklist; keep `CLAUDE.md` lean by moving XAML-porting rules out of always-loaded context and deleting stale `net8.0` / `CONTEXT.md` / census sediment.
3. **Unify `EmiDeskWindow` transform-slot ownership** (single CTS per transform target) and add a `CCP.Avalonia/Views/Windows/EmiDesk/README.md` pointer covering transform slots, clock domains, and `CancelAsk` -> `askIgnored` hold semantics, backed by a deterministic guard in `.github/scripts/core-guards.sh`.
4. **Add `ExplainGlassBlock` / `ExplainCanPerk` test diagnostics** and a shared `EmiDeskTestFixture` that pins `FidgetDue`/`StretchDue` after `Show()`, so future EmiDesk tests fail with the exact blocking gate name on the first run.
