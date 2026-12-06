# Row 1: s19-chaos-payload-firers (2026-12-05)

- Branch: `agy/s19-chaos-payload-firers` (started from `origin/sync/73-linux` at `be9ccf902a08f0beaad164fef369ffb3eee2e085`).
- Verified commit: `1450960b44186b661b5ef9ab8f883ecb13d89e89`.
- Diff size: 7 files changed, 282 insertions(+), 5 deletions(-) = 287 changed lines (`< 300`).
- WPF spec (`origin/main` at `19cf63a29`): `ConditioningControlPanel/Services/Chaos/EffectPayload.cs:262-321`, `Services/Chaos/HtLinkPool.cs:15-58`, `Services/Chaos/ChaosModeService.cs:2212-2220,2328-2338`, `Services/Browser/BrowserMediaService.cs:159-185`, `AvatarTube/AvatarTubeWindow.Speech.cs:1338`.
- Key changes:
  - Added `BrowserMediaSession.BeginTakeover(MediaOwner, Func<bool>?)` reusing the single session lock.
  - Added `CCP.Avalonia/Views/Chaos/HtLinkPool.cs` (HTTPS-only pool respecting emptied per-mod overrides).
  - Wired `BambiFreezePayload` (`CoreSubliminal.TriggerBambiFreeze()`) and `HtLinkPayload` (pre-gated on `OfflineMode` and `MainShellWindow.HasBrowserEngine`, `ShouldDeferNewVideo`, `HtLinkPool.PickRandom`, `BeginTakeover(MediaOwner.Chaos, LockCardWindow.InteractionBusy)`, `NavigateToUrlInBrowser`, rollback on failure) in `CCP.Avalonia/App.axaml.cs`. Left `AudioPayload` (#5257/#6282) and `BrainDrainMeltPayload` (owner area) untouched.
  - Released Chaos-owned `BrowserMediaSession` takeover via `ForceEnd("chaos " + reason)` in `ChaosRunHost.UnhookRunVideo` (reached by `ForceShutdown`, `EndRun`/`RequestStop`, `CleanupAfterRun`, and `HookRunVideo`) without touching user-owned media, and added `fx_freeze` detonation SFX for `bambifreeze`.
  - Updated only the `chaos-overlay-window` row in `docs/avalonia-parity.html` (status kept `stub`).
- Tests: `ChaosRunHostTests` (111 passed, 0 failed; red-proven before fix with 4/4 new tests failing) and `BrowserMediaSessionTests` (5 passed, 0 failed).
- Review loop: Verifier caught that when `BrowserView.HasEngine == false`, `NavigateToUrlInBrowser` fell back to `ExternalOpener.Open(url)` and returned `true`, opening an external browser on background Chaos detonation and stranding `MediaOwner.Chaos` for 60 s; also `OfflineMode` rolled back via `OnMediaStopped`, setting `_lastEnded` cool-off. Fixed by exposing `MainShellWindow.HasBrowserEngine`, gating offline and engine availability before `BeginTakeover`, adding a headless test with `ExternalOpener.Shell` intercepted, and tightening two WPF citations (`92c3a844` -> `1450960b`). Verified PASS.
