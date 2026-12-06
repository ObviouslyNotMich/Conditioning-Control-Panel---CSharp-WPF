# Retrospective: agy17-loc-windows (2026-12-05)

Post-lane retrospective following `retro/SKILL.md` and `writing-for-agents/SKILL.md`, focused on the worst-performing worker session in lane `agy17-loc-windows`: Part A Worker (`0e0908d4a62dc22e537693d444d7fe5c`), plus the line-budget overshoot in interrupted Part B Worker 1 (`f644be20af325a7f6113c475900760ff`).

## Primary Sources Inspected

- Base commit `be9ccf902a` (`origin/sync/73-linux`), Part A initial commit `796d4d944eed` (+229/-54), Part A amended commit `5aca52a400` (+243/-54), Part B commit `f1eadb6eab` (+251/-32).
- Part A Worker task logs: `/home/antigravity/.gemini/jetski/brain/0e0908d4a62dc22e537693d444d7fe5c/.system_generated/tasks/task-{108,172,180,197,205,221,229,250}.log` (`transcript.jsonl` absent).
- Part B Worker 1 task logs: `/home/antigravity/.gemini/jetski/brain/f644be20af325a7f6113c475900760ff/.system_generated/tasks/task-{96,141}.log` (`transcript.jsonl` absent).
- Comparison logs from Part A Reviewer (`83935798073eccf344e5bc6c884c0fd2`) and Part B Worker 2 (`bef8894469364ed6f38b6800c1885b73`).
- Lane wiki: `/home/antigravity/lane-wiki/{setup.md,scope-and-overlap.md,part-a-notes.md}`.
- Repo guardrails and steering docs: `.github/scripts/core-guards.sh`, `.github/scripts/avalonia-tests-sharded.sh`, `.github/workflows/build.yml`, `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`, `CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`.

## What Went Wrong

1. **Part A Worker (`0e0908d4a62dc22e537693d444d7fe5c`)** hit a cross-file binding conflict in `task-108.log` (`TxtBrowserStatus` stayed `"● Non Installé"` instead of `"● Hors ligne"` because `SettingsTabView.BrowserCard.cs:390` kept a live `LocBinding` underneath a local `status.Text` write), tripped `IconGuardTests.IconEmojiRatchet` late in `task-205.log` (2m 53s run, `155 -> 154`), and shipped `796d4d944eed` with four review-caught defects fixed in `5aca52a400`: unisolated `CoreSettings.Current` mutation, an empty `catch { }` block, missing non-English fallback assertions, and a `LanguageChanged` handler not directly exercised by the test.
2. **Part B Worker 1 (`f644be20af325a7f6113c475900760ff`)** stacked on `5aca52a400` and was interrupted after overshooting the 300-line branch cap. Its verbose `WindowsLocTests.cs` (`task-96.log`, failing at lines 183 and 202 before implementation) pushed total churn past budget; replacement Part B Worker 2 landed `f1eadb6eab` at 283 changed lines (+251/-32) by compacting `WindowsLocTests.cs` to +67 lines with data-driven `Assert.All` checks.

## Improvement Candidates (Ordered by Severity)

### 1. [P0 - Automated checks] Mechanical guardrails missing for Avalonia code, tests, and diff budgets

- **Evidence:** The repo has no active git hooks (`.git/hooks/*.sample` only). `.github/scripts/core-guards.sh` covers `CCP.Core` forbidden APIs and WPF XAML `clr-namespace`, leaving four mechanical failures from `796d4d944eed` and `f644be20af325a7f6113c475900760ff` completely unguarded before review:
  1. Empty `catch { }` in `Tests/CCP.Avalonia.Tests/WindowsLocTests.cs` (`796d4d944eed`), violating `ConditioningControlPanel/CLAUDE.md:155` prose.
  2. Direct `CoreSettings.Current.* =` writes in tests without assigning `CoreSettings.ServiceProvider` (`796d4d944eed`).
  3. No automated diff line-count gate against base branch, allowing Part B Worker 1 (`f644be20af325a7f6113c475900760ff`) to exceed the 300-line lane budget (and risking the repo 600-line cap in `ConditioningControlPanel/CLAUDE.md:40-46`).
  4. `IconGuardTests` runs only inside shard 1 of `.github/scripts/avalonia-tests-sharded.sh:22`, so workers running `--filter FullyQualifiedName~WindowsLocTests` miss `Baselines/icon-emoji.count` ratchets until a 2m 53s pass (`task-205.log`).
- **Action:** Add a fast `scripts/avalonia-guards.sh` (wired into the `core-guards` CI job in `.github/workflows/build.yml:600-609` and an optional `.githooks/pre-commit`) that checks: (a) zero new empty `catch { }` blocks in `CCP.Avalonia/` and `Tests/`, (b) any test touching `CoreSettings.Current` sets `CoreSettings.ServiceProvider`, and (c) changed-line budget via `git diff --shortstat <base>...HEAD`. Pair every localization worker's test filter with `IconGuardTests` (`FullyQualifiedName~WindowsLocTests|FullyQualifiedName~IconGuardTests`).

### 2. [P0 - Information access] Missing subagent transcripts and broken `IconGuardTests` failure output

- **Evidence:**
  - Neither `0e0908d4a62dc22e537693d444d7fe5c` nor `f644be20af325a7f6113c475900760ff` has a `.system_generated/logs/transcript.jsonl` file on disk. Only raw command outputs under `.system_generated/tasks/` survived, forcing root-cause analysis to reconstruct reasoning from build logs, git reflogs, and `part-a-notes.md`.
  - In `Tests/CCP.Avalonia.Tests/IconGuardTests.cs:157-162`, the second and third concatenated message strings omit `$`, so `task-205.log` printed literal `{report}` (and line 159 prints literal `{lines}`) instead of listing the file whose emoji count changed from 155 to 154.
- **Action:** Prefix the trailing string literals in `IconGuardTests.cs:159,162` with `$` so ratchet failures immediately print the per-file site list. For agent runs, ensure subagent `transcript.jsonl` logs are persisted (or require interrupted/completed workers to append a 5-line status summary to a scratch log) so retros have full tool-call visibility.

### 3. [P1 - Tool economy] 600+ pre-existing build warnings flood every `dotnet test` log (237-262 KB each)

- **Evidence:** Four Part A Worker task logs (`task-108`, `197`, `229`, `250`) and Part B Worker 1's `task-96.log` hit 237-262 KB (643-735 lines each), with 62-80 KB truncated off the front. Each build emitted 620-700+ pre-existing warnings (`AVLN5001`, `AVLN3001`, `CS*`, 445 `xUnit20xx`, `CA1416`, `CA2022`; reviewer `83935798073eccf344e5bc6c884c0fd2/task-131.log` hit 969 warnings and truncated 925 KB). `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj:13` also pins `Microsoft.NET.Test.Sdk` 17.10.0, appending a `VSTEST_ARTIFACTS_DIRECTORY` warning to every test run.
- **Action:** Standardize local worker test commands to build once with `--clp:ErrorsOnly` (or `-p:WarningLevel=0` during fast loops) and run targeted tests with `--no-build`. At the repo level, upgrade `Microsoft.NET.Test.Sdk` and suppress or clear the 445 `xUnit20xx` and 132 `AVLN5001` baseline warnings so real diagnostics stay readable without truncation.

### 4. [P1 - Navigation] Hidden cross-file binding ownership and duplicated test-isolation boilerplate

- **Evidence:**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.OfflineMode.cs:80` assigned `TxtBrowserStatus.Text`, unaware that `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs:390` owned a live `TxtBrowserStatus.Bind(TextBlock.TextProperty, LocBinding(key))`. Discovering this cost a failing run (`task-108.log`) and a refactor to `status.Bind(...)` with `StringFormat`.
  - The isolated `SettingsService` harness already existed in `Tests/CCP.Avalonia.Tests/OfflineModeShellTests.cs:91`, yet Part A Worker had no pointer to it and had to re-implement `RunIsolated` in `5aca52a400` after review.
- **Action:** Co-locate a one-line comment at `MainShellWindow.OfflineMode.cs:80` naming `SettingsTabView.BrowserCard.cs:390` as the sibling binding owner. Extract `RunIsolated` into a shared `Tests/Shared/AvaloniaLocTestScope.cs` helper (single source of truth) and add one front-loaded context pointer in `CLAUDE.md` pointing Avalonia localization tasks to it.

### 5. [P1 - Global CLAUDE.md] Oversized, drifting steering files (556 lines combined) with stale caches

- **Evidence:** `CLAUDE.md` (300 lines, 18.5 KB) and `ConditioningControlPanel/CLAUDE.md` (256 lines, 17.0 KB) load 556 lines into context on every turn and carry stale environment caches that contradict the codebase:
  - `CLAUDE.md:13-19,36,68,84` states `net8.0` and `DOTNET_ROLL_FORWARD=Major`, while `CCP.Core.csproj:16`, `CCP.Avalonia.csproj:17`, `CCP.Avalonia.Tests.csproj:3`, and `.github/workflows/build.yml:36` all target `net10.0`.
  - `ConditioningControlPanel/CLAUDE.md:67,104,198,200` cites `9` files under `ConditioningControlPanel/Localization/Languages/*.json`, while the live files are `10` JSONs under `CCP.Core/Localization/Languages/` (verified in `WindowsLocTests.cs:54` and `f1eadb6eab`).
  - `CLAUDE.md:233-250` carries a static historical XAML LOC bucket table, and `CLAUDE.md:194-197` buries the live Avalonia `LocalValue` binding pitfall in prose inside a 300-line file (sprawl).
- **Action:** Apply `writing-for-agents` progressive disclosure: shrink root `CLAUDE.md` to live invariants and branch-triggered pointers, move the Avalonia porting pitfall catalog and WPF release/service inventories into `docs/` files, and delete stale `net8.0` and `9 language files` caches so `.csproj` and the filesystem remain the single source of truth.

### 6. [P2 - Coding standards] No `CODING_STANDARDS.md` separating review judgement from implementation

- **Evidence:** The repo has no `CODING_STANDARDS.md`. Judgement-call standards caught during Part A review (`796d4d944eed -> 5aca52a400`) and line-budget discipline learned from Part B Worker 1 (`f644be20af325a7f6113c475900760ff -> f1eadb6eab`) live only in ephemeral lane notes (`part-a-notes.md`).
- **Action:** Add a short `CODING_STANDARDS.md` consumed by the review agent (leaving implementation context light) covering judgement rules that automated greps cannot enforce:
  1. Assert `Assert.NotEqual(englishLiteral, Loc.Get(key))` right after switching locale so `LocalizationManager.SetLanguage`'s English fallback (`LocalizationManager.cs:104-114`) cannot pass tests tautologically.
  2. Prove every new `LanguageChanged` handler by asserting a control that depends on the handler, not a `{Binding}` control that updates without it.
  3. Budget test-file size before coding when a branch carries a strict line cap (prefer compact table-driven `Assert.All` helpers as in `f1eadb6eab`).

### 7. [P2 - No-ops] Steering prose and negations that spend context without changing behavior

- **Evidence:**
  - `ConditioningControlPanel/CLAUDE.md:87-90` ("Debug a Crash"), lines 120-146 (directory catalog of `Services/` and `Models/`), and lines 221-229 (NuGet package list already in `.csproj`) duplicate one-command environment lookups or default model behavior (no-ops).
  - `CLAUDE.md:148` uses a blanket negation (`"Never edit the JSON"`) that conflicts with legitimate new-key work like `f1eadb6eab` (14 new keys across 10 JSONs), and `ConditioningControlPanel/CLAUDE.md:155` leads with a negation (`"No new empty catch"`) before stating the positive target.
- **Action:** Delete the `.csproj`/directory/crash-debug no-ops from `ConditioningControlPanel/CLAUDE.md`. Rephrase `"Never edit the JSON"` to positive scoped guidance (`"Use IconLabel or StrBare for icon-prefixed keys rather than removing leading glyphs from existing JSON entries"`), and lead the logging rule with the positive pattern (`"Route caught exceptions to Diag.Swallowed(ex) or a typed catch with // swallow: reason"`).
