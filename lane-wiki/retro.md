# Retrospective: Row 4 (`s12-browser-offline-chip`) and Lane Friction (2026-11-29)

Session reviewed: `aee7c217eaae33640be5a30c320fbd0a` (Row 4 worker, 63 minutes wall-clock for a 64-line diff across 3 files), cross-referenced with Row 1 (`79b64402ab0b95981b7a7f6e422090e1`, 72 minutes) and Row 3 (`7f27148dff21dac1d7e13fbb5fdfea0c`, 68 minutes) on `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.

## Findings (ordered by severity)

### 1. Tool economy / Build serialization: `flock /tmp/dotnet.lock` leaked to `VBCSCompiler`
- What happened: Row 4's initial `flock /tmp/dotnet.lock dotnet test ...` run spawned the background Roslyn `VBCSCompiler` server, which inherited fd 3 on `/tmp/dotnet.lock` and held the exclusive lock for up to 10 minutes after `dotnet test` exited. The same lock leak stalled Row 1, Row 3, and Row 5 until workers ran `dotnet build-server shutdown` and switched to `flock -o /tmp/dotnet.lock` with `-p:UseSharedCompilation=false`.
- Concrete improvement: Provide a tiny repo helper script (or update lane runner instructions) wrapping serialized builds as `flock -o /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false` (and pass `--no-restore` / `--no-build` on consecutive test runs). Also document this under `CLAUDE.md` `## Build` so every worker starts with `-o` and `-p:UseSharedCompilation=false` from its very first build.

### 2. Information access / Navigation: `origin/main` vs `sync/73-linux` WPF line drift and stale `cloud-r72-*` PRs
- What happened:
  1. `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs`, `OverlayService.cs`, and `CompanionLinkLauncher.cs` differed between `origin/sync/73-linux` (`ab1886865d`) and `origin/main` (`3e548931e9`), so checking WPF lines directly in the worktree gave stale line numbers unless workers ran `git show origin/main:<path> | nl -ba`.
  2. Eleven of the fourteen PRs listed under `check open PRs` were unmerged Nov 4-11 `avalonia-port/cloud-r72-*` PRs targeting obsolete files/symbols (`SettingsTabView.BrowserMedia.cs`, `_pendingBrowserAutoplay`, `ReassertFullscreenEffects`) that do not exist on `sync/73-linux`. Determining whether `#4621`, `#4655`, and `#4423` were active overlaps or superseded `r72` PRs took significant upfront coordinator work.
- Concrete improvement: Include each listed PR's `baseRefName` and `createdAt` in lane briefs (or filter `check open PRs` to PRs targeting `sync/73-linux` / `port/7.2` plus active restacks), and keep the `git show origin/main:<path> | nl -ba` citation command as a top-level pointer in worker briefs.

### 3. Automated checks: punctuation and diff-size guardrails
- What happened: Verifiers had to manually scan diffs and commit messages for em/en dashes, exclamation marks, 300-line diff caps, and single-row `docs/avalonia-parity.html` edits. `python3 .github/scripts/avalonia_docs.py` and `bash .github/scripts/core-guards.sh` exist and work well, but no local check script covers the punctuation rule or 300-line diff cap.
- Concrete improvement: Add a lightweight mechanical check command (run by workers before commit and verifiers during review) that checks `git diff --numstat <base>..HEAD` sum < 300, rejects em/en dashes and exclamation marks in added comments/docs/commit messages, and invokes `python3 .github/scripts/avalonia_docs.py` when `docs/` changed.

### 4. Navigation: `SandboxNet.Allows` loopback URL requirement in headless tests
- What happened: In Row 3 (`7f27148dff21dac1d7e13fbb5fdfea0c`), a headless remote-supersede test initially failed because a non-loopback URL was rejected by `SandboxNet.Allows`, requiring a retry with `https://127.0.0.1/remote-video`.
- Concrete improvement: Add a one-line navigation pointer in `CLAUDE.md` `## Traps that compile clean and fail later` noting that headless browser tests must use loopback URLs (`https://127.0.0.1/...`) to pass `SandboxNet.Allows`.

### 5. Coding standards (minor test hygiene)
- What happened: Verifier for Row 4 (`656a1905cbf5a417e793fe289a18b9ea`) noted that `Tests/CCP.Avalonia.Tests/CompanionLinkLauncherTests.cs` sets `CoreSettings.ServiceProvider` and `App.Notifications.AttachHost` immediately before `try` (copying `CompanionVideoAutoPlayTests.cs:27-34`). If `new MainShellWindow()` threw, `finally` would not restore those statics.
- Concrete improvement: Move static hook mutations inside `try` in new tests (judgement call for verifier review).
