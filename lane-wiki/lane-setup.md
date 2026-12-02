# Lane Setup (`agy15-ci-flakes`)

## Base State (2026-12-02)
- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, "Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door") as local branch `agy/base`.
- Remote `fork` points to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-02, `git ls-remote fork` confirmed neither `refs/heads/agy/s20-flake-chaos-timing` nor `refs/heads/agy/s20-flake-ui-timing` existed on `fork`.
- Skills were extracted from `origin/chore/agents-skills-port` to `~/.agents/skills/` and copied to `~/.gemini/skills/`.

## Environment Gotchas (2026-12-02)
- `remote.origin.fetch` is configured as single-branch (`+refs/heads/main:refs/remotes/origin/main`). Fetching other branches into `refs/remotes/origin/<name>` requires explicit refspecs (`git fetch origin refs/heads/<bname>:refs/remotes/origin/<bname>`). `origin/sync/73-linux` was fetched explicitly and resolves to `ab1886865dc0654fd70e156242bf79562fd8ac83`.
- Machine has 2 CPUs, 8 GB RAM, .NET SDK `10.0.115`. All `dotnet build` and `dotnet test` commands across all agents must serialize via `flock -o /tmp/dotnet.lock` (the `-o` close-on-exec flag prevents background `VBCSCompiler` server daemons from inheriting the lock fd and blocking later callers; discovered 2026-12-02 during `s20-flake-ui-timing`).
- On 2026-12-02, `libvlc-dev` and `vlc-plugin-base` were installed in the VM (matching `.github/workflows/build.yml:467`) so `FlashClipPlayerTests` runs against real LibVLC with 0 skips.
- GitHub REST API via `gh` hit rate limits on 2026-12-02; prefer `git fetch` / `git ls-remote` over `gh` for inspecting remote branches.
- On 2026-12-02, the Chaos Timing Verifier (`07d680554c6a597798668ebf5a818916`) discovered that VM provisioning had written a GitHub API 403 JSON error into `~/.gitconfig` (`user.name = {`, `user.email = "message": "API rate limit exceeded ..."`). Fixed globally to `Antigravity <noreply@github.com>` (matching `fork/agy/s20-attention-end`) and rewrote commit identities before push.

## Open PR Overlap Audit (2026-12-02)
Checked against `CC-Labs-it/Conditioning-Control-Panel` open PRs on 2026-12-02:
- PR #5957 (`avalonia-port/flake-chaos-darter-roll`, base `port/7.2`, commit `e0249eef3`, NOT in `sync/73-linux` as of `ab1886865`): modifies `ChaosRunHostTests.Spawn_ticks_fill_the_field_a_pop_scores_and_panic_clears_it` to pick treat variants (`"flash"` or `"subliminal"`) so an unseeded darter/golden roll does not become `b` or `held`. Does not touch wall clock, injectable clocks, or `ChaosDvdVideoRestackTests.cs`.
- PR #6141 (`avalonia-port/agy-s14-chaos-dvd-logo-restack`, base `sync/73-linux`, commit `70f7d9c99`): adds a new test to `ChaosDvdVideoRestackTests.cs` for `LogoWindows` in shared-host mode; does not modify `VideoEventsAndFourthPlayingTickRaiseEveryVisibleLogo`.
- PR #6223 (`avalonia-port/agy-s18e-chaos-reveal-toast`) and PR #6225 (`avalonia-port/agy-s18e-chaos-teach-tips`): add teach/reveal tests to `ChaosRunHostTests.cs`; unrelated to the flake tests.
- PR #6058 (`avalonia-port/agy-s15-flashclip-shared-budget`, base `sync/73-linux`): modifies `FlashClipPlayerTests.cs` for shared 5-slot clip budget; does not touch `NativePlayerDecodesIntoTheWindow`.
- No open PRs found fixing `PossessionGlideTests.CancelledMoveKeepsItsCapturedHome`, `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle`, `FlashClipPlayerTests.NativePlayerDecodesIntoTheWindow`, or `ProfilePrivacyCompletionTests.FailedDiscordOpenCopiesIdAndRestoresLabelAfter1500Ms`.
