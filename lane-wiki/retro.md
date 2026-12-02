# Retrospective: Row 1 (s16-tube-service-reactions)

Date: 2026-12-02
Target session: Row 1 Service Reactions Worker (`a8d76e99ad5887a31a6230a421e35eec`, branch `agy/s16-tube-service-reactions`, commits `2ab24fc80` -> `06f021ab9`), selected because it had the longest turnaround (~1h 35m initial run plus a verifier-triggered fix cycle), hit the build-lock deadlock, hit a headless timer flake, and shipped a real WPF parity defect caught in verification.

## Findings (Ordered by Severity)

### 1. Automated checks / Tool economy: `flock` + `VBCSCompiler` lock deadlock and `flock -o` trap
- **What happened**: Workers ran `flock /tmp/dotnet.lock dotnet test ...` as instructed. The first build spawned a persistent Roslyn compiler server (`VBCSCompiler`), which inherited lock file descriptor FD 3 and held `/tmp/dotnet.lock` indefinitely after `dotnet test` exited. Workers then timed out waiting for the lock; Row 1 and Row 4 worked around it by switching to `flock -o /tmp/dotnet.lock`, which closed the FD before exec and therefore released the lock early (allowing concurrent builds until Row 2's verifier caught the bug). Row 3 unblocked the machine with `dotnet build-server shutdown` and `-p:UseSharedCompilation=false`.
- **Root cause**: `dotnet` enables `UseSharedCompilation=true` by default, so any bare `flock` wrapper leaks the lock FD to `VBCSCompiler`.
- **Improvement**: Provide a small wrapper command or standard snippet in the lane brief and `CLAUDE.md` Build section:
  `flock /tmp/dotnet.lock dotnet test ... -c Release -p:UseSharedCompilation=false` (optionally with `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1`). Never recommend `flock -o` for serializing `dotnet`.

### 2. Automated checks / Environment: Corrupted `~/.gitconfig` author identity from rate-limited provisioning
- **What happened**: During VM provisioning on 2026-12-02, GitHub API rate limiting caused `~/.gitconfig` to receive `user.name = {` and `user.email = "message": "API rate limit exceeded..."`. Row 4 committed `32d0f9779` with that corrupted author metadata; Row 4's verifier caught it, and the coordinator fixed `~/.gitconfig` globally before Rows 1, 2, and 3 committed.
- **Root cause**: No pre-flight check validated `git config user.name` / `git config user.email` before workers started committing, and the repo has no pre-commit hook rejecting malformed author emails.
- **Improvement**: Add a setup check in coordinator bootstrap (and/or a pre-commit hook) that asserts `git config user.name` and `git config user.email` match a valid email format before creating worktrees.

### 3. Navigation / WPF parity: Subtle `_spec == null` guard buried in WPF emitter (`BubbleService.cs`)
- **What happened**: Row 1 initially wired `BubbleOverlay.Missed` directly to the `int` count returned by `AmbientBubbleField.Step()` (`BubbleOverlay.cs:1141`). In WPF (`CC-Labs-it/Conditioning-Control-Panel@origin/main`, `ConditioningControlPanel/Services/BubbleService.cs:4452-4461, 1464-1471`), exiting bubbles only call `_onMiss` when `_spec == null` (plain ambient bubbles); non-live Chaos/Spec bubbles (such as dodged Chaos Brittle mines) destroy silently without triggering `BubbleMissed`. Meanwhile `CCP.Core.Tests/ChaosLiveBubbleTests.cs:41, 65, 70` relies on `AmbientBubbleField.Step()` returning `1` for escaping `Spec != null` treats. Row 1's verifier caught this on first review (`2ab24fc80`), and the fix (`06f021ab9`) added `AmbientBubbleField.AmbientMissed` invoked only when `r == AmbientBubble.Result.Missed && b.Spec == null`, keeping both WPF parity and `ChaosLiveBubbleTests` intact (54/54 Core tests + 35/35 Avalonia tests).
- **Root cause**: The task brief pointed at `BubbleOverlay.cs:235, 1141` and `AvatarTubeWindow.Reactions.cs`, but did not flag the semantic difference between `AmbientBubbleField.Step()`'s return value (all exiting bubbles including `Spec != null`) and WPF's `OnBubbleMissed` (ambient `_spec == null` only).
- **Improvement**: When briefing event-emitter ports, instruct workers to inspect both the WPF listener and every WPF raise site's guard conditions (including `Chaos`/`Spec` exclusions) and run the corresponding `CCP.Core.Tests` filter whenever an Avalonia overlay hooks into a `CCP.Core` service.

### 4. Automated checks / Test determinism: Headless `DispatcherTimer` race under 2-CPU contention
- **What happened**: Row 1's `AmbientServiceReactionsSpeakAtWpfCadencesAndDetachOnClose` initially flaked reading partial typewriter text (`"s"`) because real `DispatcherTimer` ticks raced `Dispatcher.UIThread.RunJobs()` under 2-CPU load. Stubbing `tube.TriggerLoopScheduler` and setting `BubbleDurationSeconds = 10` made it deterministic.
- **Root cause**: Headless tube tests that assert full speech bubble text can race the real typewriter/hide timers when CPU load slows frame pumping.
- **Improvement**: Add a short pointer in `CLAUDE.md` (or test helper comments in `AvatarTubeWindowingTests.cs`) noting that headless speech assertions should either use a deterministic `TriggerLoopScheduler` stub or sufficiently long `BubbleDurationSeconds` so CPU contention never truncates typewriter text.

### 5. Information access: GitHub REST API rate limit (`gh api` HTTP 403)
- **What happened**: During setup overlap auditing on 2026-12-02, `gh api --paginate` hit HTTP 403 rate limit for user ID 39614847. Fortunately, `git ls-remote` and `git fetch origin` (git protocol) had already fetched all 12 overlap PR branches locally, so zero workers were blocked.
- **Improvement**: Default overlap checks to `git ls-remote origin` + `git fetch` of named PR branches first, reserving `gh pr view` for resolving PR numbers to branch names when needed.
