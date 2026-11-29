# Row: s12-billboard-featured-match

- On 2026-11-29, worker `4755f8b59c16510fea1b5c974e2044bc` committed `agy/s12-billboard-featured-match` at `7bbc6824889979190d2dfdb4a38ca40d712560d4` (base `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).
- Changes: moved `PbpFeaturedFeed.cs` and `FeaturedProvider.cs` into `CCP.Core` (preserving namespaces), added `BillboardHead.WatchFeatured`, added `BillboardCardHost.VisibilityChanged`, wired `FeaturedProvider` and `SyncFeaturedPoll` in `MainShellWindow.DashboardBillboard.cs`, added `TestIsolation` cleanup, added `BillboardFeaturedMatchTests`, updated `shell-dashboard-billboard` row in `docs/avalonia-parity.html`.
- Diff: 9 files changed, 258 insertions, 37 deletions (295 lines, under 300).
- On 2026-11-29, verifier `e8d88c488991d9744bc1986206f13c4f` returned `VERDICT: PASS`:
  - `bash .github/scripts/core-guards.sh`: passed.
  - Avalonia tests (`BillboardFeaturedMatchTests|BillboardAppProvidersTests|DashboardFoldBillboardTests`): 8/8 passed.
  - Core tests (`Billboard|Pbp|Featured`): 131/131 passed.
  - WPF call sites verified statically; zero blocking issues.
- On 2026-11-29, pushed `7bbc6824889979190d2dfdb4a38ca40d712560d4` to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` at `refs/heads/agy/s12-billboard-featured-match`.
