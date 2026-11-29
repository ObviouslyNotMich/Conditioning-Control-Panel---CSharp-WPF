# Lane Setup (agy2-awareness)

- On 2026-11-29, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`) as local branch `agy/base`.
- On 2026-11-29, added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-11-29, checked `git ls-remote fork` for `refs/heads/agy/s12-awareness-media-watcher`, `refs/heads/agy/s12-awareness-arbiter-speaker`, `refs/heads/agy/s12-awareness-older-band`, and `refs/heads/agy/report-agy2-awareness`; none existed.
- On 2026-11-29, extracted repo skills from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.

## Open PR Overlap Checks (2026-11-29)

- PR `#5996` (`avalonia-port/agy-r3-5429-media-row`, open against `port/7.2`): touches `docs/avalonia-parity.html` only. Does not wire media watcher or arbiter speaker.
- PR `#5429` (`avalonia-port/cloud-r72-s9-svc-media-session-watcher-1`, open against `port/7.2`): touches `docs/avalonia-parity.html` only.
- PR `#5382` (`avalonia-port/cloud-r72-s9-feat-companion-ai-cloud-chat-1`, open against `port/7.2`): video completion reactions with `_videoReactionGeneration` guard in `AvatarTubeWindow.Reactions.cs` and `CancelVideoReaction()` in `AvatarTubeWindow.Panic.cs`. Does not touch awareness media watcher or awareness speech delivery.
- PR `#5483` (`avalonia-port/cloud-r72-s9-avatar-tube-window-2`, open against `port/7.2`): startup greeting and random bubbles. Does not touch awareness media watcher or awareness arbiter.
- PR `#5430` (`avalonia-port/cloud-r72-s9-views-companion-awareness-privacy-1`, open against `port/7.2`): touches `docs/avalonia-parity.html` only.
- PR `#5678` (`avalonia-port/cloud-r72-s10-views-companion-awareness-privacy-2`, closed): touches `docs/avalonia-parity.html` only.
- PR `#5715` (`avalonia-port/cloud-r72-s10-views-companion-awareness-privacy-1`, open against `port/7.2`): updates `CanReviewConsent` comment in `AwarenessPrivacyViewModel.cs` and sets `AwarenessLive.ObserverEnabled = observer.IsRunning` in `V2Lifecycle`. Does not fix `_isLegacyPipeline = on && !AwarenessObserver.IsEnabled`.

## Build Serialization

- On 2026-11-29, machine has 2 CPUs and 8 GB RAM; all workers and verifiers serialize `dotnet build` and `dotnet test` with `flock /tmp/dotnet.lock` and run filtered tests only.
