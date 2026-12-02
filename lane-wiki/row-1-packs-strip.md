# Row 1: s14-assets-packs-strip (2026-12-01)

- Branch: `agy/s14-assets-packs-strip`
- Base: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit: `706e427957e3784fde28c8e42e69b84c6463f0d3`
- Status: `partial` (Part 1a verified PASS on 2026-12-01 after 1 verification round-trip)
- Worker conversation: `1da574842dc3f0af9e69d00af2ffcd07`
- Verifier conversation: `3deba9d4f3cf29bdc7e363d210fb1036`

## Summary (Part 1a)
- Ported splitter Row 3 `Height="Auto"` (`AssetsTabView.axaml`, WPF `AssetsTabView.xaml:75-81`), horizontal mouse wheel panning on `PacksScrollViewer`, `BtnCreatorDiscord` via `DiscordLinks.Invite` + `ExternalOpener`, `BtnRefreshPacks` + `ContentPackService` manifest binding, `BtnPackActivate` (activate/deactivate + asset tree and pool reload), `BtnDeleteDownloadedPacks` (empty/confirm/uninstall + store state sync), and `ContentPackService` events (`DownloadProgress`, `DownloadCompleted`, `AuthenticationRequired`, `RateLimitExceeded`).
- Exposed `ContentPackService.CreateBuiltInPacks()` in `CCP.Core/Services/Content/ContentPackService.cs` for unseeded fallback.
- Visual-tree lifecycle binding (`AttachedToVisualTree` / `DetachedFromVisualTree`) plus `VisualRoot == null` guards in async `RefreshPacksAsync` and service event callbacks.
- Added headless tests in `Tests/CCP.Avalonia.Tests/AssetsTabPacksCatalogTests.cs` (2 passed, 0 failed; combined 15/15 with `ContentPacksWireTests` and `AssetsTabTests` pack card cases; `core-guards.sh` passed).
- Updated `docs/avalonia-parity.html` row `views-tab-assets` only (status kept `stub`).
- Total diff: 6 files, +262/-35 (297 lines, under 300).

## Remaining Work (Part 1b, deferred due to 300-line PR cap)
- `BtnPackDownload_Click` on the pack card Install/Uninstall/Download button (`AssetsTabView.axaml:508`, WPF `MainWindow.Assets.cs:2043-2155`: uninstall confirm + `UninstallPack`, external pack HTTPS download URL via `GetExternalPackDownloadUrlAsync` + `ExternalOpener`, internal pack install confirm + `InstallPackAsync` + `ActivatePack` + error handling) and its headless tests.
- Part 2/2 (pack previews, URL disk cache, 1 s rotation timer) lives on sibling branch `agy/s14-assets-packs-preview`.

## Friction and Verification Round-Trip
- Hit `/tmp/dotnet.lock` fd-leak stalls from sibling workers before switching to `flock -o ... --disable-build-servers -p:UseSharedCompilation=false`.
- First commit (`cf51c33cba`) was rejected by verifier on 3 lifecycle/test findings: post-detach re-subscription in `RefreshPacksAsync` and missing `VisualRoot == null` guards in event callbacks, constructor/`Unloaded` leak instead of `AttachedToVisualTree`/`DetachedFromVisualTree`, and missing detach-cleanup test.
- Worker wrote a failing test proving both leaks (2 leaked 401 notifications), fixed all 3 findings plus optional `BtnDeleteDownloadedPacks_Click` store sync, and passed re-verification on `706e427957e3784fde28c8e42e69b84c6463f0d3`.
