# Retrospective: Worker A (agy/s21-loc-controls-a)

Date: 2026-12-02
Scope: Worker A session `2ea53a7757b9cffd85f241841ab4a24a` (41 min implementation + 4 min fix pass) from base `ab1886865d` through initial commit `33899f8bd` to amended commit `b638851e8`, compared with follow-on Worker B commit `a58152fba`.

## Summary

Worker A localized 8 feature controls and added `ControlsLocTests.cs` (269 insertions, 28 deletions). Verifier Part A rejected `33899f8bd` for two blocking issues (corrupted git author metadata and a `FeatureCard` `LanguageChanged` lifecycle bug) plus one non-blocking test-isolation leak (`CoreSettings.Current.LockCardVoiceMode`). Worker A also lost wall-clock time to a `flock` + `VBCSCompiler` lock leak and trial-and-error discovery of Avalonia headless `Loaded` ordering and identical `en`/`de` strings.

## Findings (Ranked by Severity)

### 1. [High] Automated checks: Unvalidated git identity and zero local commit hooks
- **Category**: Automated checks
- **Classification**: Mechanical
- **Evidence**: VM provisioning wrote a GitHub API rate-limit JSON payload into `/home/antigravity/.gitconfig` (`user.name` and `user.email`). Commit `33899f8bd` carried that JSON string as Author/Committer. Neither Worker A nor any local check caught it before Verifier Part A blocked the branch (fixed in `b638851e8`). `.git/hooks/` contains only `.sample` files, and `.github/workflows/build.yml` has no commit-metadata check.
- **Improvement**:
  1. Fail fast in VM provisioning / lane setup by validating `git config user.name` and `git config user.email` against a clean pattern (reject braces, quotes, or `rate limit`) before launching workers.
  2. Install a minimal local `pre-commit` or `commit-msg` hook in worktrees that checks `GIT_AUTHOR_NAME` and `GIT_AUTHOR_EMAIL` before a commit lands, replacing the prose reminder in `gotchas.md`.

### 2. [High] Automated checks + Coding standards: Unchecked `LanguageChanged` lifecycle and post-unload dispatcher mutations
- **Category**: Automated checks, Coding standards
- **Classification**: Mechanical (pattern enforcement) + Judgement call (refresh side effects)
- **Evidence**: In `33899f8bd`, `FeatureCard.axaml.cs` subscribed to `LocalizationManager.Instance.LanguageChanged` on `Loaded` and unsubscribed on `Unloaded`, but omitted `ApplyLockState()` inside `Loaded` (stale lock label after an off-loaded language change) and posted `Dispatcher.UIThread.Post(ApplyLockState)` without an `if (IsLoaded)` guard (allowing a queued callback after `Unloaded` to run `ApplyActiveBreath` and re-light `_activeGlow.Opacity`). Fixed in `b638851e8`. A repo grep shows the same unguarded `Dispatcher.UIThread.Post(...)` pattern already exists in `VideoFeatureControl.axaml.cs:196`, `MonitorTargetPicker.axaml.cs:52`, `LockCardFeatureControl.axaml.cs:81`, and (prior to `a58152fba`) `DevicesSettingsSection.axaml.cs:119`.
- **Improvement**:
  1. **Mechanical**: Add a ratcheted source-scan test in `Tests/CCP.Avalonia.Tests/` (matching `IconGuardTests.cs`) or a small shared helper (`BindLanguageRefresh(this Control, Action refresh)`) that guarantees three invariants: subscribe on `Loaded`, unsubscribe on `Unloaded`, invoke `refresh()` on `Loaded`, and guard posted callbacks with `if (IsLoaded)`.
  2. **Judgement call**: Create a review-only `CODING_STANDARDS.md` (absent today) with a rule for reviewer agents to inspect transitive side effects of refresh methods called from `LanguageChanged` (for example, `ApplyLockState()` calling `ApplyActiveState()` and restarting animations), rather than adding review rules to implementation-loaded `CLAUDE.md`.

### 3. [Medium] Tool economy: `flock` + Roslyn `VBCSCompiler` lock leak stalled test runs
- **Category**: Tool economy
- **Classification**: Mechanical
- **Evidence**: `lane-wiki/setup.md` initially specified plain `flock /tmp/dotnet.lock`. Worker A ran plain `flock /tmp/dotnet.lock dotnet test ...`, so the persistent `VBCSCompiler` build server inherited the lock FD and held `/tmp/dotnet.lock` for 10 minutes after exit until Worker A switched to `flock -o /tmp/dotnet.lock dotnet test --disable-build-servers ...`.
- **Improvement**:
  1. Update `lane-wiki/setup.md` with a dated superseding note matching `gotchas.md`.
  2. Ship a small wrapper script (for example `~/bin/dotnet-locked` running `exec flock -o /tmp/dotnet.lock dotnet "$@" --disable-build-servers`) so workers invoke one reliable command instead of memorizing flags.

### 4. [Medium] Automated checks: Unrestored global `CoreSettings.Current` mutations in tests and unratcheted `Content="{loc:Str ...}"` access-key trap
- **Category**: Automated checks
- **Classification**: Mechanical
- **Evidence**:
  1. In `33899f8bd`, `ControlsLocTests.LockCard_VoiceHint_FollowsLanguage` mutated `CoreSettings.Current.LockCardVoiceMode = false` without restoring it in `finally` (caught as non-blocking by Verifier Part A, fixed in `b638851e8`).
  2. `CLAUDE.md:135` documents in prose that Avalonia parses `_` in `Button.Content="{loc:Str ...}"` as an access key, and 8 AXAML header comments repeat this warning, yet 5 live `<Button Content="{loc:Str ...}"/>` sites remain in `DevicesSettingsSection.axaml:157-192`.
- **Improvement**:
  1. Add a tiny `IDisposable` settings-restore helper in `Tests/CCP.Avalonia.Tests/` and a test-source guard flagging direct `CoreSettings.Current.<Prop> =` mutations outside `try`/`finally` or the helper.
  2. Add a ratcheted guard test in `Tests/CCP.Avalonia.Tests/` (mirroring `IconGuardTests.cs`) that forbids new `<Button ... Content="{loc:Str` and `<CheckBox ... Content="{loc:Str` bindings, allowing the duplicate prose notes to be pruned.

### 5. [Medium] Information access + Navigation: Undocumented Avalonia headless `Loaded` ordering, colliding `en`/`de` keys, and steering-file sediment
- **Category**: Information access, Navigation
- **Classification**: Mechanical (test helper) + Disclosed reference (navigation pointer)
- **Evidence**: Worker A spent exploration cycles discovering that (a) headless `host.Show()` queues `Loaded` asynchronously so `Dispatcher.UIThread.RunJobs()` must run before `SetLanguage("de")`, and (b) 5 keys (`label_flash`, `label_allow_subliminal`, `option_flash_exit_glitch`, `setting_video`, `label_lvl_0`) have identical `en.json` and `de.json` text and require `ru` assertions. Meanwhile `CLAUDE.md` (299 lines) and `ConditioningControlPanel/CLAUDE.md` (255 lines) already carry 554 lines of always-loaded context with no pointer to Avalonia localization testing patterns, while `CONTRIBUTING.md:41,80` and `ConditioningControlPanel/CLAUDE.md:67,104,198` still state "nine" language files even though `CCP.Core/Localization/Languages/` contains 10 JSON files at `ab1886865d`.
- **Improvement**:
  1. **Information access (Mechanical)**: Extract a shared test helper in `Tests/CCP.Avalonia.Tests/` that hosts a control, calls `host.Show()` plus `Dispatcher.UIThread.RunJobs()`, restores language on exit, and exposes `PickDistinctLanguage(string key)` (returning `"de"` when `de` differs from `en`, else `"ru"`) so tests never pass vacuously on identical translations.
  2. **Navigation**: Place Avalonia localization and headless testing notes in a disclosed doc (for example `docs/avalonia-loc-testing.md`) with a single-line context pointer in `CLAUDE.md` triggered when localizing or testing Avalonia views. Prune stale "nine language files" counts in `CONTRIBUTING.md` and `ConditioningControlPanel/CLAUDE.md` (let `CCP.Core/Localization/Languages/` be the single source of truth).

## What Already Worked

- **Wiki propagation to Worker B**: Recording Worker A's lessons in `lane-wiki/gotchas.md` and including them in Worker B's brief produced immediate payoff. In `a58152fba` (`agy/s21-loc-controls-b`), Worker B used `flock -o ... --disable-build-servers`, committed with clean author metadata, guarded every new `OnLanguageChanged` post with `if (IsLoaded)` plus a `Loaded` refresh (`DevicesSettingsSection.axaml.cs`, `WorkshopAwarenessCell.axaml.cs`, `WorkshopLibraryCell.axaml.cs`), pumped `Dispatcher.UIThread.RunJobs()` after `host.Show()`, and passed Verifier Part B on the first attempt with 0 blocking findings.
- **Two-stage implementation and review**: Keeping implementation and verification separate caught both blocking defects in `33899f8bd` and turned around the fix in 4 minutes (`b638851e8`). Promoting the mechanical findings above into hooks, wrappers, and guard tests carries these gains into future lanes without adding context load to `CLAUDE.md`.
