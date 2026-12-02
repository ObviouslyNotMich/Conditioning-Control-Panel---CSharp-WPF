# Retrospective: Lane `agy16-loc-games` (2026-12-02)

- **Date**: 2026-12-02
- **Primary session reviewed**: Worker A (`574df8e954fb796746fe95278159b27e`, branch `agy/s21-loc-games-a`, ~68 min, failed first review from Verifier A `11b9c26e6738da17428a26b4b4f20d9a`)
- **Comparison session**: Worker B (`18b642b1131f62dade5e7cec73479ffd`, branch `agy/s21-loc-games-b`, ~21 min, first-pass PASS from Verifier B `39bc2cfcdf22a5892216b09c79334012`)
- **Commits cited**:
  - Base: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
  - Rejected Part A commit: `6d65acd5c504f9d69574e83d5a1547443efc0f84` (2026-12-02 13:15:33 UTC)
  - Verified Part A commit: `d0a9e67f595989f573273ee0f22086dee664b3e2` (2026-12-02 13:29:43 UTC, 241 changed lines)
  - Verified Part B commit: `fcedf72abd82609e9a157a2a86f8f190ba3fd960` (2026-12-02 13:57:07 UTC, 122 changed lines)

## Summary

Worker A took roughly three times as long as Worker B (~68 min vs ~21 min) and required a verify-and-amend cycle. Nearly all of that gap came from four environment and workflow friction points: a `flock` descriptor leak (~10 min lost), two 10-minute test timeouts on a 388-test class (~20 min lost), corrupted `~/.gitconfig` metadata from an earlier rate-limited `gh` call, and missing `try/finally` test teardown. Feeding the first two fixes and the teardown pattern into `setup-and-constraints.md` before launching Worker B eliminated every one of those failures on Part B.

## Improvement Candidates (Ordered by Severity)

### 1. [High] Automated checks: Missing git-identity guardrail let corrupted `~/.gitconfig` enter commit `6d65acd5c5`

- **Category**: Automated checks (mechanical violation, missing local guardrail).
- **Evidence**: At 11:52:45 UTC on 2026-12-02, a rate-limited `gh` invocation (`HTTP 403 API rate limit exceeded`) wrote raw JSON error text into `~/.gitconfig` `user.name` and `user.email`, overriding `/etc/gitconfig` (`Antigravity <noreply@github.com>`). The repo has CI checks in `.github/workflows/build.yml` (`core-guards.sh`, `CCP.Avalonia.Language.Tests`, sharded Avalonia tests), but zero local git hooks (`.git/hooks/` holds only `.sample` files). Worker A committed `6d65acd5c504f9d69574e83d5a1547443efc0f84` with Author and Committer set to `{ <message": "API rate limit exceeded for user ID 39614847...>`. Verifier A caught it as a hard blocker, the coordinator unset `~/.gitconfig` `user.name`/`user.email`, and Worker A amended to `d0a9e67f595989f573273ee0f22086dee664b3e2`. Worker B ran `git var GIT_AUTHOR_IDENT` before committing `fcedf72abd82609e9a157a2a86f8f190ba3fd960` and passed first try.
- **Recommended fix**:
  1. Fix VM/lane bootstrap scripts that populate `git config` from `gh` so they check exit status and validate the parsed identity before writing, leaving `/etc/gitconfig` intact on API errors.
  2. Install a deterministic local `pre-commit` hook (via `core.hooksPath` in VM setup) that checks `git var GIT_AUTHOR_IDENT` and `git var GIT_COMMITTER_IDENT` and aborts if the name or email contains `{`, `"`, or lacks `@`. Enforcing this mechanically removes reliance on agents remembering a manual check.

### 2. [High] Tool economy: Plain `flock` leaked its FD into `VBCSCompiler` and stalled builds for ~10 minutes

- **Category**: Tool economy and environment tooling.
- **Evidence**: Worker A was briefed to serialize builds with `flock /tmp/dotnet.lock dotnet ...`. Plain `flock` leaves the lock FD open in Roslyn's persistent `VBCSCompiler` daemon for up to 10 minutes after `dotnet` exits. In Worker A's logs, builds stalled between 12:18 and 12:39 UTC (`task-85.log` finished at 12:28:12, `task-93.log` blocked with 0 bytes until cancelled at 12:28:35). Switching to `flock -o /tmp/dotnet.lock` resolved the stall; after the coordinator recorded `-o` in `setup-and-constraints.md`, Verifier A, Worker B, and Verifier B experienced zero lock stalls.
- **Recommended fix**:
  1. Provide a single wrapper command in the VM environment (for example `dotnet-locked` running `exec flock -o /tmp/dotnet.lock dotnet "$@"`) and reference that wrapper in coordinator briefs and `setup-and-constraints.md`. Keeping the `-o` flag inside one executable prevents copy-paste drift across lanes.

### 3. [High] Tool economy and Navigation: Unbounded class filter on `GameWindowTests` (388 tests) burned ~20 minutes on command timeouts

- **Category**: Tool economy, Navigation.
- **Evidence**: `setup-and-constraints.md` instructed workers to run `--filter "FullyQualifiedName~<TestClass>"`, without warning that `GameWindowTests` spans multiple partial files with 388 tests (`task-150.log`). On 2 CPUs / 8 GB RAM, Worker A hit two 10-minute command timeouts trying to run `GameWindowTests` (`task-132.log` 12:44 to 12:54 UTC; `task-154.log` 12:57 to 13:07 UTC), plus a failed `--blame-hang-timeout 30s` probe (`task-160.log`) that killed `Race_TrackPick_ChartsPlaysAndPanicStops` (a test that passes in 23 s on 2 CPUs, `task-168.log`). After listing matching tests and narrowing to the 43 directly impacted methods (`Race_TrackPick*`, `Dtrh_Loom*`, `Breakout*`, `*JustDrop*`) plus `RaceTrackPlayerTests`, all 67 tests completed in 3 m 55 s (`task-176.log`).
- **Recommended fix**:
  1. Add a two-step rule to lane test briefs and `setup-and-constraints.md`: first run `dotnet test --no-build --list-tests --filter ...` to check test count; when a single class exceeds ~60 tests on a 2-CPU VM, filter by impacted method prefixes.
  2. Build once (`dotnet build <test-csproj> -c Release`) and pass `--no-build` on subsequent filtered `dotnet test` calls. Worker A paid repeated full builds (`task-74.log`, `task-124.log`, `task-205.log`), and Verifier A spent 5 m 30 s on a build (`task-74.log`), each emitting 932 pre-existing warnings (~320 to 340 KB of log text). Adding `-clp:ErrorsOnly;Summary` on iterative test loops also reduces context noise.

### 4. [Medium] Coding standards and Automated checks: Missing `try/finally` around static test state and temp directories in `GamesLocTests.cs`

- **Category**: Coding standards (verifier rubric) and future test-seam helper.
- **Evidence**: In commit `6d65acd5c5`, `BreakoutPresetWordsUseLocalizedStringsInGerman` set `CoreSettings.ServiceProvider` and created a temp directory, and `GameWindowAndCloudTitlesMatchLocInGerman` created a temp directory, with restoration and `Directory.Delete(root, true)` placed after `WithLanguage(...)` instead of inside `try/finally`. Because `Tests/CCP.Avalonia.Tests` runs in a shared testhost, any assertion failure before cleanup would leak global state into later tests. Verifier A flagged this; Worker A fixed both methods in `d0a9e67f59`, and Worker B used `try/finally` cleanly in `fcedf72abd`.
- **Recommended fix**:
  1. Add an explicit review check to verifier briefs: every test that mutates static state (`CoreSettings.ServiceProvider`, `LocalizationManager.Instance`, overlay hooks, reflection-set statics) or creates temp files must restore state in `finally` or via a `using` block.
  2. Longer-term repo improvement (outside this lane): add small `IDisposable` helpers (such as `TempDirectory` and `ScopedStaticOverride`) under `Tests/Shared/` so teardown is enforced structurally by `using` rather than manual `try/finally` blocks.

### 5. [Medium] Coding standards: Flat 300-line diff cap collided with 10-language JSON formatting

- **Category**: Coding standards and lane policy.
- **Evidence**: Adding 11 localization keys one-per-line across all 10 `CCP.Core/Localization/Languages/*.json` files would have added 110 lines and pushed Part A to ~322 changed lines, exceeding the 300-line cap. Worker A packed the 11 keys onto 2 lines per JSON file (matching lines 6 to 7 precedent from PR #5195) to land `d0a9e67f59` at 241 changed lines; Worker B followed the same 1-line packing for its 6 keys in `fcedf72abd` (122 changed lines).
- **Recommended fix**:
  1. For future localization lanes, state the budget rule explicitly in the lane brief: either exclude `CCP.Core/Localization/Languages/*.json` from the 300-line code cap (paired with a per-PR key cap such as <= 15 keys) so keys stay one-per-line and merge cleanly, or explicitly bless multi-key packed lines up front so workers do not spend cycles counting lines mid-implementation.

### 6. [Low] Navigation: Stale language-file count in `ConditioningControlPanel/CLAUDE.md`

- **Category**: Navigation (stale doc sediment).
- **Evidence**: `ConditioningControlPanel/CLAUDE.md` (lines 67, 104, 198 to 200) still refers to "9 files" under `Localization/Languages/*.json`, while the actual shipped localization set in `sync/73-linux` is 10 files under `CCP.Core/Localization/Languages/{de,en,es,fr,it,ja,ko,pt-BR,ru,zh-CN}.json`, verified by `Tests/CCP.Avalonia.Language.Tests` (`EveryLanguageFileParsesStrictlyAndIsOffered`).
- **Recommended fix**:
  1. In a future docs-maintenance PR on the repo, update `ConditioningControlPanel/CLAUDE.md` to reference the 10 files under `CCP.Core/Localization/Languages/` and point directly to `Tests/CCP.Avalonia.Language.Tests` as the strict-JSON check.

## What Worked Well

- **In-lane wiki feedback loop**: Recording `flock -o`, the `GIT_AUTHOR_IDENT` check, and `EveryLanguageFileParsesStrictlyAndIsOffered` in `setup-and-constraints.md` immediately after Worker A and Verifier A cut Worker B's wall time from ~68 min to ~21 min and yielded a zero-blocker first-pass PASS from Verifier B.
- **Two-part stacked split**: Splitting `Views/Games` (`agy/s21-loc-games-a`, 241 lines) and `Views/Overlays` (`agy/s21-loc-games-b`, 122 lines) kept both diffs focused, testable, and under budget.
- **Verifier independence**: Verifier A (`11b9c26e`) caught both the corrupted git identity and the missing `try/finally` teardown before push, preventing broken metadata and flaky test cleanup from leaving the VM.
