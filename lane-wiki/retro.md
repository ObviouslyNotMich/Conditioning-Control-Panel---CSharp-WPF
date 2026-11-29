# Retrospective — Lane `agy-recut` (`Worker recut-5724`)

- **Date**: 2026-11-29
- **Target session**: `Worker recut-5724` (conversation `22c670a5c0d4020725d69d3f11fd6f16`) contrasted with `Verifier recut-5724` (conversation `6a8fdb36166119f09286c50e6ec5ef9a`)
- **Base commit**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`8e67dba1d`, `port/7.2`)
- **Row commits**: first pass `f6786175` (589 changed lines, verified FAIL) -> second pass `c5e575fb` (582 changed lines, verified PASS, 75/75 targeted tests)
- **Related pages**: [setup.md](setup.md), [recut-5724.md](recut-5724.md)
- **Primary sources inspected**:
  - Task logs under `/home/antigravity/.gemini/jetski/brain/22c670a5c0d4020725d69d3f11fd6f16/.system_generated/tasks/` (`task-81.log` through `task-230.log`) and `6a8fdb36166119f09286c50e6ec5ef9a/.system_generated/tasks/` (`task-8.log`, `task-9.log`, `task-98.log`, `task-99.log`)
  - Lane agent specs: `47fd9360-f1bb-484f-a32f-3e5c8c0a51b9/.agents/agents/row-worker/agent.md` and `row-verifier/agent.md`
  - Repo steering & scripts at `CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`: `CLAUDE.md`, `.github/scripts/core-guards.sh`, `.github/scripts/cloud-test-env.sh`, `.github/scripts/avalonia-tests-sharded.sh`, `.github/scripts/avalonia_docs.py`, `.github/workflows/build.yml`
  - Git diffs `8e67dba1d..f6786175` and `f6786175..c5e575fb` in `/home/antigravity/worktrees/recut-5724`

## Session Timeline (2026-11-29)

- **10:41–11:35 (~54 min lost to lock contention)**: `Worker recut-5724` hit three 0-byte stalled runs (`task-81.log` @ 10:47:23, `task-99.log` @ 10:58:57, `task-129.log` @ 11:15:47) while `VBCSCompiler` spawned by concurrent worker `recut-5108` (`5e6106c9`) held `/tmp/dotnet.lock`, requiring two manual `dotnet build-server shutdown` recoveries (`task-105.log` @ 11:13:12, `task-141.log` @ 11:35:39).
- **11:35–11:48 (~13 min productive first pass + 1 wasted rerun)**: Red TDD (`task-153.log`, 5 failed / 6 passed @ 11:39:04) -> green implementation hit pre-existing `libvlc` failure (`task-169.log`, 72 passed / 1 failed @ 11:43:47) -> full rebuild+rerun excluding `Zero_gain_flash...` (`task-189.log`, 72/72 passed @ 11:48:32) -> committed `f6786175` @ 11:48:53.
- **11:50–11:54 (Verifier pass 1 -> FAIL)**: `Verifier` ran guards (`task-8.log`) and 72/72 passing tests (`task-9.log`), yet caught the `FlashOverlay.StopOwned` owned-burst isolation and off-UI-thread cancel race via static review of `f6786175` against connected code.
- **11:57–12:04 (~7 min second pass -> PASS)**: `Worker recut-5724` wrote 3 failing regression cases (`task-217.log`, 3 failed / 3 passed @ 11:59:38), tracked `_announceOwner` under `BurstGate`, passed guards (`task-229.log`) and 75/75 tests (`task-230.log` @ 12:04:04), and committed `c5e575fb` @ 12:04:13. `Verifier` confirmed PASS (`task-98.log`, `task-99.log` @ 12:08:48).

---

## Ranked Findings (Highest to Lowest Severity)

### 1. [Critical] Automated checks — Broken lock invocation, inconsistent `libvlc` test skip guard, and unwired local gate

1. **Broken `flock` command encoded in worker/verifier specs caused ~48 minutes of stalls.**
   - *Evidence (2026-11-29)*: Both `row-worker/agent.md:31` and `row-verifier/agent.md:30` prescribed `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`) and without `--disable-build-servers -p:UseSharedCompilation=false`. Background `VBCSCompiler` daemons inherited the open lock FD across worktrees, stalling `task-81.log`, `task-99.log`, and `task-129.log`.
   - *Environment change*: Provide one executable helper (e.g., extend `.github/scripts/cloud-test-env.sh` or add a lane wrapper script) that always runs `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers -p:UseSharedCompilation=false`, and update `row-worker/agent.md` and `row-verifier/agent.md` to call that single script.

2. **`FlashVoiceTests` violates the repo's own `libvlc` skip contract, wasting a full 4m45s rebuild+rerun.**
   - *Evidence (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`, `task-169.log` -> `task-189.log`)*: Twelve native-VLC test files in `Tests/CCP.Avalonia.Tests/` (`BubbleCountNativeTeardownTests.cs:211`, `BubbleCountGameTests.cs:56-58`, `MandatoryVideoOverlayTests.cs:138,452`, `BillboardShowcaseTests.cs:135`, `DeeperParseNativeTests.cs:27`, etc.) catch missing `libvlc` and call `Assert.Skip(...)` off-CI while throwing on Linux CI (where `.github/workflows/build.yml:74,170,463` installs `libvlc-dev vlc-plugin-base`). In contrast, `Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs:336-338` unconditionally rethrew (`catch { Directory.Delete(dir, true); throw; }`), failing `Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration` on a VM without `libvlc.so` and forcing `Worker recut-5724` into a second build+test pass (`task-189.log`).
   - *Environment change*: Replace ad-hoc `try { new LibVlcAudio(...) } catch` blocks with a shared `Tests/Shared/LibVlcTestGuard` helper (throw when `OperatingSystem.IsLinux() && Environment.GetEnvironmentVariable("CI") == "true"`, otherwise `Assert.Skip`), migrate `FlashVoiceTests.cs:336-338` onto it, and optionally pre-install `libvlc-dev vlc-plugin-base` in cloud VM provisioning when testing audio rows.

3. **Missing local pre-commit hook and missing `bin/gate` script referenced by CI scripts.**
   - *Evidence (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`)*: Neither `.githooks/` nor `.husky/` existed in the repo, and `.github/scripts/avalonia-tests-sharded.sh:14` cited `bin/gate`, which did not exist on `8e67dba1d`. Both `Worker recut-5724` (`task-229.log`) and `Verifier` (`task-8.log`, `task-98.log`) had to manually chain `python3 .github/scripts/avalonia_docs.py` and `bash .github/scripts/core-guards.sh`.
   - *Environment change*: Add a single local check entry point (e.g., `.github/scripts/local-gate.sh` or restore `bin/gate`) running `core-guards.sh`, `avalonia_docs.py`, and targeted tests, and wire a lightweight pre-commit hook for the fast (<1 s) guards.

---

### 2. [High] Information access — Missing subagent transcripts and silent lock stalls

1. **Subagent transcripts were not written where the harness documented them.**
   - *Evidence (2026-11-29)*: The runtime instructions pointed to `/home/antigravity/.gemini/jetski/brain/<conversation-id>/.system_generated/logs/transcript.jsonl`, but on 2026-11-29 neither `22c670a5c0d4020725d69d3f11fd6f16` nor `6a8fdb36166119f09286c50e6ec5ef9a` contained a `.system_generated/logs/` directory; only `.system_generated/tasks/task-*.log` existed on disk. Retrospection and post-mortems therefore lacked tool-call traces, command strings for the three 0-byte stalled tasks, and token/read counts.
   - *Environment change*: Fix transcript persistence (or log subagent command lines + exit codes into `.system_generated/tasks/index.jsonl`) so retros can inspect exact commands and file-read patterns without reverse-engineering stdout logs.

2. **`flock` stalls produced 0-byte logs with zero owner diagnostics.**
   - *Evidence (`task-81.log`, `task-99.log`, `task-129.log`)*: Blocking on `/tmp/dotnet.lock` yielded empty files with no indication of which process or worktree held the lock, turning a 5-second `lsof /tmp/dotnet.lock` check into ~48 minutes of blind retries.
   - *Environment change*: Wrap `flock -o` with a bounded wait (e.g., `flock -o -w 30 /tmp/dotnet.lock` retry loop) that logs the current lock metadata (`/tmp/dotnet.lock.owner`: PID, worktree, start UTC, command) whenever a worker waits >30 s.

---

### 3. [High] Coding standards — Missing `CODING_STANDARDS.md` for scoped-cancel invariants and a line-cap rule that distorted test formatting

1. **No `CODING_STANDARDS.md` captured the scoped-cancel ownership rule that `Verifier` had to enforce from scratch.**
   - *Evidence (`f6786175` vs `c5e575fb`, `FlashOverlay.cs:70-79,763-795`, `DeeperFlashCleanupTests.cs:90-149`)*: In `f6786175`, all 72 tests passed (`task-9.log`), yet `FlashOverlay.StopOwned(owner)` fired global `Stopped?.Invoke()` whenever `_burstOwner == owner` or any `Active`/`Exiting` window matched `owner` — cancelling another burst's announcement during load or while an owned window remained active, and racing off the UI thread after `FinishOwnedBurst` cleared `_burstOwner`. `Verifier` (`6a8fdb36`) caught this by static review and forced `_announceOwner` tracking under `BurstGate` in `c5e575fb`. As of `CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`, the repo had no `CODING_STANDARDS.md`; only a one-line prompt note in `row-verifier/agent.md:26` ("one lock, one hook, one cancel path") existed.
   - *Environment change*: Create `CODING_STANDARDS.md` (read at review time, keeping implementation context clean) with explicit judgement-call rules:
     - **Explicit ownership on shared cancel seams**: A scoped stop (`StopOwned`, `CancelSpeech`) must gate shared side-effects (`Stopped`, `AboutToDisplay`, bubble teardown) on explicit owner state recorded under the same lock (`BurstGate`), never inferred from unrelated lifecycle state (`_burstOwner`, `Active` windows).
     - **Three-mode boundary proof for scoped stops**: Every scoped-stop change requires regression tests for (a) stop before announce/during load, (b) stop while an unowned/other-owner artifact is active, and (c) off-UI-thread stop after burst handoff.

2. **The hard `~600 changed lines` diff cap induced vertical code-golfing in tests.**
   - *Evidence (`git diff f6786175 c5e575fb`)*: First pass `f6786175` stood at 589 changed lines (`+517/-72`). To add +9 lines in `FlashOverlay.cs` and +12 lines of regression coverage in `DeeperFlashCleanupTests.cs` without exceeding `row-worker/agent.md:28`'s `~600` cap, `Worker recut-5724` compressed `Tests/CCP.Avalonia.Tests/FlashCuesTests.cs` by 28 lines (`112 -> 84`) and packed multiple C# statements and `[InlineData]` attributes onto single lines (`FlashOverlay.OverlaysAvailable = () => true; FlashOverlay.Present = (_, _, _) => true;`, `if (scenario == "empty") { Assert.Equal(0, announcements); Assert.False(FlashOverlay.IsBusy); return; }`) to finish at 582 changed lines in `c5e575fb`.
   - *Environment change*: Scope the line budget in `row-worker/agent.md:28` to **production lines** (or exclude test formatting), and enforce formatting mechanically on touched files (`dotnet format whitespace --verify-no-changes --include ...`) rather than relying on reviewers to catch compressed test lines.

---

### 4. [Medium-High] Tool economy — 2.4 MB of repetitive build warnings, redundant rebuilds, and binary `grep` hits

1. **Every `dotnet test` run dumped 869–920 pre-existing warnings (~306–320 KB).**
   - *Evidence (`task-105.log`, `task-153.log`, `task-169.log`, `task-189.log`, `task-217.log`, `task-230.log`, `task-9.log`, `task-99.log`)*: Each build of `CCP.Avalonia.Tests` emitted 869–920 warnings (`xUnit1051`: 260, `CS0618`: 194–204, `AVLN5001`: 82, `xUnit2031`: 81, `AVLN3001`: 49, `xUnit1031`: 40, `CS8604`: 31–58, `CS0105`: 23) — ~2.4 MB (~7,100 lines) across the 8 completed runs for ~80 lines of actual VSTest output.
   - *Environment change*: Add `-clp:ErrorsOnly;Summary` to the serialized test wrapper command so build errors remain loud while pre-existing warnings drop out of agent tool output (>95% log reduction).

2. **Filter-only reruns rebuilt the entire dependency graph instead of passing `--no-build`.**
   - *Evidence (`task-169.log` @ 11:43:47 -> `task-189.log` @ 11:48:32)*: After `task-169` passed 72/73 tests and failed only on `libvlc`, re-running with an exclusion filter required zero compilation, yet omitting `--no-build` spent ~4m24s rebuilding before a 21 s test execution.
   - *Environment change*: Document the two-step loop in `row-worker/agent.md` and `row-verifier/agent.md`: build once, then use `--no-build` when iterating `--filter` expressions or re-running unchanged code.

3. **Unfiltered `grep -rn` scanned build artifacts (`task-211.log`).**
   - *Evidence (`task-211.log`)*: Searching for `FlashOwner` matched 7 binary `.dll` files under `CCP.Avalonia/bin/`, `CCP.Avalonia/obj/`, and `Tests/CCP.Avalonia.Tests/bin|obj/`.
   - *Environment change*: Prefer `rg` or `git grep` in worker guidance (both exclude `bin/`/`obj/` automatically via `.gitignore`).

---

### 5. [Medium] Global AGENTS / `CLAUDE.md` — Always-loaded bloat violating progressive disclosure

- *Evidence (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`)*: Root `CLAUDE.md` is 300 lines (18.5 KB) and `ConditioningControlPanel/CLAUDE.md` is 255 lines (17.0 KB). Every agent turn paid context load for:
  - **96 lines of XAML-porting reference (`CLAUDE.md:121-216`)**, irrelevant to non-XAML overlay/speech-queue rows like `recut-5724`.
  - **15 lines of `core-guards.sh` prose (`CLAUDE.md:48-62`)** restating checks already enforced mechanically by `.github/scripts/core-guards.sh` (`clr-namespace:`, `typeof(X).Assembly`, `GetManifestResourceStream`, `App.X`).
  - **32 lines of historical wave metrics (`CLAUDE.md:217-249`)** (old 183-file bucket table and wave-4 stub-count anecdote).
- *Environment change (applying `writing-for-agents`)*:
  1. Disclose `CLAUDE.md:121-216` into `docs/porting-avalonia-views.md` behind a single front-loaded context pointer in `CLAUDE.md` (*"Porting or editing Avalonia `.axaml` views or `ControlTheme`s -> read `docs/porting-avalonia-views.md`"*).
  2. Move review-stage invariants (desktop sandbox hygiene, `CLAUDE.md:111-116`; partial-class / seam rules) into `CODING_STANDARDS.md` so reviewers load them instead of every implementation turn.
  3. Keep root `CLAUDE.md` under ~80 lines of live navigation pointers and non-obvious build flags.

---

### 6. [Medium] Navigation — Spread-out state across large partial trees and an unpointed 3.6 MB HTML ledger

1. **State ownership spans `FlashOverlay.cs` (1,079 lines) and 25 `AvatarTubeWindow.*.cs` partials (5,342 lines).**
   - *Evidence (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`, `c5e575fb`)*: `AvatarTubeWindow.axaml.cs` alone is 1,917 lines across 25 partial files; `recut-5724` had to coordinate speech/burst lifecycles across `AvatarTubeWindow.{SpeechQueue,axaml,Panic,Reactions,ServiceReactions}.cs` and `FlashOverlay.{cs,Remix.cs}`. No short architecture map named `BurstGate` or the unified speech-cancel seam.
   - *Environment change*: Add a concise seam map in `CONTEXT.md` (already pointed to by `CLAUDE.md:299` / `docs/agents/domain.md`) listing high-churn subsystem locks and single cancel seams (`FlashOverlay.BurstGate`, `AvatarTubeWindow.CancelSpeech`, `PanicSurfaces`) with file pointers.

2. **`docs/avalonia-parity.html` is 3.6 MB across 802 single-line `<tr>` rows, with no pointer in `CLAUDE.md` to `.github/scripts/avalonia_docs.py`.**
   - *Evidence (`CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`)*: `.github/workflows/build.yml:609` runs `.github/scripts/avalonia_docs.py` to parse and validate `docs/avalonia-parity.html`, yet `CLAUDE.md` never mentions `avalonia_docs.py`. Opening or diffing raw 3.6 MB lines wastes context and risks breaking the one-`<tr>`-per-line invariant checked by `bad_lines()`.
   - *Environment change*: Add a 1-line navigation pointer in `CLAUDE.md`: *"Editing `docs/avalonia-*.html` -> inspect/validate with `python3 .github/scripts/avalonia_docs.py` (one `<tr>` per line)."*

---

### 7. [Low-Medium] No-ops & Stale Sediment — Obsolete `net8.0` caches, dead pointers, and negation-heavy agent prompts

- **Stale `net8.0` / `DOTNET_ROLL_FORWARD=Major` claims (`CLAUDE.md:13-19,36,68,84-85`)**: At `CC-Labs-it/Conditioning-Control-Panel@8e67dba1d`, `CCP.Core.csproj:16`, `CCP.Avalonia.csproj:17`, `Tests/CCP.Core.Tests.csproj:13`, `Tests/CCP.Avalonia.Tests.csproj:3`, and `ConditioningControlPanel.csproj:8` all target `net10.0` (`net10.0-windows10.0.19041.0` for WPF). Update or remove the cached TFM list so agents read `.csproj` as the single source of truth.
- **Dead pointers (`CLAUDE.md:299`, `.github/scripts/avalonia-tests-sharded.sh:14`)**: At `8e67dba1d`, neither `CONTEXT.md`, `docs/adr/`, nor `bin/gate` existed; the live decision log lived at `docs/avalonia-decisions.html`. Either create `CONTEXT.md` (per finding #6) or point directly to `docs/avalonia-decisions.html`, and delete/fix the stale `bin/gate` reference.
- **Historical prose (`CLAUDE.md:217-249`)**: The wave-4 stub-count anecdote (`1,267 -> 1,288`) and 183-file bucket table carried no actionable trigger for `port/7.2` rows; remove from always-loaded `CLAUDE.md`.
- **Negation-heavy worker rules (`row-worker/agent.md:23-33`)**: Six rules led with `Never` / `Do NOT` without pairing the positive fast-path (e.g., rule 9 banned the full suite while prescribing the broken `flock` invocation). Rewrite each guardrail as a positive target action paired with the hard boundary only where needed.
