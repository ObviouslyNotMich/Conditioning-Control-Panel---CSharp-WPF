# Row `add-5478` (PR #5478 — `host-wallpaper-service`)

- Date: 2026-11-29
- Status: **done** (verified PASS, pushed `agy/add-5478`)
- START ref: `origin/avalonia-port/cloud-r72-s9-host-wallpaper-service-1` (`436918410`)
- Pushed commit: `e04916ec54054e80552234d977743ea09ad9c25b` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@e04916ec5`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Diff vs merge-base: `6 files changed, 547 insertions(+), 15 deletions(-)` (562 changed lines, under ~600 budget)

## Key Decisions (2026-11-29)
- Reused PR #5478's existing `_remote` lock, `Queue`, and `_pending` cancel path; added `_purgeGen` captured synchronously in `KickRemoteFill()` under `lock (_remote)` so off-switch (`EnforceRemoteMaxAgeAsync(all: true)` with `allowRemoteFill: !all`) and `ShutdownAsync()` discard/release in-flight downloads and cancel pending retries.
- Failed local rotation applies `wallpaper-neutral.bmp` before releasing the remote file, marks `IsActive = false`, avoids double `Restore()`, and preserves `WallpaperOriginalPath` breadcrumb per WPF `ConditioningControlPanel/Services/Video/WallpaperService.cs:264-320` (kept PR #5478's WPF-accurate breadcrumb preservation over the fork's clearing behavior).
- Stabilized PR #5478's existing `EmptyLibraryRetriesOnceWhenTheRemotePoolLands` by awaiting `host.LastFill` before asserting `asked`.
- Tests verified (2026-11-29): `WallpaperRemotePoolTests` 11/11 passed (including `OffSwitchAndShutdown_DeleteInFlightDownloads_AndFailedLocalRotationAppliesNeutralCover`), `WallpaperHostTests` (Avalonia) 13/13 passed, `WallpaperHostTests|RemoteWallpaperCommandTests` (Core) 8/8 passed; red-before-green confirmed.
- Ledger: `docs/avalonia-parity.html` line 413 (`host-wallpaper-service`) updated only; status kept `stub`; `docs/avalonia-test-plan.html` untouched since PR START.
