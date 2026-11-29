# Row: `views-tab-settings`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-views-tab-settings` at commit `7cafafc377816959754c284c6599afc215fe57df` (amended after verifier caught 1 false-positive open gap on initial commit `6b2ed05acf`)
- Status: `stub` (verified PASS on re-verification)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Resolved vague remainder ("remaining premium/mod/live service presentation") into exact verified inventories on `sync/73-linux`:
  - Premium: Vault tile + CTA breath, Daily-free Mystery tile flip/breath/reveal/nav + opportunistic `DailyFree.RefreshAsync()` (`MainShellWindow.FavoritesRail.cs:105-106`), weekly Intake Pass flip card + CTA pulse, owned v2 badges, Favorites rail padlocks.
  - Mod: mod tile art, localized/mod-renamed titles, mod logo, mod-tinted Favorites drawer + FX, mod BambiCloud visibility/URL switching, mod marquee banner, mod Intake Pass & Program Today art, section-tinted Home depth shadows.
  - Live service: Account strip login/logout/OG flair, Link Phone QR, `HoverBubbleBar` + Discord invite + Quick Discord Rich Presence, Training Programs Today card + banner FX, Marquee + Barnum interludes, Home Audio card + Layered Audio, Browser fold + Tonight Board billboard, Browser webcam/mute/crash/offline/fullscreen/cross-frame media reporting, Quick-toggles row, wordmark achievement/bark/80 ms BeatLoop pulse + 100-click easter egg.
- Closed previously claimed gaps: single-card inactive dim/title/art mute (`FeatureCard.axaml.cs:200-203,304-325`), native browser pop-out/reparenting (`MainShellWindow.BrowserPopout.cs`), browser enhancement overlays (`PinkFilter`/`Spiral`), library `Speak`, one-shot flash/subliminal stop, live master-volume audio clips (`BrowserEnhancementRuntime.cs`), retired Tease tile (`MainWindow.Presets.cs:1129`).
- Genuine open gaps retained:
  1. Browser enhancement `BrainDrain`/`BrainDrainMelt` overlays - blocked on Linux desktop blur capture, no open PR (`BrowserEnhancementRuntime.cs:93-94,134-170`, `BrainDrainOverlay.cs:38-39`).
  2. Browser auto-discovery `Speak` dispatch + per-URL webcam prompt dedupe - unblocked, no open PR (`SettingsTabView.BrowserDiscovery.cs:104-109` binds bare `new BrowserEnhancementDispatcher()` without `SpeakActionDispatcher`, silently dropping `Speak` on discovered pages; also omits `_browserWebcamPromptShownForUrl`).
  3. Browser toolbar +/- page zoom controls - tracked by `s19-browser-zoom` and OPEN PR `#5874` (`port/7.2 <- avalonia-port/cloud-r72-s12-shell-browser-1`).
  4. Deeper mosaic tile layout routing - blocked on Deeper Play-only view, OPEN PR `#5735` (`avalonia-port/cloud-r72-s19-deeper-play-view`).
  5. Companion New Year note voice hook (`PlayNoteClip` / `note_newyear.wav`, unbundled on WPF too) - no open PR.
  6. Minor UI/data parity details: decorative depth chrome (`BrowserLip`, `BrowserBezel`, `AccountLedgeUp`, `AccountStripSheen`) and `MysteryRevealBadge` still mapping `"haptics"` to tier 1 (`SettingsTabView.DashboardFx.cs:101-102`) - unblocked, no open PR.
- Closed/merged PRs removed from open-gap text: `#3574`, `#4829`, `#4144`, `#3978`, `#4062`, `#5479`.

## Candidate Free Code Gaps (< ~200 lines, not coded)
1. Wrap `SettingsTabView.BrowserDiscovery.cs:109` with `SpeakActionDispatcher` + `_browserWebcamPromptShownForUrl` dedupe (~30-60 lines + test).
2. Remove `"haptics"` from tier 1 in `SettingsTabView.DashboardFx.cs:101-102` (~5-15 lines + test).
3. Port decorative depth accents `BrowserLip`, `BrowserBezel`, `AccountLedgeUp`, `AccountStripSheen` from WPF `SettingsTabView.xaml:1228,1614,1929,1946` (~30 lines XAML).

## Verifier Friction Caught (worth tracking for retro)
- Initial commit `6b2ed05acf` claimed `DailyFree.RefreshAsync()` was missing on Home repaint because the worker searched `SettingsTabView*.cs` and `DashboardFx.cs`, missing `MainShellWindow.FavoritesRail.cs:105-106` (which runs on Home tab entry at `MainShellWindow.TabNavigation.cs:238-239`). Fixed cleanly in `7cafafc377`.
