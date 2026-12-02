# Lane Retrospective: Row 2 Worker (agy/s16-bvs-min-loop-fill)

- Date: 2026-12-02
- Target session: Row 2 Worker (`10cf94eb764f7b8d1b6a90f027134661`), chosen as the session with the most friction in lane `agy15-browser-video` (longest wall-clock duration from 12:02 to 14:11 UTC, three stalled zero-byte `flock` logs, and three bugs caught by Verifier 2 on first review before passing on re-verification).
- Primary sources examined:
  - Worker task logs under `/home/antigravity/.gemini/jetski/brain/10cf94eb764f7b8d1b6a90f027134661/.system_generated/tasks/` (`task-75.log` through `task-247.log`).
  - Verifier 2 review findings (`d657907cd61693cb050dfc9ab779ce7a`) and commit history `a9d2f6102` -> `39370c351` -> `7bf782b6b` -> `d65fceb3c`.
  - Repo files as of `CC-Labs-it/Conditioning-Control-Panel@f0a4c8a1b`: `CLAUDE.md` (299 lines) and `.github/workflows/build.yml` (627 lines).

## Candidates for Environment Improvement (Ranked by Severity)

### 1. Automated checks / Build harness: `flock /tmp/dotnet.lock` deadlocks with `VBCSCompiler`
- Evidence: `task-96.log` (12:07 UTC, 0 bytes), `task-129.log` (12:36 UTC, 0 bytes), and `task-152.log` (12:48 UTC, 0 bytes) all stalled waiting on `/tmp/dotnet.lock` because earlier `dotnet test` invocations under `flock` spawned persistent `VBCSCompiler` / MSBuild server daemons that inherited the open lock file descriptor. Row 3 worker (`0f814bc13b0ad5db8b07af713549e2ef`) diagnosed this and switched to `--disable-build-servers`, and the coordinator propagated `env DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 dotnet ... --disable-build-servers` (see [dotnet-lock.md](dotnet-lock.md)).
- Root cause: `CLAUDE.md:87` points at `bash .github/scripts/cloud-test-env.sh dotnet test ...` for cloud images, and swarm prompts recommend `flock /tmp/dotnet.lock dotnet test ...` without disabling build servers.
- Proposed change: Wrap locked dotnet calls in a small repo or harness helper (e.g., `scripts/locked-dotnet.sh` or inside `.github/scripts/cloud-test-env.sh`) that exports `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` and appends `--disable-build-servers` (or runs `flock` in a subshell after closing extra FDs / using `--disable-build-servers` by default). Put that one-line command pointer in the lane brief and `CLAUDE.md`.

### 2. Tool economy: 150 KB to 330 KB of pre-existing compiler warnings per `dotnet test` call
- Evidence: In Row 2 worker's 14 task logs, almost every build emitted 150 KB to 331 KB (`task-113.log`: 151 KB, `task-164.log`: 167 KB, `task-196.log`: 245 KB, `task-247.log`: 331 KB) of pre-existing `CS8601`, `CS8602`, `CS0618`, `CS0105`, and `AVLN3001` warnings from untouched files. This burned worker context and hid new diagnostics.
- Proposed change: Standardize test invocations in swarm briefs and helper scripts on `-v minimal /clp:ErrorsOnly;Summary` (or `--nologo -p:WarningLevel=0` when iterating, with full warnings checked only on touched files in verification). That shrinks each test output from ~250 KB to under 2 KB without hiding failures.

### 3. Navigation / Context pointer: PR history why-comment in `#5336` (`df4629232`) was missed on first pass
- Evidence: On first pass (`7bf782b6b`), Row 2 worker bypassed the `MandatoryVideoScheduler` minimum-duration filter for all non-floating short clips whenever `MandatoryVideoLoopShortClips || MandatoryVideoFillShortWithOthers` was enabled, leaking short clips to LibVLC (which lacks `:input-repeat` on Avalonia). Commit `df4629232` on `#5336` explicitly documented why that filter was retained until playback supports looping on the selected engine, and Verifier 2 caught the regression immediately because the verifier brief explicitly pointed at `df4629232`.
- Proposed change: When a row references a sibling PR to cherry-pick or stack from (`#5336`), include a one-line pointer to every follow-up fix commit on that PR (`fcbb5d609` and `df4629232`) in the worker brief, not only the base commit.

### 4. Coding standards / Review checklist: Edge-case parity checklist for JS player scripts
- Evidence: Verifier 2 caught two WPF parity omissions in Row 2's first pass (`end()` skipping `postTime()` before `{type:'ended'}` vs WPF `player.js:638-646`, and `MandatoryVideoOverlay.Browser.cs` mutating `LengthMs` before checking `len > 0` vs WPF `VideoService.Browser.cs:495-501`). Similarly, Verifier 1 caught a `VideoMetadataCache` timer flush race on `LibVlcAudio.Shared` transitions in Row 1 (`7a731b4dd` -> `e088b7e43`).
- Observation: Having an independent `row-verifier` with fresh context and low context pressure caught 100% of these issues (4 real bugs across Rows 1 and 2) on the first review pass, validating `retro/SKILL.md`'s separation between implementation and review.
- Proposed change: Add two targeted checks to the browser-video verifier checklist: (a) every terminal path (`end`, `fail`, `stop`) matches WPF's exact message sequence and pause/timer teardown; (b) every cached or lazy singleton replacement (`_lengths`, `_browser`) flushes or disposes pending timers before replacement.

### 5. Automated checks: CI coverage of JS and Core tests
- Evidence: Checked `.github/workflows/build.yml:325` as of `f0a4c8a1b`: CI already runs `node --test Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, and lines 47 and 342 run `CCP.Core.Tests`. No unwired test script was missing, which meant every new test added in `BrowserVideoScript.test.mjs` and `BrowserVideoGateTests` runs automatically in CI.
- Gap: There is no automated pre-commit or CI check enforcing the lane's plain-punctuation rule or `docs/avalonia-parity.html` single-row edit invariant; a 10-line verification script in the coordinator/verifier harness would catch punctuation or multi-row ledger edits mechanically in under 1 second.
