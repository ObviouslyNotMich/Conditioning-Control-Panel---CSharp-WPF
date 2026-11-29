# Swarm Report — Lane `agy-1129-r3`

- **Base commit (`agy/base`)**: `8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`, `Merge pull request #5842 from CC-Labs-it/restack/r3-wave-1`)
- **Upstream**: `https://github.com/CC-Labs-it/Conditioning-Control-Panel`
- **Fork**: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Rows completed**: 5 / 5 (all independently verified and pushed; 0 skipped, 0 blocked)

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `r3-oauth-remainder` | `agy/r3-oauth-remainder` | `a27435487345749c4e6db984a4ec7fe3cf9f8ca0` | done | `CCP.Core/Services/Account/LoopbackOAuth.cs`, `CCP.Core/Services/Chaster/ChasterService.Link.cs`, `Tests/CCP.Core.Tests/LoopbackOAuthTests.cs`, `Tests/ConditioningControlPanel.Tests/ChasterLinkTests.cs`, `docs/avalonia-parity.html` (5 files, +164/-47) | `LoopbackOAuthTests` + linked `ChasterLinkTests` in `CCP.Core.Tests`: 44 passed, 0 failed, 0 skipped | Safety row: bounded `Channel(32)` + `_clients` tracking + ctor accept loops + `charset=utf-8` + `ChasterService.Link` on `LoopbackOAuth(useHttpListener: false)`; no SettingsService/SingleInstance/EmiDeskAliveTests hunks. |
| `r3-5469-banner-beat-glow` | `agy/r3-5469-banner-beat-glow` | `f1fd1678c8541f3fd0104c44325400e350fe3b6a` | done | `CCP.Avalonia/Controls/GlowTextBlock.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`, `Tests/CCP.Avalonia.Tests/BannerGlowTests.cs`, `docs/avalonia-decisions.html`, `docs/avalonia-parity.html` (5 files, +445/-26) | `BannerGlowTests` (6) + `BannerDrumTests` (8) + `BannerFxTests` (6) + `BannerLinkTests` (5) + `AmbientBeatLoopsTests.NoNewEffect*` (2): 27 passed, 0 failed, 0 skipped | Cached Skia drop-shadow painted glow in `GlowTextBlock` on all 4 banner beats; `Effect == null` (no `DropShadowEffect`, P82 compliant); follows drum/pop transforms and theme `PinkColor`; logged in `avalonia-decisions.html`, `shell-marquee` stays `stub`. |
| `r3-5177-possession-melt` | `agy/r3-5177-possession-melt` | `ab013ea4160ec8885f82970a08e60c871c4a9796` | done | `CCP.Avalonia/Possession/Effects/MeltEffect.cs`, `CCP.Avalonia/Possession/PossessionAvaloniaHead.cs`, `Tests/CCP.Avalonia.Tests/PossessionMeltDissolveTests.cs`, `docs/avalonia-decisions.html`, `docs/avalonia-parity.html` (5 files, +521/-1) | `PossessionMeltDissolveTests` (11) + `AmbientBeatLoopsTests.NoNewEffect*` (2): 13 passed, 0 failed, 0 skipped | `PossessionGhost.Capture` overlay snapshot + once-baked Skia blur opacity crossfade; zero `Visual.Effect` on target/overlay, zero per-frame `BlurEffect.Radius`; single registration line in `PossessionAvaloniaHead.cs`; `shell-possession` stays `stub`. |
| `r3-5668-autonomy-docs` | `agy/r3-5668-autonomy-docs` | `b14b48c0ecebb6241d77c6ee5c98dee542967413` | done | `docs/avalonia-parity.html` (1 file, +1/-1) | n/a (docs-only; Python `HTMLParser` balance check passed) | Updated `shell-autonomy` row: `#5475` (`BrowserMediaSession`) and `#5130` (cut-start plumbing) are in; open gaps are `BrowserPlaybackCapEnforced => false` and `#4609`; status stays `stub`. |
| `r3-5775-companion-room-docs` | `agy/r3-5775-companion-room-docs` | `196887e636a67f4668a038497412fa8e2475a084` | done | `docs/avalonia-parity.html` (1 file, +1/-1) | n/a (docs-only; Python `HTMLParser` balance check passed) | Updated `shell-companion-room` row: v2 observer composed (`#5613`, mouth seams `#5326`, `App.axaml.cs`), panic stops it (`PanicSurfaces.cs:49`); routing and speaker remain open; verified BYO key storage is already wired on `agy/base` (`EngineRoomVm.cs:131-143`, `CompanionApiKey.cs`, `LocalProvidersTests.cs`); status stays `stub`. |

## Skipped rows

None. Mechanical taken-checks against `origin` (`refs/heads/avalonia-port/*`) and `fork` (`refs/heads/agy/*`) returned empty for all 5 row IDs before starting.

## Tests that already failed on `agy/base`

None observed in the filtered baseline and verification suites run on `agy/base` (`LoopbackOAuthTests` + linked `ChasterLinkTests`: 38/38 passed on `agy/base`; `BannerDrumTests`, `BannerFxTests`, `BannerLinkTests`, `AmbientBeatLoopsTests.NoNewEffect*`: all passed).

## Operational note

Using `flock /tmp/dotnet.lock` without `-o` (`--close`) allowed spawned `VBCSCompiler` and MSBuild node-reuse workers to inherit FD 3 and keep `/tmp/dotnet.lock` held after `dotnet test` exited. Running `flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false -nr:false` (and `dotnet build-server shutdown` if a plain `flock` had spawned one) eliminated lock contention cleanly.
