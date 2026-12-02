# Row 3: s14-glassroad-clips

Date: 2026-12-01
Status: done (verified PASS, pushed)

## Metadata
- Branch: `agy/s14-glassroad-clips`
- START ref: `origin/sync/73-linux` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- Commit SHA: `52948efdd06c3cad829584832fdf60e2c96ace07`
- Diff stat vs START: 6 files changed, 131 insertions(+), 8 deletions(-) (139 lines)

## What Changed
- `CCP.Core/Services/Glassroad/GlassroadPictures.cs`: Added optional `clips` parameter to `Feed` matching WPF `GlassroadRules.cs:77-91` (up to `Rows / 2` clips first as `kind: "video"` with `offset / 2` wrap, or all `Rows` clips when stills are empty).
- `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`: Advertised `clips = true` inside `caps.scrolller` on non-Linux hosts (`RemotePicturesOffered`) while omitting `mediaOrigin = "https://ccp.assets"` so `boot.js` falls back to `location.origin`; preserved `caps.scrolller = false` on Linux hosts.
- `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs`: Switched `GlassroadPool` to `GoonOnlineMedia.ForGame("race3d", snapshot)`, mapped `snap.Videos` into `_grPictureClips` forwarded to `GlassroadPictures.Feed`, and cleared `_grPictureClips` on niche change, stop, and dispose.
- `Tests/CCP.Core.Tests/GlassroadPicturesTests.cs` and `Tests/CCP.Avalonia.Tests/GameWindowTests.GlassroadPictures.cs`: Added Core and Avalonia headless tests for clip ordering, half-step wrap, `clips = true` caps, omitted `mediaOrigin`, and `ForGame` pool allocation.
- `docs/avalonia-parity.html`: Updated `game-race` row only (status remains `stub`).

## WPF Spec Citations (origin/main)
- `ConditioningControlPanel/Services/Glassroad/GlassroadRules.cs:51,62,77-91`
- `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.Pictures.cs:31,106,122,127-140,153`

## Tests
- Pre-fix red: Core `GlassroadPicturesTests.FeedPlacesClipsFirstAndWrapsAtHalfStep` failed (`CS1501: No overload for method 'Feed' takes 4 arguments`); Avalonia `GameWindowTests.GlassroadPictures_NonLinuxHostOffersClipsAndFeedsVideoRows` failed (`Expected: 36, Actual: 24`, 1 failed, 3 passed).
- Post-fix green (worker and verifier): Core `GlassroadPicturesTests` 11 passed, 0 failed; Avalonia `GlassroadPictures` 4 passed, 0 failed.
