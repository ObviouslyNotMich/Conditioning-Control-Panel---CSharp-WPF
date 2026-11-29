# Lane Retrospective: agy2-billboard

- Date: 2026-11-29
- Session reviewed: Worker 1 (`bca20ddb3bf13cd54949ee6bcfc7e525`, row `s12-billboard-live-card`, initial commit `06f390800e` amended to `43f2027b2d` on base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`), with cross-worker context from Worker 2 (`4755f8b59c16510fea1b5c974e2044bc`, row `s12-billboard-featured-match`, commit `7bbc682488`) and Verifier 1 (`cb29f01c63d2cb123eb228ced3d21ceb`).
- Why this session went worst: Worker 1 took 1h 45m across 17 background tasks (2.5 MB of task logs), hit cross-worker `flock` lock contention, and failed its first verification round on two `CCP.Avalonia/App.axaml.cs` source-scan tests, requiring an amend and re-verify pass.

## Findings (ordered by severity)

### 1. Automated checks (High): `flock /tmp/dotnet.lock` leaks FD to `VBCSCompiler` and stalls parallel workers
- Evidence: On 2026-11-29, running `flock /tmp/dotnet.lock dotnet ...` without `-o` (`--close`) allowed Roslyn's background `VBCSCompiler` daemon to inherit the lock file descriptor on `/tmp/dotnet.lock`. After `dotnet` exited, `VBCSCompiler` kept holding the lock, stalling later `flock` callers across workers and Verifier 2 until `dotnet build-server shutdown` cleared it.
- Improvement: Standardize all swarm briefs and helper scripts on `flock -o /tmp/dotnet.lock dotnet ... --disable-build-servers` (or wrap it in a one-line `scripts/dotnet-locked.sh` script so workers never invoke raw `flock` + `dotnet`).

### 2. Automated checks and Navigation (High): Adjacent-line regex tests on `CCP.Avalonia/App.axaml.cs` are invisible to workers
- Evidence: On 2026-11-29, Worker 1 (`06f390800e`) inserted `Lobby = Views.Tabs.AvailableSubjectsTabView.BuildLobby();` between `FriendsHead.SeedInvites(...)` and `StakeHead.Seed()`, and `Lobby?.Dispose()` between `FriendsLanding.Stop()` and `(FriendsHead.Service as IDisposable)?.Dispose()`. All 28 lobby and billboard tests passed, but two unrelated source-scan tests failed during verification: `GameWindowTests.AppStartupSeedsTheStakeHooks` (`Tests/CCP.Avalonia.Tests/GameWindowStakeTests.cs:53`) and `KnockCardTests.AppStartsTheLandingWithTheFriendsServiceAndStopsItOnExit` (`Tests/CCP.Avalonia.Tests/KnockCardTests.cs:605`). Moving those two lines fixed both (`43f2027b2d`).
- Improvement:
  - Short term (navigation pointer): Add a one-line trigger in `CLAUDE.md` under "Traps that compile clean and fail later" naming the exact source-scan test filter to run whenever `CCP.Avalonia/App.axaml.cs` is edited.
  - Long term (automated check design): Relax those two regexes to verify ordering (`A` precedes `B` in the method) rather than strict line adjacency, so adding unrelated service startup or disposal lines does not produce false failures.

### 3. Tool economy (Medium): Unfiltered `dotnet test` builds emit 320 KB of pre-existing warnings per run
- Evidence: Six of Worker 1's build/test logs (`task-98`, `task-135`, `task-157`, `task-211`, `task-220`, `task-281`) were each ~321 KB because `CCP.Avalonia` and `CCP.Avalonia.Tests` emit hundreds of pre-existing `CS0105`, `CS0108`, `xUnit1051`, and `xUnit2031` warnings on every rebuild, truncating actual assertion failures in tool output.
- Improvement: For iterative TDD runs, build once with quiet verbosity (`-v:q` or `/clp:ErrorsOnly`) and pass `--no-build` on repeated filter runs, then check warnings only on changed files during verification.

### 4. Navigation (Medium): Hidden `CoreSecrets` indirection on `AppSettings.AuthToken` tripped both workers
- Evidence: On 2026-11-29, both Worker 1 and Worker 2 independently spent debugging cycles discovering that `AppSettings.AuthToken` reads from `CoreSecrets.Retrieve(CoreSecrets.AuthToken)` (`CCP.Core/Models/AppSettings.cs:8066-8069`), so assigning `AuthToken` directly in headless tests does not satisfy `FriendsHead.Identity()`.
- Improvement: Add a one-line pointer in `CLAUDE.md` (or `Tests/CCP.Avalonia.Tests/TestIsolation.cs` header) documenting that signed-in headless tests must seed `CoreSecrets.RetrieveProvider` (and `GameWindow.Server` for `GameWindow.OpenChessLobby`).

### 5. Information access (Low): Full `.sln` Windows cross-compile times out on 2-CPU cloud VMs
- Evidence: `CLAUDE.md:72-75` recommends `dotnet build ConditioningControlPanel.sln -c Release -p:EnableWindowsTargeting=true ...`, which exceeded the 10-minute command timeout on this 2-CPU / 8 GB VM during Worker 2's run.
- Improvement: Document in lane briefs that on 2-CPU cloud VMs, `bash .github/scripts/core-guards.sh` plus targeted call-site checks (or single-project `--no-dependencies` build when needed) replaces full-solution Windows builds.
