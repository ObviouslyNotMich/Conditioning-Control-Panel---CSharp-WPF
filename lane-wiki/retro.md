# Retrospective — Lane `agy-add-b` (`Worker add-5887`)

- **Date:** 2026-11-29
- **Wiki index:** [index.md](index.md) · Related: [lane-plan.md](lane-plan.md), [fork-base.md](fork-base.md), [dotnet-flock.md](dotnet-flock.md), [row-add-5887.md](row-add-5887.md), [row-add-5226.md](row-add-5226.md)
- **Target session:** `Worker add-5887` (`37d3ea2cb8af658bfec8de0b9f8a9326`, ~80 min wall time, 11 background tasks spanning 71.8 min, 1,153,859 bytes output, 4 zero-byte tasks — compared to 3–7 tasks and 0 zero-byte tasks across peer workers on 2026-11-29).
- **Verifier session:** `Verifier add-5887` (`502749f1fef9f1a4257fec078d9be0a0`, 3 background tasks spanning 7.2 min, 318,119 bytes output).
- **Primary code refs inspected on 2026-11-29:**
  - Base branch: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da` (`port/7.2`)
  - PR #5887 START: `CC-Labs-it/Conditioning-Control-Panel@f6ab84ed3` (`origin/avalonia-port/cloud-r72-s12-feat-video-1`, 456 changed lines vs merge-base)
  - Fork source: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@d572621af` atop `769799a8d` (`fork/agy/feat-video-views`, 25 files, `+1103/-91`)
  - Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@140f09298` (16 files, `+123/-22` atop `f6ab84ed3`; 22 files, `+566/-33` = 599 changed lines vs `8e67dba1da`)
- **Primary logs inspected on 2026-11-29:**
  - `/home/antigravity/.gemini/jetski/brain/37d3ea2cb8af658bfec8de0b9f8a9326/.system_generated/tasks/task-{93,107,126,151,164,172,180,189,210,220,230}.log`
  - `/home/antigravity/.gemini/jetski/brain/502749f1fef9f1a4257fec078d9be0a0/.system_generated/tasks/task-{11,12,85}.log`

## Session Timeline (Observed 2026-11-29, UTC)

| Task log | Finished (UTC) | Gap | Size | Outcome |
|---|---:|---:|---:|---|
| Worker `task-93.log` | 10:49:11 | start | 0 B | Silent / interrupted task (no output captured) |
| Worker `task-107.log` | 11:07:05 | +17.9m | 316,889 B | Full restore+build (915 warnings); red test failed (`Test_button_prompts_and_force_resets_stuck_interactions_and_video`, 4/5 passed, 7 s) |
| Worker `task-126.log` | 11:11:47 | +4.7m | 315,060 B | Full rebuild (914 warnings); green test passed (7/7, 8 s) |
| Worker `task-151.log` | 11:20:33 | +8.8m | 302,062 B | Full rebuild (864 warnings); 53-test video run failed `MandatoryVideoFloatingHostTests.AI_play_video_refuses_while_a_floating_run_plays` (`Expected: 1, Actual: 0`) |
| Worker `task-164.log` | 11:21:01 | +0.5m | 0 B | Silent / interrupted task |
| Worker `task-172.log` | 11:33:32 | +12.5m | 1,417 B | `dotnet build-server shutdown`, then `--no-build` isolated re-runs: `AI_play_video_refuses_while_a_floating_run_plays` PASS (1/1, 4 s) and with `VideoFeatureCompletionTests` PASS (6/6, 7 s) |
| Worker `task-180.log` | 11:34:04 | +0.5m | 1,976 B | `--no-build` 53-test re-run failed a *different* test: `MandatoryVideoFloatingHostTests.Joined_blur_uses_its_own_frames_and_panic_releases_it` (`Decoder[0].Stopped == false`) |
| Worker `task-189.log` | 11:34:51 | +0.8m | 0 B | Silent / interrupted task |
| Worker `task-210.log` | 11:55:05 | +20.2m | 251 B | Diff budget check (`insertions: 566 deletions: 33 total: 599`) + `dotnet build-server shutdown` |
| Worker `task-220.log` | 12:00:42 | +5.6m | 216,204 B | `dotnet build-server shutdown` + rebuild (581 warnings) + 23/23 C# PASS (8 s) |
| Worker `task-230.log` | 12:01:00 | +0.3m | 0 B | Silent / interrupted task |
| Verifier `task-11.log` | 12:04:37 | start | 33 B | Manual grep confirmed #5091 prerequisites absent (`NO_SETTINGS_MATCH`, `NO_FILES_MATCH`) |
| Verifier `task-85.log` | 12:07:53 | +3.3m | 248 B | `.github/scripts/core-guards.sh` PASS (434 XAML refs checked) |
| Verifier `task-12.log` | 12:11:47 | +7.2m | 317,838 B | Full rebuild (915 warnings) + 23/23 C# PASS (8 s) + 11/11 Node `BrowserVideoScript.test.mjs` PASS (161 ms) |

---

## Ranked Environment Improvement Candidates

Ordered strictly by severity (impact on wall time, reliability, defect prevention, and context/token budget).

### 1. [Critical — Tool economy] Replace ad-hoc `flock /tmp/dotnet.lock` invocations with a single locked `dotnet` wrapper (`flock -o` + `-p:UseSharedCompilation=false`)

- **Evidence (2026-11-29):** As recorded in [lane-plan.md](lane-plan.md) and [dotnet-flock.md](dotnet-flock.md), initial briefs instructed agents to run plain `flock /tmp/dotnet.lock dotnet test ...`. Without `-o` (`--close`) and `-p:UseSharedCompilation=false`, MSBuild spawned a background `VBCSCompiler` server that inherited the lock FD and held `/tmp/dotnet.lock` for ~10 minutes (confirmed via `lsof /tmp/dotnet.lock` on 2026-11-29). `Worker add-5887` suffered three multi-minute stalls (`+17.9m`, `+12.5m`, `+20.2m`), four zero-byte tasks (`task-93`, `task-164`, `task-189`, `task-230`), and had to issue `dotnet build-server shutdown` manually in three separate tasks (`task-172`, `task-210`, `task-220`). Even after recovery, `Verifier add-5887`'s `task-12.log` took 7.2 min wall time to execute 8 s of C# tests and 161 ms of Node tests.
- **Change:** Put a single wrapper script on `PATH` (e.g., `/home/antigravity/bin/locked-dotnet`) that enforces:
  ```bash
  flock -o /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false
  ```
  and make every lane brief point to `locked-dotnet` as the single source of truth rather than repeating three error-prone flags by hand.

### 2. [High — Automated checks] Fix cross-test singleton leakage in `MandatoryVideoFloatingHostTests` and add a local gate script matching CI's checks

- **Evidence (2026-11-29):** Running the 53-test video filter in `Worker add-5887` failed two *different* pre-existing tests across consecutive runs on identical binaries:
  - `task-151.log` (11:20:33): `MandatoryVideoFloatingHostTests.AI_play_video_refuses_while_a_floating_run_plays` failed (`Assert.Equal`: Expected `1`, Actual `0`).
  - `task-172.log` (11:33:32): that exact test passed alone (1/1) and alongside `VideoFeatureCompletionTests` (6/6).
  - `task-180.log` (11:34:04, `--no-build`): re-running the 53-test filter failed `MandatoryVideoFloatingHostTests.Joined_blur_uses_its_own_frames_and_panic_releases_it` (`Assert.All`: `Decoder[0].Stopped` remained `false`).
  As of `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da` (and `f6ab84ed3`), `Tests/CCP.Avalonia.Tests/AvaloniaTestDispatcherTests.cs:7` disables parallel execution assembly-wide (`[assembly: CollectionBehavior(DisableTestParallelization = true)]`), so the failures reflect leaked process-global state (`CoreEngine.Video`, `MandatoryVideoOverlay.Instance`, `BeatLoop.Time`, `LockCardWindow`, `DispatcherTimer` callbacks) across tests sharing `AvaloniaTestDispatcher`.
  In addition, as of `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da`, the repository has **no local pre-commit or pre-push hook** (`.githooks/`, `.husky/`, `.pre-commit-config.yaml` are all absent), and CI's fast checks in `.github/workflows/build.yml:601-623` (`core-guards.sh`, `test_avalonia_coverage.py`, `test-plan-coverage.sh`, `avalonia_docs.py` single-line ledger check, Node `.test.mjs`/`.test.cjs` runs at `build.yml:322-327`) are not bundled into a single local gate command.
- **Change:**
  1. Audit and reset `MandatoryVideoOverlay.Instance`, `BeatLoop`, and `LockCardWindow` state inside `MandatoryVideoFloatingHostTests.Run` (and add a repeated-run / shuffled-order check in CI for video-host tests so flakes cannot silently block future lanes).
  2. Add one fast local gate script (e.g., `.github/scripts/local-gate.sh`, runnable standalone or via `.githooks/pre-push`) that runs `core-guards.sh`, the `avalonia_docs.py` single-line row check, `test-plan-coverage.sh`, and the relevant Node tests in <5 s.

### 3. [High — Tool economy] Silence the 915 pre-existing build warnings and update `Microsoft.NET.Test.Sdk` (`17.10.0`)

- **Evidence (2026-11-29):** Every full build of `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` at `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da` and `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@140f09298` emitted **915 compiler/analyzer warnings** (~315 KB per run):
  - `Worker add-5887`: `task-107.log` (915 warnings / 941 lines, 316,889 B), `task-126.log` (914 / 926 lines, 315,060 B), `task-151.log` (864 / 888 lines, 302,062 B), `task-220.log` (581 / 597 lines, 216,204 B) — **3,274 warning lines** across 1.15 MB (**99.7%** of total worker task output).
  - `Verifier add-5887`: `task-12.log` (915 warnings / 1,005 lines, 317,838 B — **91.0%** of lines) to confirm 23 C# tests + 11 Node tests.
  - Top warning codes at `140f09298`: `xUnit1051` (260), `CS0618` (199 obsolete `ContentMode`), `AVLN5001` (82), `xUnit2031` (81), `CS8604` (58), `AVLN3001` (49), `xUnit1031` (40) — **381 xUnit v3 analyzer warnings** and **131 Avalonia XAML warnings** alone. Neither `Directory.Build.props` nor `.editorconfig` existed at `8e67dba1da`.
  - Every `dotnet test` run also emitted the `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found ... outdated Microsoft.NET.Test.Sdk` warning because `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj:13` pinned `Microsoft.NET.Test.Sdk` `17.10.0` under .NET 10 SDK.
- **Change:**
  1. In the agent wrapper (`locked-dotnet` above), pass `-clp:ErrorsOnly\;Summary` on `dotnet test` / `dotnet build` so successful/failing runs emit ~1.5 KB instead of ~315 KB (~200× token reduction) while keeping every error and test failure visible.
  2. In the repo, add `.editorconfig` / `Directory.Build.props` to baseline or disable noisy `xUnit1051`/`xUnit2031` diagnostics in test projects and upgrade `Microsoft.NET.Test.Sdk` to a .NET 10-compatible release.

### 4. [Medium-High — Coding standards] Enforce "no empty catch" mechanically in `core-guards.sh` and create a review-only `CODING_STANDARDS.md`

- **Evidence (2026-11-29):**
  - `ConditioningControlPanel/CLAUDE.md:155` (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1da`) mandates: `**No new empty catch.** Use Diag.Swallowed(ex) ... or a typed catch of an expected exception with a // swallow: reason comment on the closing brace.`
  - `Worker add-5887` committed a bare `catch { }` in `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:1405` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@140f09298`: `internal void CloseMessages() { foreach (var w in _messages.ToList()) { try { w.Close(); } catch { } } _messages.Clear(); }`), and `Verifier add-5887` passed the commit without flagging it ([row-add-5887.md](row-add-5887.md)).
  - At `8e67dba1da`, no automated check in `.github/scripts/core-guards.sh` or `Tests/` rejects empty `catch { }` blocks (only `DiagSwallowTests.cs` tests `Diag.Swallowed` behaviour itself), and no `CODING_STANDARDS.md` exists at repo root.
  - Meanwhile, genuine judgement rules that mattered in `add-5887` — preserving unhosted-control testability (`TopLevel.GetTopLevel(this) is Window promptOwner`, fixing a fork regression in `d572621af` that broke `BubbleCountQueueTests.VideoTestNowWaitsForTheBubbleRound`), tracking new test dialogs in `TestErrors` so `PanicSurfaces["video-test-error"]` closes them, and verifying upstream prerequisites before porting — live only in scattered prose or tribal knowledge.
- **Change:**
  1. **Mechanical rule → deterministic check:** Add a ratcheted empty-`catch` guard (rejecting `catch\s*\{\s*\}` without `Diag.Swallowed` or `// swallow:`) to `.github/scripts/core-guards.sh` covering `CCP.Core/` and `CCP.Avalonia/`.
  2. **Judgement rules → review-only `CODING_STANDARDS.md`:** Create `CODING_STANDARDS.md` (loaded by verifiers/reviewers, not implementers) holding cross-file consistency rules: panic-surface registration for modal dialogs, unhosted-control guard conventions for `TopLevel.GetTopLevel(this)`, and 10-language localization key parity.

### 5. [Medium — Navigation] Add targeted navigation pointers for Avalonia/Node tests, the 3.6 MB parity ledger, and fork-base diffs

- **Evidence (2026-11-29):**
  - `CLAUDE.md:11-20` (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1da`) lists `Tests/ConditioningControlPanel.Tests/` and `Tests/CCP.Core.Tests/`, omitting `Tests/CCP.Avalonia.Tests/`, the 8 isolated Avalonia test projects (`Tests/CCP.Avalonia.*.Tests/`), `.github/scripts/avalonia-tests-sharded.sh`, and the Node suites (`Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, etc., wired in `build.yml:322-327`).
  - `docs/avalonia-parity.html` at `8e67dba1da` spans **3,602,567 bytes** across 802 lines; line 532 (`feat-video`) alone is **34,137 bytes** on a single line (`140f09298`). Reading the file directly blows tool output budgets, and wrapping any table row fails CI's `avalonia_docs.py` check (`build.yml:616`).
  - As documented in [fork-base.md](fork-base.md), diffing fork branches against `origin/port/7.2` showed ~3,930 files until the shared parent `769799a8d` was discovered; and both `Worker add-5887` and `Verifier add-5887` (`task-11.log`) had to manually grep `port/7.2` to verify #5091 prerequisites (`MandatoryVideoLoopShortClips`, `MandatoryVideoFillShortWithOthers`, `VideoMinLoop.cs`, `VideoMinFill.cs`).
- **Change:**
  1. Add a 5-line test-and-ledger navigation block to `CLAUDE.md` pointing to `Tests/CCP.Avalonia.Tests/` (with `--filter` and `.github/scripts/avalonia-tests-sharded.sh`), the Node test command from `build.yml:325`, and `.github/scripts/avalonia_docs.py`.
  2. Add a small CLI helper (e.g., `python3 .github/scripts/avalonia_docs.py --row <id>`) so agents inspect or update one parity row without loading 3.6 MB or breaking single-line HTML formatting.
  3. Keep [fork-base.md](fork-base.md) linked in every porting lane brief so workers start from `git diff 769799a8d..fork/agy/<branch>` immediately.

### 6. [Medium — Information access] Capture lock-wait telemetry, non-empty task diagnostics, and a preflight budget/prerequisite report

- **Evidence (2026-11-29):**
  - Four of eleven `Worker add-5887` task logs (`task-93.log`, `task-164.log`, `task-189.log`, `task-230.log`) contained **0 bytes**, and `/home/antigravity/.gemini/jetski/brain/37d3ea2cb8af658bfec8de0b9f8a9326/.system_generated/logs/` did not exist — leaving no record of the command, exit code, or whether those tasks hung on `/tmp/dotnet.lock` or were cancelled.
  - Diagnosing `VBCSCompiler` lock contention required running `lsof /tmp/dotnet.lock` externally ([dotnet-flock.md](dotnet-flock.md)).
  - `Worker add-5887` spent `task-210.log` (after a +20.2m gap) manually summing `git diff --stat` (`566 + 33 = 599`), and `Verifier add-5887` ran `task-11.log` to re-check missing #5091 prerequisites. Similarly, [row-add-5226.md](row-add-5226.md) was discovered to be over the 600-line cap (684 lines at baseline) only after inspection.
- **Change:**
  1. Have `locked-dotnet` log start timestamp, command, lock-acquisition wait duration (printing the holder PID/process via `fuser`/`lsof` if blocked > 5 s), and exit code on every invocation so blocked or cancelled tasks leave a forensic trail.
  2. Run a read-only lane preflight script once per row before dispatching a worker that prints: baseline changed lines vs merge-base, remaining line budget against the 600-line cap, fork commit list (`769799a8d..fork/agy/<branch>`), and any fork-referenced files/settings absent on base.

### 7. [Medium — Global AGENTS.md] Trim always-loaded `CLAUDE.md` files to context pointers and resolve stale/conflicting steering

- **Evidence (2026-11-29):** No user-global `AGENTS.md` / `CLAUDE.md` existed on this VM (`/home/antigravity/AGENTS.md`, `~/.agents/AGENTS.md`, `~/.gemini/AGENTS.md` absent), so always-loaded context load came from `CLAUDE.md` (300 lines, 18.5 KB) and `ConditioningControlPanel/CLAUDE.md` (256 lines, 17.0 KB) — **556 lines / 35.5 KB** combined at `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da` (plus 101 lines in `CONTRIBUTING.md`). Several always-loaded claims contradicted the repo at `8e67dba1da`:
  - **Stale TFM & env var:** `CLAUDE.md:13-19, 68, 84-85` state projects target `net8.0` and require `export DOTNET_ROLL_FORWARD=Major`, whereas every `.csproj` at `8e67dba1da` targets `net10.0` (or `net10.0-windows10.0.19041.0`), matching `.github/workflows/build.yml:34`.
  - **Stale language count:** `CONTRIBUTING.md:41, 80, 89` and `ConditioningControlPanel/CLAUDE.md:55, 104, 198, 200` state **9** language files, whereas `CCP.Core/Localization/Languages/` at `8e67dba1da` holds **10** (`de, en, es, fr, it, ja, ko, pt-BR, ru, zh-CN`) — all 10 were updated in `140f09298`.
  - **Conflicting PR line cap:** `CLAUDE.md:283` sets `≤ ~1,000 changed lines`, conflicting with `CONTRIBUTING.md:72` and `ConditioningControlPanel/CLAUDE.md:32` (**600 changed lines**, the cap that constrained `add-5887` to 599 lines and blocked `add-5226` at 684 lines).
  - **Missing progressive disclosure:** `CLAUDE.md:121-263` inlines 143 lines of WPF-to-Avalonia porting gotchas, icon rules, and file-move procedures into every turn regardless of task type.
  - **Retired sediment:** `ConditioningControlPanel/CLAUDE.md:194` retains a Velopack `"Access denied"` fix although line 255 notes Velopack was retired in v5.8.4.
- **Change:** Following `writing-for-agents/SKILL.md`:
  - Disclose `CLAUDE.md:121-263` into `docs/avalonia-porting-guide.md` behind one sharp context pointer ("When porting a WPF view or moving a file into `CCP.Core`, read `docs/avalonia-porting-guide.md`").
  - Correct the TFM (`net10.0`), drop the obsolete `DOTNET_ROLL_FORWARD=Major` instruction, update the language count to 10 (or reference `CCP.Core/Localization/Languages/*.json` without hardcoding a count), unify the PR line cap in one authoritative place, and delete the retired Velopack entry.

### 8. [Low — No-ops] Remove dead pointers, identity caches, and default-behaviour filler from steering files

- **Evidence (2026-11-29):** At `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da`:
  - `CLAUDE.md:297-299` points to `CONTEXT.md` and `docs/adr/` via `docs/agents/domain.md`, neither of which exists in the repo (actual decisions live in `docs/avalonia-decisions.html`, 247 KB); `docs/agents/domain.md:11` tells agents to "proceed silently" when absent, making those lines a pure no-op on every turn.
  - `CLAUDE.md:293-295` and `docs/agents/triage-labels.md` map all five canonical labels identically to themselves (`needs-triage` → `needs-triage`, etc.) — an identity cache with zero behavioural delta.
  - `CLAUDE.md:233-249` caches a static 183-file / 131,562-LOC UI bucket table in always-loaded context that does not alter per-view porting decisions.
  - `CONTRIBUTING.md:79` ("Follows the surrounding code style"), `ConditioningControlPanel/CLAUDE.md:87-90` ("Debug a Crash: Check `logs/crash.log`, Search for the exception type"), and duplicated `CA1416` notes (`CLAUDE.md:42`, `CONTRIBUTING.md:78`, `ConditioningControlPanel/CLAUDE.md:195`) either restate default model behaviour or duplicate an existing source of truth.
- **Change:** Delete the dead `CONTEXT.md`/`docs/adr/` pointer (or repoint it to `docs/avalonia-decisions.html`), delete the identity label-mapping pointer while labels remain canonical, move the static UI bucket table into `docs/`, and keep `CA1416` documented once in `CLAUDE.md` (backed by the compiler error in `CCP.Core.csproj`).
