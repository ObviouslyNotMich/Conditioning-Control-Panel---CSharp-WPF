# Retrospective: Lane `agy-add-a` — Worst Worker Session (`Worker add-5892`)

Recorded 2026-11-29 against `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`) and pushed branch `agy/add-5892` (`5fe7b1171b3c18dedb47cbcbb4fd5f6e8831fefa`).

## Target Session
- **Session**: `Worker add-5892` (`8bf8d900d8f055a6506f4e5b9e314ee9`, Row 1 — `views-deeper-editor-window`, extending PR #5892 `fe1ab5148` from fork commit `2c5090fe2`).
- **Why this session went worst**: Longest wall-clock run (~100 min, 02:43–04:23), hit both the machine-wide `VBCSCompiler` `/tmp/dotnet.lock` 10-minute deadlock (which also caused two 10-minute timeouts on `add-5867` and multiple timeouts on `add-5719`) AND an initial diff-budget overshoot (fork `2c5090fe2` was 850 changed lines; worker had to run an extra tightening pass to land at 593 changed lines vs `8e67dba1da`).
- **Note on primary sources**: Subagent `.jsonl` transcripts were not persisted on disk in this VM; findings are drawn from the coordinator's live process snapshots (`ps aux`), worker/verifier completion reports, `CLAUDE.md`, and `.github/workflows/build.yml` at `8e67dba1da`.

---

## Improvement Candidates (Ordered by Severity)

### 1. [HIGH — Tool Economy & Automated Guardrail] Wrap `dotnet` in a helper script that disables persistent compiler servers and enforces `--no-restore`/`--no-build`
- **What went wrong**: Every worker invoked `flock /tmp/dotnet.lock dotnet test ... -c Release` directly. Without `-p:UseSharedCompilation=false -nr:false`, `dotnet` spawned `VBCSCompiler` and persistent MSBuild nodes that inherited the open `/tmp/dotnet.lock` fd and held it for ~10 minutes after `dotnet test` exited. On a 2-CPU VM, this stalled 3 concurrent workers (`add-5892`, `add-5867`, `add-5719`) and forced manual `dotnet build-server shutdown` intervention (including during `Verifier add-5892`'s run at 12:22, PID 50094).
- **Evidence**:
  - Live `ps aux` at 12:24Z showed `VBCSCompiler` PID 50094 holding the lock after its parent build finished; once all workers switched to `-p:UseSharedCompilation=false -nr:false` and `--no-build` for test re-runs, `add-5878` ran 32 tests in 9 s and `Verifier add-5892` ran 18 tests in 14 s.
  - `.github/workflows/build.yml` (at `8e67dba1da`) runs raw `dotnet build`/`dotnet test` without `UseSharedCompilation=false` (fine in single-job CI, toxic under local `flock` serialization).
- **Recommended environment change**: Ship a tiny wrapper (e.g., `~/bin/locked-dotnet` or `scripts/locked-dotnet-test.sh`) referenced by a single pointer in the lane brief:
  ```bash
  exec flock /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false -nr:false
  ```
  and make `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` default in the VM environment. One mechanical wrapper eliminates the entire deadlock class across all lanes.

### 2. [MEDIUM — Automated Checks] Add a deterministic pre-commit / verifier check for diff-line budget, ledger row scoping, and `"verified"` bans
- **What went wrong**: Both `add-5892` (fork 850 lines -> 593 final) and `add-5894` (draft ~703 lines -> 596 final) spent significant worker turns manually counting and tightening diffs to stay under ~600 changed lines, and every verifier had to manually check `git diff --shortstat`, `.agents/` leakage, single-row `docs/avalonia-parity.html` scoping, and that `"verified"` was never set. Meanwhile, two minor mechanical drifts slipped past workers as non-blocking verifier findings: stale line numbers in `docs/avalonia-parity.html` prose (`add-5892` cited `:3441` instead of `:3477`; `add-5890` cited `:552`/`:576` instead of `:558`/`:579`), and `add-5892` left two stale `ponytail:` / pre-Part-B doc comments (`DeeperEditorWindow.axaml.cs:3091-3101,3473-3474`).
- **Evidence**: Checked `.github/workflows/` at `8e67dba1da`: there is no parity-ledger or diff-budget guardrail script in CI or pre-commit hooks.
- **Recommended environment change**: Provide a single read-only check script (e.g., `scripts/check-row.sh <start-ref> <base-ref> <parity-row-id>`) that mechanically asserts:
  1. `git merge-base --is-ancestor <start-ref> HEAD` (fast-forward)
  2. Total insertions + deletions vs merge-base ≤ 600
  3. Zero `.agents/` paths staged or committed
  4. Only `<parity-row-id>` changed in `docs/avalonia-parity.html`, and its status column is not `"verified"`
  Workers run it once before committing; verifiers run it as step 1 instead of hand-inspecting 4 separate git commands.

### 3. [MEDIUM — Information Access & Tool Economy] Pre-compute fork commit SHAs and PR vs fork diff budgets before dispatching workers
- **What went wrong**: Each fork branch (`fork/agy/...`) had ~3,933 files diffed against `origin/port/7.2` because it was cut from an older merge base (`769799a8d`), while the actual fork work was always a single tip commit (`git show <tip>`). Computing `git log -n 4 --oneline` and `git show --shortstat` once in the coordinator saved every worker from mis-diffing 280k lines against `port/7.2` — AND immediately flagged the two tight-budget rows (`add-5892` and `add-5894`) up front.
- **Recommended environment change**: Standardize this pre-flight step in the lane coordinator checklist so workers always receive the exact fork tip commit SHA (`git show <sha>`) and remaining line budget (`600 - existing_pr_lines`) in their initial brief.

### 4. [LOW — Global `CLAUDE.md` Context Load] Trim or progressively disclose `CLAUDE.md` (299 lines / 18.5 KB)
- **What went wrong**: At `8e67dba1da`, `CLAUDE.md` is 299 lines (~18.5 KB) loaded into every worker/verifier turn, including sections only needed on some branches (`Moving a file into Core`, `Where the art lives`, `Stacked PRs`, `Triage labels`).
- **Recommended environment change**: Keep invariants, build command pointers, and a branch-triggered pointer table in `CLAUDE.md`, and push per-workflow checklists (`Porting a WPF view to Avalonia`, `Moving a file into Core`, `Stacked PRs`) into `docs/` files reached via context pointers per `writing-for-agents`.

### 5. [LOW — Coding Standards / Verifier Scope] Require an explicit `PanicSurfaces` test invocation when a row wires a panic seam
- **What went wrong**: On `add-5894`, `Verifier add-5894` noted (non-blocking) that `ChasterHoverAndClockFxTests` exercised `StopFxForPanic()` indirectly via `tab.IsVisible = false`, whereas `ChasterPressTests` invoked `PanicSurfaces.All.Single(s => s.Id == "chaster-trailer").Stop(null)` directly. By contrast, `add-5892`, `add-5867`, and `add-5878` all asserted direct `PanicSurfaces` stop calls and captured crisp pre-fix RED failures.
- **Recommended environment change**: Add one line to the verifier checklist: when a row adds or extends a `PanicSurfaces` callback, verify at least one test invokes `PanicSurfaces.StopAll(...)` or `PanicSurfaces.All.Single(...).Stop(...)` directly against the new state.
