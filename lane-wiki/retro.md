# Retrospective: Overlay and Control Lifetime Leaks Lane (2026-12-06)

Retrospective conducted on 2026-12-06 against `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a` (base), `fd62d1e147` (`agy/s21-leaks-overlays-a`, see [branch-a.md](branch-a.md)), and `4dea0c540e` (`agy/s21-leaks-overlays-b`, see [branch-b.md](branch-b.md); amended from failed first commit `e72a562924`). See also [setup.md](setup.md) and [audit.md](audit.md).

## Sessions Analyzed

- **Primary session (`worker-leaks-b`, `a192167b615d016800babbe2c5b4234c`, 2026-12-05 to 2026-12-06):** Implemented 10 `Views/Controls` leak fixes in 46 minutes (12 `dotnet` tasks, 07:04Z to 07:41Z), failed verification at `e72a562924` (board #14) due to stale UI state left behind in `FriendsDrawer.Unsubscribe()`, then spent ~15 minutes on rework and re-verification (`task-186.log`, `task-191.log`, `verifier-b` `task-88.log`) to land `4dea0c540e`.
- **Secondary session (`worker-leaks-a`, `37c42630aa86e9ca86aabe4acb934182`, 2026-12-05):** Implemented 11 `Views/Overlays` + `Views/Chaos` leak fixes in ~78 minutes wall time (18 `dotnet` tasks, 05:39Z to 06:47Z) to land `fd62d1e147`, losing ~22 minutes to `flock` / VBCSCompiler deadlocks and ~33 minutes to headless GC test loops before adopting `LifecycleTestPump.UntilAsync`.

Findings below are ranked by severity using the categories from `retro/SKILL.md` and the writing principles from `writing-for-agents/SKILL.md`.

---

## 1. Automated Checks (High)

### Evidence (2026-12-05 to 2026-12-06)

- As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`, CI runs rich guardrails in `.github/workflows/build.yml` (`.github/scripts/core-guards.sh`, `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`, `FontGuardTests.cs`, `NativeBundleGuardTests.cs`, sharded `avalonia-linux` / `avalonia-windows`), yet has **no automated check for Avalonia `Window`/`Control` lifetime leaks** and **no local pre-commit hook** (no `.githooks/`, no `.husky/`, no `core.hooksPath`). Twenty-seven lifetime leaks across 214 files accumulated undetected until the manual audit ([audit.md](audit.md)).
- On 2026-12-05, `worker-leaks-a` started with bare `flock /tmp/dotnet.lock dotnet test ...` (board #7). On `task-65.log` (05:39Z), VBCSCompiler and MSBuild server nodes inherited the lock fd and held `/tmp/dotnet.lock` after exit, stalling `task-75.log` (+10.1 min), `task-82.log` (+1.0 min, 0 bytes), and `task-90.log` (+10.7 min) for ~22 minutes until `worker-leaks-a` discovered `flock -o /tmp/dotnet.lock` with `-p:UseSharedCompilation=false -nr:false` (recorded in [setup.md](setup.md)).
- As of `be9ccf902a`, the repo ships `.github/scripts/cloud-test-env.sh` and `.github/scripts/avalonia-tests-sharded.sh`, so script infrastructure existed, but no wrapper encapsulated safe serialized Linux builds/tests for constrained devboxes (2 CPUs, 8 GB RAM).

### Environment Improvements

1. **Add a ratcheted source-scan guard test (`Tests/CCP.Avalonia.Tests/LifetimeGuardTests.cs`)** matching the exact ratchet pattern in `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` and `.github/scripts/core-guards.sh` (at `be9ccf902a`). Catch mechanical patterns deterministically rather than via review prose:
   - `Window` subclasses under `CCP.Avalonia/Views/{Overlays,Chaos,Controls}` that declare `DispatcherTimer`, `FrameClock`, `IFrameSource`, or static instance fields (`_active`, `_window`, `_open`, `LastShown`) without an `OnClosed` override or `Closed +=` handler.
   - `Control` / `UserControl` / `Border` / `Grid` subclasses subscribing to long-lived singletons (`LocalizationManager`, `CoreSettings`, `CoreMods`, `StartupLadder`, `GoonOpenTables`, `FriendsHead`) without an `OnDetachedFromVisualTree` override or `DetachedFromVisualTree +=` handler.
   - Baseline the 5 deferred `Views/Chaos` files (`ChaosEStimOverlay.cs`, `ChaosGifCascadeOverlay.cs`, `ChaosVibeTrailOverlay.cs`, `ChaosPopText.cs`, `ChaosDvdOverlay.cs` from [branch-b.md](branch-b.md)) so the ratchet fails on any newly introduced leak and tightens to zero as deferred items land.
2. **Add a single repo test-runner wrapper (`.github/scripts/dotnet-safe.sh`)** that wraps `flock -o /tmp/dotnet.lock`, `-p:UseSharedCompilation=false -nr:false`, and quiet compiler-warning flags by default on Linux devboxes. Make it the single source of truth instead of repeating flags in coordinator briefs.
3. **Add a tracked local guardrail hook (`.githooks/pre-commit`)** running `.github/scripts/core-guards.sh` and punctuation/diff-hygiene checks before commit, enabled via one-time `git config core.hooksPath .githooks`.

---

## 2. Coding Standards (High)

### Evidence (2026-12-06)

- As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`, the repo has **no `CODING_STANDARDS.md`** anywhere in the tree. Review criteria were repeated ad-hoc in coordinator briefs (board #9, #13) and mixed into `CLAUDE.md`.
- In `worker-leaks-b`'s first commit `e72a562924` (board #12), `FriendsDrawer.Unsubscribe()` (`CCP.Avalonia/Views/Controls/FriendsDrawer.cs`) stopped `_linkNoteTimer` and disposed `_resultTimers`, passing all leak assertions, yet left `_linkNoteText` (`FriendsDrawer.Link.cs:21,45`) and `_results` (`FriendsDrawer.cs:64,429,626,818`) populated. `verifier-b` failed the commit (board #14) because closing the drawer before the 4s / `ResultHoldSeconds` timer elapsed would leave stale banners rendered permanently on every subsequent `OnOpened()` -> `Render()` with no timer left to clear them. Fixing this in `4dea0c540e` (`FriendsDrawer.cs:229,232` and `OverlayLifetimeLeakTests.cs:247-252`) plus re-verification cost ~15 minutes.
- `verifier-b` also flagged a non-blocking test-proof flaw in `Tests/CCP.Avalonia.Tests/OverlayLifetimeLeakTests.cs:210` (`LeashAskWindow_Close_DetachesCardStopsReadTimerAndReleases` at `e72a562924`): it asserted `_readTimer` was null after close without asserting it was non-null while open, and lacked `try/finally { LeashAskWindow.CloseCurrent(); }`.
- Separating mechanical rules from judgement calls per `retro/SKILL.md`: missing `OnClosed`/`OnDetachedFromVisualTree` hooks are mechanical and belong in `LifetimeGuardTests.cs` above; deciding which UI fields are transient timer-owned state (`_linkNoteText` and `_results` vs per-render local `copied` in `FriendsDrawer.cs:875`) and verifying both pre- and post-conditions in tests are genuine **judgement calls** that belong in `CODING_STANDARDS.md` for the review stage.

### Environment Improvements

1. **Create `CODING_STANDARDS.md` at the repo root**, loaded during review (`code-review`, `ponytail-review`, `verifier-*`) rather than every implementation turn. Include concise, positively-phrased rules:
   - **Timer teardown clears companion transient state:** Whenever `OnClosed`, `OnDetachedFromVisualTree`, or `Unsubscribe` stops or disposes a transient UI timer (`DispatcherTimer`, `DispatcherTimer.RunOnce`, or `IDisposable` timer handle), inspect the timer's callback and reset every field whose only clearing path was that callback, then verify reopen renders cleanly.
   - **Leak tests prove armed-then-cleared:** Every lifetime leak test asserts the resource is live while open/attached (non-null timer, `IsEnabled == true`, populated transient banner/dictionary, or incremented event count) before closing/detaching, asserts teardown and `WeakReference` collection afterward, and restores static state in `finally`.
   - **Avalonia detach symmetry:** For reusable controls, pair `OnAttachedToVisualTree` and `OnDetachedFromVisualTree` cleanup (as in `AwarenessPrivacyView` and `InboxFlyout` at `4dea0c540e`); for `Window` hosts whose child controls rely on detach cleanup (`SeasonRecapWindow`, `CompanionRoomPreviewWindow`, `LeashAskWindow` at `4dea0c540e`), clear `Content` or child hosts on `Closed` because Avalonia `Window.Close()` leaves child visual trees attached.

---

## 3. Tool Economy (High)

### Evidence (2026-12-05 to 2026-12-06)

- Across the four agents' `.system_generated/tasks/*.log` files at `fd62d1e147` and `4dea0c540e`, `dotnet test` emitted **~6.96 MB** of logs across 36 tasks:
  - `worker-leaks-b`: 14 tasks, **3,216 KB** total; 13 of 14 runs dumped **629 to 692 warning lines (~240 to 262 KB per call)**. The single `--no-build` run (`task-168.log`) was **620 bytes** (8 lines).
  - `worker-leaks-a`: 18 tasks, **2,969 KB** total; 13 of 18 runs dumped 241 to 262 KB each.
  - `verifier-a` and `verifier-b`: 4 tasks, **770 KB** total (262 KB on every built `dotnet test` run).
- In `worker-leaks-b` `task-191.log`, **629 of 692 warnings** originated from `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` (100 `CS0618`, 49 `AVLN3001`, 22 `CS0105`, 22 `CS8604`, plus nullable warnings) and 63 from `CCP.Avalonia/CCP.Avalonia.csproj` (including 14 `AVLN5001` `Window.SystemDecorations` obsolete warnings). Because every build crossed output truncation (~68 KB dropped from the head of logs), actual compiler errors and test summaries sat buried under hundreds of unrelated lines.
- Each rebuild-plus-test cycle on the 2-CPU devbox took 2 to 4 minutes. Running targeted regression suites took **4m 33s** for 90 tests (`worker-leaks-b` `task-168.log`), **2m 25s** for 45 tests (`worker-leaks-b` `task-191.log`), and **2m 43s** for 107 tests (`worker-leaks-a` `task-241.log`).

### Environment Improvements

1. **Silence pre-existing build warnings during iterative test loops:** Pass `--nologo -clp:ErrorsOnly` (or `-p:WarningLevel=0` inside `.github/scripts/dotnet-safe.sh` for iterative runs, reserving full warning output for one final check on touched files). On `worker-leaks-b`, this cuts task log volume from 3.22 MB to under 20 KB (>99% reduction) and stops head truncation.
2. **Build once, then run filtered tests with `--no-build`:** Match `.github/workflows/build.yml:474,480` (at `be9ccf902a`) when running multi-seed or regression sweeps so unchanged assemblies are not re-evaluated on every filter.
3. **Clean up the 629 pre-existing warnings in `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj`** (starting with the 22 duplicate-`using` `CS0105` and 100 `CS0618` warnings) in a small standalone cleanup PR so normal builds stay concise without suppression flags.

---

## 4. Navigation (Medium)

### Evidence (2026-12-05 to 2026-12-06)

- As of `be9ccf902a`, `CLAUDE.md` contained no pointer to the Avalonia headless test helpers `Tests/CCP.Avalonia.Tests/LifecycleTestPump.cs` (`UntilAsync(..., collect: true)`) or `Tests/CCP.Avalonia.Tests/TestIsolation.cs` (`IsolateProcessStateAttribute`, `RunsAloneCollection`). Board #7 pointed `worker-leaks-a` only to `Tests/CCP.Avalonia.Tests/LeakedWindowIsolationTests.cs`.
- Without that pointer, `worker-leaks-a` wrote a custom synchronous `AssertCollected` helper inside `OnUi(...)`, hit **4 consecutive failures** on `SpiralOverlay` (`task-106`, `task-116`, `task-121`, `task-128`, ~16 minutes), and then hit **order-dependent GC flakes** across `CCP_TEST_ORDER_SEED` 1..4 (`task-202`, `task-211`, `task-223`, ~17 minutes) before adopting `LifecycleTestPump.UntilAsync(..., collect: true)` in `task-236.log` (`fd62d1e147`).
- `worker-leaks-b` hit 4 avoidable discovery cycles across its 12 pre-commit runs:
  - `task-84.log` (`CS7036` constructor parameter mismatch) and `task-117.log` (`CS0104` ambiguous `InboxItem` between `ConditioningControlPanel.Services.Friends.InboxItem` and `ConditioningControlPanel.Services.Startup.InboxItem`), mirroring `worker-leaks-a`'s `task-195.log` (`CS0234` `Avalonia.Media` resolving inside `RootNamespace` `CCP.Avalonia.Tests` without `global::`).
  - `task-124.log` / `task-131.log` (`AwarenessPrivacyView` pre-load detach required toggling `IsVisible` before `Loaded` ran).
  - `task-144.log` (`InboxFlyout`: unsubscribing `CollectionChanged` still left 1 subscriber because Avalonia's `ItemsControl.ItemsSource` attached its own internal `CollectionChanged` listener until `ItemsInbox.ItemsSource = null` in `4dea0c540e`).

### Environment Improvements

1. **Add `docs/agents/avalonia-testing.md`** as a disclosed reference doc, reached by one front-loaded context pointer in `CLAUDE.md` ("Writing or debugging `CCP.Avalonia.Tests` -> read `docs/agents/avalonia-testing.md`"). Include:
   - Pointers to `Tests/Shared/AvaloniaTestDispatcher.cs`, `Tests/CCP.Avalonia.Tests/LifecycleTestPump.cs` (`UntilAsync(..., collect: true)` for GC leak proofs), and `Tests/CCP.Avalonia.Tests/TestIsolation.cs`.
   - Non-obvious test-project gotchas: `RootNamespace` `CCP.Avalonia.Tests` requires `global::Avalonia.*` on ambiguous namespaces; `ItemsControl.ItemsSource` retains a `CollectionChanged` listener until cleared; `Window.Close()` does not detach visual children automatically; `Loaded`/`Unloaded` skip controls detached before layout.
   - Pointer to `.github/scripts/dotnet-safe.sh` for constrained Linux devboxes.

---

## 5. Information Access (Medium)

### Evidence (2026-12-05 to 2026-12-06)

- On 2026-12-06, none of the swarm worker or verifier brain directories (`a192167b615d016800babbe2c5b4234c`, `37c42630aa86e9ca86aabe4acb934182`, `33d5d6162822170f968972867a3e05da`, `2d1821959c963e8550da44cae4f1bd8f`) contained `.system_generated/logs/transcript.jsonl` (only `.system_generated/tasks/task-*.log` and coordinator `swarm/board.jsonl` existed). This prevented direct inspection of file-read patterns, search queries, and non-command tool calls during the retro.
- In `OverlayLifetimeLeakTests.cs:49-56` (at `fd62d1e147` and `4dea0c540e`), `EventCount` returns only an `int` and `AssertCollected` reports only `"Closed window remained rooted."`. When `worker-leaks-b` hit `Expected: 0 / Actual: 1` on `InboxFlyout` (`task-144.log`) and `Actual: Tuple (0, 0, 1, 0)` on `FriendsDrawer` (`task-103.log`), the test output did not identify which subscriber type/method remained attached, adding extra debug loops.

### Environment Improvements

1. **Enable `transcript.jsonl` persistence for swarm workers** in the agent harness (or document where swarm worker transcripts are archived) so future `retro` runs can audit tool calls and exploration paths directly rather than reconstructing them from shell task logs and board posts.
2. **Print surviving delegate targets on `EventCount` mismatch** in `OverlayLifetimeLeakTests.cs` (formatting `Target?.GetType().Name + "." + Method.Name` in the assertion message), so a leftover internal Avalonia listener (`ItemsSource`) or missed feed handler names itself on the first red run.

---

## 6. Global AGENTS.md / Repo CLAUDE.md (Medium)

### Evidence (2026-12-06)

- As of `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`, there is no `AGENTS.md` (repo or user-global `~/.agents/`), while the repo carries **554 lines / 35.5 KB** of always-loaded steering files: root `CLAUDE.md` (299 lines, 18.5 KB) and `ConditioningControlPanel/CLAUDE.md` (255 lines, 17.0 KB).
- Measured against `retro/SKILL.md` and `writing-for-agents/SKILL.md` ("Information hierarchy" and "Progressive disclosure"):
  - Root `CLAUDE.md:121-216` (95 lines) inlines a full WPF-to-Avalonia XAML porting checklist, icon-ratchet rules, and 7 UI porting traps into every agent's context window regardless of task (including Core-only or lifetime-leak tasks).
  - Root `CLAUDE.md:36-46` and `CLAUDE.md:67-99` restate target-framework and CI build rules already encoded in `CCP.Core/CCP.Core.csproj` and `.github/workflows/build.yml`.

### Environment Improvements

1. **Shrink root `CLAUDE.md` to a sparse navigation hub (~80 to 100 lines):** Keep only the architecture map, non-obvious environment traps, and front-loaded one-line context pointers to disclosed docs:
   - `CODING_STANDARDS.md` (for review agents)
   - `docs/agents/avalonia-porting.md` (extract lines 121-232 from `CLAUDE.md`)
   - `docs/agents/avalonia-testing.md` (new doc from Section 4)
   - `docs/agents/issue-tracker.md`, `docs/agents/triage-labels.md`, `docs/agents/domain.md`
2. **Keep review standards out of `CLAUDE.md`:** Moving judgement rules to `CODING_STANDARDS.md` protects implementation agents' context budget while giving `verifier-*` / `code-review` agents an explicit checklist.

---

## 7. No-ops and Stale Sediment (Low)

### Evidence (2026-12-06, at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`)

- **Stale `net8.0` and `DOTNET_ROLL_FORWARD=Major` claims:** `CLAUDE.md:13-19, 36` lists `CCP.Core`, `CCP.Avalonia`, `CCP.VR`, `CCP.LinuxSmoke`, `ConditioningControlPanel`, and `Tests/CCP.Core.Tests` as `net8.0` / `net8.0-windows`, and `CLAUDE.md:68, 84-85` tells agents to `export DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed alongside the .NET 10 SDK. Every one of those `.csproj` files already targets `net10.0` (`net10.0-windows10.0.19041.0` for WPF) at `be9ccf902a`. `ConditioningControlPanel/CLAUDE.md:4` likewise still states `(.NET 8, Windows-only)`. Exporting `DOTNET_ROLL_FORWARD=Major` is a no-op under `net10.0`.
- **Stale port-inventory table:** `CLAUDE.md:233-249` ("What actually remains in the UI: Measured across all 183 `.xaml` files...") is an undated snapshot superseded by `.github/scripts/port-dashboard.py` and the already-ported views in `CCP.Avalonia/Views/` at `be9ccf902a`.
- **Pointers to absent files:** `CLAUDE.md:299` explicitly names `CONTEXT.md` at the repo root and `docs/adr/`, neither of which exists at `be9ccf902a` (while `docs/agents/domain.md:11` already tells agents to proceed silently if absent).
- **One-time setup cache:** `CLAUDE.md:272-286` (`gh stack` installation instructions) sits in always-loaded context despite being a one-time clone setup unused in fork/devbox workflows.

### Environment Improvements

1. **Delete `CLAUDE.md:68, 84-85`** (`DOTNET_ROLL_FORWARD=Major`) and update the architecture table (`CLAUDE.md:13-19, 36` and `ConditioningControlPanel/CLAUDE.md:4`) to `net10.0` (or drop the cached TFM column and leave `.csproj` as the single source of truth).
2. **Remove `CLAUDE.md:233-249`** (the undated 183-file bucket table) and point instead to `.github/scripts/port-dashboard.py` when live parity counts are needed.
3. **Prune `CLAUDE.md:299`** so it points only to `docs/agents/domain.md` without naming nonexistent `CONTEXT.md` or `docs/adr/` paths, and move `gh stack` setup (`CLAUDE.md:272-286`) into a disclosed doc or `CONTRIBUTING.md`.
