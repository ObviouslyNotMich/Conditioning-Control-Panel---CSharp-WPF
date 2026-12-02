# Retrospective: Worker `s22-winter-core` (`c2dfd8e8db1220c4861c29ac960c6805`)

- **Date:** 2026-12-02 UTC
- **Session reviewed:** Worker `c2dfd8e8db1220c4861c29ac960c6805` (`Worker s22-winter-core`), verified by `74a6cf7c7e9302bfe90c7c903d3c4d6d`
- **Commits:** Base `CC-Labs-it/Conditioning-Control-Panel@8b0c655157` (`agy/base`) -> first attempt `agy/s22-winter-core@a8951ccb2f` (18 files, +751/-17, REQUEST CHANGES) -> verified commit `agy/s22-winter-core@cd0158e19f` (21 files, +553/-20, PASS)
- **Related wiki pages:** [index.md](index.md) · [setup-and-scope.md](setup-and-scope.md) · [s22-winter-core-notes.md](s22-winter-core-notes.md)
- **Primary sources:** `/home/antigravity/.gemini/jetski/brain/c2dfd8e8db1220c4861c29ac960c6805/.system_generated/tasks/task-{86,114,128,132,140,173,180,192}.log`, `/home/antigravity/.gemini/jetski/brain/74a6cf7c7e9302bfe90c7c903d3c4d6d/.system_generated/tasks/task-{12,49,116}.log`, and steering/guardrail files at `agy/s22-winter-core@cd0158e19f` (`CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`, `CONTRIBUTING.md`, `.github/scripts/core-guards.sh`, `.github/workflows/build.yml`).

On 2026-12-02 UTC, every finding below was derived from concrete friction observed in the `s22-winter-core` run and ranked by severity across the remaining winter and main-sync #22 lanes. Changes below target the agent **environment** (wrappers, interfaces, automated checks, review standards, and context pointers), rather than blaming worker execution.

---

## Ranked Improvement Candidates

### 1. [Critical] Build-lock FD leak (`VBCSCompiler`) and stale `--no-build` verification
- **Categories:** Automated checks · Tool economy
- **Evidence (2026-12-02 UTC):**
  - Invoking `flock /tmp/dotnet.lock dotnet ...` without `flock -o` and `--disable-build-servers` allowed Roslyn's persistent `VBCSCompiler` daemon to inherit the lock FD and stall subsequent builds for up to 10 minutes (`task-114.log` finished 0 B at `03:55 UTC`; `task-128.log:1-3` had to shut down the MSBuild server before running).
  - After editing `Tests/CCP.Core.Tests/WinterSeasonTests.cs` in the review-fix pass (`a8951ccb2f` -> `cd0158e19f`), the worker re-ran `WinterSeasonTests` with `--no-build` (`task-192.log:8-14` jumped straight to `Test run for ... CCP.Core.Tests.dll` with zero compile lines), testing the stale pre-edit binary. Verifier `74a6cf7c7e9302bfe90c7c903d3c4d6d` (`task-116.log`) had to force a fresh compile to verify the edited tests.
  - Earlier, `task-86.log:72` hit `error CS0234` (`Services.Season` missing) when `CCP.Core.Tests` compiled before the moved `Season/` files were built in `CCP.Core`.
- **Environment fix (causes, not workarounds):**
  1. Ship a single harness wrapper (e.g., `.github/scripts/locked-dotnet.sh` or VM helper `bin/dotnet-locked`) that always runs:
     ```bash
     flock -o /tmp/dotnet.lock env DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 \
       dotnet "$@" --disable-build-servers -p:UseSharedCompilation=false
     ```
  2. In that wrapper, reject `--no-build` whenever any `.cs`/`.axaml`/`.csproj` under the target project or `CCP.Core/` has a newer mtime than the target DLL (or default verification runs to omit `--no-build` so every edited test assembly compiles before running).

---

### 2. [High] `KillAllAudio` stop-ID registries split across three unrelated files
- **Categories:** Navigation · Automated checks (constrained interface)
- **Evidence (2026-12-02 UTC, `agy/s22-winter-core@a8951ccb2f` -> `@cd0158e19f`):**
  - At `a8951ccb2f`, the worker registered `"winter"` in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:47` (and `Tests/CCP.Avalonia.Tests/PanicSurfacesTests.cs:236`) to mirror WPF `App.KillAllAudio()`, but missed two separate hand-maintained copies in other directories:
    - `CCP.Avalonia/Views/Windows/MainShellWindow.BlinkStop.cs:34-35` (`BlinkStopIds`)
    - `CCP.Avalonia/Platform/RemoteStopPass.cs:11-12` (`RemoteStopIds`)
  - `PanicSurfaces.cs:2-5` at `cd0158e19f` claims *"one list of everything a panic stops, so a new surface is one line here instead of a call remembered in each route"*, which actively conceals `BlinkStopIds` and `RemoteStopIds`.
  - Adding `"winter"` to `BlinkStopIds` then broke `Tests/CCP.Avalonia.Tests/BlinkStopTests.cs:72` (`task-180.log:1279-1285`: `Expected: "blink-trainer", Actual: "winter"`), because that test hardcodes the exact ordered stop list independently of `BlinkStopIds`.
- **Environment fix:**
  1. **Single source of truth (preferred):** Extend `PanicSurfaces.Surface` (`PanicSurfaces.cs:22`) with a `[Flags] StopScopes` field (e.g., `Panic | BlinkStop | RemoteStop`, or a `KillAllAudio` preset flag), and derive `BlinkStopIds` and `RemoteStopIds` directly from `PanicSurfaces.All`. Registering a WPF `KillAllAudio` surface then becomes one edit in one file.
  2. **Navigation pointer (if sets remain separate):** Add an inline comment directly on `PanicSurfaces.cs:24-27` naming `MainShellWindow.BlinkStop.cs` (`BlinkStopIds`), `RemoteStopPass.cs` (`RemoteStopIds`), and `BlinkStopTests.cs:72`, and add a structural parity test in `PanicSurfacesTests.cs` checking that every surface tagged `KillAllAudio` appears in both secondary stop passes.

---

### 3. [High] Mechanical "no new empty catch" rule lacks an automated check and lives only in WPF `ConditioningControlPanel/CLAUDE.md`
- **Categories:** Automated checks · Coding standards
- **Evidence (2026-12-02 UTC, `agy/s22-winter-core@a8951ccb2f` -> `@cd0158e19f`):**
  - WPF's `ConditioningControlPanel/Views/Controls/AppSettings/WinterSettingsCard.xaml.cs:45` contained a bare `catch { }`. Porting it verbatim introduced `catch { }` at `CCP.Avalonia/Views/Controls/AppSettings/WinterSettingsCard.axaml.cs:66` in `a8951ccb2f`, which passed both `dotnet build` and `.github/scripts/core-guards.sh` and was only caught by verifier review (`cd0158e19f` replaced it with `Diag.Swallowed(ex, "WinterSettingsCard.Refresh")`).
  - As of `cd0158e19f`, the logging policy (*"No new empty catch. Use `Diag.Swallowed(ex)`"*) existed solely in `ConditioningControlPanel/CLAUDE.md:155`, which root `CLAUDE.md:3-4` scopes as *"covers the WPF head"*.
  - As of `cd0158e19f`, the repo held 2,386 legacy `catch { }` sites across 691 files (`CCP.Core`: 427, `CCP.Avalonia`: 433, `ConditioningControlPanel`: 1,526), so a blanket whole-repo grep would fail on legacy debt.
- **Environment fix:**
  - This is a **mechanical** violation (fixed syntactic pattern) — build a deterministic check rather than adding another prose reminder:
  - Add **Guard 3 (no new empty catch)** to `.github/scripts/core-guards.sh` (already wired into CI at `.github/workflows/build.yml:605` and run locally in <1 s), using either:
    - a diff-scoped check (`git diff <base>...HEAD -- '*.cs'`) that fails on added lines matching `catch\s*(\([^)]*\))?\s*\{\s*\}` without `// swallow:`, **or**
    - a per-project count ratchet matching `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` (`Baselines/*.count` that fails up and down so counts only move downward).
  - Relocate non-mechanical review rules (judgement calls) into a review-stage `CODING_STANDARDS.md` so implementation context stays lean.

---

### 4. [High] Split ambient stand-down lifecycle in Avalonia + stale Linux WPF compile guidance
- **Categories:** Information access · Navigation · Global `CLAUDE.md`
- **Evidence (2026-12-02 UTC, `agy/s22-winter-core@a8951ccb2f` -> `@cd0158e19f`):**
  - **Fragmented stand-down seam:** In WPF (`ConditioningControlPanel/App.xaml.cs:1418,1429`, `Services/MotionFx.cs:64,97-116`), both `IsSessionRunning` and `IsEngineRunning` feed one `MotionFx.SetShowRunning(...)` -> `PanelQuiet` -> `MotionFx.AmbientChanged` signal. In Avalonia at `cd0158e19f`, `AmbientFxCanvas.Env.AllowAmbientLoops` (`CCP.Avalonia/Controls/AmbientFxCanvas.cs:1468-1469`) omitted `PanelQuiet` and `MotionGateChanged` (`:1398`) fired only from Settings -> Performance. As a result, `s22-winter-core` had to manually hook three separate sites (`AmbientFxCanvas.Env.MotionGateChanged` in `App.axaml.cs:1079`, `OnEngineStarted`/`OnEngineStopped` in `MainShellWindow.StartStop.cs:157,181`, and — missed until review — `Sessions.Started`/`Stopped` in `App.axaml.cs:1504-1505`).
  - **Linux WPF compile gap & stale doc:** Root `CLAUDE.md:65-75` claimed at `cd0158e19f` that *"On Linux, building the Windows head works and is the normal way to verify a change"* (`net8.0-windows` + `-p:EnableWindowsTargeting=true`). In fact, `ConditioningControlPanel/ConditioningControlPanel.csproj:8,11` targeted `net10.0-windows10.0.19041.0` with `<UseWPF>true</UseWPF>`, which cannot execute WPF XAML compilation on Linux. Because `s22-winter-core` edited `ConditioningControlPanel/App.xaml.cs` and `git mv`'d three files out of `ConditioningControlPanel/Services/Season/`, neither worker nor verifier could compile-prove the WPF head locally and had to rely on manual static review until Windows CI (`build.yml:316`).
- **Environment fix:**
  1. **Constrained interface:** Add `PanelQuiet` and single-point engine + session wiring inside `AmbientFxCanvas.Env` (subscribing once to `CoreEngine` + `App.Sessions` and raising `MotionGateChanged`), so downstream lanes (`s22-winter-snowfall`, `s22-winter-hats`, etc.) read one gate and subscribe to one event.
  2. **Information access:** Update `CLAUDE.md` to record the true `net10.0-windows10.0.19041.0` Linux limit and document the sanctioned Windows compile check (`gh workflow run build.yml --ref <branch> -f scope=windows` per `.github/workflows/build.yml:7-13`, or a lightweight Roslyn C# syntax/reference check for touched `ConditioningControlPanel/*.cs` files).

---

### 5. [Medium] Conflicting PR size caps (`1,000` vs `600` vs `200`) and repetitive test-scope boilerplate
- **Categories:** Coding standards · Automated checks · Global `CLAUDE.md`
- **Evidence (2026-12-02 UTC, `agy/s22-winter-core@a8951ccb2f` -> `@cd0158e19f`):**
  - At `cd0158e19f`, three steering files gave three different PR caps:
    - Root `CLAUDE.md:283`: *"≤ ~1,000 changed lines (rename-aware)"*
    - `ConditioningControlPanel/CLAUDE.md:40` and `CONTRIBUTING.md:72`: *"about **600 changed lines**"*
    - `ConditioningControlPanel/CLAUDE.md:27-28`: *"Seam PRs (anything touching both a contractor directory and `ConditioningControlPanel/`): under 200 changed lines"*
  - First commit `a8951ccb2f` landed at 768 changed lines (`+751/-17`) largely because `Tests/CCP.Avalonia.Tests/WinterSettingsCardTests.cs` (294 lines) repeated ~20 lines of `EnsureApp()` + save/restore `CoreSettings.Current` + `try/finally` across 5 tests. Refactoring to one `WinterScope : IDisposable` in `cd0158e19f` cut `WinterSettingsCardTests.cs` from 294 -> 176 lines and `WinterSeasonTests.cs` from 252 -> 167 lines, dropping total diff to 573 lines (`+553/-20`) with zero lost assertions.
- **Environment fix:**
  1. Keep one authoritative PR-size rule (remove the conflicting `1,000` line from `CLAUDE.md:283` and clarify how `git mv` + seam edits count against the 600-line budget).
  2. Add a 3-line check to the worker pre-commit verification command (or advisory line in `core-guards.sh`): `git diff -M --shortstat <base>...HEAD` printing a red warning above 600 changed lines before commit/handoff.
  3. Add a shared `IDisposable` settings/app-host test scope in `Tests/CCP.Avalonia.Tests/` so new test suites reuse one fixture instead of duplicating save/restore blocks.

---

### 6. [Medium] Compiler-warning flood (148–483 KB per run) and `bin/`/`obj/` grep noise
- **Categories:** Tool economy · Information access
- **Evidence (2026-12-02 UTC):**
  - Every `dotnet build` / `dotnet test` run emitted 148 KB to 483 KB of pre-existing warnings (`CS0618`, `CS8604`, `CS0105`, `xUnit1051`, `CA1416`):
    - Worker: `task-128.log` (148 KB), `task-180.log` (469 KB — 1,278 lines of warnings before 1 test failure!), `task-192.log` (230 KB).
    - Verifier: `task-12.log` (483 KB), `task-116.log` (483 KB).
  - In sibling session `94fa3e7fb5405788a9eb0daadaa491c2`, raw `grep -rn` scanned `bin/` and `obj/` artifacts (`task-29.log`: 865 KB; `task-30/38/39.log` polluted with `binary file matches` on `.dll`/`.pdb`).
- **Environment fix:**
  - In the `locked-dotnet.sh` wrapper (Candidate 1), pass `-clp:ErrorsOnly;Summary` (or `--verbosity minimal` + filter warnings outside changed files) for routine test runs, shrinking 480 KB logs to ~25 lines while keeping every error, failure stack trace, and summary intact. Provide a `--warnings-for-diff` flag to check the PR checklist's *"no new build warnings"* strictly against modified files.
  - Prefer `rg` (respects `.gitignore`, skips `bin/`/`obj/`) over raw `grep -r` in agent helper snippets.

---

### 7. [Low-Medium] Steering-file sprawl, stale caches, and misplaced review rules across `CLAUDE.md` files
- **Categories:** Global `CLAUDE.md` · No-ops
- **Evidence (2026-12-02 UTC, `agy/s22-winter-core@cd0158e19f`):**
  - Root `CLAUDE.md` (300 lines, 18.5 KB) + `ConditioningControlPanel/CLAUDE.md` (256 lines, 17.0 KB) put **556 lines (~35.5 KB)** of always-loaded context into every turn.
  - **Stale caches / contradictions** verified at `cd0158e19f`:
    - `CLAUDE.md:13-19,36,68,84-85`: still describes `net8.0` projects and claims `DOTNET_ROLL_FORWARD=Major` is required because no 8.0 runtime exists; all projects (`CCP.Core.csproj:16`, `CCP.Avalonia.csproj:17`, `ConditioningControlPanel.csproj:8`) target `net10.0`.
    - `ConditioningControlPanel/CLAUDE.md:194` documents a Velopack build workaround even though `:255` notes *"Velopack was retired in v5.8.4"*.
    - `ConditioningControlPanel/CLAUDE.md:34` instructs *"Claude sessions: never edit files under the contractor's directories"*, conflicting directly with Avalonia-port sessions working in `CCP.Core/` and `CCP.Avalonia/`.
  - **Sprawl & misplaced reference:** `CLAUDE.md:233-249` embeds a historical 183-file bucket census; `CLAUDE.md:121-232` embeds a 112-line WPF-to-Avalonia porting guide needed only on UI-porting branches; `ConditioningControlPanel/CLAUDE.md:58-116,154-256` embeds release steps, server notes, and review policies alongside implementation context.
  - **No-ops:** Generic prose such as `CONTRIBUTING.md:79` (*"Follows the surrounding code style"*) spends context load without shifting default model behavior.
- **Environment fix (per `writing-for-agents` & `retro/SKILL.md`):**
  1. Compress root `CLAUDE.md` to a ~60–80 line navigation hub: updated `net10.0` project map, exact build/guard commands, and sharp **context pointers** (front-loaded branch triggers, one trigger per branch) to disclosed reference docs (`docs/agents/porting-wpf-views.md`, `docs/agents/moving-to-core.md`, `CODING_STANDARDS.md`).
  2. Create `CODING_STANDARDS.md` (loaded by the review/verifier stage, not implementation) for judgement-based review checks (WPF parity, lifecycle hook completeness, test-fixture hygiene), keeping mechanical rules in `.github/scripts/core-guards.sh`.
  3. Prune retired sediment (Velopack troubleshooting, stale `net8.0` claims, historical bucket census) from always-loaded `CLAUDE.md` files.

---

## Summary Matrix by `retro/SKILL.md` Category

| Category | Key Finding (`2026-12-02 UTC`, `cd0158e19f`) | Primary Lever |
|---|---|---|
| **Automated checks** | No FD-safe build wrapper; no guard for new empty `catch { }`; no `--no-build` staleness guard; no diff-size check | `locked-dotnet.sh` wrapper + Guard 3 in `.github/scripts/core-guards.sh` |
| **Navigation** | `KillAllAudio` IDs duplicated across `PanicSurfaces.cs`, `MainShellWindow.BlinkStop.cs`, `RemoteStopPass.cs`, `BlinkStopTests.cs`; Avalonia ambient stand-down split across 3 hooks | Derive stop subsets from `PanicSurfaces.Surface` flags; unify `PanelQuiet` in `AmbientFxCanvas.Env` |
| **Coding standards** | Logging policy (`Diag.Swallowed`) and PR cap live in WPF `ConditioningControlPanel/CLAUDE.md`; mechanical vs judgement rules mixed | Move mechanical rules to `core-guards.sh`; create review-only `CODING_STANDARDS.md` |
| **Global `CLAUDE.md`** | 556 lines (35.5 KB) across two files; stale `net8.0` & Linux WPF compile claims; conflicting 1,000 vs 600 vs 200 line caps | Trim to ~70-line pointer hub; reconcile single PR cap; disclose porting guide |
| **Tool economy** | 148–483 KB of pre-existing warnings per `dotnet` run; raw `grep -r` scanning `bin/`/`obj/` | `-clp:ErrorsOnly;Summary` in wrapper; prefer `rg` |
| **No-ops** | Retired Velopack notes (`ConditioningControlPanel/CLAUDE.md:194`), one-time 183-file census (`CLAUDE.md:233-249`), generic style truisms | Delete stale sediment and non-behavioral prose |
| **Information access** | Linux cannot compile `net10.0-windows10.0.19041.0` WPF head; edited `ConditioningControlPanel/App.xaml.cs` went uncompiled locally | Document true Linux limit + `build.yml` `scope=windows` dispatch / Roslyn syntax check |
