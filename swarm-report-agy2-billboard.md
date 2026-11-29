# Swarm Report: agy2-billboard

- Date: 2026-11-29
- Base commit (`agy/base`, `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`
- WPF reference (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- Open PR overlap checks (`#5268`, `#3553`): neither PR implements `LiveProvider` or `FeaturedProvider`/`PbpFeaturedFeed`.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-billboard-live-card` | `agy/s12-billboard-live-card` | `43f2027b2de6e0ba408b01dd8353c048bc639cd3` | `done` | `CCP.Core/Services/Lobby/LobbyPoll.cs`, `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DashboardBillboard.cs`, `Tests/CCP.Core.Tests/LobbyPollTests.cs`, `Tests/CCP.Avalonia.Tests/BillboardLiveProviderTests.cs`, `docs/avalonia-parity.html` (287 lines) | `LobbyPollTests\|LiveCardsTests`: 17 pass / 0 fail; `BillboardLiveProviderTests\|LobbyReuseTests\|BillboardAppProvidersTests\|DashboardFoldBillboardTests\|LobbyPageTests` + 6 `App.axaml.cs` source-scan tests: 34 pass / 0 fail; `core-guards.sh`: pass | Shared `App.Lobby` slow/fast lease + `LiveCardsProvider` wired; Goon join awaits `#5489` and logs cleanly. |
| `s12-billboard-featured-match` | `agy/s12-billboard-featured-match` | `7bbc6824889979190d2dfdb4a38ca40d712560d4` | `done` | `CCP.Core/Services/PieceByPiece/PbpFeaturedFeed.cs`, `CCP.Core/Services/Billboard/FeaturedProvider.cs`, `CCP.Core/Services/Billboard/BillboardAppProviders.cs`, `ConditioningControlPanel/Services/Billboard/Providers/BillboardProviders.cs`, `CCP.Avalonia/Controls/Billboard/BillboardCardHost.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DashboardBillboard.cs`, `Tests/CCP.Avalonia.Tests/TestIsolation.cs`, `Tests/CCP.Avalonia.Tests/BillboardFeaturedMatchTests.cs`, `docs/avalonia-parity.html` (295 lines) | `BillboardFeaturedMatchTests\|BillboardAppProvidersTests\|DashboardFoldBillboardTests`: 8 pass / 0 fail; `CCP.Core.Tests` (`Billboard\|Pbp\|Featured`): 131 pass / 0 fail; `core-guards.sh`: pass | Moved `PbpFeaturedFeed` and `FeaturedProvider` to Core; poll runs only while board is visible and window is not minimized, stops on close. |

## Skipped Rows
None. Both assigned rows were free on `fork` and not covered by `#5268` or `#3553`.

## Tests That Already Failed on `agy/base`
None observed in the filtered test suites run for this lane.
