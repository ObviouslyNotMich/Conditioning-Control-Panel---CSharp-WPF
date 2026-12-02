# Retrospective: Worst Worker Session (`s14-deeper-force-close`) and Lane Friction

Date: 2026-12-01
Primary sessions reviewed:
- Row 1 Worker `b82ca309b45b8fa801a291647431267f` (`agy/s14-deeper-force-close`, commit `509582cbe` -> REJECT -> commit `086c2da2e` -> PASS; 14 background task logs under `b82ca309b45b8fa801a291647431267f/.system_generated/tasks/`).
- Cross-referenced Row 2 Worker `b1f203c6626c851f57d82f27e9431388` (`task-59.log`, 10m hang that deadlocked Row 1 and Row 2 on `/tmp/dotnet.lock`).

Findings are ordered by severity.

## 1. Automated Checks and Build Lock Hygiene (High)
- **Evidence**: Row 2's initial `flock /tmp/dotnet.lock dotnet test ...` (`task-59.log`) timed out at 10m while `CCP.Avalonia.Tests` hung and daemonized `VBCSCompiler` (PID 12507) inherited FD 3 (`/tmp/dotnet.lock`). Both Row 1 (`task-63.log`) and Row 2 blocked for ~15m until the coordinator killed PID 12323 and switched the lane to `flock -o` (`--close`) + `timeout` + `--disable-build-servers -p:UseSharedCompilation=false --blame-hang-timeout`. Later, Row 1's combined run `DeeperEditorForceCloseTests|ShellTrayTests` (`task-196.log`) tripped `--blame-hang-timeout 45s` on a 5-row `[Theory]` (`ShellTrayTests.WhatComesAfterAnXDuringTheRecheckDecidesIt`) under 2-CPU contention.
- **Improvement**: Provide a tiny wrapper script in the harness (e.g., `~/bin/locked-dotnet-test`) that enforces `flock -o /tmp/dotnet.lock timeout -k 10s 360s dotnet test ... -c Release --disable-build-servers -p:UseSharedCompilation=false --blame-hang-timeout 90s`. That turns a fragile multi-flag convention into a single mechanical guardrail that no worker can forget.

## 2. Coding Standards and Review Checklist for Owned Avalonia Windows (High)
- **Evidence**: Row 1 Worker passed its initial 2 tests (`509582cbe`) because it tested `RequestExit()` with an owned editor and tray hide with an **unowned** editor (`editor.Show()`). Row 1 Verifier (`f5e883f9`) rejected the commit after spotting that Avalonia 11 fires `OwnedWindows` `Closing(WindowCloseReason.OwnerWindowClosing)` before `MainShellWindow.OnClosing`, breaking direct `shell.Close()` exit (no tray), X-to-tray hide, and Lockdown's `EscapeKinds.Close` tripwire. Fixing and re-verifying added ~34 minutes and 8 more test runs.
- **Improvement**: Add a short reviewer rule (and a pointer in `port-rules.md` / `avalonia-closing-order.md`) for any change touching `Closing`/`OnClosing` on a child window opened via `Show(owner)`: require headless tests with an **owned** child (`child.Show(shell)`) across all three shell close modes (no-tray direct `Close()`, tray-hide direct `Close()`, and Lockdown active on both `RequestExit()` and direct `Close()`).

## 3. Tool Economy: 300 KB Compiler Warning Spam per `dotnet test` Run (Medium)
- **Evidence**: Every build-and-test log in Row 1 (`task-73.log` 330 KB, `task-105.log` 313 KB, `task-128.log` 312 KB, `task-188.log` 312 KB, `task-230.log` 328 KB) emitted ~310 KB of pre-existing `CA1416`, `xUnit1051`, `xUnit2031`, and `CA2022` warnings from untouched test files before VSTest started, forcing log truncation and wasting context/IO on every TDD cycle.
- **Improvement**: Pass `-clp:ErrorsOnly;Summary` (or `/p:RunAnalyzers=false` during intermediate red/green TDD runs, reserving analyzer warnings for the final compile) and reuse `--no-build` whenever only `--filter` changes.

## 4. Tool Economy: Serialized Cold Compiles Across Separate Worktrees (Medium)
- **Evidence**: Six worktrees built from the identical START commit `fd50c5c0f` each ran a full cold Release build (~4 minutes each) under the single `/tmp/dotnet.lock`, spending ~24 minutes on identical compilations of `CCP.Core` and `CCP.Avalonia`.
- **Improvement**: Keeping worktrees isolated is required for safe parallel edits, so avoid running more than 2-3 workers simultaneously against the single lock, and keep cold-build timeout at 360s (`dotnet-lock.md`). Where NuGet restore/obj caching is allowed, pre-building START once in a template or sharing MSBuild binary caches would cut cold compiles significantly.

## 5. Information Access: Single-Branch Refspec and WPF `origin/main` Drift (Low)
- **Evidence**: The pre-cloned repo used single-branch fetch refspec `+refs/heads/main:refs/remotes/origin/main`, so `git fetch origin <branch>` did not create `refs/remotes/origin/<branch>` until explicitly mapped. Additionally, `ConditioningControlPanel/Services/Deeper/EnhancementLibrary.cs` and `MainWindow.WindowChrome.cs` differed between PR #5892 (`fd50c5c0f`) and `origin/main` (`3e548931`).
- **Improvement**: Keep the setup step that maps explicit remote tracking refs and checks `git diff START origin/main -- ConditioningControlPanel/...` up front (recorded in `setup.md`), preventing workers from citing stale WPF lines from the PR branch checkout.
