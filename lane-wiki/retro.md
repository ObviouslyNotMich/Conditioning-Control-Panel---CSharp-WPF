# Retrospective: agy6-webview-host-n2 (2026-12-01)

Target sessions: Row 2 worker (`s14-webview-refocus-restore`, conversation `46556e575437f96f96f833626fd9e428`, 37 min wall clock) and its paired trigger in Row 1 worker (`s14-webview-main-owner`, `72d262435080e00fc17d97717a74f45c`) and Row 1 verifier (`3e6628f9375ccc77cb9b94a6d68e9c53`). All four rows passed verification on the first pass, so the worst session was determined by operational friction and wasted wall time.

## Candidates for Environment Improvement (Ranked by Severity)

### 1. Automated check / tooling wrapper: `flock /tmp/dotnet.lock` leaks lock FD into `VBCSCompiler` (High)
- **What happened**: On 2026-12-01, Row 1 worker and Row 1 verifier ran `flock /tmp/dotnet.lock dotnet test ...` as written in the lane prompt and subagent system prompt. Without `flock -o` (`--close`) and `-p:UseSharedCompilation=false`, MSBuild spawned a long-lived `VBCSCompiler` daemon that inherited the open `/tmp/dotnet.lock` file descriptor and held the lock after `dotnet test` exited. This stalled Row 2 worker (requiring manual lock diagnosis and `dotnet build-server shutdown`) and later stalled Row 2 verifier (PID 28397 from Row 1 verifier).
- **Fix**: Replace bare `flock /tmp/dotnet.lock` in lane prompts, worker/verifier system prompts, and shared runner scripts with a single wrapper script (for example `scripts/dotnet-locked.sh` or `flock -o /tmp/dotnet.lock dotnet ... -p:UseSharedCompilation=false`). Once `dotnet-flock-gotcha.md` was wired into Row 2 verifier, Row 3, and Row 4 briefs, zero lock stalls occurred.

### 2. Automated check: mechanical pre-commit / verifier check for diff line budget, punctuation, and parity line citations (Medium)
- **What happened**: Row 1 finished at 294 changed lines (6 lines below the 300-line ceiling) and cited `GameWindow.FypGhost.cs:86,166` in `docs/avalonia-parity.html` when the resume line landed at `:169` after edits. All four workers and all four verifiers manually re-checked em/en dashes, exclamation marks, `.agents/` exclusion, and line counts by hand.
- **Fix**: Provide a single deterministic shell check (`git diff --numstat`, regex scan for em dash, en dash, or exclamation mark in added comment/doc/commit lines, `docs/avalonia-parity.html` row-count check, and `.github/scripts/core-guards.sh`) that workers run before committing and verifiers invoke first. Per `retro` guidance, mechanical rules belong in a deterministic check rather than prose checklists.

### 3. Navigation / Information access: cross-PR merge hints and line-level overlap table (Medium)
- **What happened**: Three rows touched files overlapped by open PRs (`#5749` on `GameWindow.JustDropOwner.cs`, `#5960` on `GameWindow.FypGhost.cs`, `#6002`/`#6004` on `GameWindow.PrizeCounter.cs`). Fetching PR diffs once at the coordinator saved every worker from redundant `gh pr diff` calls and enabled Row 3 to match PR #5960's `ResyncWebRender` rename cleanly, while Row 1 and Row 2 surfaced concrete merge notes (`BackRoomHostService` vs PR #5749's `breakoutdemo` negative test, `ICounterSurface.FocusWeb` in PR #6002).
- **Fix**: Keep the coordinator pre-fetch step (`/tmp/pr*.diff` plus a short dated summary in `lane-wiki/setup-and-pr-checks.md`) as standard setup, and include a one-line symbol-alignment note when an open PR renames a shared helper.

### 4. Tool economy: worktree checkout + Release restore cost across four worktrees (Low)
- **What happened**: Each of the four worktrees checked out 30,043 files and compiled `CCP.Avalonia` + `CCP.Avalonia.Tests` from scratch in Release mode (~35-45 s per cold build on 2 CPUs). Passing `--no-restore` / `--no-build` on follow-up filtered test runs cut verification time significantly.
- **Fix**: Document `--no-build` for second-pass filtered test runs in worker/verifier briefs so verifiers and workers do not pay a duplicate Release build when only changing `--filter`.
