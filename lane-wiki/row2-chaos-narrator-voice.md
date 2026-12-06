# Row 2: s19-chaos-narrator-voice (2026-12-05)

- Branch: `agy/s19-chaos-narrator-voice` (started from `origin/sync/73-linux` at `be9ccf902a08f0beaad164fef369ffb3eee2e085`).
- Verified commit: `226bec7236d29f7ea0e260ef12dbb01cdb89b1f1`.
- Diff size: 10 files changed, 284 insertions(+), 12 deletions(-) = 296 changed lines (`< 300`).
- WPF spec (`origin/main` at `19cf63a29`): `ConditioningControlPanel/Services/Chaos/ChaosNarrator.cs:25-194`, `Chaos/ChaosAnnouncerOverlay.cs:89-106,271-275`, `Services/Companion/BarkService.cs:1704`, `Services/Chaos/ChaosModeService.cs:52-53,3181,3234,3337,3349-3351`.
- Key changes:
  - Replaced private `ChaosNarrator` stub in `ChaosOverlayWindow.axaml.cs` with `CCP.Avalonia/Views/Chaos/ChaosNarrator.cs` (voice line playback via `CoreAudio.PlayStoppable("chaos-narrator")`, ducking via `CoreAudio.Duck(72)`/`Unduck`, single lock + generation guard so `Reset` wins over queued/in-flight starts).
  - Added `ChaosAnnouncerOverlay.AnnounceNarrator` and `CutShort` with close-generation guard across `Dispatcher.UIThread.Post`.
  - Added `BarkEngine.IsNarratorPlaying` and `"narrator-active"` gate in `BarkEngine.cs`, wired in `BarkHead.cs`.
  - Wired `ChaosNarrator.Reset()` in `ChaosRunHost.ForceShutdown`, `EndRun`, and `CleanupAfterRun`, and reset `ActiveMode = ChaosPlayMode.Story` in `CleanupAfterRun`.
  - Updated only the `chaos-announcer` row in `docs/avalonia-parity.html` (status kept `wired`).
- Tests: `ChaosAnnouncerOverlayTests` (17 passed, 0 failed) and `BarkEngineTests` (34 passed, 0 failed); red-proven before implementation.
- Review loop: Verifier caught missing `ActiveMode = ChaosPlayMode.Story` reset in `CleanupAfterRun` (which would leave `NarrativeActive` stuck false after a FreeDesktop run), `106-112` -> `106-115` citation on `Reset`, and root-outer vs ext-inner ordering in `ResolveAudio` (`ChaosArt.Roots()`). All 3 fixed (`159eeb44` -> `226bec72`) and verified PASS.
- Operational finding: Running `dotnet build/test` under plain `flock` can let `VBCSCompiler` inherit the lock fd; switched to `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers -p:UseSharedCompilation=false`.
