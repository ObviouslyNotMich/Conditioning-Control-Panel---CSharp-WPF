# Lane Retrospective: Worker s14-deeper-tab-retire (2026-12-01)

Target session: `Worker s14-deeper-tab-retire` (`ab21b9bfd5a87043b841a3a1c2252acd`, commit `391e6d6d1085d3ef348b9226d66bfabb511864bf` on base `ab1886865dc0654fd70e156242bf79562fd8ac83`). Selected as the worst-performing worker session in lane `agy6-shell-nav-billboard-n2`: longest wall-clock duration (~1h44m), hit the shared `flock` deadlock across multiple TDD cycles, and encountered an intermittent pre-existing test flake.

Primary sources reviewed on 2026-12-01:
- Worker and verifier completion reports for all four rows in this lane.
- Live process snapshots (`ps aux`) during the `flock` lock stall.
- `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs:298-318` (commit `ab1886865dc0654fd70e156242bf79562fd8ac83`).
- Repo check scripts in `.github/scripts/` (`core-guards.sh`, `avalonia_docs.py`, `cloud-test-env.sh`) and `CLAUDE.md` (299 lines).

Note on information access: subagent `transcript.jsonl` logs were not materialized under `<appDataDir>/brain/<subagent-id>/.system_generated/logs/` on this VM, so turn-level tool counts were inferred from coordinator messages and process snapshots.

## Ranked Candidates for Environment Improvement

### 1. High (Tool economy / build serialization): Prevent `VBCSCompiler` FD inheritance on `flock /tmp/dotnet.lock`
- **What happened:** The lane prompt and initial worker briefs instructed `flock /tmp/dotnet.lock dotnet test ...`. Without `-o` (`--close`), Roslyn's persistent `VBCSCompiler` server inherited the open lock FD and held `/tmp/dotnet.lock` for ~10 minutes after `dotnet` exited. Multiple workers queued behind an idle build server until `Worker s14-bark-playeyes-alias` (`0f07cf871ba3c339f3dca8aa6870247e`) diagnosed it and ran `dotnet build-server shutdown`.
- **Change:** Put `flock -o /tmp/dotnet.lock dotnet ... --disable-build-servers -p:UseSharedCompilation=false` (or provide a small wrapper script on `PATH`, e.g. `~/bin/dotnet-locked`) in the coordinator setup and every worker/verifier brief from turn 1.

### 2. Medium (Automated checks / test determinism): Stabilize `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle`
- **What happened:** Both `Worker s14-deeper-tab-retire` and `Verifier s14-deeper-tab-retire` (`1f1202ecaeb439b0cc18a16dbdc0632e`) saw an intermittent failure in untouched pre-existing test `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle` at `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs:317` (`Expected: 1, Actual: 0.009974` after `shell.CompleteTabTransition(); time.RenderAt(1);`), which passed on clean reruns. Because `TabTransitionsTests` takes ~2m14s per run on 2 CPUs, each flake costs a full rerun plus triage time.
- **Change:** File a follow-up fix to inspect why `CompleteTabTransition()` leaves an opacity animation fraction (`~0.01`) visible at `time.RenderAt(1)` under CPU contention, and document known flakes in the lane wiki early so workers do not re-investigate them.

### 3. Medium (Tool economy): Reuse worker Release builds in verifiers via `-c Release --no-build`
- **What happened:** `Verifier s14-deeper-hub-stale` (`e02c290caa7c1d82a86540d13c487c3a`) ran `dotnet test` without `-c Release`, causing an extra Debug compilation even though the worker had already built Release in the same worktree. On a 2-CPU VM, a cold compile takes 60-90 s and holds `/tmp/dotnet.lock`.
- **Change:** Specify `-c Release --no-build` (with fallback to `-c Release` only if binaries are missing or stale) in verifier briefs, and verify build timestamp against `HEAD` rather than rebuilding Debug.

### 4. Low (Navigation / git setup): Explicit refspec fetch on single-branch clones
- **What happened:** The pre-mounted clone had `remote.origin.fetch = +refs/heads/main:refs/remotes/origin/main`. A plain `git fetch origin sync/73-linux` updated `FETCH_HEAD` without creating `refs/remotes/origin/sync/73-linux`, which would have broken `origin/sync/73-linux` references in worktree creation and diff commands if not caught during setup.
- **Change:** Standardize lane setup to run `git fetch origin +refs/heads/<START>:refs/remotes/origin/<START> +refs/heads/main:refs/remotes/origin/main` before creating worktrees.

### 5. Low (Automated checks): Wire punctuation and parity-row lint into verifier commands
- **What happened:** Every worker and verifier manually grepped for em/en dashes, exclamation marks, diff line count (<300), and single-row edits in `docs/avalonia-parity.html`. Repo guard scripts (`core-guards.sh`, `avalonia_docs.py --check`) exist and caught no issues, but lane-specific mechanical rules were checked ad hoc.
- **Change:** Run a one-line deterministic shell check in every verifier brief (checking `git diff --shortstat`, non-ASCII dashes/exclamation marks in added comments/docs/commits, and touched `docs/avalonia-parity.html` lines) alongside `avalonia_docs.py --check` and `core-guards.sh`.
