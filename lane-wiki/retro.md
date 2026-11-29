# Lane Retrospective: `agy-dares` (`fix-5733` Worker Session)

- On 2026-11-29, conducted a retrospective on the worst-performing worker session in lane `agy-dares`: worker `8e9ee7b2557fe486e137a922a7cef82a` (row `fix-5733`, PR #5733 — Dares Meter Part B), which took ~77 minutes (`~10:42` to `11:59:35 UTC`) and spawned 9 background tasks to land commit `CC-Labs-it/Conditioning-Control-Panel@9f5b56d914f9509dde9f58ae7fe53e15403059f9` (`18 files changed, 500 insertions(+), 205 deletions(-)` vs `ba1e95cef`).
- Secondary evidence inspected on 2026-11-29:
  - Worker `d59ae93ef0d0f3dd7353bd74d979978b` (row `fix-5935`, `CC-Labs-it/Conditioning-Control-Panel@06bdb0b159ee8c78541b5e2aa9aaac9805ef20f7`, 2 tasks) and [fix-5935.md](fix-5935.md) / [fix-5733.md](fix-5733.md).
  - Verifier `fcb6fddb19ee0a3a8493c1851f9cadcc` (row `fix-5733`, 4 tasks against `CC-Labs-it/Conditioning-Control-Panel@9f5b56d914f9509dde9f58ae7fe53e15403059f9`).
  - Steering and guardrail files at `CC-Labs-it/Conditioning-Control-Panel@9f5b56d914f9509dde9f58ae7fe53e15403059f9`: `CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`, `.github/scripts/core-guards.sh`, `.github/scripts/avalonia-tests-sharded.sh`, `.github/workflows/build.yml`, and `.csproj` files.
- Headline finding (2026-11-29): ~58 minutes of the 77-minute `fix-5733` session (~75%) were spent in avoidable infrastructure stalls — ~38 minutes from `flock /tmp/dotnet.lock` leaking its lock fd and stdout/stderr pipes into detached `VBCSCompiler` daemons (10-minute idle timeout), plus `19m21s` from two consecutive silent `CCP.Core.Tests` timeouts (`task-190.log`, `task-196.log`).

---

## Session Timeline Evidence (2026-11-29 UTC)

### Target session: `8e9ee7b2557fe486e137a922a7cef82a` (`fix-5733` worker)

| Log / Event | Start (UTC) | End (UTC) | Duration | Gap Before | Size | Warnings | Outcome |
|---|---|---|---:|---:|---:|---:|---|
| `task-111.log` | `10:47:42` | `10:47:42` | `0s` | — | `0 B` | `0` | Blocked on `/tmp/dotnet.lock` held by `fix-5935/task-27` + `VBCSCompiler`; followed by `6m12s` (`372s`) gap |
| `task-134.log` | `10:53:54` | `10:59:17` | `5m23s` (`323s`) | `372s` | `158 KB` | `418` | Waited ~`4m04s` until `10:57:58`; actual Core restore/build + Red #1 (`1 failed, 9 passed, 392 ms`) took ~`79s` |
| `task-160.log` | `11:01:53` | `11:11:33` | `9m40s` (`580s`) | `156s` | `158 KB` | `418` | Rebuilt Core + Core.Tests; `Passed! 10/10` in `359 ms`, yet stalled to exact `580.45s` boundary |
| `task-166.log` | `11:11:59` | `11:21:40` | `9m41s` (`581s`) | `26s` | `71 KB` | `243` | Starved behind `task-160`'s `VBCSCompiler` lock, then killed mid-compile at `AVLN3001` (`ChaosSlotPickerWindow.axaml`) at `580.44s` |
| `task-170.log` | `11:21:58` | `11:21:58` | `0s` | `18s` | `0 B` | `0` | Starved for `10m05s` (`605s` gap) while `task-166`'s orphaned `VBCSCompiler` held `/tmp/dotnet.lock` |
| `task-176.log` | `11:32:03` | `11:33:29` | `1m26s` (`86s`) | `605s` | `5.6 KB` | `0` | Lock free after 10-min `VBCSCompiler` timeout; incremental Avalonia build + Red #2 (`3 failed, 1 passed, 3 s`) |
| `task-186.log` | `11:34:35` | `11:38:16` | `3m41s` (`221s`) | `66s` | `321 KB` | `931` | Full Core + Avalonia + Avalonia.Tests rebuild; `Passed! 16/16` in `20 s` |
| `task-190.log` | `11:38:42` | `11:48:23` | `9m41s` (`581s`) | `26s` | `143 KB` | `368` | Rebuilt `CCP.Core.Tests`, printed `Starting test execution...`, timed out silently at `580.50s` |
| `task-196.log` | `11:48:40` | `11:58:20` | `9m40s` (`580s`) | `17s` | `262 B` | `0` | Retried `--no-build` `CCP.Core.Tests.dll`, again timed out silently at `580.47s` |
| Fast filtered runs + commit | `11:58:20` | `11:59:35` | `1m15s` | — | — | — | Two short `TestResults/` runs (`11:58:32`, `11:58:47`) passed; committed `9f5b56d91` at `11:59:35` |

### Corroborating sessions (2026-11-29 UTC)

| Session / Log | Start (UTC) | End (UTC) | Duration | Size | Warnings | Key Signal |
|---|---|---|---:|---:|---:|---|
| `d59ae93e/task-27.log` (`fix-5935`) | `10:43:47` | `10:48:40` | `4m53s` (`293s`) | `325 KB` | `939` | Cold restore + Avalonia build (`CCP.Avalonia.Tests.dll` mtime `10:47:44`), `16 passed` in `34 s`; spawned `VBCSCompiler` |
| `d59ae93e/task-40.log` (`fix-5935`) | `10:49:40` | `10:57:58` | `8m18s` (`498s`) | `1.7 KB` | `0` | `--no-build`, `6 passed` in `12.6 s`; acquired lock at `10:57:45` — exactly `601 s` after `task-27` finished compiling at `10:47:44` |
| `fcb6fddb/task-74.log` (verifier) | `12:04:09` | `12:13:49` | `9m40s` (`580s`) | `158 KB` | `418` | `CCP.Core.Tests.dll` mtime `12:05:04`, `56 passed` in `1 s`, yet task stayed open `8m40s` past exit to `580.41s` |
| `fcb6fddb/task-110.log` (verifier) | `12:14:07` | `12:18:23` | `4m16s` (`256s`) | `307 KB` | `882` | `16 passed` in `21 s`; spawned `VBCSCompiler` PID `28590` at `12:15`, still holding `/tmp/dotnet.lock` at `12:23` |

---

## Findings (Ranked by Severity)

### 1. [Severity: Critical | Category: Tool economy] `flock /tmp/dotnet.lock` + `VBCSCompiler` FD inheritance caused ~38 min of lock/pipe stalls

- **Evidence (2026-11-29)**:
  - Live kernel state observed at `2026-11-29 12:23 UTC`: detached `/usr/lib/dotnet/sdk/10.0.115/Roslyn/bincore/VBCSCompiler` (PID `28590`, spawned at `12:15` during verifier `task-110.log`, PPID reparented to `461`) held `/proc/28590/fd/3 -> /tmp/dotnet.lock` (inode `2371802`) AND inherited stdout/stderr pipes (`fd 0/1/2/6/7/8/35 -> pipe:[60216..60218]`). Simultaneously, `/proc/locks` reported `FLOCK ADVISORY WRITE 28486 00:17:2371802 0 EOF` even though PID `28486` had already exited at `12:18:23`.
  - Because `flock /tmp/dotnet.lock` was called without `-o` (`--close`) and `dotnet` was called with default shared compilation enabled (`VBCSCompiler` default `ServerKeepAlive` = `600 s`), every build that spawned a fresh `VBCSCompiler` pinned `/tmp/dotnet.lock` for 10 full minutes after compilation ended and kept task pipes open.
  - Exact 600-second signature confirmed across all three sessions:
    - `fix-5935/task-27.log` finished compiling `CCP.Avalonia.Tests.dll` at `10:47:44`; `fix-5935/task-40.log` (`--no-build`, `12.6 s` actual test time) could not run until `10:57:45` (`+601 s`), finishing at `10:57:58` (`498 s` wall time). Note: [fix-5935.md](fix-5935.md) attributed that wait to `fix-5733`, whereas timestamps show `fix-5935/task-27`'s own `VBCSCompiler` held the lock until `10:57:44` and stalled both `fix-5935/task-40` and `fix-5733/task-134` (`10:53:54 -> 10:57:58`, `4m04s` wait before `79 s` of actual work).
    - In `fix-5733`, the same leak drove `task-111.log` (`0 B`, `6m12s` gap), `task-160.log` (`580.45 s` for a `359 ms` test), `task-166.log` (killed mid-build at `580.44 s`), and `task-170.log` (`0 B`, `10m05s` starvation gap until `task-176.log` at `11:32:03`).
    - In verifier `fcb6fddb/task-74.log`, `CCP.Core.Tests.dll` finished compiling at `12:05:04` and 56 tests passed in `1 s`, yet the task hung to `12:13:49` (`580.41 s`, `8m40s` after `dotnet test` exited).
- **Recommended environment change**:
  - Standardize every worker/verifier `dotnet` invocation on a single wrapper (or lane brief command) that passes both `flock -o` and non-daemon MSBuild/Roslyn flags:
    ```bash
    DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 \
    flock -o -w 120 /tmp/dotnet.lock \
      dotnet test <proj> -c Release -p:UseSharedCompilation=false /nr:false ...
    ```
  - `flock -o` closes the lock fd in the child before `exec` (parent `flock` still holds the lock until `dotnet` exits, so no grandchild daemon can ever inherit `/tmp/dotnet.lock`), while `-p:UseSharedCompilation=false /nr:false` and `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` stop `VBCSCompiler` and MSBuild worker nodes from detaching with inherited stdout/stderr pipes.

---

### 2. [Severity: High | Category: Information access] Silent VSTest timeouts burned `19m21s` (`task-190` + `task-196`), and lack of PR-head pre-flight wasted a full worker cycle on `fix-5935`

- **Evidence (2026-11-29)**:
  - `task-190.log` (`11:38:42 -> 11:48:23`, `581 s`) and `task-196.log` (`11:48:40 -> 11:58:20`, `580 s`) both printed only `Starting test execution, please wait...` and `A total of 1 test files matched the specified pattern.`, then hit the `580 s` cutoff with zero test names emitted.
  - As of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`, `Tests/CCP.Core.Tests/` contained `572` `.cs` test files (`3,821` `[Fact]`/`[Theory]` attributes), the VM had `2` vCPUs and no `~/.cache/ccp-test/vosk` model, and `.github/workflows/build.yml:47` required excluding `BoardTilesTests.A_frame_fits_the_budget` on Linux CI. Because VSTest's default logger buffers passing tests until suite exit and had no hang timeout, `task-190.log` gave the worker zero visibility into whether a test hung or a huge unfiltered slice was crawling — causing an immediate blind retry (`task-196.log`) that burned another `9m40s` before the worker switched to two fast filtered runs (`TestResults/` directories created at `11:58:32` and `11:58:47`).
  - Secondary evidence in `fix-5935`: worker `d59ae93ef0d0f3dd7353bd74d979978b` and verifier `b4f91f79bdd5b275d902b458721a98a1` ran full worktree builds (`326 KB` of logs, `14m11s` task span) only to confirm commit `CC-Labs-it/Conditioning-Control-Panel@d7533f298b21be1355a4a503ae9365578c98bbc0` had already fixed the P2 item on PR head `06bdb0b15`.
- **Recommended environment change**:
  - Always include `--logger "console;verbosity=normal" --blame-hang-timeout 30s --blame-hang-dump-type none` in `dotnet test` invocations so passing/hanging test names stream immediately and any hung test aborts with its exact FQN in 30s instead of 580s.
  - Add a 5-second orchestrator pre-flight check (`git log -n 5 --oneline <pr-head>` + targeted `rg` on the reported symbol/line) before spawning a worktree worker for review-fix rows.

---

### 3. [Severity: High | Category: Tool economy] 94.9% of `fix-5733` build/test log output (`837 KB`) was pre-existing compiler/analyzer warning spam

- **Evidence (2026-11-29)**:
  - Across `8e9ee7b2`'s 9 logs, `2,378` of `2,506` lines (`94.9%`, `837.2 KB`) were pre-existing compiler/analyzer warnings (`task-134`: `418`, `task-160`: `418`, `task-166`: `243`, `task-186`: `931`, `task-190`: `368`). The same ratio held in `fix-5935` (`939/995` lines = `94.4%`, `318.9 KB`) and verifier `fcb6fddb` (`1,300/1,431` lines = `90.8%`, `458.8 KB`) — `1.61 MB` total across one lane.
  - Dominant repeat offenders on `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`: `xUnit1051` (`325` in `CCP.Core.Tests`, `267` in `CCP.Avalonia.Tests`), `CS0618` (`204`), `AVLN5001` (`82`), `xUnit2031` (`81`), `CS8604` (`58`), `AVLN3001` (`49`), `xUnit1031` (`41`).
  - Every `dotnet test` run also emitted `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found... outdated Microsoft.NET.Test.Sdk` because `Tests/CCP.Core.Tests/CCP.Core.Tests.csproj:51` and `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj:13` pinned `Microsoft.NET.Test.Sdk` at `17.10.0` under VSTest `18.0.2`.
  - Worker `8e9ee7b2` also rebuilt `CCP.Core` / `CCP.Core.Tests` from scratch on back-to-back runs without passing `--no-build` on unchanged assemblies (`task-190` recompiled `CCP.Core.Tests` with 368 warnings right after `task-186`).
- **Recommended environment change**:
  - Pass `--nologo /clp:ErrorsOnly;Summary` on routine worker/verifier `dotnet build`/`dotnet test` loops (reducing `321 KB` logs to `<2 KB`), reserving full warning output for explicit warning-audit runs.
  - Upgrade `Microsoft.NET.Test.Sdk` in test `.csproj` files (or set a repo-wide `.editorconfig` / `Directory.Build.props` analyzer severity baseline for `xUnit1051`/`xUnit2031`) so real warnings on touched files stand out.

---

### 4. [Severity: Medium-High | Category: Automated checks] Unwired local guardrails: no git hooks, Linux WPF compile check skipped, and mechanical rules unenforced

- **Evidence (2026-11-29, as of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`)**:
  - **No local git hooks**: `CC-Labs-it/Conditioning-Control-Panel/.git/hooks/` contained only `.sample` files, and neither `.husky/` nor `.githooks/` existed. `.github/scripts/core-guards.sh` (`4 s` in verifier `task-100.log`) only ran when manually remembered.
  - **Linux WPF compile proof existed in docs but was skipped**: `CLAUDE.md:72-74` and `:118` documented compiling the WPF head on Linux via `dotnet build ConditioningControlPanel.sln -c Release -p:EnableWindowsTargeting=true -p:ValidateExecutableReferencesMatchSelfContained=false`, yet neither worker `8e9ee7b2` nor verifier `fcb6fddb` ran it — leaving `ConditioningControlPanel/Services/Dares/DareMeterWpfHost.cs` and `ConditioningControlPanel/App.xaml.cs` to manual visual audit ([fix-5733.md](fix-5733.md)).
  - **Mechanical logging rules unenforced**: `ConditioningControlPanel/CLAUDE.md:155, 157` prohibited bare empty `catch` blocks (requiring `Diag.Swallowed(ex)` — which already existed in `CCP.Core`, e.g., `CCP.Core/Services/Possession/PossessionDirector.cs:141`) and mandated `[Category]` log prefixes. No `.editorconfig` or `core-guards.sh` check enforced either rule, so `9f5b56d91` introduced new bare catches (`CCP.Avalonia/Platform/DareMeterHead.cs:58`, `CCP.Avalonia/App.axaml.cs:2169`, `CCP.Core/Services/Dares/DareMeterHooks.cs:111, 147`) and unprefixed `Log.Debug("Dares ...")` calls without any automated failure.
  - **No duplicate-test-file guard**: Part A (`CC-Labs-it/Conditioning-Control-Panel@c4485b8746`) copied `DareMeterCoreTests.cs` into `Tests/CCP.Core.Tests/` instead of linking `Tests/ConditioningControlPanel.Tests/Dares/DareMeterCoreTests.cs` in `CCP.Core.Tests.csproj`; worker `8e9ee7b2` caught and deduplicated it manually (`-123` lines) to stay under the ~600-line cap.
- **Recommended environment change**:
  - Add two cheap deterministic guards to `.github/scripts/core-guards.sh` (using its existing ratcheted `BASELINE` pattern): (1) reject new bare `catch { ... }` without `Diag.Swallowed` or `// swallow:` in `CCP.Core/` and `CCP.Avalonia/`, and (2) fail if a filename in `Tests/CCP.Core.Tests/` duplicates a file in `Tests/ConditioningControlPanel.Tests/` instead of using `<Compile Include="..." Link="..."/>`.
  - Make `dotnet build ConditioningControlPanel/ConditioningControlPanel.csproj -c Release -p:EnableWindowsTargeting=true -p:ValidateExecutableReferencesMatchSelfContained=false` a required verifier check whenever a diff touches `ConditioningControlPanel/` or `CCP.Core/` public/internal signatures.

---

### 5. [Severity: Medium | Category: Global AGENTS.md] 554 lines (`35.5 KB`) of always-loaded `CLAUDE.md` sprawl, a conflicting PR line cap, and no `CODING_STANDARDS.md`

- **Evidence (2026-11-29, as of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`)**:
  - Root `CLAUDE.md` (`300 lines`, `18,546 bytes`) and `ConditioningControlPanel/CLAUDE.md` (`256 lines`, `16,987 bytes`) totaled `554 lines` (`35.5 KB`) of always-loaded context; no `CODING_STANDARDS.md` existed in the repo.
  - **Contradictory single-source-of-truth**: `CLAUDE.md:283` set a layer cap of `≤ ~1,000 changed lines (rename-aware)`, while `ConditioningControlPanel/CLAUDE.md:40` set `about 600 changed lines`.
  - **Undisclosed branch sprawl**: `CLAUDE.md:121-249` inlined `129 lines` of XAML view-porting rules, FluentIcons migration details, and a historical 183-file UI bucket table that did not apply to headless Core/service ports like `fix-5733`.
  - **Review rules mixed into implementation context**: Logging policy (`ConditioningControlPanel/CLAUDE.md:154-158`) and PR size gates sat inside the WPF `CLAUDE.md` rather than a review-only `CODING_STANDARDS.md`.
- **Recommended environment change** (following `writing-for-agents/SKILL.md` progressive disclosure):
  - Shrink root `CLAUDE.md` to `<80 lines` of core architecture invariants and front-loaded context pointers:
    - `Porting a WPF XAML view to Avalonia (ControlTheme, {loc:Str}, FluentIcons, --render-view) -> docs/agents/avalonia-view-porting.md`
    - `Running Linux builds, Core/Avalonia tests, or WPF compile verification -> docs/agents/linux-test-commands.md`
    - `Reviewing a PR diff (size cap, parity, safety teardown, logging) -> CODING_STANDARDS.md`
  - Pick one authoritative PR size cap (either 600 or 1,000, with explicit scope if stacked-port layers differ from `main` PRs) in one file only.

---

### 6. [Severity: Medium | Category: Coding standards] No `CODING_STANDARDS.md` for the verifier/reviewer agent

- **Evidence (2026-11-29, as of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`)**:
  - Neither the repo nor `/home/antigravity` contained a `CODING_STANDARDS.md`. Verifier `fcb6fddb` had to reconstruct review criteria from the dispatch prompt and scattered `CLAUDE.md` paragraphs, and mechanical catch/log-prefix rules in `ConditioningControlPanel/CLAUDE.md:155-157` were missed in `9f5b56d91`.
- **Recommended environment change**:
  - Keep mechanical rules (bare `catch`, duplicate test filenames, forbidden Core APIs, XAML `clr-namespace`) in `.github/scripts/core-guards.sh` and Roslyn analyzers.
  - Create `CODING_STANDARDS.md` (loaded by verifiers/reviewers, not implementers) for judgement calls only:
    - Safety-stop parity: any Avalonia background timer/camera/overlay host must halt on both `PanicSurfaces.All` and `LockdownService.Current.LockdownDeactivated`, with a test proving late events after stop do not advance state.
    - Cross-assembly move discipline: preserve 100% `git mv` history where possible; isolate WPF/Avalonia differences behind narrow `CCP.Core` host interfaces rather than duplicating service logic.
    - Intentional swallow exceptions: accept a teardown `catch` only when it calls `Diag.Swallowed(ex, "reason")` or carries a typed exception + `// swallow: reason` comment.

---

### 7. [Severity: Medium-Low | Category: Navigation] Hidden cross-file couplings lacked pointers in `CLAUDE.md`

- **Evidence (2026-11-29, as of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`)**:
  - Four structural dependencies touched by `fix-5733` had no navigation pointer in `CLAUDE.md`:
    1. **Panic allowlist lockstep**: adding `"dare-meter"` in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:211` required updating the expected surface set in `Tests/CCP.Avalonia.Tests/PanicSurfacesTests.cs:340`.
    2. **WPF-to-Avalonia runtime seam map**: `CLAUDE.md:125-131` mapped XAML markup, but had no pointer mapping WPF `App.*` hooks (`App.Flash`, `App.Bubbles`, `App.Video`, `App.IsEngineRunning`, `App.IsSessionRunning`) to their Avalonia counterparts (`FlashOverlay.Displayed`, `BubbleOverlay.Popped`, `MandatoryVideoOverlay.Instance`, `BrowserMediaSession.Shared`, `CoreSession.*`, `LockdownService.Current.LockdownDeactivated`).
    3. **Linked Core tests**: `Tests/CCP.Core.Tests/CCP.Core.Tests.csproj` linked `24` files from `Tests/ConditioningControlPanel.Tests/` via `<Compile Include="..." Link="..."/>`, undocumented in `CLAUDE.md` (which led Part A `c4485b8746` to duplicate `DareMeterCoreTests.cs`).
    4. **Linux `dotnet test` invocation**: `CLAUDE.md:67-99` documented `dotnet build` and `--smoke`/`--render-view`, but omitted `--filter` usage for `CCP.Core.Tests` (`3,821` tests + Vosk/BoardTiles caveats in `.github/workflows/build.yml:46-52`) and `.github/scripts/avalonia-tests-sharded.sh`.
- **Recommended environment change**:
  - Add a disclosed `docs/agents/avalonia-seams.md` (runtime/overlay/panic seam map + linked-test convention) and `docs/agents/linux-test-commands.md` (filtered Core/Avalonia test commands, `flock -o` + non-shared-compilation flags, Linux WPF compile check) behind one-line context pointers in root `CLAUDE.md`.

---

### 8. [Severity: Low | Category: No-ops] Stale `.NET 8` / `DOTNET_ROLL_FORWARD=Major` and retired Velopack sediment in `CLAUDE.md` files

- **Evidence (2026-11-29, as of `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`)**:
  - All `22` `.csproj` files across the repo targeted `net10.0` or `net10.0-windows10.0.19041.0`. Yet `CLAUDE.md:13-19, 36, 68, 84-85` still claimed `net8.0` and instructed `export DOTNET_ROLL_FORWARD=Major # SDK 10 host, net8.0 projects` (a no-op under .NET 10 SDK `10.0.115` with `net10.0` targets), and `ConditioningControlPanel/CLAUDE.md:4` still read `.NET 8`.
  - `ConditioningControlPanel/CLAUDE.md:194` retained Velopack `"Access denied"` troubleshooting despite `ConditioningControlPanel/CLAUDE.md:256` stating Velopack was retired in `v5.8.4`.
  - Minor wiki accuracy note (2026-11-29): [fix-5733.md](fix-5733.md) recorded "updated ledger row 218 to `ported`"; in `CC-Labs-it/Conditioning-Control-Panel@9f5b56d91`, the edited ledger entry in `docs/avalonia-main-sync-20261124.html` was **row #151** (located at file line `218`).
- **Recommended environment change**:
  - Delete the `DOTNET_ROLL_FORWARD=Major` instruction and `.NET 8` TFM cache lines from `CLAUDE.md` and `ConditioningControlPanel/CLAUDE.md` (let `.csproj` files be the single source of truth for TFMs), and delete the retired Velopack troubleshooting entry (`ConditioningControlPanel/CLAUDE.md:194`).
