# Retrospective: s12-leash-explain-art (2026-11-29)

Retrospective on worker session `72e3bcae3a3801fb18859e7f6143c252` for row `s12-leash-explain-art` (branch `agy/s12-leash-explain-art`, base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, result `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@83b448895a`), plus verifier session `e95ae813bdb55889194d584de31ac07d`. See [setup.md](setup.md) and [s12-leash-explain-art.md](s12-leash-explain-art.md) for environment and row details.

## Session Summary (2026-11-29)

- Wall time for worker `72e3bcae3a3801fb18859e7f6143c252`: about 64 minutes (`16:28:06Z` to `17:31:00Z`) for a 272-line diff (6 files, 260 insertions, 12 deletions).
- Primary sources inspected on 2026-11-29: the 7 worker task logs under `/home/antigravity/.gemini/jetski/brain/72e3bcae3a3801fb18859e7f6143c252/.system_generated/tasks/`, the 2 verifier task logs under `/home/antigravity/.gemini/jetski/brain/e95ae813bdb55889194d584de31ac07d/.system_generated/tasks/`, live `/proc/locks` and `/proc/15344/fd`, `/tmp` build timestamps, `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@83b448895a`, and repo steering and CI files at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.
- Of the 7 worker `dotnet` tasks, 3 hung or timed out at about 9m 41s each (`task-64`: `16:46:04Z` to `16:55:45Z`; `task-83`: `16:58:16Z` to `17:07:56Z`; `task-97`: `17:16:17Z` to `17:25:58Z`), losing ~29 minutes with zero test result.

## Improvement Candidates (Ordered by Severity)

### 1. [Critical | Tool economy] `flock /tmp/dotnet.lock` without `-o` leaks the lock fd to `VBCSCompiler`, causing cascading 10-minute lockouts

- **Evidence (2026-11-29):** After verifier session `e95ae813bdb55889194d584de31ac07d` finished at `17:38:37Z`, `/proc/locks` still showed an active `FLOCK ADVISORY WRITE` lock on inode `655589` (`/tmp/dotnet.lock`). Live inspection of `VBCSCompiler` (PID `15344`, started `17:32Z`, 472 MB RSS) showed `/proc/15344/fd/3 -> /tmp/dotnet.lock`.
- **Root cause:** Running `flock /tmp/dotnet.lock dotnet ...` without `-o` (`--close`) leaves fd 3 open across `exec`. MSBuild spawns Roslyn's shared compiler daemon (`VBCSCompiler`), which inherits fd 3 and stays alive for its default 600-second (10-minute) idle keepalive. Because Linux `flock(2)` locks bind to the open file description rather than the parent process, `/tmp/dotnet.lock` stays locked for 10 full minutes after every compile finishes.
- **Observed cascade in `72e3bcae3a3801fb18859e7f6143c252`:**
  - `task-52` finished compiling around `16:44:13Z`; `task-64` started at `16:46:04Z`, blocked until `/tmp/MSBuildTemp*` started at `16:54Z` (about 10 minutes after `task-52` compiled), and then got cut off mid-build at `16:55:45Z` (9m 41s), spawning a fresh `VBCSCompiler` holding the lock.
  - `task-83` started at `16:58:16Z`, blocked until `17:07Z`, compiled only `CCP.Core`, and timed out at `17:07:56Z` (9m 40s).
  - `task-93` finished compiling around `17:13:35Z` (2m 23s test run ending `17:15:58Z`); `task-97` (`--no-build`) started at `17:16:17Z`, blocked until `17:23Z` (`clr-debug-pipe-12467` and `12494` timestamps match `17:13:35Z` plus 10 minutes), started `vstest`, and timed out at `17:25:58Z` (9m 41s) before the 3m 25s test run could complete.
  - Only `task-105` (`17:26:32Z` to `17:30:33Z`) ran immediately because `task-97` used `--no-build` and did not spawn `VBCSCompiler`.
- **Recommended fix:** Always pass `-o` (`--close`) to `flock` so the child process does not inherit the lock fd (`flock -o /tmp/dotnet.lock ...`). Also pass `--disable-build-servers` (or `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` with `-p:UseSharedCompilation=false -nr:false`) so orphaned 470 MB `VBCSCompiler` daemons do not linger on this 2-CPU, 8 GB VM. Put this in a small wrapper script (such as `/home/antigravity/lane-wiki/dotnet-locked.sh`) and point [setup.md](setup.md) at it as the single command for all `dotnet` calls.

### 2. [High | Tool economy] Repeated `-c Release` rebuilds and unfiltered 932-warning build logs waste wall time and context tokens

- **Evidence (2026-11-29):** Four `dotnet test` logs (`task-38`: 333 KB, 966 lines, 801 warnings; `task-52`: 236 KB, 669 lines, 593 warnings; `task-93`: 317 KB, 893 lines, 750 warnings; verifier `task-9`: 332 KB, 944 lines, 801 warnings) emitted ~1.2 MB of pre-existing compiler and analyzer warnings (`xUnit1051`: 267, `CS0618`: 204, `AVLN5001`: 82, `xUnit2031`: 81, `CS8604`: 58, `AVLN3001`: 49, plus the `VSTEST_ARTIFACTS_DIRECTORY` warning from `Microsoft.NET.Test.Sdk` 17.10.0 in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj:13` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- **Build redundancy:** `task-52` spent 6m 13s total for a 5-second red TDD test run because it triggered a full `-c Release` rebuild. The verifier (`e95ae813bdb55889194d584de31ac07d`, `task-9`) rebuilt `CCP.Core`, `CCP.Avalonia`, and `CCP.Avalonia.Tests` again for 6m 21s (3m 52s build plus 2m 29s test run) on the exact commit `83b448895a` that the worker had just built.
- **Recommended fix:**
  - Add `-v:q -nologo -clp:ErrorsOnly` (or `-clp:ErrorsOnly;Summary`) to the locked `dotnet` wrapper for test runs so 300 KB of unrelated warnings never flood logs or context windows.
  - Separate `dotnet build` from `dotnet test --no-build --filter ...` whenever multiple filtered test suites run against the same build (worker only switched to `--no-build` at `task-97`/`task-105`).
  - Let the verifier run `dotnet test --no-build` when `git status` is clean and the worktree `bin/Release/net10.0/CCP.Avalonia.Tests.dll` is newer than `HEAD`, falling back to a single build only when outputs are stale or missing.

### 3. [High | Information access] Subagent `transcript.jsonl` files were not persisted in this devbox environment

- **Evidence (2026-11-29):** `/home/antigravity/.gemini/jetski/brain/72e3bcae3a3801fb18859e7f6143c252/.system_generated/logs/transcript.jsonl` did not exist, and a search across `/home/antigravity/.gemini/jetski/` found zero `transcript*.jsonl` files for worker `72e3bcae3a3801fb18859e7f6143c252`, verifier `e95ae813bdb55889194d584de31ac07d`, or parent `38f0d1fe-9a4d-4d75-a1fa-7ec13971ded9`. Only `.system_generated/tasks/task-*.log` files were written.
- **Impact:** Retrospective analysis could reconstruct build/test timings and lock failures from task logs and `/proc`, but could not inspect exact tool-call counts, file-search dead ends, or edit retries made by the worker.
- **Recommended fix:** Verify whether the devbox harness writes transcripts to another location or omits them by design. Until transcripts are available, include a short 3-line telemetry block in each worker's completion message (commands run, dead ends hit, files searched) so the chief of staff and retro agent have full visibility.

### 4. [High | Automated checks] `IconGuardTests.Ratchet` omits `$` interpolation on its failure output, hiding offending sites

- **Evidence (2026-11-29, `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`):** In `Tests/CCP.Avalonia.Tests/IconGuardTests.cs:155-162`, the concatenated failure strings on lines 159 and 162 lack `$` interpolation prefixes, so a ratchet failure prints literal `{lines}` or literal `{report}` instead of the offending file paths and line numbers.
- **Impact:** Any agent adding drawn vector art (`Geometry.Parse` / `new Path`) or converting icons gets a blind failure message and must rerun with `ICON_GUARD_DUMP` (expensive on this 2-CPU VM) or grep manually to see which sites tripped the ratchet.
- **Recommended fix:** In an upstream hygiene PR, add `$` to lines 159 and 162 of `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` so ratchet failures immediately print every offending site and per-file count.

### 5. [Medium | Automated checks and coding standards] Mechanical lane checks lack a single local preflight script

- **Evidence (2026-11-29):** At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `.git/hooks/` had only `.sample` templates (no active pre-commit hook). CI (`.github/workflows/build.yml:600-627`) runs `core-guards.sh`, `test_avalonia_coverage.py`, `test-plan-coverage.sh`, and `avalonia_docs.py` (which enforces single-line table rows in `docs/avalonia-parity.html`). Meanwhile, verifier `e95ae813bdb55889194d584de31ac07d` had to author a one-off script (`task-52.log`) to check lane punctuation rules across commit messages, parity text, `IconGuard.allow.txt`, and C# code.
- **Classification:** Plain-punctuation enforcement, diff-size cap (300 lines), single-line `docs/avalonia-parity.html` rows, and `core-guards.sh` are all mechanical checks. Per `retro/SKILL.md`, mechanical rules belong in deterministic checks rather than prose instructions or reviewer judgement.
- **Recommended fix:** Add a fast (under 2 seconds) lane preflight script under `/home/antigravity/lane-wiki/check-lane.sh` that runs `bash .github/scripts/core-guards.sh`, `python3 .github/scripts/avalonia_docs.py` plus the single-line `docs/avalonia-parity.html` check from `build.yml:614-626`, the 300-line `git diff --shortstat` cap, and the plain-punctuation scan on commit messages and added lines. Run it before every commit and handoff.

### 6. [Medium | Steering files and no-ops] Repo `CLAUDE.md` is 299 lines with stale `net8.0` instructions and inline reference that should be disclosed

- **Evidence (2026-11-29, `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`):**
  - **Stale sediment and no-ops:** `CLAUDE.md:13-19, 36, 68, 84-85` states that `CCP.Core`, `CCP.Avalonia`, `CCP.VR`, `CCP.LinuxSmoke`, and test projects target `net8.0` and instructs agents to run `export DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed. At `ab1886865d`, all 20 `.csproj` files already target `net10.0` (or `net10.0-windows10.0.19041.0`), matching `.github/workflows/build.yml:34`. The `DOTNET_ROLL_FORWARD=Major` instruction is a stale no-op.
  - **Context load and missing pointers:** Every session loads all 299 lines (18.5 KB) of `CLAUDE.md`, including branch-specific reference (Bucket A-E UI census at lines 233-249, `ponytail:` stub-restoration history at lines 217-231, Core file-move steps at lines 251-263, and detailed WPF-to-Avalonia traps at lines 121-215). At the same time, the architecture map at lines 11-20 omits `Tests/CCP.Avalonia.Tests/` and `.github/scripts/avalonia-tests-sharded.sh`, and no `CODING_STANDARDS.md` exists to offload review-only rules from implementation context.
- **Recommended fix (upstream steering cleanup):** Delete the stale `net8.0` / `DOTNET_ROLL_FORWARD` lines; disclose branch-specific porting traps, Core-move steps, and UI census into `docs/agents/` behind sharp one-line context pointers in `CLAUDE.md`; add `Tests/CCP.Avalonia.Tests/` and `avalonia-tests-sharded.sh` to the architecture map; move review-only conventions into `CODING_STANDARDS.md`.

### 7. [Medium | Navigation] Duplicated leash explainer motion (`LeashHolderIntro` vs `LeashExplainArt`) and unindexed art-port touchpoints

- **Evidence (2026-11-29, `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@83b448895a`):**
  - `CCP.Avalonia/Views/Controls/Leash/LeashHolderIntro.cs:119-148` and the newly added `CCP.Avalonia/Views/Controls/Leash/LeashExplainArt.cs:58-75` duplicate the same ~30-line `MotionFrame` timeline. Leaving `LeashHolderIntro.cs` untouched preserved `FriendLeashOfferTests` and stayed under the 300-line diff cap, but leaves two diverging implementations of the explainer animation.
  - Implementing `LeashExplainArt` required touching four non-obvious coupled files: `LeashAskCard.cs` (which supplies `LeashExplainWindow.cs:62`), `Tests/CCP.Avalonia.Tests/IconGuard.allow.txt` (D6 art wildcard exemption for `Geometry.Parse` / `new Path`), `docs/avalonia-parity.html:686` (`feat-leash`), and WPF `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainArt.cs` + `LeashExplainCard.cs`.
- **Recommended fix:** File a small follow-up to extract a shared motion helper between `LeashExplainArt` and `LeashHolderIntro` once `FriendLeashOfferTests` expectations are reconciled. For future Avalonia art-port briefs, include explicit context pointers to `IconGuard.allow.txt` (D6 art section) and the target `docs/avalonia-parity.html` row upfront.

### 8. [Low | Coding standards] `LeashExplainArtTests` leaves `SoftwareRender.DevOverride` unpinned for particle-burst assertions

- **Evidence (2026-11-29, `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@83b448895a`):** `Tests/CCP.Avalonia.Tests/LeashExplainArtTests.cs:90` checks `Assert.All(bits, b => Assert.Equal(AmbientFxCanvas.Env.AllowParticles, b.IsVisible))` without pinning `SoftwareRender.DevOverride = false` inside `Run(...)`. If a runner evaluates `AllowParticles` as `false`, that assertion passes without ever proving the burst particles become visible under `MotionLevel.Full`.
- **Relation to repo standards:** `CLAUDE.md:107` explicitly warns against non-failing proofs ("a proof that cannot fail is not a proof").
- **Recommended fix:** Add a review check (in `CODING_STANDARDS.md` or the verifier brief) requiring motion/particle tests to pin and restore `SoftwareRender.DevOverride = false` (or assert `AllowParticles` is `true` in the positive branch) so the visible-particle path is unconditionally tested.
