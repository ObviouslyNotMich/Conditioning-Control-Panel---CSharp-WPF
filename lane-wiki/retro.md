# Retrospective: agy18-emi-exit-nudges (2026-12-06)

On 2026-12-06, this retrospective reviewed worker session `14beaf47c0c676c04131c7c658add043`, verifier session `b62177b951a1cfd6074b5d80e563aa7f`, and the overall `agy18-emi-exit-nudges` lane against [index.md](index.md), [setup-and-pr-landscape.md](setup-and-pr-landscape.md), [s20-emidesk-exit-nudges-decision.md](s20-emidesk-exit-nudges-decision.md), task logs under `~/.gemini/jetski/brain/`, and repository guardrails at `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`.

## Session Summary (2026-12-06)

- On 2026-12-06, row `s20-emidesk-exit-nudges` started from `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a` (`avalonia-port/agy-s12-emi-nudges`, PR #6009) and asked to wire `StopNudges` from `EmiDeskService.cs Shutdown` and reset `_shuttingDown` in `finally`, based on a stale "What is left" note in sibling PR #6202 (`CC-Labs-it/Conditioning-Control-Panel@ec65074e27`).
- As of `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`, neither `Shutdown()` nor `_shuttingDown` existed on START (both lived in PR #6202 at `ec65074e27`), while PR #6009 already called `StopNudges()` inside `UnwireAppEvents()` (`CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:53`), which PR #6202's `Shutdown()` invokes.
- On 2026-12-06, worker `14beaf47c0c676c04131c7c658add043` spent ~7 minutes building and running `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj` (filtered to `EmiDeskNudgesTests`, 8/8 passed) in Release before returning `skipped` under Rules #2 and #7.
- On 2026-12-06, verifier `b62177b951a1cfd6074b5d80e563aa7f` returned `PASS` on the `skipped` verdict, proved via read-only `git merge-tree --write-tree` that #6009 and #6202 merge cleanly on code hunks preserving `Shutdown() -> UnwireAppEvents() -> StopNudges()`, and caught two minor citation precision nits.

## Existing Guardrails Audited (2026-12-06)

As of `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`, the repository already enforced the following checks (none should be reinvented):

- CI workflow `.github/workflows/build.yml` (628 lines): `core-guards` job running `.github/scripts/core-guards.sh` (forbidden APIs in `CCP.Core` and XAML `clr-namespace` tripwire), `.github/scripts/test_avalonia_coverage.py`, `.github/scripts/test-plan-coverage.sh`, `.github/scripts/avalonia_docs.py` (enforcing single-line `<tr>` rows in `docs/avalonia-*.html`), and `.github/scripts/port-dashboard.py`; plus `core-linux`, `windows`, 5-shard `avalonia-linux` and `avalonia-windows` via `.github/scripts/avalonia-tests-sharded.sh`, `avalonia-coverage`, and perf-bench jobs.
- Snapshot workflow `.github/workflows/snapshot-lock.yml`: ran `Tests/CCP.Avalonia.Snapshot.Tests` on `avalonia-port/**` pushes.
- Source-scanning test guards: `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`, `FontGuardTests.cs`, `NativeBundleGuardTests.cs`, `ChaosVideoGuardTests.cs`, `GuardedMonoConsumerTests.cs`, plus WPF `*GuardTests.cs` under `Tests/ConditioningControlPanel.Tests/`.
- Local git hooks: `.git/hooks/` contained only `.sample` files on 2026-12-06, with no committed `.githooks/` or pre-commit hook.
- Steering files: root `CLAUDE.md` (300 lines, 18,546 bytes), `ConditioningControlPanel/CLAUDE.md` (256 lines, 16,987 bytes), and `docs/agents/{domain,issue-tracker,triage-labels}.md`. No `CODING_STANDARDS.md` existed at `304ba7c53a`.

## Improvement Candidates (Ranked by Severity)

### 1. [HIGH] Tool economy and Information access: Pre-build skip triage and sibling-PR verification

- **Evidence (2026-12-06):** Worker `14beaf47c0c676c04131c7c658add043` ran a full Release `dotnet test` build of `CCP.Avalonia.Tests` (`task-6.log`: 261,961 bytes, 677 compiler/analyzer warnings including `AVLN3001` and `xUnit2031`, ~7 minutes wall time) before confirming whether the target symbols (`Shutdown`, `_shuttingDown`) even existed on `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a` or whether #6009 + #6202 already closed the gap.
- **Root cause:** Row briefs inherited prose claims ("What is left" in PR #6202) without a read-only symbol/merge check against START, and worker execution ran baseline builds ahead of read-only applicability triage.
- **Environment change:**
  - Add a read-only pre-flight step before launching a worker or running `dotnet test`: grep START for every symbol named in the row brief (`git grep`), inspect sibling open PRs touching the same subsystem, and run `git merge-tree --write-tree <start> <sibling>` when sibling PRs overlap.
  - Gate baseline `dotnet test` execution on a passing applicability check: require baseline tests only when edits are planned, and allow a clean-tree `skipped` verdict without a 7-minute compile.
  - Pass `--nologo -v minimal /p:WarningLevel=0` (or redirect full MSBuild output to a file and inspect only errors/summary) when running baseline tests so 677 pre-existing warnings do not consume tool output budgets.

### 2. [HIGH] Automated checks: Cross-PR concurrency and shutdown-latch invariants for stacked EmiDesk branches

- **Evidence (2026-12-06):** Although `git merge-tree --write-tree` between `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a` (#6009) and `CC-Labs-it/Conditioning-Control-Panel@ec65074e27` (#6202) merged code hunks cleanly, it left two silent semantic defects that single-branch CI could not detect:
  1. PR #6009 converted `_summonGen` increments to `Interlocked.Increment(ref _summonGen)`, while PR #6202 (`EmiDeskService.cs:356` at `ec65074e27`) still used non-atomic `++_summonGen` inside `Shutdown()`.
  2. PR #6202's `Shutdown()` left `IsOut` unchanged and `StartNudges()` unguarded against `_shuttingDown`, with no exit-path test in `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs`.
- **Classification:** Mutating an `Interlocked`-managed field with bare `++`/`--` is a mechanical violation; it belongs in a deterministic check rather than a prose standard.
- **Environment change:**
  - Add a source-scan guard test in `Tests/CCP.Avalonia.Tests/` (matching existing `*GuardTests.cs` patterns) or a check in `.github/scripts/core-guards.sh` that fails if any field passed to `Interlocked.*(ref _field)` is mutated via bare `++`, `--`, or direct assignment outside constructors.
  - Once #6009 and #6202 share a branch, add the `App.FlushEmiDeskOnExit()` test case (resetting `_shuttingDown` in `finally`) to `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs` and guard `StartNudges()` on `_shuttingDown`.

### 3. [MEDIUM] Tool economy: `docs/avalonia-parity.html` single-line rows flooding `gh pr diff` and `grep`

- **Evidence (2026-12-06):** `docs/avalonia-parity.html` was 4,095,186 bytes at `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`, and `.github/workflows/build.yml:610-626` plus `.github/scripts/avalonia_docs.py:73-77` intentionally enforce one `<tr>...</tr>` per line. Running bare `gh pr diff` or unfiltered `grep` across PRs touching the ledger dumped huge single-line HTML rows into tool output until manually excluded.
- **Existing config checked:** At `304ba7c53a`, `.gitattributes` (lines 1-20) had no diff rule for `docs/avalonia-*.html`, and `docs/agents/issue-tracker.md:22` recommended bare `gh pr diff <number>`.
- **Environment change:**
  - Update `docs/agents/issue-tracker.md` and lane runbooks with positive diff/search commands: inspect PR file lists via `gh pr diff <n> --name-only`, read code diffs via `git diff <base>...<head> -- ':(exclude)docs/avalonia-*.html'`, and search code via `git grep <pattern> -- ':(exclude)docs/avalonia-*.html'`.
  - Evaluate marking `docs/avalonia-parity.html linguist-generated=true` in `.gitattributes` so web PR views collapse the generated ledger by default without breaking `.github/scripts/avalonia_docs.py`.

### 4. [MEDIUM] Information access: Single-branch `origin` fetch refspec blocked branch lookups

- **Evidence (2026-12-06):** The provisioned clone at `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel/.git/config` carried `fetch = +refs/heads/main:refs/remotes/origin/main`. Plain `git fetch origin <branch>` updated only `FETCH_HEAD` and did not create `refs/remotes/origin/<branch>`, stalling PR inspection and `git merge-tree` until explicit refspecs were supplied.
- **Environment change:**
  - Add a one-line step to lane bootstrap that sets multi-branch refspecs for active port namespaces (`git config --add remote.origin.fetch '+refs/heads/avalonia-port/*:refs/remotes/origin/avalonia-port/*'` and `'+refs/heads/sync/*:refs/remotes/origin/sync/*'`, or wildcard `'+refs/heads/*:refs/remotes/origin/*'`), so `origin/<branch>` refs populate on first fetch.

### 5. [MEDIUM] Navigation and Global `CLAUDE.md` / No-ops: Stale `net8.0` cache, steering sprawl, and missing Avalonia EmiDesk path pointer

- **Evidence (2026-12-06):**
  - **Navigation mismatch:** At `CC-Labs-it/Conditioning-Control-Panel@304ba7c53a`, Avalonia `EmiDeskService*.cs` partials lived under `CCP.Avalonia/Views/Windows/EmiDesk/` (`EmiDeskService.cs`, `EmiDeskService.AppMoments.cs`, `EmiDeskService.Nudges.cs`, `EmiDeskService.Speech.cs`, `EmiDeskService.Targets.cs`), whereas WPF placed `EmiDeskService.cs` under `ConditioningControlPanel/Services/EmiDesk/` and Core placed pure state machines under `CCP.Core/Services/EmiDesk/`. No navigation pointer in `CLAUDE.md` surfaced that head-vs-Core layout split.
  - **Stale cache and sprawl:** Root `CLAUDE.md` (300 lines, 18.5 KB) and `ConditioningControlPanel/CLAUDE.md` (256 lines, 17.0 KB) totaled 556 lines (~35.5 KB) of always-loaded context at `304ba7c53a`. Root `CLAUDE.md:13-19,36,68,84-85` still documented `net8.0` and `DOTNET_ROLL_FORWARD=Major`, even though `CCP.Core/CCP.Core.csproj:16`, `CCP.Avalonia/CCP.Avalonia.csproj:17`, `ConditioningControlPanel/ConditioningControlPanel.csproj:8`, and `.github/workflows/build.yml:34-36` all targeted `net10.0` at `304ba7c53a`.
- **Environment change (applying `writing-for-agents`):**
  - Remove cached TFM/roll-forward statements from `CLAUDE.md` so `.csproj` files remain the single source of truth.
  - Disclose branch-specific reference blocks in `CLAUDE.md` (Avalonia view-porting checklist at lines 121-250, Core file-move procedure at lines 251-264) into `docs/agents/` files behind crisp one-line context pointers triggered only on those branches.
  - Add a one-line navigation pointer for Avalonia head services colocated with windows (such as `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService*.cs` vs `CCP.Core/Services/EmiDesk/`).

### 6. [LOW] Coding standards: Grounding `file:line` citations in command output during cross-branch skip reports

- **Evidence (2026-12-06):** Verifier `b62177b951a1cfd6074b5d80e563aa7f` caught two minor citation precision errors in worker `14beaf47c0c676c04131c7c658add043`'s skip report: attributing singleton cleanup (`Tests/CCP.Avalonia.Tests/LaunchMigrationsTests.cs:145`) to `EmiDeskAppMomentsTests.cs:219-263`, and slight line offsets on WPF `Dispose()` (`:2133`) and `NoteRingOpened` (`:1250`) on `CC-Labs-it/Conditioning-Control-Panel@19cf63a29d`.
- **Classification:** Judging whether a `skipped` verdict preserves lifecycle contracts (`UnwireAppEvents()` re-wireability, cross-PR wiring) is a reviewer judgement call that belongs in a review checklist (not always-loaded `CLAUDE.md`). Verifying exact line numbers is mechanical.
- **Environment change:**
  - Instruct workers positively in the row/skip template to copy every `file:line` reference directly from `rg -n` or `git show <ref>:<path> | nl -ba` tagged with the exact commit SHA, avoiding cross-branch line drift.
  - Keep the skip-review contract checks (re-wireability, sibling-PR merge proof via `git merge-tree --write-tree`, residual follow-ups) in the verifier checklist rather than in implementation context.
