# Lane Retrospective (`agy-1129-pc-hosts`)

Date: 2026-11-29  
Focus session: **Worker `pc-1124-16`** (`50368d0c9c9811f6dba73d45753e0480`, initial commit `734dcf7c2f` -> fixed `155818d532`), plus cross-lane build-lock friction observed on `CC-Labs-it/Conditioning-Control-Panel@42848928e6`.

## What Went Worst on `pc-1124-16`
1. **`/tmp/dotnet.lock` starvation & orphaned test processes (highest wall-clock cost)**:
   - On the first pass, an earlier `dotnet` command without `-nr:false -p:UseSharedCompilation=false` left idle MSBuild / VBCSCompiler daemons inheriting FD 3 on `/tmp/dotnet.lock`, requiring a manual `dotnet build-server shutdown`.
   - Later, an unrelated verifier (`pc-1124-45`) ran `dotnet build Tests/ConditioningControlPanel.Tests` on Linux under `/tmp/dotnet.lock`; that Windows-only project timed out at 600s and left an orphaned child holding `/tmp/dotnet.lock`, blocking `pc-1124-16`, `pc-1124-43`, and `pc-1124-40` until the coordinator killed it.
   - During `pc-1124-16`'s fix pass, an earlier timed-out `dotnet test` left a child `CCP.Avalonia.Tests` host spinning at 115% CPU for 6+ minutes on `/tmp/dotnet.lock`, delaying `pc-1124-43` and `pc-1124-76`.
2. **Silent `-1` from `RootGrid.Children.IndexOf(LockdownVeil)` (`LauncherWindow.axaml:455`)**:
   - The worker assumed `LauncherWindow.axaml` matched WPF's visual tree (`LockdownVeil` direct child of `RootGrid`). In Avalonia at `42848928e6`, `LockdownVeil` was nested inside `ContentRoot`, so `IndexOf` returned `-1` and the test `Assert.Equal(launcherRoot.Children.IndexOf(veil), launcherSheet.InsertAt)` compared `-1 == -1` and passed!
3. **Oversized first diff (873 changed lines) + leaked test state (`CoreSettings.ServiceProvider`)**:
   - First pass shipped 797+/76- with dead test code (`StubShopHandler`, unused HTTP/secrets plumbing), duplicated 5-case message switch across `HandleCounter` and `HandleSheetMessage`, a failed-load leak in `LaunchPrizeCounter`, and an unrestored `CoreSettings.ServiceProvider` static mutation.
4. **Filter mismatch on partial test class**:
   - Prompt/brief used `FullyQualifiedName~GameWindowPrizeCounterTests`, which matches 0 tests because `GameWindowTests.PrizeCounter.cs` defines `PrizeCounter_*` methods on partial class `GameWindowTests`.

## Environment Improvement Candidates (Ranked by Severity)

### 1. [Automated check / Tool economy] Wrapper script for serialized `dotnet` commands (`scripts/dotnet-locked.sh`)
- **Problem:** Bare `flock /tmp/dotnet.lock dotnet ...` leaks FD 3 into MSBuild node-reuse daemons, VBCSCompiler servers, and timed-out `vstest` children. It stalled the lane three separate times.
- **Change:** Provide a 10-line wrapper (or standard lane invocation) that:
  - Runs `dotnet` inside its own process group (`setsid` / `timeout --kill-after=10s 300s ...`) so a timeout kills the entire tree and never leaves an orphan holding the lock.
  - Always passes `-nr:false -p:UseSharedCompilation=false` (and `--blame-hang-timeout 90s` for `dotnet test`).
  - Rejects Windows-only `ConditioningControlPanel*.csproj` builds on Linux immediately instead of hanging for 600s.

### 2. [Automated check] Mechanical guardrail for static `CoreSettings.ServiceProvider` leaks and em dashes
- **Problem:** Across 6 rows, verifiers repeatedly had to audit `CoreSettings.ServiceProvider` restoration in `finally`, fire-and-forget `Task.Run` / `ContinueWith` exception handling, and em dashes in C# comments by hand.
- **Change:** Add a tiny check in `.github/scripts/` (or extend `.github/scripts/core-guards.sh` / test analyzer) for:
  - Any `CoreSettings.ServiceProvider =` in `Tests/CCP.Avalonia.Tests/` outside a shared `IDisposable` test-scope helper (e.g. `GameWindowTests.Run`), making static pollution impossible by construction.
  - `Assert.True(insertAt >= 0)` / visual-tree hierarchy checks in `LauncherWindow` tests so `IndexOf(...) == -1` can never silently match `-1 == -1`.

### 3. [Navigation] Point workers directly at WPF source-text tests before moving types to `CCP.Core`
- **Problem:** `Tests/ConditioningControlPanel.Tests/` contains several source-reading tests (`PrizeCounterHostTests.cs:86` asserting `"RequestSignIn(_host.Window)"`, `CounterWearRouteTests.cs`, `GameCounterDoorTests.cs`, `CounterSheetRulesTests.cs`). Because Windows-only tests cannot run on Linux, `pc-1124-40`'s worker missed `PrizeCounterHostTests.cs:86` until its verifier grepped `Tests/ConditioningControlPanel.Tests/`.
- **Change:** Add a 2-line navigation pointer to `CLAUDE.md` / lane architecture docs: *"Before moving or editing WPF `Services/` files on Linux, grep `Tests/ConditioningControlPanel.Tests/` for `Read(` and `Assert.Contains` against the edited file/method names."*

### 4. [Tool economy] Pre-build `CCP.Avalonia.Tests` once per worktree and run narrow `--no-build` filters
- **Problem:** Full `dotnet test` rebuilds + broad Avalonia filters (`LockdownVeilTests`, `GameWindowTests.PrizeCounter`) take 2-5 minutes each on 2 CPUs. Running `dotnet build -nr:false -p:UseSharedCompilation=false` once and following with `--no-build --filter ...` cut re-verification times to 6-50 seconds.
- **Change:** Standardize worker & verifier briefs on exact class/method filter names (`FullyQualifiedName~PrizeCounter` instead of nonexistent `GameWindowPrizeCounterTests`) and `--no-build` on re-runs when no code changed.

### 5. [Coding standards / Review boundary] Keep verifiers strictly on `ponytail-review` + `code-review`
- **What worked well:** Every single `NEEDS_FIX` round caught real, high-impact bugs before push (`PrizeCounterHostTests.cs:86` Windows CI break, `LauncherWindow.axaml` `LockdownVeil` `-1` index, async sign-in static race, `DeskEquipmentSync.Dispose()` race leaving `EmiDeskEquipPushOwed` stuck `true`, `GameCounterSheet` animated-close focus loss, `CloseAllForPanic` stealing standalone openers). Running fresh verifiers on every row paid for itself many times over.
