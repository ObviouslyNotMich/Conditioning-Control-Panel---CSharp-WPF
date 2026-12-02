# Lane Overview (agy15-tube-window)

## Setup (2026-12-02)
- Base repo: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Local branch `agy/base` checked out at `CC-Labs-it/Conditioning-Control-Panel@de1e18fa0ba6ba7adc6355c1a5d62372a2e85fb3` (`avalonia-port/agy-s15-tube-dblclick-comment`).
- Fork remote `fork`: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Checked on 2026-12-02: `git ls-remote fork 'refs/heads/agy/s16-tube-*'` returned empty; none of the four target branches are taken on the fork.
- Skills extracted from `origin/chore/agents-skills-port` (or `origin/port/7.2` fallback) to `~/.agents/skills/` and copied to `~/.gemini/skills/`.

## Open PR Overlap Audit (2026-12-02)
- Fetched all twelve PR branches listed across the four rows plus `sync/73-linux` and `port/7.2`.
- None of the open PRs duplicate any of the four rows:
  - `#6086` (`avalonia-port/agy-s15-tube-dblclick-comment`): double-click triggers (START for rows 1 and 2).
  - `#5997` (`avalonia-port/agy-r3-5724-flash-announce`): flash burst announcements and `SpeechSource.VideoAnnouncement`; does not port Subliminal, Bubble pop/miss, MindWipe, or EngineStop reactions.
  - `#5974` (`avalonia-port/agy-svc-media-session-watcher`): awareness reaction arbiter and panic queued speech drop.
  - `#6078`, `#5989`, `#5981`, `#5976`: chaos mode bubble/field/skia effects in `BubbleOverlay.cs`.
  - `#6030` (`avalonia-port/agy-s14-mindwipe-suppressed`): suppresses MindWipe playback when audio output is suppressed; does not wire avatar tube MindWipe reaction.
  - `#5855` (`avalonia-port/cloud-r72-s12-avatar-tube-window-1`): avatar click bounce.
  - `#6047` (`avalonia-port/agy-s15-tube-rapid-click-collapse`): rapid click collapse and 1-in-25 pop in `AvatarTubeWindow.AvatarClick.cs` (START for row 3).
  - `#6114` (`avalonia-port/agy-s15-tube-companion-greeting`): companion switch greeting (START for row 4).
  - `#5257` (`avalonia-port/cloud-r72-row8-game-dtrh--dtrh-native-video-and-payload`): DtRH native video/audio bridge.
- Note on GitHub API: `gh api` hit rate limit during pagination on 2026-12-02, so workers should inspect already-fetched `origin/<branch>` refs locally instead of calling `gh`.

## Build and Test Protocol (2026-12-02)
- Machine has 2 CPUs and 8 GB RAM.
- All `dotnet build` and `dotnet test` commands MUST be serialized with `flock /tmp/dotnet.lock`.
- Always run filtered tests in Release configuration:
  `flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<TestClass>"`
- Never run the full `CCP.Avalonia.Tests` suite.

## Port Rules Summary
- WPF (`ConditioningControlPanel/`) on `origin/main` is the spec for behavior, layout, copy, and timing. Always cite WPF as `file:line` checked on `origin/main` (or the checked-out commit if identical to `origin/main`, verify with `git show origin/main:<path>`).
- Keep each row's diff against its START ref under 300 changed lines (tests included).
- Every fixed behavior gets a headless test written first (TDD) that fails without the change; for safety paths (audio stop, panic), capture the failing test output before the fix.
- Update only the PR's own ledger row in `docs/avalonia-parity.html` if applicable; never touch other rows; never set "verified".
- Text written in docs, comments, commit messages, and strings: plain punctuation, no em or en dashes, no exclamation marks. Any new user string goes into all ten language files under `CCP.Core/Localization/Languages/`.
- Never commit `.agents/` into any branch. Never rebase or squash commits already on the START branch.
