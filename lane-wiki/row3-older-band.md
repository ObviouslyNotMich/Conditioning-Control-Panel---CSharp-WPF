# Row 3: s12-awareness-older-band

- Date: 2026-11-29
- Branch: `agy/s12-awareness-older-band` (from `origin/sync/73-linux` `ab1886865d`)
- Pushed commit: `da20dadae2a551c56c958f66cc1d18b2ad0a4209` to `fork`
- Status: done (verified PASS, pushed)

## Key Decisions and Findings

- On 2026-11-29 at `da20dadae2`, switched `_isLegacyPipeline` in `CCP.Avalonia/Views/Controls/Companion/AwarenessPrivacyViewModel.cs:272` from `on && !AwarenessLive.ObserverEnabled` to `on && !AwarenessObserver.IsEnabled`, matching `origin/main` `ConditioningControlPanel/Views/Controls/Companion/Runtime/AwarenessPrivacyRuntimeVm.cs:323`.
- Verified all dependent properties (`IsLegacyPipeline`, `IncognitoCopy`, `WireCaption`, `WireLine`, `IsWireLive`, `WireJson`/`HasWireJson`) against `origin/main` WPF (`AwarenessPrivacyRuntimeVm.cs:149-189,315-455`, `AwarenessPrivacyView.xaml:178-194,246-261,359`).
- `CanReviewConsent` stays `(!_preview && AvApp.AwarenessObserverHost != null)` (true whenever desktop startup installs the observer host; stays false in observerless preview/tests, matching existing assertions).
- Left `AwarenessLive.ObserverEnabled` writers in `App.axaml.cs` untouched under smallest-change discipline to avoid colliding with `#5715` or sibling lanes.
- Added `LegacyPipelineFollowsAwarenessObserverIsEnabled`, updated `PublishedAdultFrameUsesProjection` and `AwarenessObserverHostTests`, and extended `TestIsolationTests.PrivacyFrameTestRestoresGlobalState` to assert `AwarenessObserver.EntitlementProvider` restoration.
- Surfaced the `flock /tmp/dotnet.lock` + `VBCSCompiler` fd-inheritance stall; documented in [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md).
