# Row 2: s14-assets-packs-preview (2026-12-01)

- Branch: `agy/s14-assets-packs-preview`
- Base: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit: `c6bdb7dd145bf172d732f6ccf2dfb942d69fdd21`
- Status: `done` (verified PASS on 2026-12-01)
- Worker conversation: `5b0de0a74f21424ed75b153794139084`
- Verifier conversation: `cb38006a71a26375e742d4e8e0d82dcb`

## Summary
- Ported static fallback preview resolution (`basic-bimbo-starter` -> `pack1.png`, `enhanced-bimbodoll-video` -> `pack2.png`), parallel installed decrypted preview loading via Core `ContentPackService.GetPackPreviewBytes`, URL preview loading and disk caching via Core `ContentPackService.GetPreviewBytesFromUrlsAsync` (`pack-previews/<safeId>/<stem>.<ext>`, 10 s timeout, sniffed ext, 404 skip, sandbox/offline safety), 1 s `DispatcherTimer` rotation with `IsVisible` pause/resume and `Unloaded` cleanup, and `PackDownloadCompleted` post-install preview reload.
- Implemented `INotifyPropertyChanged` and preview properties on `PackCardViewModel` in `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml.cs`.
- Added 4 headless tests in `Tests/CCP.Avalonia.Tests/AssetsTabPacksCatalogTests.cs` (4 passed, 0 failed, 0 skipped; 23/23 `AssetsTabTests` regression).
- Updated `docs/avalonia-parity.html` row `views-tab-assets` only (status kept `stub`).
- Total diff: 4 files, +277/-13 (290 lines, under 300).
