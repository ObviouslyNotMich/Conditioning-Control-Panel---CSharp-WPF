# Lane Retrospective: Worker 1 (s12-flash-natasha-roll) (2026-11-29)

Primary sources inspected:
- Worker 1 (`5eae06b37e11302e815261154bff7043`) task logs under `~/.gemini/jetski/brain/5eae06b37e11302e815261154bff7043/.system_generated/tasks/` (`task-82.log` through `task-197.log`) and Row 1 commits `2db0f3df84` -> amended `e70b900c10` on `agy/s12-flash-natasha-roll`.
- Comparison baseline: Worker 2 (`fcc247a6590f26cb0c9ba7a00ee66b95`, `863ad3badb`), which ran after recording Worker 1's findings in this wiki (29 min, 0 amends vs Worker 1's 49 min, 1 amend).
- Repo CI and steering files at `ab1886865d`: `.github/workflows/build.yml`, `CLAUDE.md` (18.5 KB).

Candidates for environment improvement, ordered by severity:

## 1. Automated checks / Tool economy: `flock` lock hang with `VBCSCompiler` daemon

- What happened: In Worker 1's `task-97.log`, running `flock /tmp/dotnet.lock dotnet ...` without `-o` or `--disable-build-servers` let a background `VBCSCompiler` daemon inherit the `/tmp/dotnet.lock` file descriptor. The next build (`task-107.log`, 0 bytes) hung waiting on the lock until Worker 1 diagnosed it and ran `dotnet build-server shutdown` (`task-119.log`).
- Root cause: The lane brief showed `flock /tmp/dotnet.lock` without `-o` (close fd before exec) or `--disable-build-servers`.
- Improvement: Provide a tiny repo or VM helper wrapper (or update the lane template command) to `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers`. Passing this note via [dotnet-flock.md](dotnet-flock.md) completely eliminated lock hangs in Worker 2 and both verifiers.

## 2. Automated checks: mechanical rule-10 checks (WPF `origin/main` citations and ASCII punctuation)

- What happened: Coordinator's combined diff/grep command (`git diff ... && rg ...`) had its leading lines truncated by output size, masking a 6-line offset in `ConditioningControlPanel/Services/Flash/FlashService.cs` between `sync/73-linux` (`ab1886865d`) and `origin/main` (`3e548931e`) after line 1672. Worker 1 cited `sync/73-linux` lines in comments, tests, and `docs/avalonia-parity.html`, requiring Verifier 1 to catch it and Worker 1 to amend `2db0f3df84` -> `e70b900c10`.
- Root cause: `.github/workflows/build.yml` has a snapshot-lock check for verified parity rows (line 122), but no deterministic script verifying (a) `docs/avalonia-parity.html` / diff plain-ASCII punctuation rules (no em/en dashes, no exclamation marks in prose) or (b) diff line budget (< 300 lines) or (c) `origin/main` line-number drift. These are mechanical checks currently enforced only by prose and review.
- Improvement: Add a small deterministic pre-commit / verifier script that checks added lines for banned punctuation (`U+2013`, `U+2014`), diff size, `.agents/` cleanliness, and flags when cited WPF files differ between `HEAD` and `origin/main`. Recording the offset in [wpf-line-offset.md](wpf-line-offset.md) prevented the mistake in Row 2.

## 3. Tool economy: ~320 KB of pre-existing compiler warnings per `dotnet test` run

- What happened: Worker 1's test logs (`task-82.log` 335 KB, `task-132.log` 322 KB, `task-171.log` 319 KB, `task-197.log` 334 KB) each emitted hundreds of kilobytes of pre-existing `CS0618` and nullable warnings from untouched files (`CCP.Core/Models/AppSettings.cs`, `Tests/CCP.Avalonia.Tests/AttentionCheckControlTests.cs`, etc.), forcing log truncation and extra reads across 8 build/test invocations.
- Improvement: Standardize test invocations with `-v minimal /clp:ErrorsOnly` (or `-p:WarningLevel=0` only when inspecting test failures after a clean targeted compile) or add a short `scripts/test-filtered.sh` wrapper that prints compiler errors plus the xUnit summary, keeping tool output under a few KB.

## 4. Navigation: duplicate `feat-flash` rows in `docs/avalonia-parity.html`

- What happened: As of `ab1886865d`, `docs/avalonia-parity.html` has two `<tr><td>feat-flash</td>` rows (line 515 and line 521). Coordinator had to inspect both tails to determine that line 515 is the active row tracking Natasha gaps.
- Improvement: Deduplicate the stale row at line 521 in a dedicated parity-cleanup PR, or add a CI check in `build.yml` that fails on duplicate row IDs in `docs/avalonia-parity.html`.

Related: [row1-natasha-roll.md](row1-natasha-roll.md), [row2-natasha-dodge.md](row2-natasha-dodge.md), [dotnet-flock.md](dotnet-flock.md), [wpf-line-offset.md](wpf-line-offset.md).
