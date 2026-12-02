# Retrospective: Row 1 Worker (`s16-flash-remix-burst`) and Lane Friction (2026-12-02)

## Scope and Session Summary (2026-12-02)

- Target session: Row 1 Worker (`996ca11e5fcc7a2f51a7dad04dc97a5e`, branch `agy/s16-flash-remix-burst`), the slowest worker run in lane `agy15-flash` (~25 minutes active work plus lock stalls and a ~28-minute verifier rework cycle).
- Commits inspected on 2026-12-02:
  - Base: `CC-Labs-it/Conditioning-Control-Panel@61d197269321d31153ecb6a8687c34af303f666b` (`origin/avalonia-port/agy-r3-5724-flash-announce`, PR #5997).
  - Initial worker commit (rejected with `CHANGES_REQUESTED`): local commit `af58fe0beb82fb228a60312cf058181039125cf7` (2026-12-02 13:24:33 UTC).
  - Verified pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@1e79e2540cd9141c3a98ecb792f0d2cf843a7098` (2026-12-02 13:52:35 UTC; 4 files changed, 243 insertions, 9 deletions).
- Primary sources cited (not copied):
  - Task logs under `/home/antigravity/.gemini/jetski/brain/996ca11e5fcc7a2f51a7dad04dc97a5e/.system_generated/tasks/` (`task-57.log`, `task-73.log`, `task-88.log`, `task-96.log`, `task-104.log`, `task-118.log`, `task-124.log`, `task-132.log`, `task-149.log`, `task-159.log`, `task-180.log`).
  - Lane wiki pages: [index.md](index.md), [lane-setup.md](lane-setup.md), [lessons.md](lessons.md), [row-1-flash-remix-burst.md](row-1-flash-remix-burst.md), [row-2-flash-window-fade-ramp.md](row-2-flash-window-fade-ramp.md).
  - Repo checks and docs at `CC-Labs-it/Conditioning-Control-Panel@61d197269`: `CLAUDE.md`, `.github/scripts/core-guards.sh`, `.github/scripts/avalonia_docs.py`, `.github/scripts/avalonia-tests-sharded.sh`, `.github/workflows/build.yml`, `CCP.Core/Models/AppSettings.cs:693-704`, `CCP.Core/Models/PerkEffectsMode.cs:43-44`, `Tests/CCP.Avalonia.Tests/TestIsolation.cs`, and `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs` (updated at `1e79e2540`).
- Session timeline observed from task log timestamps on 2026-12-02:
  - 12:09:34 UTC (`task-57.log`, 342 KB, 789 warnings): baseline filtered test run passed 9/9 in 14 s.
  - 12:20:23 UTC (`task-73.log`, 233 KB, 586 warnings, 3 errors): first build of new tests failed on `CS0117` (`MonitorTarget.Primary` missing) and `CS0234` (`HapticSettings` namespace mismatch).
  - 12:21:13 to 12:57:40 UTC (`task-88.log`, `task-96.log`, `task-104.log`, `task-124.log`): two multi-minute build stalls (20 min and 16 min) consistent with `VBCSCompiler` holding `/tmp/dotnet.lock`, ending with a `ps` check (`task-124.log`).
  - 12:57:47 UTC (`task-118.log`): red proof run (3 failed, 9 passed in 17 s) before editing `FlashOverlay.Remix.cs`.
  - 13:05:15 UTC (`task-132.log`, 325 KB, 738 warnings): green run after implementation (12/12 passed in 15 s).
  - 13:16:50 to 13:24:00 UTC (`task-149.log`, `task-159.log`): another 11.5-minute build gap followed by a broader 41-test filter that passed 40/41 and hit `System.DllNotFoundException` on `libvlc` in `FlashVoiceTests`.
  - 13:24:33 to 13:52:35 UTC (`af58fe0be` -> `task-180.log` -> `1e79e2540`): verifier returned `CHANGES_REQUESTED` for a `SuppressPerkNotifications = false` no-op restore leak in `JackpotRemixFlowTests.cs` and a `:67-118` vs `:67-127` line-range typo in `docs/avalonia-parity.html`; rework re-verified 12/12 pass in `task-180.log` (233 KB, 586 warnings).

## Ranked Environment Improvement Candidates (2026-12-02)

Candidates follow `retro` steps 1 to 4 and `writing-for-agents` principles, ranked from highest to lowest severity. Mechanical violations default to deterministic checks rather than written review rules.

### 1. [Critical] Automated checks: Missing mechanical guardrail on the one-way `AppSettings.SuppressPerkNotifications` setter

- **Date and code ref**: Observed on 2026-12-02 at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (`CCP.Core/Models/AppSettings.cs:693-704`, `CCP.Core/Models/PerkEffectsMode.cs:43-44`) and Row 1 commits `af58fe0be` -> `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@1e79e2540`.
- **What happened**: `AppSettings.SuppressPerkNotifications` delegates to `PerkEffectsRules.FromLegacySuppress`, where assigning `true` raises `PerkEffectsMode.Full` to `NoCards` while assigning `false` does nothing. In `af58fe0be`, Row 1 Worker saved, mutated, and restored `s.SuppressPerkNotifications` in two test `finally` blocks in `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs`, leaking `NoCards` across the shared testhost until the verifier caught it and triggered a ~28-minute rework cycle. At `61d197269`, `.github/scripts/core-guards.sh` had no check for this property, `.git/hooks/` contained only `.sample` files, `SuppressPerkNotifications` lacked `[Obsolete]` (unlike lines 98 and 465 to 469 of `AppSettings.cs`), and other tests (`Tests/CCP.Avalonia.Tests/AppSettingsRefreshTests.cs:69`, `Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs:56`, `Tests/CCP.Avalonia.Language.Tests/LanguageSelectorTests.cs:350`) already wrote the property directly. Note also that `ProcessStateSnapshot.Restore()` in `Tests/CCP.Avalonia.Tests/TestIsolation.cs:278-279` restores JSON snapshots after each test, masking broken `finally` blocks during isolated runs while leaving intra-test state leaks unflagged.
- **Classification**: Mechanical violation (fixed banned write pattern), not a coding-standards judgement call.
- **Recommended fix**:
  - Mark `AppSettings.SuppressPerkNotifications` with `[Obsolete("Legacy JSON migration view. Read or assign PerkEffects instead.")]` (keeping `[JsonProperty]` for wire compatibility) or add a baselined Guard 3 pattern in `.github/scripts/core-guards.sh` rejecting `.SuppressPerkNotifications\s*=` outside explicit JSON-migration tests (`PerkEffectsModeTests.cs`, `NotificationsSettingsSectionTests.cs`).
  - Run `bash .github/scripts/core-guards.sh` in a repo pre-commit hook or lane gate wrapper so the mistake fails in 1 second before review.

### 2. [Critical] Automated checks and Tool economy: Unwrapped `flock /tmp/dotnet.lock` leaks lock ownership to `VBCSCompiler`

- **Date and code ref**: Observed on 2026-12-02 across Row 1 (`996ca11e5fcc7a2f51a7dad04dc97a5e/.system_generated/tasks/task-88.log` through `task-149.log`) and Row 2 (`CC-Labs-it/Conditioning-Control-Panel@cee8715d3`, documented in [lessons.md](lessons.md) and [lane-setup.md](lane-setup.md)).
- **What happened**: Lane resource serialization wrapped `dotnet build` and `dotnet test` in `flock /tmp/dotnet.lock` on the 2-CPU / 8 GB VM without disabling shared compilation. The spawned `VBCSCompiler` daemon inherited the lock file descriptor and held `/tmp/dotnet.lock` for 10 minutes after `dotnet` exited. Row 1 Worker experienced three long stalls (20 minutes between `task-88.log` and `task-96.log`, 16 minutes between `task-104.log` and `task-124.log`, and 11.5 minutes between `task-132.log` and `task-149.log`), turning 15-second test runs into the dominant wall-clock bottleneck of the session.
- **Recommended fix**:
  - Provide a single lane wrapper script (such as `~/.local/bin/locked-dotnet`) that runs `flock /tmp/dotnet.lock dotnet "$@" -p:UseSharedCompilation=false -nodeReuse:false` (or closes the lock FD on exec via `O_CLOEXEC` and fails fast with a bounded `-w` timeout plus diagnostic output showing the holder PID).
  - Have lane setup run `dotnet build-server shutdown` before spawning workers and point every worker brief at the wrapper instead of raw `flock`.

### 3. [High] Tool economy: Unfiltered MSBuild warnings dump 1.13 MB into worker logs, and 29 KB single-line HTML parity rows bloat edits

- **Date and code ref**: Observed on 2026-12-02 in Row 1 task logs (`task-57.log`, `task-73.log`, `task-132.log`, `task-180.log`) and at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (`docs/avalonia-parity.html`, `.github/scripts/avalonia_docs.py`, `.github/workflows/build.yml:608-623`).
- **What happened**:
  - Four `dotnet test` invocations in Row 1 emitted 1.13 MB of compiler warnings (`task-57.log`: 342 KB / 789 warnings; `task-73.log`: 233 KB / 586 warnings; `task-132.log`: 325 KB / 738 warnings; `task-180.log`: 233 KB / 586 warnings). The top recurring noise was pre-existing analyzer chatter (`xUnit1051`: 260, `CS0618`: 103 to 204, `xUnit2031`: 81, `xUnit1031`: 40, `CS0105`: 20 to 23 per build). In `task-73.log`, 3 real compile errors (`CS0117`, `CS0234`) sat buried inside 586 warning lines.
  - At `61d197269`, `docs/avalonia-parity.html` was 3,603,203 bytes across 802 lines, with the `feat-flash` table row on line 515 spanning 29,419 characters on a single line (enforced by `.github/scripts/avalonia_docs.py:bad_lines`). Editing that 29 KB line directly wastes tool payload and contributed to the `:67-118` vs `:67-127` citation mismatch caught by Row 1 Verifier on `af58fe0be`.
- **Recommended fix**:
  - Pass `-clp:ErrorsOnly;Summary` inside the lane `dotnet` wrapper during inner-loop edit/test cycles and reuse `--no-build` on consecutive filtered runs, cutting log size by over 95% while keeping full warnings for a dedicated final check.
  - Add a small helper beside `.github/scripts/avalonia_docs.py` that appends a note to a row by `id` (without loading the 3.6 MB file into agent context) and checks every `path:start-end` code span in the edited note against the file's actual line count and changed diff range.

### 4. [High] Information access: Linux VM lacks CI's `libvlc` runtime packages and lacked a pre-flight git-author check

- **Date and code ref**: Observed on 2026-12-02 in Row 1 (`task-159.log`), Row 3 ([lessons.md](lessons.md), `CC-Labs-it/Conditioning-Control-Panel@ad7690b55` and `a75923433`), Row 2 ([row-2-flash-window-fade-ramp.md](row-2-flash-window-fade-ramp.md), `cee8715d3` -> `be0ba3694`), and `.github/workflows/build.yml:74,463` at `CC-Labs-it/Conditioning-Control-Panel@61d197269`.
- **What happened**:
  - CI installs `libvlc-dev vlc-plugin-base` on every `ubuntu-latest` job (`.github/workflows/build.yml:74,463`) because `FlashVoiceTests.Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration` (`Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs:331-357`) and `CCP.Avalonia --smoke` load native `libvlc`. Because those packages were missing on the VM, Row 1 Worker's 41-test verification run (`task-159.log`) failed 1/41 with `System.DllNotFoundException`, costing investigation time and repeating across Row 3.
  - VM setup wrote a GitHub API rate-limit JSON snippet into `~/.gitconfig` `user.name` and `user.email`, which went undetected until Row 3 Verifier flagged commit `a75923433` and forced author amends on earlier commits (including Row 2).
- **Recommended fix**:
  - Run a lane `env-setup` script before dispatching workers that installs `libvlc-dev vlc-plugin-base` (parity with CI), asserts `git config --global user.name` and `user.email` match valid non-JSON values, and records tool/library readiness in [lane-setup.md](lane-setup.md).

### 5. [Medium] Global AGENTS.md / CLAUDE.md: Oversized `CLAUDE.md` (300 lines, 18.5 KB) carries stale `net8.0` cache and 130 lines of branch-specific XAML prose

- **Date and code ref**: Inspected on 2026-12-02 at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (`CLAUDE.md:1-300`, `CCP.Core/CCP.Core.csproj:16`, `CCP.Avalonia/CCP.Avalonia.csproj:17`, `Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj:3`, `ConditioningControlPanel/ConditioningControlPanel.csproj:8`).
- **What happened**:
  - **Stale environment cache**: `CLAUDE.md:13-19,36,68,84-85` states that projects target `net8.0` and instructs agents to export `DOTNET_ROLL_FORWARD=Major`. At `61d197269`, all verified `.csproj` files and `.github/workflows/build.yml:34-36` already target `net10.0`, while the architecture block at `CLAUDE.md:11-20` omits `Tests/CCP.Avalonia.Tests` altogether.
  - **Missing progressive disclosure**: `CLAUDE.md:121-250` (~130 lines, ~43% of the always-loaded file) details WPF-to-Avalonia XAML view porting (`ControlTheme`, `IconGlyph`, `ContentPresenter`, `MainShellWindow.axaml.cs`, and the 183-file UI bucket census). Pure C# overlay tasks like Row 1 (`FlashOverlay.Remix.cs`) and Row 2 (`FlashOverlayWindow.cs`) touched zero `.axaml` files yet paid that context load on every turn.
  - **Negation-heavy rules**: Several paragraphs steer with prohibitions ("Do not propose a fork", "Never edit the JSON", "Do not 'fix' that by editing a `.csproj`") instead of concise positive commands.
- **Recommended fix** (applying `writing-for-agents` progressive disclosure and single-source-of-truth rules):
  - Slim `CLAUDE.md` to ~60 to 80 lines: an accurate `net10.0` project map (including `Tests/CCP.Avalonia.Tests`), the canonical build/guard/test commands, and front-loaded **context pointers** with one trigger per branch:
    - Porting a `.xaml` view, `ControlTheme`, or `IconGlyph`: read `docs/agents/avalonia-view-porting.md` (move `CLAUDE.md:121-250` there).
    - Moving a file into `CCP.Core`: read `docs/agents/core-migration.md` (move `CLAUDE.md:34-62,251-264` there).
    - Writing or running `CCP.Avalonia.Tests`: read `docs/agents/avalonia-testing.md` (covering `TestIsolation.cs`, `CoreSettings.Current.PerkEffects`, `avalonia-tests-sharded.sh`, and `libvlc-dev`).

### 6. [Medium] Navigation: Missing pointers to test seams, `CCP.Core` namespaces, and parity-ledger tooling caused avoidable compile retries

- **Date and code ref**: Observed on 2026-12-02 in Row 1 (`task-73.log`) and at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (`CCP.Core/Services/UI/MonitorTarget.cs:10`, `CCP.Core/Models/HapticSettings.cs:22`, `Tests/CCP.Avalonia.Tests/FlashWireTests.cs:265-273`, `Tests/CCP.Avalonia.Tests/TestIsolation.cs:50-56`).
- **What happened**: Row 1 Worker's first test build (`task-73.log`) failed with three symbol errors (`MonitorTarget.Primary` does not exist because `MonitorTarget` is a static class of string constants; `HapticSettings` lives in `ConditioningControlPanel.Models`, not `ConditioningControlPanel.Services.Haptics.Core`). Neither `CLAUDE.md` nor the lane docs pointed workers to existing exemplar tests (`Tests/CCP.Avalonia.Tests/FlashWireTests.cs:265-273` already demonstrates saving and restoring `s.PerkEffects`), to `Tests/CCP.Avalonia.Tests/TestIsolation.cs`, or to `.github/scripts/avalonia_docs.py` and `.github/scripts/test-plan-coverage.sh`. A similar navigation gap in Row 3 caused a duplicate `FlashScheduleRule` type collision with `ConditioningControlPanel.csproj` (`InternalsVisibleTo`, [lessons.md](lessons.md)).
- **Recommended fix**:
  - Create `docs/agents/avalonia-testing.md` (linked from `CLAUDE.md`) listing the headless test harness (`TestIsolation.cs`, `AvaloniaTestDispatcher`, `CCP_TEST_ORDER_SEED`), common `CCP.Core` model/service namespaces, and the exact parity-ledger check commands (`python3 .github/scripts/avalonia_docs.py` and `bash .github/scripts/test-plan-coverage.sh`).
  - Include one exemplar test file pointer in each worker brief (for Flash overlay work: `Tests/CCP.Avalonia.Tests/FlashWireTests.cs` and `JackpotRemixFlowTests.cs`).

### 7. [Low] Coding standards: No reviewer-only `CODING_STANDARDS.md` separates judgement-call checks from implementation context

- **Date and code ref**: Inspected on 2026-12-02 at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (confirmed `CODING_STANDARDS.md` absent at repo root; verified against Row 1 review of `af58fe0be` -> `1e79e2540` and Row 2 review of `cee8715d3` -> `be0ba3694`).
- **What happened**: The Row 1 Verifier caught both issues in `af58fe0be`, confirming the two-stage worker/verifier split caught real defects. Both of those defects were mechanical and belong in automated checks (Findings 1 and 3). Meanwhile, genuine judgement-call standards that no linter can substitute for (symmetric teardown of shared process state in test `finally` blocks, WPF parity fidelity against `origin/main` line citations, and open-PR overlap discipline as seen in Row 2's decision to leave `FlashOverlay.cs:147-153` untouched at `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@be0ba3694`) had no shared `CODING_STANDARDS.md` home and had to be repeated in each verifier brief.
- **Recommended fix**:
  - Add a short, verifier-only `CODING_STANDARDS.md` (not auto-loaded by implementation workers) containing only judgement-call review checks, keeping mechanical rules in `.github/scripts/core-guards.sh` and Roslyn attributes.

### 8. [Low] No-ops: Stale and non-behavioral lines in `CLAUDE.md` and `docs/agents/domain.md` add context drag

- **Date and code ref**: Inspected on 2026-12-02 at `CC-Labs-it/Conditioning-Control-Panel@61d197269` (`CLAUDE.md:22-24,68,84-85,235-249,277-281,297-299`; `docs/agents/domain.md:11`; `CONTEXT.md` confirmed absent).
- **What happened**:
  - `CLAUDE.md:68,84-85` (`export DOTNET_ROLL_FORWARD=Major`) is a no-op once every project targets `net10.0`.
  - `CLAUDE.md:297-299` points agents to `CONTEXT.md` at the repo root, which did not exist at `61d197269` (and `docs/agents/domain.md:11` instructs agents to proceed silently when absent), making the pointer dead weight.
  - `CLAUDE.md:277-281` embeds one-time `gh-stack` installation commands in always-loaded context, and `CLAUDE.md:22-24,235-249` retains historical planning prose that does not alter per-row implementation behavior.
- **Recommended fix**:
  - Delete stale sentences outright rather than trimming words: remove `DOTNET_ROLL_FORWARD=Major`, move `gh-stack` setup behind a pointer (`docs/agents/stacked-prs.md`), drop the `CONTEXT.md` pointer until `CONTEXT.md` exists, and move historical UI census tables into `docs/`.

## Summary of Proposed Next Actions (2026-12-02)

1. **Immediate lane-harness fixes (no repo commit required)**: add a `locked-dotnet` wrapper with `-p:UseSharedCompilation=false -nodeReuse:false -clp:ErrorsOnly;Summary`, plus a lane `env-setup` pre-flight installing `libvlc-dev vlc-plugin-base` and validating `~/.gitconfig` author identity.
2. **High-leverage repo follow-up PR**: add `[Obsolete]` or a `core-guards.sh` check for `.SuppressPerkNotifications =`, add a row-updater + line-range checker beside `.github/scripts/avalonia_docs.py`, trim `CLAUDE.md` with progressive-disclosure pointers (`docs/agents/avalonia-testing.md`, `docs/agents/avalonia-view-porting.md`), and introduce a lean verifier-only `CODING_STANDARDS.md`.
