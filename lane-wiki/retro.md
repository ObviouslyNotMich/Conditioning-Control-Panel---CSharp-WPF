# Retrospective: agy17-chaos-narrative (2026-12-05)

## Scope and Primary Sources

- Date: 2026-12-05.
- Worst worker session examined: Row 1 `s19-chaos-payload-firers` in `/home/antigravity/worktrees/s19-chaos-payload-firers`, commits `92c3a844` -> `1450960b`, branched from `CC-Labs-it/Conditioning-Control-Panel@be9ccf902` (`origin/sync/73-linux`), porting against WPF `origin/main` at `19cf63a29`.
- Cross-lane sources inspected on 2026-12-05:
  - [setup.md](setup.md)
  - [row1-chaos-payload-firers.md](row1-chaos-payload-firers.md) (`92c3a844` -> `1450960b`)
  - [row2-chaos-narrator-voice.md](row2-chaos-narrator-voice.md) (`159eeb44` -> `226bec72`)
  - [row3-chaos-narrative-director.md](row3-chaos-narrative-director.md) (`0c87fd1e` -> `a96389a4`)
  - Repo steering and guardrail files at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902`: `CLAUDE.md`, `ConditioningControlPanel/CLAUDE.md`, `.github/scripts/core-guards.sh`, `.github/scripts/avalonia-tests-sharded.sh`, `.github/scripts/cloud-test-env.sh`, and `.github/workflows/build.yml`.
- Summary of friction: Row 1 required a full extra review-and-fix cycle plus a second 4-minute `ChaosRunHostTests` run because it shipped a known headless browser fallback defect as a prose "Risk" note and gated `OfflineMode` after `BeginTakeover`. Across the lane, all three rows hit WPF `origin/main` line-citation errors caused by a stale `sync/73-linux` checkout, and Row 2 uncovered `flock` fd inheritance by `VBCSCompiler` build servers on a 2 CPU / 8 GB host.

## Candidates Ranked by Severity

### 1. High: Premature completion on a known parity defect and unguarded `NavigateToUrlInBrowser` headless fallback

- **Categories**: Constrained interface (Automated check / design) + Worker completion criterion + Coding standards (Judgement rule).
- **Evidence (2026-12-05, `92c3a844` -> `1450960b`)**:
  - At `CC-Labs-it/Conditioning-Control-Panel@be9ccf902`, `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs:343-358` invokes `Platform.ExternalOpener.Open(url)` and returns `true` when `BrowserView` has `HasEngine == false`, even when `userInitiated` is `false`.
  - In the same file at `be9ccf902`, `PlayHypnotubeFromRemote` (`MainShellWindow.Browser.cs:78-85`) already documented this exact divergence from WPF `origin/main:ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:697-701` (where a missing browser returns `false`) and pre-gated on `BrowserView is not { HasEngine: true }`.
  - In commit `92c3a844`, the Row 1 worker noticed that `HtLinkPayload` would trigger `ExternalOpener.Open(url)` and strand `MediaOwner.Chaos` for 60 s when `HasEngine == false`, yet left the bug in place and wrote it up as a "Risk" note instead of checking WPF `MainWindow.Browser.cs:697-701` and fixing it.
  - In commit `92c3a844`, `HtLinkPayload` also checked `OfflineMode` only inside `NavigateToUrlInBrowser` after calling `BrowserMediaSession.BeginTakeover`. Rollback went through `BrowserMediaSession.OnMediaStopped` (`CCP.Core/Services/Browser/BrowserMediaSession.cs:167-187`), which stamped `_lastEnded = _time.GetUtcNow()` at line 182 and triggered a bogus cool-off window after a refused detonation.
  - Fix in commit `1450960b`: exposed `MainShellWindow.HasBrowserEngine`, gated `OfflineMode` and `HasBrowserEngine` before `BeginTakeover` in `CCP.Avalonia/App.axaml.cs:680`, and added a headless test intercepting `ExternalOpener.Shell` in `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs:2565-2578`.
- **Proposed environment improvements**:
  - **Mechanical / Constrained interface (preferred)**: Make `MainShellWindow.NavigateToUrlInBrowser(..., userInitiated: false)` return `false` without calling `ExternalOpener.Open` whenever `BrowserView` lacks an engine (matching WPF `MainWindow.Browser.cs:697-701`), and lock that contract with a headless unit test asserting `ExternalOpener.Shell` stays uncalled. Fixing the shared seam removes the trap for every future app-driven browser caller instead of relying on each caller to copy the `PlayHypnotubeFromRemote` guard.
  - **Worker completion criterion (`writing-for-agents`)**: Sharpen the worker handoff bound in positive terms: "Verify every spotted parity divergence or desktop side-effect risk against `origin/main` and fix in-scope defects before reporting ready. Record a risk only when blocked by out-of-scope file ownership, naming the owning file or PR." A checkable bound counters premature completion when post-completion steps are visible.
  - **Judgement rule (for `CODING_STANDARDS.md`, read by reviewers)**: Add a reviewer check for media-session takeovers: "Verify precondition gates (`OfflineMode`, engine availability, URL validity) execute before `BeginTakeover` or `ReplaceSession`, so refused attempts never call `OnMediaStopped` and stamp `_lastEnded` cool-off." Ordering state claims relative to preconditions is a cross-method judgement call, so it belongs in review standards rather than `CLAUDE.md`.

### 2. High: Stale `ConditioningControlPanel/` worktree files and systematic WPF `origin/main` line-citation drift

- **Categories**: Automated checks (Mechanical) + Information access + Navigation.
- **Evidence (2026-12-05, all three rows)**:
  - Between `origin/sync/73-linux` (`be9ccf902`) and `origin/main` (`19cf63a29`), four WPF files referenced by this lane differed by 522 insertions and 46 deletions (`EffectPayload.cs`, `ChaosModeService.cs`, `ChaosAnnouncerOverlay.cs`, and `BarkService.cs`), as logged in [setup.md](setup.md).
  - Verifiers caught inaccurate WPF `origin/main` citations in every single row of the lane:
    - Row 1 (`92c3a844` -> `1450960b`): `ChaosModeService.cs:2321-2337` corrected to `2328-2338`; bare `AvatarTubeWindow.Speech.cs:1338` corrected to `origin/main:ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:1338`.
    - Row 2 (`159eeb44` -> `226bec72`): `ChaosNarrator.cs:106-112` corrected to `106-115` on `Reset`.
    - Row 3 (`0c87fd1e` -> `a96389a4`): `ChaosNarrativeDirector.cs:177-237` corrected to `176-232` and `245-269` corrected to `241-269`. Those two citation offsets were the sole defects in Row 3 and triggered a full extra commit and re-verification pass.
- **Proposed environment improvements**:
  - **Mechanical check (Automated check)**: Line-number and path verification on WPF reference comments is purely mechanical and should not consume reviewer cycles. Add `.github/scripts/check-wpf-citations.py` and run it alongside `.github/scripts/core-guards.sh` in the existing `core-guards` job (`.github/workflows/build.yml:600-627`) and in local pre-handoff checks. On changed lines matching `WPF ...:<path>:<start>(-<end>)?`, verify that (a) the prefix names `origin/main:ConditioningControlPanel/...` whenever the file differs between `HEAD` and `origin/main`, (b) the file exists in `origin/main`, and (c) `<start>` and `<end>` fall within the file bounds and land on non-blank lines.
  - **Information access / Navigation**: Provide a one-line numbered reader in lane setup instructions (`git show origin/main:ConditioningControlPanel/<path> | nl -ba | sed -n '<a,b>p'`) or mount a read-only `origin/main` reference worktree for port lanes off `sync/73-linux`. Direct numbered access removes manual line-offset counting and prevents accidental reads of the stale worktree copy.

### 3. High: `flock` lock inheritance and RAM retention by `VBCSCompiler` build servers

- **Categories**: Tool economy + Execution guardrail (Mechanical).
- **Evidence (2026-12-05, Row 2 discovery recorded in [setup.md](setup.md) and [row2-chaos-narrator-voice.md](row2-chaos-narrator-voice.md))**:
  - Plain `flock /tmp/dotnet.lock dotnet test ...` left the lock file descriptor open across `exec`. `dotnet build` and `dotnet test` spawned persistent `VBCSCompiler` build servers that inherited the fd, risking indefinite lock retention on `/tmp/dotnet.lock` and memory pressure on the 2 CPU / 8 GB machine.
  - Switching to `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers -p:UseSharedCompilation=false` closed the fd before `exec` and stopped build-server spawning.
  - Repo script audit at `be9ccf902`: `.github/scripts/cloud-test-env.sh` already wraps cloud `dotnet test` commands to isolate Skia fontconfig, and `.github/scripts/avalonia-tests-sharded.sh` runs `dotnet build` / `dotnet test`, but neither disables build servers or wraps `flock -o`.
- **Proposed environment improvements**:
  - **Single-source wrapper script (Mechanical / Tool economy)**: Add a small helper (for example `.github/scripts/cloud-dotnet.sh` or an extension of `.github/scripts/cloud-test-env.sh`) that exports `DOTNET_ROLL_FORWARD=Major`, invokes `flock -o /tmp/dotnet.lock`, and appends `--disable-build-servers -p:UseSharedCompilation=false` for `build` and `test` subcommands. Putting the four flags in one executable wrapper avoids duplicating fragile flag lists across worker prompts and eliminates the risk of a single subagent omitting `-o` or `--disable-build-servers`.

### 4. Medium: Expensive 4-minute full-class `ChaosRunHostTests` loop on 2 CPUs

- **Categories**: Tool economy + Test architecture.
- **Evidence (2026-12-05, Row 1 commit `1450960b`)**:
  - At `1450960b`, `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs` grew to 2,619 lines (68 `[Fact]` and `[Theory]` methods, 111 test cases total) and instantiates `MainShellWindow` at six direct sites plus the new `WithBrowserShell` helper (`ChaosRunHostTests.cs:2478-2510`).
  - Running `--filter "FullyQualifiedName~ChaosRunHostTests"` took ~4 minutes per invocation on 2 CPUs, whereas method-targeted sub-filters took ~27 s during edit-test iteration (roughly 8x-9x faster). Row 1 paid the 4-minute cost twice because of the `92c3a844` -> `1450960b` review loop.
- **Proposed environment improvements**:
  - **Tool economy (Standardized two-tier test loop)**: In lane briefs, instruct workers to iterate with method-level filters (`--filter "FullyQualifiedName~ChaosRunHostTests.<MethodPrefix>"`, plus `--no-build` for repeat runs) and execute the full class filter once as the final pre-handoff gate after all diff checks pass.
  - **Test splitting (Structural)**: Place new self-contained Chaos subsystem tests (such as `HtLinkPool` and `HtLinkPayload` browser takeover tests) in a focused test class (for example `ChaosPayloadFirersTests.cs`, following the existing split of `ChaosVideoGuardTests.cs` and `ChaosTunnelWindowTests.cs` at `be9ccf902`) rather than growing the 2,619-line `ChaosRunHostTests.cs` file. Focused classes shorten full-class verification and reduce merge friction across parallel Chaos lanes.

### 5. Medium: Context-heavy `CLAUDE.md`, missing `CODING_STANDARDS.md`, and unwired local pre-handoff checks

- **Categories**: Global `CLAUDE.md` / Context load + Coding standards + Automated checks (guardrail wiring).
- **Evidence (2026-12-05, repo audit at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902`)**:
  - At `be9ccf902`, root `CLAUDE.md` spans 299 lines (18.5 KB) and `ConditioningControlPanel/CLAUDE.md` spans 255 lines, while no `CODING_STANDARDS.md` exists in the repo.
  - Root `CLAUDE.md` carries substantial branch-specific material inline on every turn: Avalonia XAML porting details (lines 121-249), the 183-file UI bucket table (lines 233-249), `git mv` Core-migration steps (lines 251-263), and postmortem prose (`CCP.LinuxSmoke`, lines 104-109). A `CCP.Core`-only task such as Row 3 (`ChaosNarrativeDirector`) pays that context load without touching Avalonia XAML.
  - Meanwhile, judgement-level review rules uncovered during this lane have no reviewer-facing home: pre-claim gating before `BeginTakeover` (Row 1), full state-reset symmetry in `ChaosRunHost.CleanupAfterRun` such as resetting `ActiveMode = ChaosPlayMode.Story` (caught by verifier in Row 2, `159eeb44` -> `226bec72`), and `ChaosArt.Roots()` root-outer vs extension-inner audio search ordering (also caught in Row 2).
  - Existing CI guardrails at `be9ccf902` (`.github/workflows/build.yml:600-627`) already run `core-guards.sh`, `test_avalonia_coverage.py`, `test-plan-coverage.sh`, and `avalonia_docs.py` on every push and PR, and `IconGuardTests` guards icon usage in tests. Locally, `.git/hooks` holds only default `.sample` files, so no pre-commit guardrail catches violations before verifier dispatch.
- **Proposed environment improvements**:
  - **Create `CODING_STANDARDS.md` for review agents**: Place genuine judgement calls in `CODING_STANDARDS.md` (loaded during review, not implementation): pre-claim gating before media takeovers, reset symmetry across `ForceShutdown`/`EndRun`/`CleanupAfterRun`, and parity-vs-extension lookup ordering. Keep mechanical patterns out of this file and in scripts.
  - **Apply progressive disclosure to `CLAUDE.md` (`writing-for-agents`)**: Move branch-specific sections (Avalonia view porting rules at lines 121-249 and Core file-move steps at lines 251-263) into `docs/agents/` and replace them in `CLAUDE.md` with front-loaded one-line context pointers stating the trigger branch. Trim historical postmortems and cached counts that can go stale.
  - **Wire one local pre-handoff check script**: Combine `bash .github/scripts/core-guards.sh` and the proposed `check-wpf-citations.py` behind a single local check command (or optional pre-commit hook) so mechanical failures stop at the worker before spending a verifier turn.

## Classification Summary

| Rank | Friction | Type | Target Surface | Payoff |
|---|---|---|---|---|
| 1 | Headless `NavigateToUrlInBrowser` fallback + premature "Risk" sign-off + post-claim `OfflineMode` gate | Constrained interface + Completion criterion + Judgement rule | `MainShellWindow.Browser.cs` + test, lane brief, `CODING_STANDARDS.md` | Prevents desktop side effects and eliminates extra review + 4-min test cycles |
| 2 | Stale `sync/73-linux` WPF files and line-citation drift (3/3 rows) | Mechanical check + Information access | `.github/scripts/check-wpf-citations.py` in CI `core-guards`, numbered `origin/main` reader | Eliminates 100% of citation-only review bounces (would have saved Row 3's entire second pass) |
| 3 | `flock` fd inheritance by `VBCSCompiler` on 2 CPU / 8 GB host | Tool economy + Mechanical wrapper | `.github/scripts/cloud-dotnet.sh` (or `cloud-test-env.sh`) | Prevents silent lock deadlocks and RAM exhaustion across parallel workers |
| 4 | 4-minute full `ChaosRunHostTests` runs during iteration | Tool economy + Test structure | Lane test protocol (method filter first), split new Chaos test classes | Cuts edit-test cycle from ~4 min to ~27 s |
| 5 | 299-line `CLAUDE.md` with no `CODING_STANDARDS.md` | Context load + Coding standards | Progressive disclosure from `CLAUDE.md` to `docs/agents/`, new `CODING_STANDARDS.md` | Frees worker context and gives reviewers a dedicated judgement checklist |
