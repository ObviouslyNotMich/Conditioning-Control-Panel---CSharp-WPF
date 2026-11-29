# Retrospective: agy2-awareness (Row 2 Failure and Fix Round)

- Date: 2026-11-29
- Lane: `agy2-awareness`
- Primary session reviewed: Row 2 (`agy/s12-awareness-arbiter-speaker`, worker `48b9dc4e7b8096af5058906a51c82f12`), stacked on Row 1 (`0fab9c5b6b`) from base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Commits compared:
  - First pass (failed verification): `fd3f9a6127` (`fd3f9a61279685accb9089e4cdde19abbf3d5e97`, 8 files, 280 insertions, 18 deletions, 298 changed lines).
  - Fix round (verified PASS): `be81354fab` (`be81354fab20fa65508d057aa7d1400b73e69284`, 8 files, 263 insertions, 27 deletions, 290 changed lines; delta from `fd3f9a6127`: 3 files, 47 insertions, 73 deletions).
- Related lane context: Row 3 (`da20dadae2`, worker `9fd6499eca7a39948a645932d4867fdc`, `dotnet-flock-gotcha.md`).

## Summary of What Went Wrong

On 2026-11-29, Row 2 failed its first verification at `fd3f9a6127` for four concrete reasons, alongside one lane-level build-lock failure surfaced in Row 3:

1. **Missed cancellation race at shared sink**: `CCP.Core/Services/Awareness/ReactionArbiter.cs` scattered six `cancellationToken.IsCancellationRequested` checks across `RunLlmAsync` branches while leaving `FallbackBark`/`TryBark` (lines 211 and 245-261 at `fd3f9a6127`) unguarded. A panic or stop during `IsStale(frame)` on an empty LLM reply still fell through to `FallbackBark(frame, "llm-empty")` and emitted a bark.
2. **Unrestored static mutation in manual `finally` block**: `Tests/CCP.Avalonia.Tests/AwarenessSpeechPanicTests.cs:105` mutated `CoreEntitlement.HasPremiumProvider` without restoring it in `finally`, copying a pre-existing omission from `AwarenessObserverHostTests.cs:62` (at `ab1886865d`) and relying silently on `TestSettingsScope` hidden inside `TakeoverCommentHeadTests.cs:109-123`.
3. **New analyzer warnings silently passed compilation**: `Tests/CCP.Core.Tests/Awareness/ReactionArbiterCoreTests.cs:69,71,90` introduced three `xUnit1051` warnings (plus an unforwarded token at `AwarenessSpeechPanicTests.cs:120`) because no test project, `Directory.Build.props`, or `.editorconfig` escalates `xUnit1051` to an error.
4. **Zero headroom under a 300-line diff cap**: Duplicated 30-line awareness test setup pushed `fd3f9a6127` to 298/300 changed lines, forcing `be81354fab` to compact formatting (joining statements with semicolons, collapsing assertions into tuples, replacing `using` imports with fully-qualified names) just to fit the fix and regression test.
5. **Lane-level `flock` + `VBCSCompiler` stall**: Running `flock /tmp/dotnet.lock dotnet test` without `-p:UseSharedCompilation=false` let Roslyn's `VBCSCompiler` inherit the lock fd and stall later workers and verifiers (`dotnet-flock-gotcha.md`).

---

## Improvement Candidates (Ranked by Severity)

### 1. [HIGH] Coding Standards (Review): Enforce Cancellation and Silence Guards at the Shared Delivery Sink

- **Category**: Coding standards (judgement call for the review agent, not a mechanical lint).
- **Evidence (2026-11-29)**:
  - At `fd3f9a6127`, `CCP.Core/Services/Awareness/ReactionArbiter.cs` checked `cancellationToken.IsCancellationRequested` at six separate call sites (lines 151, 171, 181, 186, 227, 230) yet missed `FallbackBark(frame, "llm-empty")` at line 211 and the `TryBark` entry point at line 249.
  - At `be81354fab`, threading `cancellationToken` into `FallbackBark` and guarding `TryBark` at entry (lines 239-245) eliminated all bark fallback races in one seam, simplified the `catch` blocks, and enabled the `"empty-before-fallback"` regression test in `ReactionArbiterCoreTests.cs`.
  - At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, the repo has no `CODING_STANDARDS.md`; all guidance sits in `CLAUDE.md` (implementation context) or `CONTRIBUTING.md`.
- **Why review-only**: Identifying the single delivery sink of an async flow is an architectural judgement call that no regex or compiler analyzer can enforce. Keeping it in `CODING_STANDARDS.md` (loaded during review, where context pressure is lowest) avoids adding context load to every implementation turn.
- **Recommended environment change**:
  - Create `CODING_STANDARDS.md` for the review stage with a positively phrased rule:
    - *"Guard cancellation, panic silence, and shutdown gates at the single shared delivery sink (in addition to early-exit checks before expensive work). When a flow has fallback paths after an await, require a regression test that cancels between the await and each fallback sink."*

### 2. [HIGH] Automated Checks: Escalate `xUnit1051` to a Compile Error in Test Projects

- **Category**: Automated checks (mechanical violation; build the deterministic check rather than writing a prose rule).
- **Evidence (2026-11-29)**:
  - At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, the repo has no `Directory.Build.props`, no `.editorconfig`, and no `.githooks`.
  - `CCP.Core/CCP.Core.csproj:42` and `CCP.Avalonia/CCP.Avalonia.csproj:23` already set `<WarningsAsErrors>$(WarningsAsErrors);CA1416</WarningsAsErrors>`, and `CONTRIBUTING.md:78` requires "No new build warnings beyond the existing CA1416 platform warnings".
  - However, neither `Tests/CCP.Core.Tests/CCP.Core.Tests.csproj` nor `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` sets `<WarningsAsErrors>`, and `.github/workflows/build.yml` runs `dotnet build` and `dotnet test` with default warning handling. As a result, `xunit.v3` 3.2.2 emitted `xUnit1051` as soft warnings on `ReactionArbiterCoreTests.cs:69,71,90` at `fd3f9a6127` while the build exited 0.
- **Recommended environment change**:
  - Add `Tests/Directory.Build.props` with `<WarningsAsErrors>$(WarningsAsErrors);xUnit1051</WarningsAsErrors>` for test projects (or, if legacy test files currently carry `xUnit1051`, add a ratchet count in `.github/scripts/core-guards.sh` matching the existing `core-guards.sh` and `IconGuardTests` ratchet pattern so new occurrences fail immediately).
  - Run `dotnet build -c Release -p:UseSharedCompilation=false` with warning visibility in the local verification command so the implementation loop catches analyzer warnings before handoff.

### 3. [HIGH] Automated Checks and Navigation: Close `TestIsolation.cs` Blind Spots and Extract a Shared `AwarenessObserverTestScope`

- **Category**: Automated checks (mechanical isolation gap) and Navigation (hidden helper).
- **Evidence (2026-11-29)**:
  - **Pre-existing leaky pattern copied across three commits**: At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `Tests/CCP.Avalonia.Tests/AwarenessObserverHostTests.cs:62` mutated `CoreEntitlement.HasPremiumProvider = () => true` without restoring it in `finally` (lines 100-113). Row 1 (`0fab9c5b6b`) duplicated that setup/teardown block at lines 148-216, and Row 2 (`fd3f9a6127`) copied the same manual 15-field restore block into `AwarenessSpeechPanicTests.cs:90-154`.
  - **Hidden restoration inside an unrelated file**: `TestSettingsScope` actually captures and restores `CoreEntitlement.HasPremiumProvider` on `Dispose()`, but it is defined at the bottom of `Tests/CCP.Avalonia.Tests/TakeoverCommentHeadTests.cs:109-123` with a name that hides its entitlement responsibility. Both the Row 2 worker and the verifier could not tell at the call site whether `CoreEntitlement.HasPremiumProvider` was restored, causing an avoidable review rejection.
  - **Scanner blind spot in `TestIsolation.cs`**: `Tests/CCP.Avalonia.Tests/TestIsolation.cs:394` discovers mutated statics using a regex for `Type.Member =` directly. It fails to match C# tuple deconstruction assignments such as `(BarkHead.TubeProvider, BarkHead.EchoTarget) = (...)` (`AwarenessSpeechPanicTests.cs:105-110`) and fails to cover method-mutated statics (`AwarenessV2Routing.Attach`/`Detach`, `AwarenessPause`, private `AwarenessLive._lastFrame`/`_lastFrameAt`). While `Core*` types happen to be covered by the whole-class loop (`TestIsolation.cs:376`), non-`Core*` seams mutated only via tuple assignment silently bypass `ProcessStateSnapshot`.
  - **30-line setup duplication**: Repeating the same ledger/live/observer/pause/routing teardown across `AwarenessObserverHostTests.cs` (twice) and `AwarenessSpeechPanicTests.cs` inflated Row 2 by ~30-40 lines before the fix round even began.
- **Recommended environment change**:
  - Move `TestSettingsScope` out of `TakeoverCommentHeadTests.cs` into `Tests/CCP.Avalonia.Tests/Testing/TestSettingsScope.cs` and add a co-located `AwarenessObserverTestScope` `IDisposable` helper that owns temp ledger creation, `CoreEntitlement`, `AwarenessLive`, `AwarenessObserver`, `AwarenessPause`, `AwarenessV2Routing`, `BarkHead`, and `WindowAwarenessService.V2Lifecycle` save/restore in one place.
  - Update `Tests/CCP.Avalonia.Tests/TestIsolation.cs` so `ProcessStateSnapshot` parses tuple LHS assignments and explicitly captures `AwarenessV2Routing`, `AwarenessLive`, `AwarenessObserver`, and `AwarenessPause`, backed by a `TestIsolationTests.cs` regression test (matching Row 3's `PrivacyFrameTestRestoresGlobalState` check at `da20dadae2`).

### 4. [HIGH] Tool Economy and Information Access: Standardize Serialized `dotnet` Execution With Shared Compilation Disabled

- **Category**: Tool economy and Information access.
- **Evidence (2026-11-29)**:
  - On the 2-CPU / 8 GB lane host (`lane-setup.md`), workers serialized builds with `flock /tmp/dotnet.lock dotnet test ...`.
  - During Row 3 (`9fd6499eca7a39948a645932d4867fdc`, `dotnet-flock-gotcha.md`), running `dotnet test` under `flock` without `-p:UseSharedCompilation=false` spawned Roslyn's persistent `VBCSCompiler` daemon, which inherited the open `/tmp/dotnet.lock` fd and kept the lock held after `dotnet test` exited, stalling subsequent workers and verifiers until `dotnet build-server shutdown` was issued.
  - The repo already provides `.github/scripts/cloud-test-env.sh` (referenced in `CLAUDE.md:87`), but that wrapper does not pass `--disable-build-servers` or `-p:UseSharedCompilation=false`, and does not serialize builds.
- **Recommended environment change**:
  - Provide one lane/cloud build wrapper (for example, extend `.github/scripts/cloud-test-env.sh` or add a small repo/lane script `dotnet-locked.sh`) that runs `flock -o` or exports `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` and injects `-p:UseSharedCompilation=false` (or `--disable-build-servers`) on every `dotnet build`/`dotnet test` call.
  - Document that single wrapper command once in the lane setup prompt rather than repeating ad-hoc `flock` invocations that invite fd-inheritance stalls.

### 5. [MEDIUM] Tool Economy and Coding Standards: Reconcile Conflicting Diff Caps and Protect Readability Under Line Budgets

- **Category**: Tool economy and Coding standards.
- **Evidence (2026-11-29)**:
  - At `fd3f9a6127`, Row 2 landed at 298/300 changed lines (280 insertions, 18 deletions), leaving 2 lines of headroom.
  - To add the `TryBark` cancellation guard, `"empty-before-fallback"` test case, and explicit `CoreEntitlement` restoration within 300 lines at `be81354fab` (290 changed lines), the worker had to golf readability in `AwarenessSpeechPanicTests.cs` and `ReactionArbiterCoreTests.cs`: removing blank lines, joining unrelated statements on one line (`awareness.Stop(); awareness.Start();`, `tube.Close(); PanicAftermath.EndQuiet();`, `ledger.Dispose(); Directory.Delete(dir, recursive: true);`), packing four assertions into tuple equality (`Assert.Equal((AwarenessVerdict.Bark, "llm-timeout", 1, 0), ...)`), and removing `using` statements by expanding type names to 60+ character fully-qualified paths (`ConditioningControlPanel.Services.Companion.Brain.CompanionBrain`).
  - Meanwhile, the repo itself publishes inconsistent size limits: `CLAUDE.md:283` specifies `<= ~1,000 changed lines`, `CONTRIBUTING.md:72` specifies `under about 600 changed lines`, and the lane harness enforced 300 lines including new test files.
- **Recommended environment change**:
  - Unify the repo PR size guideline in one source of truth (`CONTRIBUTING.md`) and delete duplicate copies in `CLAUDE.md`.
  - For lane worker caps, budget production lines separately from test lines (or budget ~240 lines for first pass when a 300-line hard ceiling applies) so fix rounds do not degrade test maintainability.
  - Add a review rule in `CODING_STANDARDS.md`: *"Write readable, normally formatted tests with one statement per line and normal `using` imports; factor shared test setup into a helper instead of compacting lines to fit a diff budget."*

### 6. [MEDIUM] Global AGENTS.md and No-Ops: Prune Stale `CLAUDE.md` Facts and Disclose Branch-Specific Porting Reference

- **Category**: Global AGENTS.md and No-ops (applying `writing-for-agents` progressive disclosure and pruning).
- **Evidence (2026-11-29)**:
  - At `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, root `CLAUDE.md` is 299 lines (18.5 KB), loaded into every worker's context on every turn.
  - **Stale cached environment facts (sediment)**: `CLAUDE.md:13-19,36,68,84` claims `CCP.Core`, `CCP.Avalonia`, and `Tests/CCP.Core.Tests` target `net8.0` and instructs `export DOTNET_ROLL_FORWARD=Major # SDK 10 host, net8.0 projects`. Every `.csproj` in the repo (`CCP.Core.csproj:16`, `CCP.Avalonia.csproj:17`, `CCP.Core.Tests.csproj:13`, `CCP.Avalonia.Tests.csproj:3`) now targets `net10.0`, and `.github/workflows/build.yml:34-36` installs only SDK 10.0.x.
  - **Unnecessary context load on non-XAML tasks**: Lines 121-250 (~130 lines, 43% of `CLAUDE.md`) cover WPF-to-Avalonia XAML porting mechanics, Fluent icon conversion rules, and an historical 183-file UI bucket table. Pure C# service/wiring tasks like Row 2 (`ReactionArbiter`, `App.axaml.cs`) pay that token and attention cost on every turn without touching a single `.axaml` file.
  - **Missing navigation pointers**: `CLAUDE.md` has no pointer to `Tests/CCP.Avalonia.Tests/TestIsolation.cs` or shared test scopes, while `docs/agents/domain.md` points to `CONTEXT.md` and `docs/adr/`, neither of which exists at `ab1886865d`.
- **Recommended environment change**:
  - Move `CLAUDE.md:121-250` (XAML porting rules and bucket table) into a disclosed reference file (`docs/agents/avalonia-xaml-porting.md`) reached by a single sharp context pointer in `CLAUDE.md` triggered when editing `.axaml` or porting WPF views.
  - Delete the stale `net8.0` and `DOTNET_ROLL_FORWARD=Major` cache lines; let `.csproj` files remain the single source of truth for target frameworks.
  - Add one sharp context pointer in `CLAUDE.md` for Avalonia test authors pointing to `Tests/CCP.Avalonia.Tests/TestIsolation.cs` and `Tests/CCP.Avalonia.Tests/Testing/` helpers.

### 7. [LOW] Information Access and Navigation: Surface Build Warnings Directly and Anchor Cross-Head Comments to Symbols

- **Category**: Information access and Navigation.
- **Evidence (2026-11-29)**:
  - `dotnet test` output on default verbosity mixes compiler warnings above long test-runner transcripts, letting the three `xUnit1051` warnings in `fd3f9a6127` slip past the worker's self-check.
  - Both Row 1 (`row1-media-watcher.md`) and Row 2 (`row2-arbiter-speaker.md`) spent exploration turns re-verifying WPF `origin/main` line numbers because comments in `CCP.Avalonia/App.axaml.cs` (`App.xaml.cs:2853/2928`, `App.OnExit:6285` vs actual `2437-2452, 2456-2500, 6061-6065`) and `docs/avalonia-decisions.html:471` ("Not moved: AwarenessV2Routing/AwarenessSpeech/ReactionArbiter stay in the WPF head") had drifted after later syncs.
- **Recommended environment change**:
  - Add a dedicated warning-check step (`dotnet build <test.csproj> -c Release -p:UseSharedCompilation=false --no-incremental -clp:WarningsOnly`) to the worker verification recipe so any new warning prints in a handful of lines.
  - In cross-head parity comments, anchor references to stable type and method symbols (`App.CreateAwarenessObserver`, `AwarenessV2Routing.Attach`) alongside or instead of line numbers so navigation stays accurate across `origin/main` syncs.
