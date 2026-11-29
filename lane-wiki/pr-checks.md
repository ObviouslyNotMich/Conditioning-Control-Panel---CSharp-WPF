# PR Overlap Check (`agy2-browser`, 2026-11-29)

Checked all 14 PRs listed across the 5 rows against `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`).

## Active PRs targeting `sync/73-linux` or `port/7.2`
- `#5905` (`sync/73-linux` <- `avalonia-port/cloud-r72-s19-takeover-fullscreen`): takeover fullscreen retry rules and fullscreen screen selection. Does not add iframe media hooks, DOMContentLoaded autoplay, or fullscreen overlay raising.
- `#5653` (`sync/73-linux` <- `avalonia-port/cloud-r72-s19-bambicloud-header`): BambiCloud header fit in short windows. No overlap.
- `#5888` (`port/7.2` <- `avalonia-port/cloud-r72-s12-shell-autonomy-1`): enables takeover random cut starts (`BrowserPlaybackCapEnforced`). No overlap with iframe media or DOMContentLoaded.

## Legacy `avalonia-port/cloud-r72-*` PRs (Nov 4-11, obsolete stack)
- `#3907`, `#4028`, `#4048`, `#4051`, `#4280`, `#4609`, `#4662`: none implements iframe media, DOMContentLoaded autoplay, Core `BrowserMediaSession.Shared` watch-chip claim, offline chip external fallback, or fullscreen overlay raising.
- `#4621` (`cloud-r72-row6-shell-companion-tab--avatar-link-rendering`, Nov 11): added DOM-parsed polling for old `r72` `OnAvatarBrowserNavigationFinished`/`_pendingBrowserAutoplay`, which do not exist on `sync/73-linux` (`ArmVideoAutoPlay`/`PlayVideoAfterLoadAsync`/`NavigateCompanionUrlAsync`). Not mergeable onto `sync/73-linux`; useful as prior-art reference only.
- `#4655` (`cloud-r72-row6-shell-autonomy--browser-interaction-queue`, Nov 11) and `#4031` (`cloud-r72-row3-shell-companion-tab`): claimed watch-chip sessions against deleted `SettingsTabView.BrowserMedia.cs` / old `_avatarBrowserPlaying` before `Core BrowserMediaSession.Shared` existed (`#5475`). Neither targets `sync/73-linux` nor claims `BrowserMediaSession.Shared`. Neither touches `OfflineMode`.
- `#4423` (`cloud-r72-row3-shell-multi-monitor`, Nov 4): earlier browser fullscreen PR; partially hand-ported in `c4692cb43` ("re-cut") and `#5488` (`880e6f1df`). Its `ReassertFullscreenEffects` does not exist on `sync/73-linux` and did not skip while `CoreEngine.Video.IsPlaying`.

## Conclusion (2026-11-29)
None of the 5 rows is already done on `sync/73-linux` or in any `sync/73-linux`-targeted PR. All 5 rows proceed in order on fresh worktrees branched from `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`).
