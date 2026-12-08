# Lane Retrospective: worker-n14 (2026-12-08)

Retrospective on `worker-n14` (`agy/1208-room-warp-restore`, commits `09b58e461f` -> `0e3d4b8292`, base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`), the slowest and highest-friction worker session in lane `agy19-linux-platform` (~1h48m end-to-end, 15 background tasks, 13 `dotnet` invocations, 1 review round-trip).

## Primary Sources
- Swarm board messages #1, #4, #15, #17, #18, #19, #21.
- Worker task logs under `/home/antigravity/.gemini/jetski/brain/e220671e0a79e63c5eb45c7effdc9e5f/.system_generated/tasks/task-*.log` (`task-12` through `task-198`).
- Repo build/steering files at `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`: `CLAUDE.md` (18.5 KB, 297+ lines), `.github/workflows/build.yml`.

## Findings (Ordered by Severity)

### 1. Tool Economy and Environment: Plain `flock` Deadlocks on MSBuild Build Servers
- **Evidence**: `task-37.log` stalled on `/tmp/dotnet.lock` because plain `flock /tmp/dotnet.lock dotnet ...` left the lock file descriptor open in persistent MSBuild `nodeReuse` / `VBCSCompiler` daemons (board message #4, pid 5410). Later, an orphaned `VBCSCompiler` (pid 16060) consumed ~98% of one CPU core on this 2-CPU VM for 45 minutes while workers were using `--disable-build-servers`.
- **Root cause**: Neither `CLAUDE.md` (`## Build`) nor the lane setup provided a single serialized build wrapper script that closes the lock fd (`flock -o`) and disables persistent build servers (`--disable-build-servers` / `-nr:false`).
- **Recommendation**: Provide a one-line repo or harness helper script (for example `scripts/dotnet-locked.sh`) that runs `flock -o /tmp/dotnet.lock dotnet "$@" --disable-build-servers -clp:ErrorsOnly` (and `--no-restore` once `obj/project.assets.json` exists in that worktree). Point to it in `CLAUDE.md` (`## Build`) instead of repeating raw `flock` flags in every worker brief.

### 2. Tool Economy: Unfiltered `AVLN3001` Build Warning Spam Bloated Worker Context
- **Evidence**: `task-80.log` (380 lines), `task-96.log` (686 lines, >44 KB truncated), and `task-116.log` (686 lines, >149 KB truncated) flooded `worker-n14` with unrelated `Avalonia warning AVLN3001` XAML warnings before the worker added `-clp:ErrorsOnly` in `task-134.log` (dropping output to 8-48 lines).
- **Root cause**: `dotnet test -c Release` emits hundreds of pre-existing XAML warnings on every build unless `-clp:ErrorsOnly` is passed.
- **Recommendation**: Bake `-clp:ErrorsOnly` into the `dotnet-locked.sh` wrapper (or `CLAUDE.md` `## Build`) so workers never waste context tokens reading pre-existing warnings.

### 3. Navigation and Traps: Undocumented Avalonia 12 `SizeToContent` / `HandleResized` Behavior
- **Evidence**: `worker-n14` spent 7 consecutive test cycles (`task-85` through `task-163`, ~40 minutes including lock waits) discovering three undocumented Avalonia 12 layout behaviors: (a) `Window.Show()` writes `BindingPriority.LocalValue` to `WidthProperty`/`HeightProperty` via `HandleResized` even on `SizeToContent` windows, (b) single-axis `SizeToContent.Width`/`Height` snaps back unless temporarily switched to `Manual`, and (c) writing manual-axis pixels after `ClearValue` re-pins the cleared axis.
- **Root cause**: `CLAUDE.md` (`## Traps that compile clean and fail later`, lines 48-62) does not link a reference note for Avalonia 12 window-sizing and `SizeToContent` differences from WPF.
- **Recommendation**: Add a concise entry (or pointer to a short Avalonia layout traps doc) under `## Traps that compile clean and fail later` in `CLAUDE.md` noting `HandleResized` `LocalValue` pinning and `ClearValue` ordering on `SizeToContent` windows.

### 4. Coding Standards (Reviewer Checklist): Stateful Avalonia Workarounds vs Stateless WPF Invariants
- **Evidence**: Both review rejections in this lane came from the same pattern:
  - `N14` (`09b58e461f`, board #17): Avalonia mutated `SizeToContent = Manual` during squeeze (WPF never mutates it), then copied WPF's `WindowState != WindowState.Normal` early-return, leaving `SizeToContent` permanently stuck at `Manual`.
  - `N16` (`fba375941c`, board #7): Avalonia cached `leftAltDown`/`rightAltDown` booleans from `XI_RawKeyPress`/`XI_RawKeyRelease` (WPF queries `Keyboard.IsKeyDown` live), leaving Alt stuck true after a dropped XWayland release.
- **Root cause**: This is a genuine judgement call across WPF/Avalonia parity, best caught at review time rather than by a linter.
- **Recommendation**: Add one rule to the reviewer checklist (`CODING_STANDARDS.md` or verifier brief): whenever an Avalonia port introduces mutable state or a temporary property override that WPF does not have, audit every early-return, focus-loss, and non-Normal window-state exit path to verify the state cannot get stuck.

### 5. Automated Checks: Mechanical Localization Parity and Punctuation Checks
- **Evidence**: On `N40`, both `worker-n40` and `verifier` manually verified all 10 `CCP.Core/Localization/Languages/*.json` files for valid JSON, key parity, LF endings, and plain punctuation.
- **Root cause**: No pre-commit or CI script verifies localization JSON key parity across all 10 language files.
- **Recommendation**: Add a small deterministic test or CI check verifying that all 10 `CCP.Core/Localization/Languages/*.json` files parse cleanly and contain the same key set as `en.json`.

### 6. Parallelism Tuning on 2-CPU Machines
- **Evidence**: Running 3 workers concurrently against a single `flock` lock caused each `worker-n14` iteration to wait behind `worker-n16`, `worker-n40`, and `verifier` Release builds (~3-6 minutes per queued build on 2 CPUs).
- **Recommendation**: On 2-CPU VMs, limit concurrent build-heavy workers to 2 (or pipeline edit + verify in pairs) while keeping `--no-restore` on repeat builds in the same worktree.
