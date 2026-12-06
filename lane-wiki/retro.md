# Retrospective: Worker Session `9c18af7aa5d267024182987998b78000` (`s21-a11y-icons-b`)

Recorded on 2026-12-05 for lane `agy17-a11y-b` ([index.md](index.md), [lane-plan.md](lane-plan.md)).

## Session Summary (2026-12-05)

- Repo and commits: `CC-Labs-it/Conditioning-Control-Panel` base `be9ccf902a` (`sync/73-linux`), WPF reference `19cf63a29d` (`origin/main`), initial worker commit `f8c5f3f6be`, verifier-amended commit `d5757aa193`.
- Timing: roughly 37 minutes (`21:18` to `21:55` local on 2026-12-05) for initial commit `f8c5f3f6be` (6 `AutomationProperties.Name` additions across 2 `.axaml` files plus an 81-line test), followed by roughly 3 minutes (`22:05` to `22:07` local) to fix 1 verifier finding from session `d2bd6be77284ce615259a1a30a7f6440` into `d5757aa193` (93-line test).
- Primary sources inspected on 2026-12-05: worktree `/home/antigravity/worktrees/s21-a11y-icons-b`, commit diffs `be9ccf902a..f8c5f3f6be` and `f8c5f3f6be..d5757aa193`, task logs under `/home/antigravity/.gemini/jetski/brain/9c18af7aa5d267024182987998b78000/.system_generated/tasks/`, repo steering and CI files (`CLAUDE.md`, `CONTRIBUTING.md`, `.github/workflows/build.yml`, `.github/workflows/reference-render.yml`, `.github/scripts/core-guards.sh`, `.github/scripts/uia-parity.py`, `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`, `Tests/ConditioningControlPanel.Tests/LocalizationEncodingTests.cs`), and lane wiki pages ([a11y-icon-conventions.md](a11y-icon-conventions.md), [dotnet-flock.md](dotnet-flock.md)).

## Ranked Improvement Candidates

Ordered from highest to lowest severity across all `retro` categories.

### 1. [High] Automated checks: Missing deterministic guards for unnamed icon-only buttons and vacuous language-switch tests

- **Existing checks audited at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a` (2026-12-05):**
  - CI (`.github/workflows/build.yml`) ran `core-guards.sh`, sharded `CCP.Avalonia.Tests` (including `IconGuardTests.cs`), and headless render proofs; no repo-committed pre-commit hooks existed at `be9ccf902a`.
  - `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` enforced `fx:IconGlyph`, `FluentIcons.*` containment, and emoji/path ratchets, but had no check for `AutomationProperties.Name` on icon-only buttons despite the prose rule at `CLAUDE.md:155-156`. A scan at `d5757aa193` found 19 icon-only `<Button>` candidates across `CCP.Avalonia/**/*.axaml` still missing `AutomationProperties.Name`.
  - `.github/scripts/uia-parity.py` was wired into `.github/workflows/reference-render.yml`, but its docstring stated it never fails on a diff, so missing accessible names stayed report-only.
  - `Tests/ConditioningControlPanel.Tests/LocalizationEncodingTests.cs` checked UTF-8/Latin-1 mojibake only, not key coverage across `CCP.Core/Localization/Languages/*.json`. At `be9ccf902a`, `en.json` had 10,345 keys while `de.json` (plus `es`, `fr`, `ja`, `ko`, `pt-BR`, `ru`) had 9,589 keys (756 missing from `en.json`), `zh-CN.json` had 10,090 (256 missing), and `it.json` had 10,324 (21 missing).
- **Failure observed on 2026-12-05:** At `f8c5f3f6be`, `IconButtonNameTests2` copied `SetLanguage("de")` from sibling PR #6263 without checking whether `de.json` defined `deeper_editor_help_*`. All four keys were absent from `de.json`, so `Loc.Get` fell back to English and the test passed vacuously until verifier `d2bd6be77284ce615259a1a30a7f6440` caught it and required `"it"` plus `Assert.NotEqual(enValue, itValue)` in `d5757aa193`. At `be9ccf902a`, 35 test files in `Tests/CCP.Avalonia.Tests/` contained 49 `SetLanguage("de")` calls, making vacuous fallback a repo-wide risk.
- **Recommended fix:**
  1. Add a ratcheted `IconButtonAccessibleNameRatchet` test inside `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` (using `Baselines/*.count`) that flags `<Button>` elements containing only `<fx:IconGlyph>` or 1-to-2 character non-alphanumeric `Content` when `AutomationProperties.Name` is absent.
  2. Add a shared test helper in `Tests/CCP.Avalonia.Tests/` (for example `LocalizationTestAssert.AssertLiveBound(keys, assertControlMatches)`) that picks a locale with non-English values for every key and asserts `Assert.NotEqual(enValue, translatedValue)`, enforcing the "proof that cannot fail is not a proof" rule recorded in `CLAUDE.md:107`.

### 2. [High] Tool economy: `flock` fd leak deadlock and 245-262 KB warning flood per `dotnet test` call

- **Evidence from 2026-12-05 (`9c18af7aa5d267024182987998b78000` task logs):**
  - The lane brief and [a11y-icon-conventions.md](a11y-icon-conventions.md) (lines 20-21) instructed plain `flock /tmp/dotnet.lock dotnet test ...`. `VBCSCompiler` inherited the lock file descriptor and held `/tmp/dotnet.lock` after `dotnet test` exited, stalling subsequent runs (`task-123.log` stopped after `CCP.Core` at `05:39` UTC; `task-131.log` stayed 0 bytes at `05:40` UTC) until the worker ran `dotnet build-server shutdown` and switched to `flock -o /tmp/dotnet.lock` (recorded in [dotnet-flock.md](dotnet-flock.md)).
  - Wiki contradiction observed on 2026-12-05: [a11y-icon-conventions.md](a11y-icon-conventions.md) lines 20-21 still listed plain `flock /tmp/dotnet.lock` without `-o`, contradicting [dotnet-flock.md](dotnet-flock.md).
  - Every build-plus-test run emitted ~250 KB of pre-existing warnings (`task-109.log`: 262,038 bytes; `task-151.log`: 261,890 bytes; `task-169.log`: 244,905 bytes and 629 warnings, led by 294 `xUnit1051`, 100 `CS0618`, 89 `xUnit2031`, 41 `xUnit1031`, and 41 `AVLN3001`) before 6 lines of test results. That noise wastes context tokens and masks new warnings.
- **Recommended fix:**
  1. Standardize lane briefs and host helpers on `flock -o /tmp/dotnet.lock dotnet test <csproj> -c Release --nologo -clp:ErrorsOnly --filter "..."` (and `--no-build` on repeat filter runs when no code changed).
  2. Replace lines 20-21 of [a11y-icon-conventions.md](a11y-icon-conventions.md) with a single context pointer to [dotnet-flock.md](dotnet-flock.md) so the serialization command lives in one source of truth.

### 3. [Medium] Navigation: 37-minute manual audit across 154 files for 6 edits in 2 files

- **Evidence from 2026-12-05 (`be9ccf902a` vs `19cf63a29d`):**
  - The four target directories (`Views/Chaos`, `Views/Games`, `Views/Deeper`, `Views/Overlays`) held 8 `.axaml` files and 146 `.cs` files at `be9ccf902a`, while WPF counterparts on `origin/main` (`19cf63a29d`) sat across different folders (`Windows/`, `Controls/`, `Views/`, `Services/`).
  - Auditing all 154 files and cross-referencing `origin/main` (`task-66.log` shows broad `git grep` output including `Localization/Languages/*.json` and `docs/*.md`) consumed ~37 minutes even though only `ChaosHubWindow.axaml` and `DeeperEditorWindow.axaml` needed 6 edits.
- **Recommended fix:**
  1. Add a small audit script (for example `.github/scripts/audit-icon-buttons.py`) that scans specified `CCP.Avalonia/Views/*` folders for icon-only `<Button>` elements and code-behind `new Button` / `ToolTip.Tip` sites and prints candidate `origin/main` WPF paths via filename-stem lookup or `docs/avalonia-parity.html`.
  2. In lane briefs, instruct `git grep` against `origin/main` to scope to `ConditioningControlPanel/` with `:(exclude)ConditioningControlPanel/Localization` and `:(exclude)ConditioningControlPanel/docs` pathspecs so translation JSONs and design docs do not flood output.

### 4. [Medium] Global `CLAUDE.md` / `AGENTS.md`: Always-loaded sprawl and stale `net8.0` sediment

- **Evidence from 2026-12-05 at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`:**
  - Root `CLAUDE.md` spanned 299 lines (18,546 bytes) and `ConditioningControlPanel/CLAUDE.md` spanned 255 lines, paying context load on every turn regardless of task branch.
  - Factual sediment at `be9ccf902a`: `CLAUDE.md:13-19`, `CLAUDE.md:36`, and `CLAUDE.md:68` stated that `CCP.Core`, `CCP.Avalonia`, `CCP.VR`, `CCP.LinuxSmoke`, and `Tests/CCP.Core.Tests` target `net8.0` and need `DOTNET_ROLL_FORWARD=Major` for `net8.0` projects, whereas `CCP.Core/CCP.Core.csproj:16` and `CCP.Avalonia/CCP.Avalonia.csproj:17` targeted `net10.0` (matching `.github/workflows/build.yml:34-36`).
  - Task-specific porting gotchas (`CLAUDE.md:121-216`), historical stub counts (`CLAUDE.md:217-231`), and a static UI bucket table (`CLAUDE.md:233-249`) sat inline in root `CLAUDE.md` rather than behind progressive-disclosure pointers.
- **Recommended fix:**
  1. Prune root `CLAUDE.md` to architecture boundaries, active build/guard commands, and sharp context pointers per task branch (for example `docs/agents/avalonia-porting.md` for view porting and `docs/agents/core-moves.md` for Core extractions).
  2. Remove duplicated TFM facts from `CLAUDE.md` and leave `.csproj` files as the single source of truth so future SDK upgrades cannot drift.

### 5. [Low] Coding standards: Split mechanical rules from reviewer judgement calls

- **Evidence from 2026-12-05 (`f8c5f3f6be` -> `d5757aa193`):**
  - Verifier `d2bd6be77284ce615259a1a30a7f6440` caught the vacuous `"de"` language switch in ~3 minutes, confirming that separating implementation and review worked well.
  - At `be9ccf902a`, no `CODING_STANDARDS.md` existed in the repo, and [a11y-icon-conventions.md](a11y-icon-conventions.md) mixed mechanical rules (which belong in automated checks under Candidate 1) with genuine judgement rules (no invented copy beyond WPF; runtime language update parity with WPF code-behind).
- **Recommended fix:**
  - Introduce a concise review-only `CODING_STANDARDS.md` (not pushed into implementation context) limited to judgement checks that automated guards cannot verify: WPF copy parity against `origin/main`, runtime behavior parity, and checking that every new test can fail when its target behavior breaks.

### 6. [Low] Information access: Opaque per-locale key coverage when writing localization tests

- **Evidence from 2026-12-05 at `be9ccf902a`:**
  - Each file under `CCP.Core/Localization/Languages/*.json` held 9,589 to 10,345 keys (~500 KB), so verifying which locale translates a specific key required manual JSON inspection. Without a quick lookup helper, copying `"de"` from a sibling PR looked safe even though `de.json` omitted 756 keys from `en.json` while `it.json` omitted only 21.
- **Recommended fix:**
  - Expose a small test utility in `Tests/CCP.Avalonia.Tests/` (such as `LocTestHelper.PickTranslatedLocale(params string[] keys)`) that reads `LocalizationManager` / language JSONs and returns a locale whose values differ from English for every requested key, failing loudly if none exists.

### 7. [Low] No-ops: Unenforced prose rules and redundant guard restatements

- **Evidence from 2026-12-05 at `be9ccf902a`:**
  - `CONTRIBUTING.md:80` instructed contributors to "add the key to all nine files in `Localization/Languages/`" (10 files existed at `be9ccf902a`, and 7 of them lagged `en.json` by 756 keys). Unenforced prose did not alter agent or human behavior and drifted stale.
  - `CLAUDE.md:144-162` restated `FluentIcons.*` and emoji rules that `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` already enforced with explicit failure diagnostics; keeping only a short pointer to `IconGuardTests` and `fx:IconGlyph` avoids duplicated steering.
  - `CLAUDE.md:233-249` (historical UI bucket counts) provided background status rather than an actionable rule for scoped lanes like `s21-a11y-icons-b`.
- **Recommended fix:**
  - Delete or move historical status tables out of always-loaded steering files, replace prose copies of automated rules with pointers to the guard that enforces them, and remove or enforce the stale 9-file localization checklist line in `CONTRIBUTING.md`.
