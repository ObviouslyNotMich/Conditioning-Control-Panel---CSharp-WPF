# Retrospective: Row 1 Worker Session (`35fbcf9cf4c47fbb928645ae9eccb183`)

Date: 2026-12-01
Session reviewed: Row 1 worker (`agy/s14-tube-zorder-stand-down`, `35fbcf9cf4c47fbb928645ae9eccb183`), chosen as the lane session with the most friction (74 minutes wall-clock from 00:09 to 01:23 UTC, 13 background build/test logs, one verifier FAIL on `aea52ed3d1`, and one rework cycle landing at `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@567656df44`).
Primary sources:
- Worker task logs under `/home/antigravity/.gemini/jetski/brain/35fbcf9cf4c47fbb928645ae9eccb183/.system_generated/tasks/` (`task-11.log` through `task-196.log`).
- Cross-worker lock contention evidence in `/home/antigravity/.gemini/jetski/brain/72c83c2e6445380ba7cb5c7d65ed7825/.system_generated/tasks/task-115.log` (Row 3) and `task-77.log`, `task-93.log`, `task-155.log`.
- Verifier reports from `c29d4d56a3f28d83d89ea91fd112c979` on `aea52ed3d1` (FAIL) and `567656df44` (PASS).
- Repo context `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`CLAUDE.md`, `.github/workflows/build.yml`).

## Improvement Candidates (Ordered by Severity)

### 1. Tool Economy and Build Serialization: `flock /tmp/dotnet.lock` Deadlocks on `VBCSCompiler`
- **Category:** Tool economy / Automated checks
- **What happened:** The lane brief specified `flock /tmp/dotnet.lock dotnet test ...`. Without `-o` (close lock fd before exec) and `-p:UseSharedCompilation=false -nr:false`, Roslyn's background `VBCSCompiler` and MSBuild worker nodes inherited the open fd for `/tmp/dotnet.lock` and kept holding it after `dotnet` exited. Multiple parallel test commands across Row 1 and Row 3 stalled until Row 3 ran `dotnet build-server shutdown` (`task-115.log`) and switched to `flock -o`.
- **Change to make:** Provide a single shared wrapper script (for example `scripts/locked-dotnet-test.sh` or in the lane harness) that runs `flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false -nr:false`, and point workers at that wrapper instead of bare `flock /tmp/dotnet.lock dotnet test`.

### 2. Automated Checks / Navigation: Avalonia `Window.Show()` After `Hide()` Raises `Opened`
- **Category:** Navigation / Coding standards (Avalonia lifecycle trap)
- **What happened:** In `aea52ed3d1`, Row 1 added `PropertyChanged += OnVisibilityChangedForStacking` in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.InputShape.cs` assuming re-showing a hidden window needed a separate `IsVisibleProperty` hook. Because that branch had no test in `aea52ed3d1`, a real double-sink bug (`Show()` after `Hide()` fires both `IsVisibleProperty` and `Opened -> ApplyStacking()`) went unnoticed until the verifier flagged the untested branch. Writing the test immediately went red (`5` sinks instead of `4`) and led to deleting the redundant handler (`567656df44`).
- **Change to make:** Add a one-line trap entry under `## Traps that compile clean and fail later` in `CLAUDE.md`: in Avalonia, `Window.Show()` after `Hide()` fires `Opened` again (unlike WPF), so stacking hooks wired to `Opened` already cover re-show without a second `IsVisibleProperty` listener.

### 3. Review and Test Completeness Gate: Every New Branch in Production Diff Must Have a Test
- **Category:** Coding standards (reviewer checklist)
- **What happened:** `aea52ed3d1` added two explicit branches (`|| w is EmergencyExitWindow` in `GameActivity.IsHost` and `OnVisibilityChangedForStacking` in `AvatarTubeWindow.InputShape.cs`) that were not exercised by `GameActivityTests.cs`. Verifier `c29d4d56` caught both on the first pass, which prevented a real bug from shipping, but cost an extra 13-minute rework and re-verification cycle.
- **Change to make:** Add one explicit completion criterion to worker briefs (before committing): verify every added conditional branch or type case in the production diff has a test that fails if that branch is deleted.

### 4. Tool Economy: 350 KB of `AVLN3001` Build Warnings Flood Every Test Log
- **Category:** Tool economy / Information access
- **What happened:** Every `dotnet test` build in Row 1 (`task-117.log` 338 KB, `task-131.log` 563 KB, `task-190.log` 339 KB) and across both verifiers emitted hundreds of pre-existing `AVLN3001` warnings for unrelated `.axaml` windows, truncating command output and forcing extra file reads to inspect actual warnings or test failures.
- **Change to make:** Either pass `-p:NoWarn=AVLN3001` in the locked test wrapper (or filter build output to changed files / errors while running `--verbosity minimal`), and track fixing or suppressing `AVLN3001` in `CCP.Avalonia.csproj` separately.

### 5. Automated Checks: Mechanical Guardrail for Port Rules (Diff Size, Punctuation, Parity Ledger Row)
- **Category:** Automated checks
- **What happened:** Every worker and verifier manually audited the same mechanical port constraints: total changed lines under 300, no `.agents/` files staged, no em/en dashes or exclamation marks in added prose/comments/commit messages, and single-row edits in the 3.6 MB `docs/avalonia-parity.html` without setting `verified`.
- **Change to make:** Replace manual checks with a small pre-commit or verifier helper script that checks `git diff --numstat`, scans added prose/comments/commit message for em dashes, en dashes, or exclamation marks, verifies `.agents/` is absent, and confirms `docs/avalonia-parity.html` touches at most one `<tr>` without changing status to `verified`.

### 6. Coding Standards: Place Global Test Hook Mutations Inside `try`
- **Category:** Coding standards (minor)
- **What happened:** Both Row 1 (`GameActivityTests.cs`) and Row 3 (`ChaosHudTooltipTests.cs`) assigned static test hooks (`NativeWindowOwner.HandleForTests`, `ToolTipLifetime.Time`) or `CoreSettings.Current` fields just above `try { ... } finally { ... }`, mirroring existing `MainWindowThemeParityTests.cs:347-354`. If a window constructor throws before `try`, `finally` does not restore the hook.
- **Change to make:** Keep this as a brief reviewer check (judgement call) and fix the reference pattern in `MainWindowThemeParityTests.cs` so future workers do not copy the pre-`try` assignment.
