# Row 1: agy/s16-bvs-meta-duration-cache

- Date: 2026-12-02
- Branch: `agy/s16-bvs-meta-duration-cache`
- START: `origin/avalonia-port/agy-s14-video-browser-noactivate` (`f0a4c8a1b`)
- Commits: `7a731b4dd` (`port(video): backfill VideoMetadataCache from browser meta`), `e088b7e43724e7da456d6a3751f8b03d970ca7b3` (`fix(video): flush retiring VideoMetadataCache on LibVLC owner change`)
- Worker: `a7ddff55ec8067a4518c806e080a226a`
- Verifier: `19f22541ccaac34edaabc9aeb2bf78ee` (FAIL on first pass -> PASS on re-verify)
- Diff: 5 files changed, 288 insertions(+), 11 deletions(-) (299 changed lines).
- Behavior: Ports WPF browser `meta` duration backfill to `VideoMetadataCache` (`OnBrowserMeta` ignores non-positive/non-finite `durationMs`, skips `CorePaths.MediaTemp()` via `IsMediaTempPath`, calls `StoreDuration` without requiring LibVLC, catches exceptions; mirrors and post-stop late messages are gated by `BrowserCurrent(view)`). Added `VideoMetadataCache.Flush()` and called `_lengths?.Flush()` when `LibVlcAudio.Shared` transitions so debounced entries persist and retired timers cannot clobber disk.
- WPF refs verified on `origin/main`: `VideoService.Browser.cs:486-531,593-608`, `VideoMetadataCache.cs:134-148`, `VideoService.cs:778-788`.
- Tests: `MandatoryVideoBrowserMetaTests` (3/3 pass, fail-proven before both initial fix and `Flush()` fix), plus `MandatoryVideoBrowserTests`, `MandatoryVideoClickRaiseTests`, `BubbleCountDurationTests` (20 pass, 0 fail, 5 pre-existing LibVLC skips).
- Lesson: Verifier 1 caught the `LibVlcAudio.Shared` transition race from the worker's own risk note; calling `_lengths?.Flush()` before replacing `_lengths` eliminates both data loss and orphaned timer writes.
