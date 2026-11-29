# Row: s12-billboard-live-card

- On 2026-11-29, worker `bca20ddb3bf13cd54949ee6bcfc7e525` committed `agy/s12-billboard-live-card` at `06f390800ea7680d41a9de08df85afa1af26a080` (base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- On 2026-11-29, verifier `cb29f01c63d2cb123eb228ced3d21ceb` returned `VERDICT: FAIL` due to two `CCP.Avalonia/App.axaml.cs` source-scan test regressions (`GameWindowTests.AppStartupSeedsTheStakeHooks` and `KnockCardTests.AppStartsTheLandingWithTheFriendsServiceAndStopsItOnExit`).
- On 2026-11-29, worker moved `Lobby = AvailableSubjectsTabView.BuildLobby();` after `Platform.StakeHead.Seed();` and moved `Lobby?.Dispose()` directly before `Platform.FriendsLanding.Stop();`, amending the commit to `43f2027b2de6e0ba408b01dd8353c048bc639cd3` (7 files changed, 270 insertions, 17 deletions, 287 lines).
- On 2026-11-29, verifier `cb29f01c63d2cb123eb228ced3d21ceb` re-verified `43f2027b2de6e0ba408b01dd8353c048bc639cd3` and returned `VERDICT: PASS`:
  - `bash .github/scripts/core-guards.sh`: passed.
  - Core tests (`LobbyPollTests|LiveCardsTests`): 17/17 passed.
  - Avalonia tests (`BillboardLiveProviderTests|LobbyReuseTests|BillboardAppProvidersTests|DashboardFoldBillboardTests|LobbyPageTests` plus all 6 `App.axaml.cs` source-scan tests): 34/34 passed.
- On 2026-11-29, pushed `43f2027b2de6e0ba408b01dd8353c048bc639cd3` to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` at `refs/heads/agy/s12-billboard-live-card`.
- Remaining scope note: Goon join from LIVE card awaits Goon host `#5489` (safely logged when `BillboardJoinGoon` is null).
