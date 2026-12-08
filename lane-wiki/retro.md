# Retrospective: Lane agy19-webcam-firstshow (2026-12-08)

Primary target: Worker N41 (`agy/1208-first-show-x11`, conversation `acc2536ae3487141f0f2ca89eaa8ad65`, commits `f6cf776d3d` -> `535b9c6149`), which failed first verification and required a fix and re-verify round.
Cross-worker scope: Verifier N41 (`e9c7e3c847b4af2973b96c6b7db3421e`), Worker N19 (`6bd55f75fc7c26a0b27cecaef0b88ba2`, commit `776b2f4f9d`), Verifier N19 (`eb7e35b03a89b91547f0aa9fc4ee4f1d`), and repo baseline `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`.

## Session Summary (2026-12-08)

- On 2026-12-08, Worker N41 implemented X11 desktop capture blur and Wayland veil preservation in `CC-Labs-it/Conditioning-Control-Panel@f6cf776d3d` (3 files, +287/-11 lines). All 70 filtered Release tests passed on Linux (`acc2536ae3487141f0f2ca89eaa8ad65/.system_generated/tasks/task-114.log`, 19:48:17Z, 1.75 min).
- On 2026-12-08, Verifier N41 rejected `f6cf776d3d` for two defects:
  1. `Tests/CCP.Avalonia.Tests/FirstShowX11CaptureTests.cs` lacked an `OperatingSystem.IsLinux()` skip guard in `WithSession`, which would break the `avalonia-windows` CI shards (`.github/workflows/build.yml:534-568`).
  2. `CCP.Avalonia/Platform/FirstShowCapture.cs` carried an unused `_readX11` field and unused optional `readX11` / `read` parameters alongside the static `ReadX11` delegate seam.
- On 2026-12-08, Worker N41 fixed both defects in `CC-Labs-it/Conditioning-Control-Panel@535b9c6149` (2 files, +32/-29 lines; total diff vs `fc80458e67`: 3 files, +288/-9 lines), re-ran the 70-test suite (`task-140.log`, 20:06:00Z, 1.76 min), and Verifier N41 confirmed PASS (`e9c7e3c847b4af2973b96c6b7db3421e/.system_generated/tasks/task-71.log`, 20:14:21Z, 1 m 37 s).
- On 2026-12-08, across both N41 and N19 (`776b2f4f9d`), two environment issues dominated wall-clock time and log visibility: `flock /tmp/dotnet.lock` lock-fd inheritance by Roslyn `VBCSCompiler` (up to 10-minute stalls, stretching N19 to ~64 minutes wall-clock) and ~650 compiler/analyzer warnings in `Tests/CCP.Avalonia.Tests` truncating every build/test log at the 262 KB buffer limit.

---

## Ranked Environment Improvements (2026-12-08)

### 1. [Critical] Cross-OS Avalonia test portability guardrail and pointer
Categories: **Automated checks**, **Navigation**

- **Evidence (2026-12-08):**
  - `CC-Labs-it/Conditioning-Control-Panel@fc80458e67` runs `Tests/CCP.Avalonia.Tests` in CI on both `ubuntu-latest` (`avalonia-linux`, `.github/workflows/build.yml:467-530`) and `windows-latest` (`avalonia-windows`, `.github/workflows/build.yml:534-568`).
  - `CLAUDE.md:15` at `fc80458e67` labels `CCP.Avalonia/` as `Avalonia head (Linux)`, omits `Tests/CCP.Avalonia.Tests/` from the Architecture tree (`CLAUDE.md:11-20`), and notes only that the WPF test suite (`ConditioningControlPanel.Tests`) cannot execute on Linux (`CLAUDE.md:118-119`).
  - `.github/scripts/core-guards.sh` at `fc80458e67` checks only `CCP.Core/` forbidden APIs and WPF XAML `clr-namespace` prefixes. `.git/hooks/` contains only `.sample` files (no local pre-commit hook).
  - Existing Linux-only tests already follow an unwritten convention (`Assert.SkipUnless(OperatingSystem.IsLinux(), ...)` in `Tests/CCP.Avalonia.Tests/LinuxScreenOcrTests.cs:25` and `OperatingSystem.IsLinux()` checks in `WebKitEnvStartupTests.cs:46,63`), but nothing enforced or pointed to it before Worker N41 committed `f6cf776d3d`.
- **Root cause:** Implementation agents working on a Linux VM saw `CLAUDE.md` describe `CCP.Avalonia` as a Linux head and had no automated guard or pointer warning that `CCP.Avalonia.Tests` also executes on `windows-latest`.
- **Action:**
  1. Add a deterministic check (either a new guard section in `.github/scripts/core-guards.sh` or a source-scan test in `Tests/CCP.Avalonia.Tests/` matching the `IconGuardTests.cs` ratchet pattern) that scans `Tests/CCP.Avalonia.Tests/*.cs` for Linux-only session/platform indicators (`X11`, `Wayland`, `WAYLAND_DISPLAY`, `XDG_SESSION_TYPE`, `V4l2`) and fails if the file lacks an `OperatingSystem.IsLinux()` / `OperatingSystem.IsWindows()` guard or an injected OS seam, with an exact-file baseline ratchet.
  2. Add a repo-managed local pre-commit hook script (e.g., `scripts/install-hooks.sh` running `bash .github/scripts/core-guards.sh`) so mechanical guards run before commit.
  3. Update `CLAUDE.md:15-20` to mark `CCP.Avalonia/` as `Windows + Linux head`, list `Tests/CCP.Avalonia.Tests/`, and add one positive context pointer under Build/Testing: when adding platform-dependent tests in `Tests/CCP.Avalonia.Tests/`, check `.github/workflows/build.yml:534-568` (`avalonia-windows`) and guard Linux-only paths with `Assert.SkipUnless(OperatingSystem.IsLinux(), ...)` (see `Tests/CCP.Avalonia.Tests/LinuxScreenOcrTests.cs:25`).

### 2. [High] Wrapper script for serialized `dotnet` commands to prevent `VBCSCompiler` lock leaks
Categories: **Tool economy**, **Information access**

- **Evidence (2026-12-08):**
  - On the 2-CPU / 8 GB VM, `lane-wiki/lane-setup.md:11` initially instructed workers to serialize builds with `flock /tmp/dotnet.lock dotnet test ...`.
  - Without `-o` and `-p:UseSharedCompilation=false`, the background Roslyn `VBCSCompiler` process inherited `/tmp/dotnet.lock` and held it for up to 10 minutes after `dotnet` exited (`lane-wiki/dotnet-lock.md`).
  - Worker N19 `task-134.log` (19:47:59Z) recorded `PID 19066` (`flock /tmp/dotnet.lock dotnet test ...` started at 19:40) and `PID 20735` (`VBCSCompiler` at 97.4% CPU, 678 MB RSS) holding the build lock. Worker N19 ran `dotnet build-server shutdown` twice (`task-138.log` at 19:48:56Z, `task-189.log` at 20:06:02Z), and Verifier N19 also had to clear an orphaned `VBCSCompiler` lock before its 58 tests completed in 17 s (`eb7e35b03a89b91547f0aa9fc4ee4f1d/.system_generated/tasks/task-65.log`, 20:25:21Z; `lane-wiki/n19-webcam-probe.md:15`).
  - Wall-clock cost: ~64 minutes for Worker N19 (`776b2f4f9d`) and ~60 minutes across 6 build/test tasks for Worker N41 (`f6cf776d3d` -> `535b9c6149`), despite individual filtered runs taking 6-26 s (N19) and 7-105 s (N41).
- **Root cause:** Relying on each agent prompt to remember multiple lock-safety flags (`flock -o`, `-p:UseSharedCompilation=false`, node reuse flags) is fragile across parallel subagents.
- **Action:**
  1. Install a single shared wrapper script in the VM harness (or `scripts/dotnet-locked.sh` in the workspace): `exec env DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 MSBUILDDISABLENODEREUSE=1 flock -o /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false`.
  2. Point worker and verifier prompts at that wrapper as the single command for all `dotnet build` and `dotnet test` calls.

### 3. [High] Eliminate 262 KB warning flood in `CCP.Avalonia.Tests` and streamline build/test output
Categories: **Tool economy**, **Automated checks**, **Information access**

- **Evidence (2026-12-08):**
  - Every `dotnet test` run across all four sessions hit the 262 KB task-log cap and truncated 31 KB to 157 KB of leading output:
    - Worker N41: `task-44.log` (154 KB truncated), `task-101.log` (138 KB truncated), `task-114.log` (44 KB truncated), `task-140.log` (147 KB truncated).
    - Verifier N41: `task-8.log` and `task-71.log` (both 262,113 B, 153,481 B truncated, 644 visible warning lines).
    - Worker N19: `task-98.log`, `task-114.log`, `task-128.log`, `task-161.log`, `task-181.log` (all ~262 KB, 32-157 KB truncated).
    - Verifier N19: `task-65.log` (262,101 B, 148,332 B truncated).
  - In Verifier N41 `task-71.log`, the visible warnings alone were dominated by `xUnit1051` (377), `xUnit2031` (99), `CS0618` (68, obsolete `Bitmap.Save`), `xUnit1031` (48), `CS8604` (10), `CS0067` (7), and `CA1416` (7 in `AppSettingsRefreshTests.cs` and `LaunchSettingsTests.cs`).
  - `CCP.Avalonia/CCP.Avalonia.csproj:23` enforces `<WarningsAsErrors>$(WarningsAsErrors);CA1416</WarningsAsErrors>`, whereas `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` at `fc80458e67` does not.
  - Because `CCP.Avalonia` compiles before `CCP.Avalonia.Tests`, the 644+ test warnings pushed `CCP.Avalonia` diagnostics out of the 262 KB buffer and also buried two new `CS0618` warnings introduced by `FirstShowX11CaptureTests.cs` (`task-101.log` lines referencing `:52` and `:239`).
  - Both Worker N41 (`task-114.log`, `task-140.log`) and Verifier N41 (`task-8.log`, `task-71.log`) recompiled on each test run and executed the 50-test `FirstShowStageTests` (~96 s, with 8 tests taking 4-13 s each) inside every verification pass.
- **Root cause:** Unmanaged warning debt in `Tests/CCP.Avalonia.Tests` turns every build log into a 400 KB stream that truncates useful compiler feedback and wastes tokens on every tool call.
- **Action:**
  1. In `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj`, fix the 7 `CA1416` call sites (`AppSettingsRefreshTests.cs:34,46,100`, `LaunchSettingsTests.cs:25,48,60,74`) and promote `CA1416` to `WarningsAsErrors` to match `CCP.Avalonia.csproj:23`.
  2. Decide explicitly on `xUnit1051`/`xUnit2031`/`xUnit1031` in the test project (either suppress in `CCP.Avalonia.Tests.csproj` if unenforced, or burn down and enable as errors) so build output stays near zero warnings.
  3. Until the warning backlog is cleared, standardize agent build/test commands to build production code cleanly first (`dotnet build CCP.Avalonia/CCP.Avalonia.csproj -c Release -v:m`) and pass `--no-build` on repeated `dotnet test --filter ...` runs (or `/clp:ErrorsOnly;Summary` on test project builds) so logs stay under 5 KB without truncation.

### 4. [Medium] Catch dead seam parameters deterministically and separate review-stage standards
Categories: **Automated checks**, **Coding standards**

- **Evidence (2026-12-08):**
  - In `CC-Labs-it/Conditioning-Control-Panel@f6cf776d3d`, Worker N41 added both a static delegate seam (`FirstShowCapture.ReadX11`) and an unused instance/parameter seam (`_readX11`, `readX11 = null`, `read = null`). Every test used `ReadX11`, leaving the parameter seam dead until Verifier N41 caught it and Worker N41 removed it in `535b9c6149`.
  - As of `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, the repo has no root `.editorconfig`, no `Directory.Build.props`, and no `CODING_STANDARDS.md`.
- **Classification (per `retro/SKILL.md`):**
  - **Mechanical violation (deterministic check):** Unused private fields and unreferenced optional parameters on `internal` members are catchable by Roslyn analyzers (`IDE0052`, `IDE0060`, `CS0414`).
  - **Judgement call (review-stage `CODING_STANDARDS.md`):** Picking one test-seam convention per class that matches neighboring `Platform/` classes and auditing new tests for dual-OS CI behavior require cross-file judgement and belong in the review agent's standards file, not in implementation-time `CLAUDE.md`.
- **Action:**
  1. Add a minimal root `.editorconfig` (or `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` scoped to `IDE0052` and `IDE0060` in `CCP.Avalonia.csproj`) so dead fields and unused parameters fail compilation deterministically.
  2. Create a concise `CODING_STANDARDS.md` (loaded by verifier/review agents, not implementation workers) containing only non-mechanical review checks:
     - Single test-seam mechanism per class matching adjacent `CCP.Avalonia/Platform/` files.
     - Dual-OS portability check for every new or edited test under `Tests/CCP.Avalonia.Tests/` against `.github/workflows/build.yml` (`avalonia-linux` and `avalonia-windows`).

### 5. [Medium] Prune stale facts, no-ops, and XAML-porting sprawl from `CLAUDE.md`
Categories: **Global AGENTS.md**, **No-ops**, **Navigation**

- **Evidence (2026-12-08):**
  - Global `~/.agents/` contains no `AGENTS.md`; all always-loaded steering lives in repo `CLAUDE.md` (300 lines, 18,546 B at `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`) and `ConditioningControlPanel/CLAUDE.md` (255 lines).
  - **Stale facts (active traps):**
    - `CLAUDE.md:13-19` lists every project as `net8.0` / `net8.0-windows`, while all 21 `.csproj` files at `fc80458e67` target `net10.0` or `net10.0-windows10.0.19041.0` (matching `.github/workflows/build.yml:34`).
    - `CLAUDE.md:15` labels `CCP.Avalonia/` as `Avalonia head (Linux)` despite `CCP.Avalonia.csproj:7-8` and `.github/workflows/build.yml:534-568` targeting both Windows and Linux.
  - **No-ops:**
    - `CLAUDE.md:68,84-85` tells every agent to set `export DOTNET_ROLL_FORWARD=Major` for `net8.0` projects on a `.NET 10` SDK; because every project now targets `net10.0`, that instruction does nothing.
    - `CLAUDE.md:299` points at root `CONTEXT.md` and `docs/adr/`, neither of which exists at `fc80458e67` (`docs/agents/domain.md:10` instructs agents to ignore their absence silently).
    - `CLAUDE.md:39-43` and `159-162` duplicate rules already enforced by `CCP.Core.csproj`, `core-guards.sh`, and `IconGuardTests.cs` instead of keeping a single source of truth.
  - **Sprawl (missing progressive disclosure):**
    - `CLAUDE.md:121-250` (130 lines, 43% of the file) contains WPF-to-Avalonia XAML porting recipes, `ControlTheme` gotchas, `IconGlyph` migration rules, and a historical 183-file Bucket A-E table. Backend and platform workers like N19 and N41 pay that context load on every turn without touching any `.axaml` file.
- **Action (applying `writing-for-agents/SKILL.md`):**
  1. Disclose `CLAUDE.md:121-250` into `docs/agents/avalonia-xaml-porting.md` behind one front-loaded context pointer in `CLAUDE.md`: "Porting or editing `.axaml` views, `ControlTheme`s, or icons: read `docs/agents/avalonia-xaml-porting.md`."
  2. Delete the stale `DOTNET_ROLL_FORWARD=Major` no-op (`CLAUDE.md:68,84-85`) and update the project tree (`CLAUDE.md:11-20`) to `net10.0`, dual-OS `CCP.Avalonia/`, and `Tests/CCP.Avalonia.Tests/`.
  3. Remove the `CONTEXT.md` / `docs/adr/` pointer (`CLAUDE.md:297-300`) until those files are created.
  4. Rewrite negative prohibitions ("Do not propose a fork", "Never edit the JSON") as positive target rules only where no automated guard enforces them, cutting `CLAUDE.md` from ~300 lines to ~90-100 lines.

### 6. [Low] Surface existing `xvfb-run` X11 test path for Linux capture/window work
Categories: **Information access**, **Navigation**

- **Evidence (2026-12-08):**
  - Worker N41 verified `FirstShowCapture` X11 behavior through mocked `ReadX11` delegates (`FirstShowX11CaptureTests.cs:95,135,172`); its first test run (`task-86.log`, 19:31:15Z) failed all 5 tests before harness fixes passed 5/5 in 7 s (`task-101.log`, 19:40:03Z).
  - CI already documents a live isolated X11 test pattern using `xvfb-run` in `.github/workflows/build.yml:503-515` (`AwarenessX11ForegroundTests`), and the repo contains `scripts/x11-overlay-probe.sh`, but neither is linked from `CLAUDE.md` or `docs/agents/`.
- **Action:**
  1. Add a single navigation pointer in `CLAUDE.md` (or `docs/agents/platform-testing.md`) linking `.github/workflows/build.yml:503-515` and `scripts/x11-overlay-probe.sh` for workers touching `CCP.Avalonia/Platform/X11*.cs` or desktop capture code.

---

## Category Coverage Checklist (2026-12-08)

| Category | Findings |
|---|---|
| Navigation | #1 (`CLAUDE.md` missing `Tests/CCP.Avalonia.Tests/` and `avalonia-windows` pointer), #5 (dead `CONTEXT.md`/`docs/adr/` pointer), #6 (unlinked `xvfb-run` / `x11-overlay-probe.sh`) |
| Automated checks | #1 (no cross-OS test guard in `core-guards.sh`; no pre-commit hook), #3 (`CA1416` not `WarningsAsErrors` in `CCP.Avalonia.Tests.csproj`), #4 (no `.editorconfig` / `IDE0052`/`IDE0060` enforcement) |
| Coding standards | #4 (create review-stage `CODING_STANDARDS.md` for single-seam consistency and dual-OS test review) |
| Global AGENTS.md | #5 (no global `AGENTS.md`; prune repo `CLAUDE.md` from 300 to ~100 lines via progressive disclosure) |
| Tool economy | #2 (`dotnet-locked.sh` wrapper with `flock -o` and `-p:UseSharedCompilation=false`), #3 (warning flood truncating 262 KB logs; `--no-build` and `/clp:ErrorsOnly;Summary`) |
| No-ops | #5 (`DOTNET_ROLL_FORWARD=Major` on `net10.0`, nonexistent `CONTEXT.md`/`docs/adr/`, duplicated guard prose) |
| Information access | #2 (cross-worker lock visibility), #3 (262 KB truncation hiding `CCP.Avalonia` compiler warnings and new `CS0618` warnings), #6 (offline Windows CI visibility and `xvfb-run` X11 path) |
