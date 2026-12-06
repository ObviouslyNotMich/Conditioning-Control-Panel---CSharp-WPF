# Retrospective: Lane agy18-bark-chaos (2026-12-06)

Target sessions reviewed: `chaos-keydown` (Row 5, conversation `c12340fc83a3566d4a998ea6e1728f6b`, 53 minutes wall-clock, 5 test/build tasks, highest iteration cost) and the Wave 1 `flock` stall triggered during `bark-video` (Row 1, conversation `a9e85352afeb8eab781a8d8041487aa7`, `task-66.log`).

Primary sources inspected on 2026-12-06:
- `chaos-keydown` task logs: `task-11.log`, `task-114.log`, `task-132.log`, `task-148.log`, `task-174.log`, `task-179.log`
- `bark-video` task logs: `task-66.log`, `task-82.log`, `task-98.log`
- `deeper-ach` task logs: `task-79.log`, `task-92.log`, `task-106.log`, `task-119.log`, `task-147.log`
- Repo steering and CI files at `4e4439da96`: `CLAUDE.md` (299 lines, 18.5 KB), `.github/workflows/build.yml`

Findings ranked by severity:

## 1. Environment and Build Serialization: VBCSCompiler Held `flock /tmp/dotnet.lock`
- **Category:** Tool economy / Information access
- **Observed:** On 2026-12-06 at 08:41 UTC, `bark-video` ran `flock /tmp/dotnet.lock dotnet test ...` without `--disable-build-servers` (`task-66.log`, 0 bytes). Roslyn's persistent `VBCSCompiler` daemon inherited the open lock file descriptor and kept `/tmp/dotnet.lock` locked for 10 minutes after the command exited, stalling `bark-video`, `bark-tutorial`, and `deeper-ach` until `bark-video` diagnosed it and ran `dotnet build-server shutdown` at 08:52 UTC (board message #4).
- **Fix for future lanes:** Put `--disable-build-servers` (and `flock -o` where supported, or `-p:UseSharedCompilation=false`) directly in the lane brief's `RESOURCES` snippet and in a shared wrapper script (for example `scripts/locked-dotnet.sh`), so no worker ever launches persistent build daemons inside `flock` on an 8 GB VM.

## 2. Tool Economy: 260 KB Warning Flood and Multi-Minute `ChaosRunHostTests` Feedback Loop
- **Category:** Tool economy
- **Observed:** In `chaos-keydown`, four separate `dotnet test` invocations (`task-114.log`, `task-132.log`, `task-148.log`, `task-174.log`) each emitted ~260 KB of pre-existing warnings (`xUnit1051`, `xUnit1031`, `CS8604`, `CS0618`) from unrelated files (`BlinkTrainerDecodeTests.cs`, `BrainDrainAudioTests.cs`, `AppUpdaterTests.cs`, `CCP.Core`), hitting the 256 KB log truncation boundary and obscuring the actual test failure lines. In addition, running all 109 `ChaosRunHostTests` took 6 m 11 s (`task-148.log`) to 7 m 12 s (`task-179.log`), and even 2 tests took 3 m 44 s (`task-174.log`), turning two TDD red/green iterations into ~25 minutes of build and test wait time.
- **Fix for future lanes:**
  - Recommend `-p:WarningLevel=0` or `/clp:ErrorsOnly;Summary` during narrow TDD red/green runs (keeping full warnings checked once on the final diff for touched files).
  - Run only the new test method filter (`--filter "FullyQualifiedName~<NewTestMethod>"`) during red/green debugging, and run the full test class filter (`FullyQualifiedName~ChaosRunHostTests`) once at the end and once in verification.
  - Investigate slow wall-clock timers in `ChaosRunHostTests` (as noted in PR #6272 `agy-s20-flake-chaos-timing`) so single-method headless tests complete in seconds rather than 3 to 7 minutes.

## 3. Automated Check Opportunity: Inconsistent `CoreSettings.HasProvider` Guards on Safety Paths
- **Category:** Automated checks / Coding standards
- **Observed:** In `chaos-keydown` (`task-148.log`, `ChaosRunHostTests.cs:2527`), the first post-fix test run failed (`Expected: 0 / Actual: 20` on `PanicKey = "Q"` collision) because `ChaosRunHost.StartToys` and `OnToyKey` gated settings access behind `CoreSettings.HasProvider`, silently dropping `PanicKey`, `PanicKeyEnabled`, and custom toy keys whenever `ServiceProvider` was unseeded. Meanwhile `MainShellWindow.PanicKey.cs`, `ChaosIntroWindow.cs`, and `X11PanicKey.cs` read `CoreSettings.Current` directly.
- **Fix for future lanes:** This is a mechanical pattern check rather than a prose coding-standard rule. Add a lightweight Roslyn analyzer or grep check in CI (`.github/workflows/build.yml`) flagging `CoreSettings.HasProvider` guards in safety/input handlers, or remove unnecessary `HasProvider` gates in favor of `CoreSettings.Current` everywhere so headless tests and early startup behave identically to production.

## 4. Tool Economy: Repeated Git Fetches for Duplicate-PR Checks Across Worktrees
- **Category:** Tool economy / Navigation
- **Observed:** Each worker fetched and diff-checked 8 to 21 open PR branches (`bark-video`: 8, `bark-tutorial`: 9, `deeper-ach`: 14, `chaos-skia`: 21, `chaos-keydown`: 17) even though all worktrees share the same `.git` object database. Providing `pr-map.md` saved `gh pr view` lookups, but workers still repeated overlapping fetches for PRs touching `BarkHead.cs` and `ChaosRunHost.cs`.
- **Fix for future lanes:** During coordinator setup, pre-fetch all PR head branches listed in `pr-map.md` once into local refs (`refs/remotes/origin/...`), so workers inspect local diffs immediately without repeated network fetches.
