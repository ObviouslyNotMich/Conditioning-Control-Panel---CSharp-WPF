# Scout A Report: Bucket A_shell_platform (37 Unique IDs)

- Audit date: 2026-12-05
- Avalonia/Core base (`agy/base` / `sync/73-linux`): `be9ccf902a08f0beaad164fef369ffb3eee2e085`
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- Scope: 37 unique stub IDs from `/tmp/stub_buckets.txt` (`=== A_shell_platform`), excluding CB areas and already-rescouted / open-docs-PR rows (`setup-and-rules.md`).
- Open PRs cross-checked against `/tmp/open_prs.json` (500 open PRs; no unmerged PR work claimed as ported).
  - Open docs/parity PRs checked: `#5991` (6 excluded shell/bark rows), `#5982` (`shell-autonomy`), `#5781` (`shell-play-tab`), `#6340` (`docs/avalonia-main-sync-20261124/20261125` totals only). None of these touch any of the 37 IDs in Bucket A.

## Summary Counts

- Total unique IDs audited: 37
- Confirmed stale, candidate for `stub -> wired` (stale duplicate rows whose sibling rows are already `wired`): 2
  - `shell-patreon` (line 127)
  - `shell-windows-win32-gaps` (line 202)
- Confirmed stale, status stays `stub` (real gaps remain; notes list already-ported items or stale duplicate rows): 27
  - `rt-linux-packaging` (line 62)
  - `rt-engine-fetch` (line 70)
  - `shell-browser` (line 79)
  - `shell-companion-room` (line 87)
  - `shell-dashboard-billboard` (line 89)
  - `shell-deeper-tab` (line 95)
  - `shell-inbox` (line 107)
  - `shell-login` (line 115)
  - `shell-marquee` (line 117)
  - `shell-nav-rail` (lines 125, 130, 145)
  - `ctrl-section-tab-strip` (line 126 stale duplicate of line 131)
  - `shell-possession` (lines 129, 134, 135, 137, 143, 147, 152)
  - `shell-presets` (lines 149, 155)
  - `shell-quests-tab` (line 167)
  - `shell-session-io` (line 177)
  - `shell-she-listening` (line 179)
  - `shell-sparkle-wallet` (line 180)
  - `shell-tab-navigation` (line 187)
  - `shell-takeaway` (line 188)
  - `shell-main-window` (line 194)
  - `shell-global-hotkeys` (line 197)
  - `shell-clickthrough-overlays` (line 227 stale duplicate of line 198)
  - `shell-multi-monitor` (line 199)
  - `shell-webview2-hosts` (lines 200, 205)
  - `shell-video-playback` (lines 203, 208)
  - `game-race` (lines 223, 224)
  - `game-dtrh` (line 226)
- Confirmed accurate / not stale (status stays `stub`, no edit needed): 8
  - `shell-ambient-fx` (line 65)
  - `shell-just-drop` (line 108)
  - `shell-remote-control` (line 174)
  - `shell-spiral-room` (line 181)
  - `shell-ui-updates` (line 191)
  - `svc-discord-rich-presence` (line 216)
  - `svc-media-session-watcher` (line 217)
  - `game-prize-counter` (line 225)

---

## Section 1: Confirmed Stale Rows - Candidate for `stub -> wired` (2 IDs)

### 1. `shell-patreon` (line 127 `stub`; sibling rows lines 132, 142, 146, 151, 153 are already `wired`)
- **Stale claim in line 127:** Still marked `stub` and lists missing live tier rise (`EntitlementTierSync.Offer/OnAppFocused/TierRaised`, `CanCelebrateNow`, profile-bubble burst and glow), `OnPatreonTierChanged` (`UpdateUnlockablesVisibility`, companion effect gate, takeover autonomy lock), `RefreshProfileBubble`, `RefreshProgramsUI`, sign-in UI, tier UI, premium celebration, and `PremiumGateFx`.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.Patreon.cs:65-113` (`EnforceEntitlementLapse`), `:245-293` (`InitializePremiumCelebration`, `TierChanged`, `TierRaised`, `OnAppFocusedAsync`, `GraceClosed`, Programs rebuild, Today card, `RefreshProfileBubble`), `:298-346` (`MaybeShowPremiumCelebration`, `CanCelebrateNow`, `OnEntitlementTierRaised` burst and glow), `:348-355` (`RefreshTierDependentViews` takeover lock), `:359-379` (`ApplyVoiceMute`, `AdjustMasterVolume`, `SetMasterVolume`), `:381-421` (`TierOnNoticePass`).
  - Owning controls already wired on `be9ccf902a`: `CCP.Avalonia/Views/Controls/AppSettings/AccountSettingsSection.axaml.cs`, `CCP.Avalonia/Views/Controls/ProfilePrivacyPanel.axaml.cs`, `CCP.Avalonia/Views/Controls/Companion/CompanionHeroCard.axaml.cs`, `CCP.Avalonia/Views/Controls/Companion/EngineRoomVm.cs`, `CCP.Avalonia/Views/Controls/Companion/AiPermissionsGrid.axaml.cs`, `CCP.Avalonia/Views/Controls/Companion/Runtime/WorkshopBehaviorCell.axaml.cs`, `CCP.Avalonia/Views/Controls/Companion/Runtime/WorkshopCommunityCell.axaml.cs`, `CCP.Avalonia/Views/Controls/Companion/MakeHerYoursView.axaml.cs`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Patreon.cs:173-344` (`EnforceEntitlementLapse`), `:1212-1235` (`OnGraceClosed`, `OnPatreonTierChanged`), `:1247-1394` (`MaybeShowPremiumCelebration`, `OnEntitlementTierRaised`), `:2396-2440` (`ApplyVoiceMute`).
- **Open PR cross-check:** Open PR `#6224` (`fix(patreon): close Arcademy on Lab access lapse`) is a narrow fix for Arcademy, not claimed here.
- **Recommended status:** `stub -> wired` on line 127 (matching sibling lines 132, 142, 146, 151, 153; do not delete duplicate rows).
- **Remaining real gaps:** None beyond live desktop verification and the stale header comment at `MainShellWindow.Patreon.cs:3`.

### 2. `shell-windows-win32-gaps` (line 202 `stub`; sibling row line 207 is already `wired`)
- **Stale claim in line 202:** Duplicate row still marked `stub` and missing the 2026-11-28 closeout carried on sibling line 207.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Windows microphone (`WinMmMicSource`): `CCP.Avalonia/Platform/WinMmMicSource.cs:20,92-111,161-163`, selected on Windows at `CCP.Avalonia/Platform/PulseMicSource.cs:38`.
  - Dark title bars and mod-switch retint: `CCP.Avalonia/Platform/Win32Window.cs:77-113`, registered at `CCP.Avalonia/App.axaml.cs:579`.
  - Non-activating click suppression (`WM_MOUSEACTIVATE` / `WS_EX_NOACTIVATE`): `CCP.Avalonia/Platform/Win32Window.cs:46`, wired in `CCP.Avalonia/Views/Windows/BubbleCountWindow.axaml.cs:409` and `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:61-62`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Speech/SpeechService.cs:169-193,447` (`WaveInEvent` enumeration and capture).
  - `ConditioningControlPanel/Services/UI/WindowChromeHelper.cs:31` (`ApplyDarkTitleBar`), registered at `ConditioningControlPanel/App.xaml.cs:2120-2156`.
  - `ConditioningControlPanel/Windows/BubbleCountWindow.xaml.cs:162,1872-1885` and `ConditioningControlPanel/Services/Video/VideoService.cs:3514,9094,9169` (`WM_MOUSEACTIVATE` -> `MA_NOACTIVATE`).
- **Open PR cross-check:** No conflicting open PRs on `sync/73-linux`.
- **Recommended status:** `stub -> wired` on line 202 (matching sibling line 207; do not delete duplicate rows).
- **Remaining real gaps:** Sherpa wake spotter belongs to `shell-she-listening`; OS balloons belong to `shell-notifications-toasts`; real Windows desktop run remains unverified (keeps it `wired`, not `verified`).

---

## Section 2: Confirmed Stale Rows - Status Stays `stub` (27 IDs)

### 3. `rt-linux-packaging` (line 62)
- **Stale gaps listed:** Claims "About names Electron (MIT) / Chromium (BSD)" and "cancellation and panic coverage remain to be wired" are still open.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - About licence notice: `CCP.Avalonia/Views/Features/AppInfoFeatureControl.axaml:35` (`TxtRaceEngineLicence` with `Text="Electron (MIT) / Chromium (BSD)"`).
  - Panic and watchdog fetch cancellation: `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:55` and `CCP.Avalonia/Platform/PanicWatchdog.cs:134` call `RaceEngineDownload.Cancel()`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:21,66,88` (host entry/gate).
- **Open PR cross-check:** Open PR `#6211` (`fix(race): cancel engine fetch on exit`) and earlier `#5128` (`ProbeEngineAsync`) are unmerged; do not claim them.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:39-45` still skips `packaging/linux/rt-engine-check.sh` (`ProbeEngineAsync`) and the licence gate before spawn; live engine/GPU/Flatpak validation remains open.

### 4. `rt-engine-fetch` (line 70)
- **Stale gaps listed:** Claims "Missing: owned shell and host, B2 steps 2 through 6 and desktop validation; Download remains disabled."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Fetcher adapter seeded on Linux when the shell exists, enabling the Download button: `CCP.Avalonia/App.axaml.cs:960-962` (`GameWindow.RaceEngineFetch = Platform.RaceEngineFetchAdapter.Seed(...)`), `CCP.Avalonia/Platform/RaceEngineDownload.cs:47-69`, `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:27-86`.
  - Owned Electron race shell and host (B2 steps 2-3): `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:16-184`, `Assets/web/glassroad-shell/main.js`, `Assets/web/glassroad-shell/preload.js`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:66,88`.
- **Open PR cross-check:** Open PR `#6211` (`fix(race): cancel engine fetch on exit`) is unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `LinuxRaceHost.cs:39-45` still does not invoke the namespace/licence probe helper (`rt-engine-check.sh`), and live Linux desktop validation remains open.

### 5. `shell-browser` (line 79)
- **Stale gaps listed:** Claims Home audio-sync host injection/routing/overlays/rearm (`Part B` at lines 80-99), media reporting (`ccpMedia`), remote video takeover (`RevealBrowserForRemoteVideo`), ad CSS, and fullscreen/mirroring/fullscreen zoom save and restore remain missing.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Home audio-sync host wiring (injection, message routing, progress/chunk overlays, connection/settings rearm, stop/disposal): `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserAudioSync.cs:34-251`, initialized at `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserPopout.cs:22`.
  - Home media reporter script and session consumer: `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserMedia.cs:15-138`, wired at `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs:222-223`.
  - Home ad CSS injection: `CCP.Avalonia/Services/BrowserAdCss.cs:7-49`, called at `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs:198`.
  - Remote video takeover (`PlayHypnotubeFromRemote`, `StopBrowserVideoFromRemote`, `EndRemoteBrowserVideo`, `RevealBrowserForRemoteVideo`): `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs:83-127` and `CCP.Avalonia/Views/Windows/MainShellWindow.RemoteControl.cs:256`.
  - Embedded and pop-out fullscreen, display mirror, and fullscreen zoom save/restore: `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserFullscreen.cs:88-225` (`_browserTakeoverWindow`, `_browserMirror`, `_browserPreFullscreenZoom`) and `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs:375`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:85,148-157` (audio sync), `:1099,1142,1243` (media messages), `:3063,3233,3241,3285,3330,3437` (fullscreen, zoom, placeholder), `:3492,3506,3532` (remote video); `ConditioningControlPanel/Services/Browser/BrowserService.cs:346-388,755,801,1114`.
- **Open PR cross-check:** Open PRs `#6185`, `#6345`, `#6074`, `#6100`, `#6171` are unmerged; none of their fixes are claimed here.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Asynchronous init retry, general document-created scripts, cross-origin iframe mute/reporting, `BrowserPlaybackCapEnforced => false` (`MainShellWindow.Browser.cs:184`), DOM-ready autoplay arming, Takeover Web Video rotation, and native desktop verification.

### 6. `shell-companion-room` (line 87)
- **Stale gaps listed:** Claims "secure BYO key entry is inert (`EngineRoomVm.cs:132`)" and "Full v2 observer is still absent from the Avalonia lifecycle (`App.axaml.cs:35-45` only runs ledger timers)".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Secure BYO key storage and read: `CCP.Avalonia/Platform/CompanionApiKey.cs:8-46` (`Store` via `SecretStore.StoreWithStatus` with session fallback, `Read` via `CoreSecrets.Retrieve` and legacy DPAPI fallback), wired at `CCP.Avalonia/Views/Controls/Companion/EngineRoomVm.cs:131-143`.
  - V2 `AwarenessObserver` composition in app lifecycle with foreground/input/microphone probes and panic stop: `CCP.Avalonia/App.axaml.cs:124-139,159-188,1123-1126` and `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:49`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.CompanionRoom.cs:318` (`SecureStringHelper.Protect` for `OpenAiCompatibleApiKey`).
  - `ConditioningControlPanel/App.xaml.cs:576,2444-2509` (`AwarenessObserver` construction).
- **Open PR cross-check:** No conflicting open PRs on `sync/73-linux`.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `AwarenessObserver` is still constructed with `null` media watcher and an arbiter without a speaker (`CCP.Avalonia/App.axaml.cs:137-139`), so v2 observer speech and media reactions are not yet armed.

### 7. `shell-dashboard-billboard` (line 89)
- **Stale gaps listed:** Repeatedly claims "MISSING: drawn art views (`BoardTileView` pixel board + `BoardProvider`, `WheelArtView`, `QuestsArtView`, `InviteArtView`, `LivingPosterArt`, `BillboardVectorArt` tables/spiral/calendar/tip, Tip/House scenes incl. drawn backroom)... text rise, badge thud, CTA press/lift juice, sparks, motes, glint, snooze fold + dot pop, dot open/tick/hover-scale animations".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Drawn art views registered and implemented: `CCP.Avalonia/Views/Windows/MainShellWindow.DashboardBillboard.cs:109-118`, `CCP.Avalonia/Controls/Billboard/BuiltInArt.cs:35-45` (`Poster`/`HouseScenes`, `TablesArtView`, `WheelArtView`, `SpiralArtView`, `CalendarArtView`, `TipScenes`, `InviteArtView`, `QuestsArtView`), `CCP.Avalonia/Controls/Billboard/BoardTileView.cs:33-270` (including `Touch` ripple at `:153`), plus `LivingPosterArt.cs`, `BillboardVectorArt.cs`, `HouseScenes*.cs`, `TipScenes*.cs`.
  - Card host animations and particles: `CCP.Avalonia/Controls/Billboard/BillboardCardHost.Fx.cs:76-115` (push and glint), `:137-167` (text rise, CTA thud, badge pop), `:190-209` (snooze fold), `:259-281` (dot tick and pop), `:289-333` (sparks, motes, CTA glints), plus `CCP.Avalonia/Controls/Billboard/BillboardCardHost.Cta.cs`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Controls/Billboard/BuiltInArt.cs:25-33`, `ConditioningControlPanel/Controls/Billboard/BoardTileView.cs:21`, `ConditioningControlPanel/Controls/Billboard/BillboardCardHost.Fx.cs:46,82,157,270,289`.
- **Open PR cross-check:** Open PR `#6136` (`billboard link copy`) and `#6150` (`lobby tierlock hold`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `BoardProvider` and `LiveProvider` are not wired into `BillboardProviders` (`MainShellWindow.DashboardBillboard.cs:99-102`), `BillboardActionKind.Launch` only logs (`:182`), and `OpenBillboardBackRoom` routes to `play` (`:190-194`).

### 8. `shell-deeper-tab` (line 95)
- **Stale gaps listed:** Claims "Browser discovery, webcam offer and badge remain missing on this base", "Missing: ... browser bind/webcam half (`OnDeeperBrowserBound`, `BtnWebcamTracking_Click`, `ToggleEnhanceIfPossible`)", and "Still missing: no startup modal ladder, so the nudge does not queue behind other startup dialogs."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Browser auto-discovery, `ccp:` reference scrape/fetch, badge display, and webcam offer prompt: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs:85-124` (`DiscoverBrowserEnhancementAsync`, `DeeperBrowserBadge`, `browser_webcam_prompt_title` -> `BtnWebcamTracking_Click`).
  - Library browser enhancement match, toggle, status, and panic resume: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserEnhance.cs:27-44,107-143` (`HookBrowserEnhance`, `ToggleEnhanceIfPossible_Changed`, `EvaluateBrowserEnhancement`, `UpdateBrowserEnhanceStatus`).
  - Startup modal ladder queuing for the engine-start nudge: `CCP.Avalonia/Views/Windows/MainShellWindow.VideoEnhanceNudge.cs:21,46` -> `CCP.Avalonia/Platform/StartupLadder.cs:54`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:175` (`OnDeeperBrowserBound`), `:246,349` (`BtnWebcamTracking_Click`), `:374` (`MaybePromptMandatoryVideoEnhancement`), `:482` (`ToggleEnhanceIfPossible_Changed`); `ConditioningControlPanel/Services/Deeper/BrowserAutoDiscovery.cs:24-189`.
- **Open PR cross-check:** Open PR `#6128` (`drop dead BtnDeeper_Click`) and `#6131` (`deeper hub stale editor handles`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `OpenDeeperLibraryFolder` (`MainShellWindow.DeeperHub.cs:182-190`) swallows errors to log without a WPF error dialog (`origin/main` `MainWindow.DeeperTab.cs:724`); `DeeperTabView.axaml.cs:385` still hardcodes `ShowWelcomeCard => true`; browser enhancement overlay and bubble actions are not dispatched.

### 9. `shell-inbox` (line 107)
- **Stale gaps listed:** Claims "Still missing: ... the modal pump / launcher parking", "no tour yet, so `CoreTutorial.IsActiveProvider` is never set", and "there is no modal ladder (`LadderBusy`/`Defer`, launcher hold, game-host park, quiet watch/`QuietChanged`)".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Startup modal ladder pump, launcher hold/release, `LadderBusy`, and game-host parking: `CCP.Avalonia/Platform/StartupLadder.cs:26-90,170` (`LauncherHolding`, `Hold`, `Release`, `EnqueueModal`, `CancelModal`, `PumpModalsAsync`, `LadderBusy`).
  - Tutorial active provider seeded: `CCP.Avalonia/Tours/TutorialHead.cs:56` (`CoreTutorial.IsActiveProvider = () => Service.IsActive`) feeding `CCP.Core/CoreTutorial.cs:98,117` and `StartupLadder.cs:84`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Startup/StartupPresenter.cs:90,134,361` (`EnqueueModal`, `Hold`, `LadderBusy`).
- **Open PR cross-check:** No conflicting open PRs on `sync/73-linux`.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `MaybePostPassEndsRow`, the post-code row's Inbox path, `QuietChanged` watch, profile-load account/token identity check on tier readings, and remaining WPF posters (friends/descent/welcome-back/remote-media/etc.).

### 10. `shell-login` (line 115)
- **Stale gaps listed:** Claims "Still missing: Glassroad and chess (Pbp) merged recovery".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Glassroad merged-account recovery is wired: `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs:44,316` (`GlassroadMergedRecovery = MergedAccountRecovery.TryHandle`).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:402` (`MergedAccountRecovery.TryHandle(status, reply)`).
- **Open PR cross-check:** Open PRs `#6181` (`sync 401 recovery`), `#6182` (`sync install date`), `#6189`/`#6221` (`sync streak 4xx`), `#6220` (`heartbeat progression guard`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Piece by Piece (Pbp) merged recovery (`GameWindow.Pbp.cs` has no relay `MergedAccountRecovery` call), login-streak pair adopt on sync replies, Bureau/Goon/Arcademy presence recovery, level-based avatar auto-switch (`MainShellWindow.ProfileLoaded.cs:32-33`), and sync reply whitelist and top-level lifetime spend reconciliation.

### 11. `shell-marquee` (line 117)
- **Stale gaps listed:** The b18 (`#4779`) note appended after b03 (`#4281`) re-states as Part B: "priority modal queue and ownership, wizard, welcome-back and failed-update arbitration, game-host parking, and parked age-gate".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - All of those arbitration pieces are live in `CCP.Avalonia/Platform/StartupLadder.cs:26-90,170` (`EnqueueModal`, `PumpModalsAsync`, `CanStartModal`, `LauncherHolding`, game-host park), `CCP.Avalonia/Views/Windows/MainShellWindow.FirstRun.cs`, `CCP.Avalonia/Platform/WelcomeBackOffer.cs`, and `CCP.Avalonia/Platform/AppUpdater.cs`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Startup/StartupPresenter.cs:90,134,361`.
- **Open PR cross-check:** Open PR `#6129` (`dispose startup banner timers`) is unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `QuietChanged` watch, baked text glow on banner beats, explicit `ProfileAdopt` sync reset latch, and Tonight Board `BoardProvider` handoff (`MainShellWindow.ServerBanners.cs:63`).

### 12. `shell-nav-rail` (lines 125, 130, 145 - 3 duplicate rows)
- **Stale gaps listed:** All three rows claim "Still missing: the possession reroute producer (`MisrouteEffect`), the Social Lobby badge producer and the Web App rehome" (claiming `MainShellWindow.axaml:622-636` still has the foot launcher).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - `MisrouteEffect` producer ported and registered: `CCP.Avalonia/Possession/Effects/MisrouteEffect.cs:12-100` (sets `MainShellWindow.PossessionReroute = _hook` at `:65`), registered in `CCP.Avalonia/Possession/PossessionAvaloniaHead.cs:167`.
  - Web App rehomed to Play Games card and removed from nav rail foot: `CCP.Avalonia/Views/Tabs/PlayTabView.axaml:431` (`SlotWebApp`), `CCP.Avalonia/Views/Tabs/PlayTabView.axaml.cs:305` (`BtnPlayWebApp_Click`), `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:396` (`OpenPlayWebApp`), and no `WebApp` foot launcher remains in `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Possession/Effects/MisrouteEffect.cs:26,54,70` and `ConditioningControlPanel/MainWindow/MainWindow.NavRail.cs:525-539`.
  - `ConditioningControlPanel/Views/Tabs/PlayTabView.xaml:610,625-627`.
- **Open PR cross-check:** No conflicting open PRs on `sync/73-linux`.
- **Recommended status:** `stub` (unchanged; update stale notes on lines 125, 130, 145).
- **Remaining real gaps:** Social Lobby badge producer (`NavBadges.Set` has no caller in `CCP.Avalonia/`; WPF calls `NavBadges.Set(NavSections.Social, ...)` at `origin/main` `ConditioningControlPanel/MainWindow/MainWindow.Lobby.cs:63,101`).

### 13. `ctrl-section-tab-strip` (line 126 stale duplicate of line 131)
- **Stale gaps listed:** Line 126 omits the tray/pill/breadcrumb polish already ported on `sync/73-linux` and recorded on sibling line 131 (`SectionTabStrip.cs:147,296,313,394-411,465-483`), and both lines still carry earlier Part B sentences for edge fog and cloud-sync title suffix (already superseded later in the same rows).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - `CCP.Avalonia/Views/Controls/SectionTabStrip.cs:147,296,313,394-411,465-483` (tray host visibility without collapse, ExtraBold reserved width, 500 ms tooltip delay, UIA HelpText, breadcrumb focus/hover/ink).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs:700,848,971,974,1088,1115`.
- **Open PR cross-check:** No conflicting open PRs on `sync/73-linux`.
- **Recommended status:** `stub` (unchanged; sync line 126 with line 131 without deleting duplicate rows).
- **Remaining real gaps:** Billboard coin/bead section-depth consumers and after-load push failure sync-error handling (`AccountSeed.cs`).

### 14. `shell-possession` (lines 129, 134, 135, 137, 143, 147, 152 - 7 duplicate rows)
- **Stale gaps listed:**
  - Lines 143, 147, 152 still claim "no Avalonia head wired yet", "Avalonia `MainShellWindow.Possession.cs` remains a stub. No possession lifecycle was added by this recovery slice", and "25 effects left".
  - Line 129 still claims `Fall`, `Swap`, `ReorderDoors`, `Dissolve`, and `Toast` are missing.
  - Lines 135 and 137 still list `DissolveEffect` as Part B; line 134 omits `PossessionGhost.ExplodeIntoTiles`.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Full shell host lifecycle, A1 target walk, Lockdown rung readout, and first-run rules: `CCP.Avalonia/Views/Windows/MainShellWindow.Possession.cs:39-646`.
  - Effect catalog with 21 directed/head effects + `WhereYouAreScene` + `Warden`: `CCP.Avalonia/Possession/PossessionAvaloniaHead.cs:151-190`, including `CCP.Avalonia/Possession/Effects/DissolveEffect.cs`, `FallEffect.cs`, `SwapEffect.cs`, `ReorderDoorsEffect.cs`, `ToastEffect.cs`, `MisrouteEffect.cs`, `StealCardEffect.cs`, `RoomWarpEffect.cs`, `DokiDialogEffect.cs`, `DeleteDialogEffect.cs`.
  - Ghost tile explosion: `CCP.Avalonia/Possession/PossessionGhost.cs:50` (`ExplodeIntoTiles`).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Possession.cs:53,355,658`; `ConditioningControlPanel/Services/Possession/PossessionDirector.cs:26,30,81`; `ConditioningControlPanel/Services/Possession/Ghost.cs:355`; `ConditioningControlPanel/Services/Possession/Effects/{Dissolve,Fall,Swap,ReorderDoors,Toast}Effect.cs:18-27`.
- **Open PR cross-check:** Many Possession PRs are OPEN and UNMERGED (`#6095` room warp toll, `#6101` lease return, `#6123` steal card tube flight, `#6133` lockdown exclude, `#6135` delete dialog fade, `#6192` rail sweep scene, `#6212` count scene, `#6213` warden steal return note, `#6323` wait for warden leave). None of these are claimed here.
- **Recommended status:** `stub` (unchanged; update stale notes across the 7 rows, especially lines 143, 147, 152, 129, 135, 137).
- **Remaining real gaps:** `MeltEffect`, `XpDrainEffect`, `RoomWarpEffect` escape toll/singleton, `StealCard` tube flight, `DeleteDialog` undo fade, `SwapEffect` cross-panel landing, `RailSweep`/`Count` scenes, and XAML hand tags.

### 15. `shell-presets` (lines 149, 155 - 2 duplicate rows)
- **Stale gaps listed:** Both lines claim "Session Mind Wipe remains missing", "Missing: ... `RefreshMysteryTile` ... `NoteDashboardToggleUsed` caption counter"; line 149 also claims "Part B: session bark lifecycle and context remain missing (`BarkHead.cs:48`)"; line 155 omits later updates already on line 149 (b13 mystery reveal, b17 intake credit, b166 corner GIF live updates, session audio repaint, Yes-first dialog buttons).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Session Mind Wipe start, pause, plain resume, and stop: `CCP.Core/Services/Session/SessionRunner.cs:147,196-198,351,382-383,423,709`.
  - Session bark lifecycle (`SessionStarted`, `SessionStopped`, `SessionCompleted`, `SessionPhaseChanged`, `SessionProgress`, `SessionPaused`, `SessionResumed`): `CCP.Avalonia/Platform/BarkHead.cs:114-132`.
  - Mystery tile face refresh: `CCP.Avalonia/Views/Tabs/SettingsTabView.DashboardFx.cs:51,89`, triggered at `CCP.Avalonia/App.axaml.cs:63` and `CCP.Avalonia/Views/Tabs/SettingsTabView.TileTitles.cs:52`.
  - Dashboard toggle hint counter: `CCP.Avalonia/Views/Windows/MainShellWindow.Presets.cs:263` (`DashboardToggleHintRule.NoteUse`) and `CCP.Avalonia/Views/Tabs/SettingsTabView.ClickChoice.cs:52`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Session/SessionEngine.cs:159,225-243` (session Mind Wipe).
  - `ConditioningControlPanel/Services/Companion/BarkService.cs:956-1003` (`AttachSessionEngine`).
  - `ConditioningControlPanel/MainWindow/MainWindow.Presets.cs:1184` (`RefreshMysteryTile`), `:1312` (`NoteDashboardToggleUsed`).
- **Open PR cross-check:** Open PRs `#6145`, `#6230`, `#6256`, `#6295`, `#6303` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged; update lines 149 and 155).
- **Remaining real gaps:** `RefreshMosaicTierBadges` / `SetTierBadge` (`MainShellWindow.Presets.cs:68,191`), live FX action methods (`ApplySessionSettings`, `EnableSpiral`, `EnablePinkFilter`, `EnableBrainDrain`, `SetBubblesActive` at `MainShellWindow.Presets.cs:101-108`), and dashboard click-choice/inverted routing integration.

### 16. `shell-quests-tab` (line 167)
- **Stale gaps listed:** Claims "Part B: ... issued remote-command credit (`App.xaml.cs:3267`)", "Part B: Emi streak moments require the missing desk Fire director", and "Part B: cloud quest merge and outbound stats (`SyncPush.cs:29`)".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Cloud quest merge and outbound stats block: `CCP.Core/Services/Account/SyncStats.cs:82,171`, `CCP.Core/Services/Account/SyncPush.cs:119,268,389,541`, seeded at `CCP.Avalonia/Platform/AccountSeed.cs:257`.
  - Giving-side issued remote-command quest credit: `CCP.Core/Services/RemoteControl/RemoteRelay.cs:107-116` (`CommandIssued`/`ReportCommandIssued`), wired at `CCP.Avalonia/App.RemoteQuests.cs:18-20` -> `CCP.Core/Services/Progression/QuestService.cs:1557`.
  - EMI Desk streak moments (`streakBroken`, etc.): `CCP.Avalonia/Platform/LoginStreakHead.cs:22-29,113` -> `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs` (`Fire`).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:1789,1886,2025,2259-2271,3231,3491-3503`.
  - `ConditioningControlPanel/Services/RemoteControlService.cs:91,807` and `ConditioningControlPanel/App.xaml.cs:2650`.
  - `ConditioningControlPanel/Models/AchievementProgress.cs:382`.
- **Open PR cross-check:** Open PRs `#6139`, `#6146`, `#6347` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Login streak bonus popup notification (`LoginStreakHead.cs:247-251` pays XP without popup), OCR keyword quest credit, and external controller reporting into `ReportCommandIssued`.

### 17. `shell-session-io` (line 177)
- **Stale gaps listed:** Claims "Still missing: the enhancement import (toasts `deeper_import_library_not_ready`), the post-import Flash cache refresh and asset tree (no asset tree on this head...), the launcher window file drop, and the global chat/camera hotkeys (Win32 `RegisterHotKey`)."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Enhancement drop import wired to Deeper library: `CCP.Avalonia/Views/Windows/MainShellWindow.SessionIO.cs:171-173` -> `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperImport.cs:42-114` (no longer toasts `deeper_import_library_not_ready`).
  - Launcher window file drop: `CCP.Avalonia/Views/Windows/LauncherWindow.Drop.cs:11-30` -> `panel.ImportDroppedFilesAsync(files)`.
  - Global chat and camera hotkeys (Win32, X11, and Wayland portal): `CCP.Avalonia/Views/Windows/MainShellWindow.ChatHotkey.cs:17-58`, `CCP.Avalonia/Platform/PortalChatHotkey.cs`, `CCP.Avalonia/Platform/Win32ChatHotkey.cs`; `CCP.Avalonia/Views/Windows/MainShellWindow.CameraHotkey.cs:25-65`, `CCP.Avalonia/Platform/PortalCameraHotkey.cs:12-45`, `CCP.Avalonia/Platform/Win32QuickRecalHotkey.cs:41-46`.
  - Asset tree exists at `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml.cs`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.SessionIO.cs:1253-1281` (chat hotkey), `:1417-1433` (camera hotkey), `:1569,1601` (`ImportDroppedFilesAsync` / `ImportEnhancementFiles`).
  - `ConditioningControlPanel/Windows/Launcher/LauncherWindow.xaml.cs:171-180` (`Launcher_Drop` -> `OpenPanelWithDrop`).
- **Open PR cross-check:** Open PR `#6342` (`session-editor`) is unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `HandleAssetDropAsync` (`MainShellWindow.SessionIO.cs:219-237`) still refreshes only the video queue (`:227`) and does not refresh the Flash cache or call `AssetsTabView.RefreshAssetTree()`; `SessionBtn_Share` / catalogue submission write path remains unported (`MainShellWindow.SessionIO.cs:37-38`).

### 18. `shell-she-listening` (line 179)
- **Stale gaps listed:** Claims "Missing: sherpa KWS initialization/status/calibration, keyword/shake/deeper, session pause/resume and primary-video pause/resume voice actions" and "Remaining: keyword arming (no Linux keyword source...) and sherpa KWS".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - All listed non-KWS voice command intents are wired in `CCP.Avalonia/Views/Windows/MainShellWindow.VoiceCommands.cs:124-170`:
    - `video_pause` / `video_resume` (`:130-131` -> `MandatoryVideoOverlay.Instance.PausePrimary/PlayPrimary`)
    - `deeper` (`:132` -> `CoreEngine.StartBrainDrain`)
    - `shake_once` (`:133` -> `Deeper.ScreenShake.Shake(60, 1200)`)
    - `pause` / `resume` (`:134-135` -> `PauseSessionFromRemote` / `ResumeSessionFromRemote`)
    - `keyword_off` (`:151` -> `Platform.KeywordTriggerHead.Stop`)
    - `keyword_on` (`:154-158` -> `Platform.KeywordTriggerHead.Start()` and `AttachKeyboard()`, gated by `HasKeyboardInput`)
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/AutonomyService.VoiceCommands.cs:248` (`video_pause`), `:272` (`video_resume`), `:489` (`keyword_on`), `:503` (`keyword_off`), `:549` (`shake_once`), `:565` (`deeper`), `:620` (`pause`), `:647` (`resume`).
- **Open PR cross-check:** Open PRs `#6119`, `#6125`, `#6332` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Sherpa KWS wake-word discovery, capture, status, and calibration (`SherpaWakeService`) remain unported; wake fallback stays on `SpeechEngine`.

### 19. `shell-sparkle-wallet` (line 180)
- **Stale gaps listed:** Opening sentence still claims "Still missing on this branch: the bubble-milestone producer (WPF `AchievementService.cs:380-465`, one Sparkle per 100 bubbles...)" (the later b108 note only explicitly named Chaos pops and batch milestones, leaving ambient pops ambiguous against the opening line).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Bubble-milestone Sparkle producer is live for ambient bubbles (`CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:1050,1073`), Chaos pops (`CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:658`), and Race pops (`CCP.Avalonia/Views/Games/GameWindow.Race.cs:271`), calling `CCP.Core/Services/Progression/AchievementEngine.cs:215,244-257` -> `SparklePointRewards.PublishCredit(..., SparklePointSource.BubbleMilestone)`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Progression/AchievementService.cs:570-609,620-657` (`TrackBubblePopped`, `TrackBubblesPopped`, `SparklePointRewards.PublishCredit` at `:590,:645`).
- **Open PR cross-check:** Open PR `#6301` (`port(sparkle-wallet): reconcile stale visor parity`) and `#6126` (`SparklesHead.AdoptSp`) are UNMERGED; do not claim their changes.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `MainShellWindow.SparkleWallet.cs:73` (`VisitFromSparkleWallet`) still calls `OpenBillboardBackRoom()` -> `ShowTab("play")` instead of opening the Prize Counter; darter pops have no Avalonia path yet.

### 20. `shell-tab-navigation` (line 187)
- **Stale gaps listed:** Claims "Missing: Available Subjects `StopPolling`/`LeaveLobbyTab`/`EnterLobbyTab` (unported directory + `LobbyService`); `RefreshDashboardRail`'s mosaic tier badges/mystery tile and toggle-caption counter; EMI `TargetOpened` nudge listener (unported EMI moment bus)."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Available Subjects lobby polling start/stop tied to tab visibility and unload: `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml.cs:55,68-73,87-91` (`SyncWatch` acquires/releases `_lobby.Watch()` on `IsVisibleProperty` and `Unloaded`).
  - Mystery tile face and toggle-caption counter: `CCP.Avalonia/Views/Tabs/SettingsTabView.DashboardFx.cs:51,89`, `CCP.Avalonia/Views/Windows/MainShellWindow.Presets.cs:263`, `CCP.Avalonia/Views/Tabs/SettingsTabView.ClickChoice.cs:52`.
  - EMI Desk tab-open tracking and moment bus: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:187` (`EmiTargets.NoteTabOpened(tab)`) and `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:28-100`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:349` (`EmiTargets.NoteTabOpened`), `:392` (`LeaveLobbyTab`), `:669` (`EnterLobbyTab`); `ConditioningControlPanel/MainWindow/MainWindow.Lobby.cs:92`; `ConditioningControlPanel/MainWindow/MainWindow.Presets.cs:1184,1312`.
- **Open PR cross-check:** Open PRs `#6105`, `#6130`, `#6201` (`launcher goon open badge`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** `RefreshMosaicTierBadges` / `SetTierBadge` (`MainShellWindow.Presets.cs:68,191`), Goon join and open-tables tile badge, and real-desktop verification.

### 21. `shell-takeaway` (line 188)
- **Stale gaps listed:** Claims "Still missing: the native owner glue (minimize/hide-aware)... document-start hooks, and a native desktop check of the WebKitGTK strip."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Win32 minimize/hide-aware native owner glue (`WM_SHOWWINDOW` cascade veto, `RepairVisibility`, and WebView2 render visibility resync): `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs:14-77`, `CCP.Avalonia/Platform/NativeWindowOwner.cs:91,105`, wired at `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:257`.
  - Windows WebView2 document-start Escape registration: `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:150,169` (`Web.WindowsDocumentStartScript = JustDropEscapeScript`) and `CCP.Avalonia/Views/Controls/WebHost.axaml.cs:930,1018`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:318,917-967,1060-1142,1882` (`AttachMainWindowGlue`, `WM_SHOWWINDOW` veto, `EnsureNativeVisible`).
- **Open PR cross-check:** Open PRs `#6180` (`justdrop linux profile`) and `#6302` (`bounce child when visibility resync fails`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Document-start carrier shim, WebKitGTK document-start Escape, visibility bounce fallback on resync failure, and real-desktop check of the WebKitGTK fullscreen strip.

### 22. `shell-main-window` (line 194)
- **Stale gaps listed:** Contains a stale duplicate sentence (after Restack b16 `#4668`) claiming "Part B: Mystery reveal name, art and tier painting remain missing (`SettingsTabView.axaml:813`; WPF `MainWindow.Presets.cs:1182`)", and an earlier Part B sentence listing "takeover labels (`BambiTakeoverTabView.axaml.cs:135`)" that the final sentence already notes landed.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Mystery reveal name, art, and tier painting: `CCP.Avalonia/Views/Tabs/SettingsTabView.DashboardFx.cs:89-125`, `CCP.Avalonia/Views/Tabs/SettingsTabView.TileTitles.cs:37-55`, `CCP.Avalonia/App.axaml.cs:63`.
  - Takeover locked label and start/stop tooltip: `CCP.Avalonia/Views/Tabs/BambiTakeoverTabView.axaml.cs:135`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Presets.cs:1184` (`RefreshMysteryTile`).
- **Open PR cross-check:** Open PR `#6308` (`titlebar pills loc`), `#6324` (`lockdown exit phrase`), `#6346` (`tray restore`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Content folder prompt (`MainShellWindow.FirstRun.cs`), Intake and AI memory header art crop framing (`GradedIntakeTabView.axaml.cs:50`, `AiPermissionsGrid.axaml.cs:76`), and launch wallpaper collage (`MainShellWindow.LaunchSettings.cs`).

### 23. `shell-global-hotkeys` (line 197)
- **Stale gaps listed:** Opening notes still claim "Panic key only (other global hotkeys still Win32-only)", "X11 has no Pause press", and "Escape claim: ... Windows hook only" (and final notes omit the already-ported Camera and Quick Recal Wayland portals).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Global Camera hotkey on Win32, X11, and Wayland GlobalShortcuts portal: `CCP.Avalonia/Views/Windows/MainShellWindow.CameraHotkey.cs:25-65`, `CCP.Avalonia/Platform/PortalCameraHotkey.cs:12-45`, `CCP.Avalonia/Platform/Win32QuickRecalHotkey.cs:41-46`.
  - Global Quick Recal hotkey on Win32 and Wayland portal: `CCP.Avalonia/Views/Windows/MainShellWindow.QuickRecal.cs:34`, `CCP.Avalonia/Platform/PortalQuickRecalHotkey.cs:16-47`, `CCP.Avalonia/Platform/Win32QuickRecalHotkey.cs:38`.
  - Global Chat hotkey on Win32, X11, and Wayland portal: `CCP.Avalonia/Views/Windows/MainShellWindow.ChatHotkey.cs:17-58`, `CCP.Avalonia/Platform/PortalChatHotkey.cs`, `CCP.Avalonia/Platform/Win32ChatHotkey.cs`.
  - X11 Pause key and X11 `EscapeClaim` check: `CCP.Avalonia/Platform/X11PanicKey.cs:225,301,355-362`, `CCP.Avalonia/Platform/EscapeClaim.cs:30-33`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Input/GlobalHotkeyService.cs:28-37,86` (`ChatHotkeyId`, `CameraHotkeyId`, `QuickRecalHotkeyId`, `Register`); `ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:926,971-976,1060-1063`.
- **Open PR cross-check:** Open PRs `#6299`, `#6322` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Native Wayland GlobalShortcuts portal for the EMI Desk summon chord (`EmiDeskService.cs:260` uses `X11SummonChord` / Win32 only), `EscapeClaim` marks on Circe's price box and click-choice popup, and live compositor confirmation of accepted Wayland portal binds.

### 24. `shell-clickthrough-overlays` (line 227 stale duplicate of line 198)
- **Stale gaps listed:** Duplicate row line 227 still claims "Still stub: tutorial spotlight hole/rect input remains unavailable" and "mixed-DPI sizing ... remain open".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Tutorial overlay moved into host `OverlayLayer` (no OS window input hole needed) while `SetWindowInputRegion` and Core `SpotlightInputRegion` remain implemented.
  - Per-monitor target screen scaling and screen-change tracking: `CCP.Avalonia/Platform/X11Overlay.cs:339-353` (`SetOverrideRedirect` uses `screen.Scaling`), `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:194,322,399-405` (`Screens.Changed`).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:1009,1593-1619` (`ReassertBounds`, `GetWpfScreenBounds`).
- **Open PR cross-check:** Open PRs `#6096`, `#6173`, `#6174`, `#6176`, `#6177`, `#6304` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged; update stale duplicate line 227 to match line 198 without deleting rows).
- **Remaining real gaps:** `LayeredCompositorHost` off-UI-thread frame pacing, periodic `AvatarTubeWindow` restacking (`AvatarTubeWindow.InputShape.cs:35-63` only restacks on open/activate), and native Windows desktop verification.

### 25. `shell-multi-monitor` (line 199)
- **Stale gaps listed:** Claims "Still missing: the embedded card going fullscreen in its own host window with the card placeholder (WPF `MainWindow.Browser.cs:2953-3055`)... Browser display clone is missing on this base... Browser mirror remains missing on this base despite the earlier note... fullscreen zoom is also missing."
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Embedded browser fullscreen takeover window (`_browserTakeoverWindow`), card placeholder (`label_browser_in_fullscreen`), multi-monitor display clone (`_browserMirror` via `ScreenMirrorHead`), and fullscreen zoom save/restore (`_browserPreFullscreenZoom` -> `1.0` -> restore): `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserFullscreen.cs:88-225` (takeover window `:100-141`, mirror `:127-128,193`, zoom `:130-131,202-203`) and `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs:375`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:2829,3090-3107,3233-3285,3330,3437`; `ConditioningControlPanel/Services/Video/ScreenMirrorService.cs:37,94`.
- **Open PR cross-check:** Open PRs `#6074` (`stop cloning displays for shell fullscreen`) and `#6100` (`hold takeover page exits`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Effect Z-order reassertion timer over a fullscreen browser (`MainShellWindow.BrowserFullscreen.cs` has no overlay raise timer), portable player audio/`EnhancementHost` engine binding, and real multi-monitor hardware validation.

### 26. `shell-webview2-hosts` (lines 200, 205 - 2 duplicate rows)
- **Stale gaps listed:** Both lines claim "Part B: mandatory playback still uses LibVLC at `MandatoryVideoOverlay.cs:268`; browser routing, fallback and unsafe-cache marking, scheduler events, page keys and strict and panic teardown remain missing" and "Part B: the browser media lifecycle consumer is missing"; line 200 also omits the `Watch-chip AvatarLink claim` already recorded on line 205.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Mandatory video browser playback, fallback to LibVLC, unsafe cache gate, page key forwarding, and teardown: `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33-100` (`BrowserFits`, `TryStartBrowser`, `OnBrowserMessage`) and `CCP.Avalonia/Platform/BrowserVideoSurface.cs:9-55` (`BrowserVideoGate`, `BrowserUnsafeVideoCache`).
  - Home browser media lifecycle consumer (`ccpMedia`, `videoStarted`, `videoEnded`, `videoDuration`, `fsDenied`, `fsExit` -> `BrowserMediaSession.Shared`): `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserMedia.cs:101-137`, wired at `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs:223`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:3351` and `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:111` (`StartBrowserVideoPlayback`).
  - `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:1099,1142,1243` (`OnBrowserWebMessageReceived`, `HandleBrowserMediaMessage`).
- **Open PR cross-check:** Open PRs `#6158`, `#6162`, `#6185`, `#6302`, `#6310` are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged; update lines 200 and 205).
- **Remaining real gaps:** Avatar tube attach state during browser fullscreen, DOM-ready video autoplay arming, iframe media reporting, WebKitGTK document-start carrier shim, and native desktop verification.

### 27. `shell-video-playback` (lines 203, 208 - 2 duplicate rows)
- **Stale gaps listed:** Both lines claim "shared LibVLC retirement... remain" and "replacing the process-wide shared engine remains open"; line 208 also omits the 2026-12-02 `Browser controls host` entry from line 203.
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - Isolated video LibVLC engine retirement and fresh replacement (`LibVlcAudio.Retire` + `ReplaceVideoEngine` -> `LibVlcAudio.CreateIsolatedVideo`): `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:254,271,289-315,1563-1590`.
  - Browser controls host non-activating/tool window handling (already on line 203, missing from line 208): `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:25` and `MandatoryVideoOverlay.cs:61-62`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:1131,1249,1383,7314` (`RetireSharedLibVLC`), `:3411,8290` (`AwaitPendingStops`).
- **Open PR cross-check:** Open PRs `#6197`, `#6200`, `#6203`, `#6206`, `#6208`, `#6209`, `#6214` (`cap LibVLC retirements`), `#6261`, `#6278`, `#6280`, `#6281`, `#6283`, `#6309`, `#6310`, `#6318` are UNMERGED; do not claim any of them.
- **Recommended status:** `stub` (unchanged; update lines 203 and 208).
- **Remaining real gaps:** Browser attention targets/gentle visuals/blurred background/min-loop-fill (`BrowserFits` at `MandatoryVideoOverlay.Browser.cs:33` still routes attention/floating/gentle clips to LibVLC), playback wedge rescue (`VideoWedgeWatchdog.cs:46`), external mute for floating/DtRH video (`MandatoryVideoOverlay.cs` only has `_userMuted`), and equal floating instances.

### 28. `game-race` (lines 223, 224 - 2 duplicate rows)
- **Stale gaps listed:** Both lines still claim "This build seeds no `IRaceEngineFetch`, so Download is disabled up front", "Still missing: the owned Electron race host and shell ... and an `IRaceEngineFetch`", "Sparkles place claims from Avalonia game hosts (WPF `SparklesGameEnd` not ported; the Core claim service is seeded but nothing claims)", and "the Prize Counter door (the garage gets `prizeCounter=false`)". In addition, lines 223 and 224 have diverged tails (line 223 has 2026-12-02 initial window focus; line 224 has own-media sync).
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - `IRaceEngineFetch` seeded and Download enabled on Linux when the shell exists: `CCP.Avalonia/App.axaml.cs:960-962`, `CCP.Avalonia/Platform/RaceEngineDownload.cs:47-69`.
  - Owned Electron race shell and host: `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:16-184`, `Assets/web/glassroad-shell/main.js`, `Assets/web/glassroad-shell/preload.js`.
  - Sparkles place claims from both Race hosts: `CCP.Avalonia/Views/Games/GameWindow.Sparkles.cs:13-14`, `CCP.Avalonia/Views/Games/GameWindow.Race.cs:236` (`SparklesGameEnd.Claim`), `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs:200` (`SparklesPageResults.Glassroad`).
  - Prize Counter garage door advertised and wired: `CCP.Avalonia/Views/Games/GlassroadHostRules.cs:53` and `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs:186` (`case "open-prize-counter"`).
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:88,295,357-365`; `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:450-451`.
- **Open PR cross-check:** Open PRs `#6108` (`race cloud messages`), `#6121` (`race cloud fetch`), `#6140` (`race kept escape focus`), `#6211` (`cancel engine fetch on exit`) are unmerged; not claimed.
- **Recommended status:** `stub` (unchanged; update both lines 223 and 224).
- **Remaining real gaps:** Classic Race BambiCloud levels browser/cloud bridge wired into `GameWindow.Race.cs`, creator mod media, mandatory-video pause/resume sequence-end event, per-account garage snapshot in `Assets/web/glassroad`, `rt-engine-check.sh` probe in `LinuxRaceHost`, and live desktop run.

### 29. `game-dtrh` (line 226)
- **Stale gaps listed:** Claims "Still missing: ... barks ... freeze/mute ... haptics, report-bug ... bubble credit ... crash sentinel, EMI desk fires ... `SeasonRecap TrackFeature` ... and kept-escape for race/board/Breakout", "this head still sends no DtRH haptics", "Part B: native metrics, haptics and the command-line shortcut remain missing", and "Run bubble credit is left to PR 5396".
- **Verified ported on `sync/73-linux` (`be9ccf902a`):**
  - DtRH haptics director wired end-to-end: `CCP.Avalonia/Views/Games/GameWindow.Dtrh.cs:119,122-123,184,221,429,453,517,530,589` (`DtrhHapticDirector`).
  - World freeze (`freeze-state` / `ApplyDtrhWorldFreeze`, holding haptics, primary video via `PausePrimary`/`PlayPrimary`, and avatar speech): `CCP.Avalonia/Views/Games/GameWindow.Dtrh.cs:125-126,181,425-441,455,595`.
  - Season feature tracking: `CCP.Avalonia/Views/Games/GameWindow.Dtrh.cs:174` (`SeasonFeatureTracking.Track(..., SeasonFeatureKeys.Dtrh, ...)`).
  - EMI Desk moments (`dtrhOpened`, `dtrhClosed`): `CCP.Avalonia/Views/Games/GameWindow.Dtrh.cs:511,602`.
  - Run bubble credit (PR `#5396` already merged): `CCP.Avalonia/Views/Games/GameWindow.Dtrh.cs:487` (`DtrhCreditBubbles`).
  - Kept Escape for race, board (Pbp), Breakout, Glassroad, Prize Counter, and DtRH: `CCP.Avalonia/Views/Games/GameWindow.Escape.cs:23-32`.
- **Verified WPF reference on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Chaos/DtrhHostService.cs:119` (`PostKeptEscape`), `:147,1128` (`dtrhOpened`/`dtrhClosed`), `:226,379,389,395` (`DtrhHapticDirector`), `:347,371,675,906` (`ApplyWorldFreeze`), `:369` (`SeasonFeatureKeys.Dtrh`), `:746` (`TrackBubblesPopped`); `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:112`.
- **Open PR cross-check:** Open PRs `#6073`/`#6102` (`mod content`), `#6186` (`tray tuck`), `#6191` (`--dtrh CLI`), `#6205`/`#6311` (`session stats`/`native metrics`), `#6282` (`fire-payload`) are UNMERGED; do not claim them.
- **Recommended status:** `stub` (unchanged).
- **Remaining real gaps:** Meta bridge (`meta`/`meta-command`), `ccp.spirals`/`ccp.content`/`ccp.mod` origins, creator mod `dtrh.json` media merge, `sfx`, `fire-payload`, `vn-speaking`, native session metrics, panel tray tuck, `--dtrh` CLI shortcut, `audio-web` pack request, and `RevealService.Sync`.

---

## Section 3: Confirmed Accurate / Not Stale (8 IDs)

1. **`shell-ambient-fx` (line 65, `stub`):** Accurate. `CCP.Avalonia/Views/Windows/MainShellWindow.AmbientFx.cs:81-104` still has no `SwitchTabFx(string.Empty)` call on motion drop; canvases re-read `Env.MotionGateChanged` live instead, matching the exact stated gap.
2. **`shell-just-drop` (line 108, `stub`):** Accurate. Already records `GameWindow.JustDropOwner.cs:14-77` Win32 cascade veto and WebView2 document-start Escape; remaining gaps (visibility bounce fallback in open PR `#6302`, document-start carrier shim, WebKitGTK gaps) are still open on `sync/73-linux`.
3. **`shell-remote-control` (line 174, `stub`):** Accurate. `CCP.Core/Services/RemoteControl/RemoteScreenFeed.cs:84-123` still omits lock card snapshot, count answer, and local video duration; `start_session` has no dispatch handler in `RemoteCommands.cs`; external controller still needs to call `ReportCommandIssued`; HUD motion remains missing. (Open PRs `#6076`, `#6110`, `#6117`, `#6287`, `#6345` are unmerged.)
4. **`shell-spiral-room` (line 181, `stub`):** Accurate. Remaining gap is the offer-in-hand hold behind a pre-zero fuse, which is in unmerged open PR `#6159`.
5. **`shell-ui-updates` (line 191, `stub`):** Accurate. `CCP.Avalonia/Views/Tabs/AssetsTabView.axaml.cs:530-534` (`BtnRefreshAssets_Click`) still calls only `RefreshAssetTree()` without resetting video queues, and remaining mod-aware surfaces (e.g. Intake/AI memory framing) remain open.
6. **`svc-discord-rich-presence` (line 216, `stub`):** Accurate. `GameWindow.cs:73,79` (`RegisterGoon`) is still unimplemented, `PlayTabView.axaml:288` (`BtnPlayGoon`) still has `IsEnabled="False"`, and `CoreAudio.IsOutputSuppressedProvider` (`CCP.Core/CoreAudio.cs:71`) is still unseeded in `LibVlcAudio.cs`.
7. **`svc-media-session-watcher` (line 217, `stub`):** Accurate. `CCP.Avalonia/App.axaml.cs:137-139` still constructs `ReactionArbiter` without a speaker and `AwarenessObserver` with a `null` media watcher; Windows SMTC backend and stop-safe cancellation/queued delivery remain missing.
8. **`game-prize-counter` (line 225, `stub`):** Accurate. `GameWindow.PrizeCounter.cs:196` still advertises only `wears = new[] { "profile" }`; `MainShellWindow.SparkleWallet.cs:73` still routes to `OpenBillboardBackRoom`; `GameWindow.cs:282-286` still does not attach `BrowserProcessFailed` for `PrizeCounterId`; Rain price cache and boot wallet read remain missing. (Open PRs `#6041`, `#6258`, `#6312`, `#6329` are unmerged.)
