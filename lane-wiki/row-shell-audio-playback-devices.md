# Row: `shell-audio-playback-devices`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-shell-audio-playback-devices` at commit `94d70af018b5f16f7c33c703b8db81db003474e2` (amended after verifier caught 2 wording/count defects on initial commit `cbf646bca`)
- Status: `stub` (verified PASS on re-verification)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Closed previously claimed gaps:
  - Browser-video-session forced exclusion OR (`LibVlcAudio.cs:681-683`, `WindowsDucker.cs:72,177`, tested at `MandatoryVideoBrowserTests.cs:287-317`; landed in merged PR `#5484`).
  - Engine-off / persistent audio trace & most player feeds (`RecentSounds.cs:18,48`, `Program.cs:79-82`, etc.; PR `#4744` merged and removed from open-gap text).
- Genuine open gaps retained:
  1. Output-failure circuit breaker (`CoreAudio.IsOutputSuppressedProvider` checked at 9 Avalonia/Core call sites across 7 files, never seeded), `MaxConcurrentOneShots`, and endpoint-change recovery (`IMMNotificationClient` / `pactl subscribe`) - no open PR.
  2. Remaining audio diagnostics parity (`duck` and `quiz-drone` feeds into `RecentSounds.Shared`, `DescribeLibVlcAudioRouting`, `RunStartupDiagnostics`) - no open PR.
  3. Windows-desk and live hardware verification (WASAPI `MMDeviceEnumerator`, DirectSound GUID routing, WASAPI ducking, per-player DirectSound session isolation, live WebKitGTK/WebView2 ownership).
- Adjacent OPEN PR cited: `#5903` (`avalonia-port/cloud-r72-s21-duck-watchdog` -> `avalonia-port/main-20261128-compat`, main-sync-21 video-owner watchdog hold).

## Candidate Free Code Gaps (< ~200 lines, not coded)
1. Audio diagnostics parity (~60-100 lines, fully unblocked): `"duck"` / `"quiz-drone"` `RecentSounds.Shared` feeds + `DescribeLibVlcAudioRouting` + `RunStartupDiagnostics`.
2. Output-failure circuit breaker + `CoreAudio.IsOutputSuppressedProvider` + `MaxConcurrentOneShots` (~100-160 lines, pure logic unblocked; native `IMMNotificationClient` still needs Windows-desk proof).

## Verifier Friction Caught (worth tracking for retro)
- Initial commit `cbf646bca` failed verification on two accuracy items: `CoreAudio.IsOutputSuppressed` caller count (reported 8 instead of 9 call sites across 7 files) and over-broad "before gain" wording for `ApplyPreferredDevice` across `DeeperLocalAudio`/`RaceTrackPlayer`. Worker fixed cleanly in `94d70af01`.
