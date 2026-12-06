# Retrospective: agy18-perf-overlays (`worker-a`)

- **Date:** 2026-12-06
- **Target session:** `worker-a` (conversation `16e4809d2824748e241dc1739bb8b551`, branch `agy/s21-perf-overlay-alloc-a`, commits `13979982e8` -> `fa26045ae4`). Chosen because it was the slowest worker session (77 minutes wall time from brief #3 at 00:45 to completion #5 at 02:02, plus a rework round for verifier Must Fix #7).
- **Primary sources inspected:**
  - `worker-a` task logs under `/home/antigravity/.gemini/jetski/brain/16e4809d2824748e241dc1739bb8b551/.system_generated/tasks/` (`task-58.log` through `task-202.log`).
  - Swarm board messages #3, #4, #5, #7, #8, #9, #11 (and corroborating #15 from `worker-b`).
  - Repo guardrails and steering docs at `be9ccf902a`: `CLAUDE.md` (299 lines), `.github/scripts/core-guards.sh`, `.github/workflows/build.yml`.

## Findings (Ordered by Severity)

### 1. [High / Tool Economy and Environment] `flock /tmp/dotnet.lock` leaked into `VBCSCompiler` and stalled `worker-a` for ~35 minutes
- **Evidence:** In `worker-a` task logs, `task-58.log` finished at 08:56, `task-63.log` sat blocked until 09:06 (10 min), `task-87.log` finished at 09:19, `task-96.log` sat blocked until 09:29 (10 min), `task-104.log` stalled at 09:30 (0 bytes), and `task-113.log` did not complete until 09:41. `worker-a` diagnosed the cause in board #4: `flock /tmp/dotnet.lock dotnet test ...` passes the open lock file descriptor to `VBCSCompiler`, which keeps `/tmp/dotnet.lock` held for its 10-minute idle timeout after `dotnet` exits. Once `-p:UseSharedCompilation=false` and `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` were passed into `verifier` and `worker-b`, every subsequent build/test cycle dropped to 3 to 8 minutes (`worker-b` finished its entire row in 35 minutes).
- **Environment fix:** Add a small helper wrapper (or standard lane invocation) such as:
  ```bash
  DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 flock -o /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false
  ```
  Putting `flock -o` (close fd before exec) together with `-p:UseSharedCompilation=false` and `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` prevents both lock leaks and lingering compiler servers on 8 GB VMs. Add a one-line pointer in `CLAUDE.md` under `## Build` for constrained Linux hosts.

### 2. [High / Automated Checks] Mechanical static-retention and test-isolation defects were only caught in review
- **Evidence:**
  - `worker-a` cached `_frameWindow` and `_frameCallback` as `static` fields on `BouncingTextOverlay` (`13979982e8`), pinning closed `BouncingTextOverlayWindow` instances after `Stop()`. `verifier` caught it in #7; `worker-a` moved the fields onto `BouncingTextOverlayWindow` in `fa26045ae4`.
  - `worker-b` wrote `ChaosOverlayAllocTests` mutating `CoreSettings.Current`, `BeatLoop.Time`, and `FlashOverlay._lastPoolTick` without `[Collection(RunsAloneCollection.Name)]`, breaking `FlickerDeckOverlayTests` on 3 of 5 `CCP_TEST_ORDER_SEED` values (`verifier` #15, fixed in `96035be4ba`).
- **Classification:** Both violations are mechanical, not judgement calls. The repo already runs `.github/scripts/core-guards.sh` for cheap grep tripwires that the compiler misses, and `CLAUDE.md` points to it under `## Build`.
- **Environment fix:**
  1. Add two cheap tripwires to `.github/scripts/core-guards.sh`:
     - Flag `static` fields holding `Window`, `Control`, `TopLevel`, or `Action<TimeSpan>` inside `CCP.Avalonia/Views/Overlays/` unless listed in an explicit allowlist.
     - Flag test classes in `Tests/CCP.Avalonia.Tests/` that write `CoreSettings.Current`, `BeatLoop.Time`, or `FlashOverlay` statics without `[Collection(RunsAloneCollection.Name)]`.
  2. In worker briefs (or a test helper script), require running new/modified test classes paired with their neighbor test class under `CCP_TEST_ORDER_SEED=1..3` using `--no-build` before declaring done.

### 3. [Medium / Tool Economy] Repeated `dotnet test` rebuilds dumped ~262 KB of existing warnings per run
- **Evidence:** `worker-a` ran four separate filtered `dotnet test` commands without `--no-build` (`task-135.log`, `task-165.log`, `task-173.log`, `task-179.log`), each emitting ~262 KB (969 pre-existing warnings in `CCP.Avalonia.Tests`) and paying full MSBuild evaluation time. By contrast, `verifier` ran one build plus `--no-build` for extended test suites (#7) and 5-seed order checks (#19) in a fraction of the time and output volume.
- **Environment fix:** Instruct workers to build once per code edit (`dotnet test ... --filter ...`) and pass `--no-build` (and `-v minimal -clp:ErrorsOnly` when iterating) on follow-up test filters against the same build.

### 4. [Low / Coding Standards (Review Checklist)] Cache-safety judgement rules for overlay perf PRs
- **Evidence:** Both `worker-a` and `worker-b` introduced new caches (`HintCache`, `FieldCanvas` pen dictionary, `SteamCanvas` font cache, `FxCache`, `SKRoundRect` clip). All passed review, but only because `verifier` manually checked cache bounds, re-entrancy, detach/re-attach recreation, and shared `SKTypeface`/`SKShader` non-disposal.
- **Environment fix:** Keep these as a compact 4-bullet review checklist (judgement call, belongs in reviewer guidance rather than `CLAUDE.md`):
  1. Every new cache dictionary is domain-bounded or capped.
  2. Static scratch lists holding UI objects clear in `finally` or immediately after iteration.
  3. Shared/static `SKTypeface`, `SKShader`, and `SKColorFilter` are never disposed.
  4. Instance-owned Skia objects are disposed on detach and lazily re-created on re-attach (tested explicitly).
