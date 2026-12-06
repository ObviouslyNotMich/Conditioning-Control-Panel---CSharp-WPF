# Scout B Report: B_windows_views (2026-12-05)

- Base checked: `sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`)
- WPF reference checked: `origin/main` (`19cf63a29d66d4f54285c4a4170502e4cf887481`)
- Bucket scope: 24 unique stub IDs (34 `<tr>` rows) under `=== B_windows_views` in `/tmp/stub_buckets.txt`
- Repo untouched: read-only scout, zero edits to git repo.
- Open PR cross-check: checked `/tmp/open_prs.json` (500 open PRs). No unmerged PR work is claimed as landed; no open docs/rescout PR overlaps these 24 IDs (note `#6340` touches only `docs/avalonia-main-sync-20261124.html` and `20261125.html`).

## Summary Counts

- **Candidates for `stub` -> `wired` (2 unique IDs, 4 rows):** `rt-linux-host` (L244), `views-companion-chat-threshold` (L357, L363, L370).
- **Confirmed stale, status stays `stub` (20 unique IDs, 28 rows):** `win-bubble-count`, `win-emi-desk`, `win-feature-intro`, `win-launcher`, `win-mod-creator`, `win-tutorial-overlay`, `views-settings-emidesk`, `views-settings-performance`, `views-companion-awareness-privacy` (3 rows), `views-deeper-editor-window`, `views-deeper-enhancement-player`, `views-tab-assets`, `views-tab-available-subjects` (2 rows), `views-tab-chaster` (2 rows), `views-tab-exclusives`, `views-tab-friends`, `views-tab-leash` (2 rows), `views-tab-lockdown` (2 rows), `views-tab-play` (2 rows), `views-tab-she-listening`.
- **Confirmed still accurate / not stale (2 unique IDs, 2 rows):** `views-tab-graded-intake` (L422), `host-wallpaper-service` (L427).

---

## Section 1: Candidates for `stub` -> `wired`

### 1. `rt-linux-host` (L244)
- **Recommended status:** `wired` (from `stub`; never `verified` since no live X11/Wayland desk run yet)
- **Stale gaps in ledger:** Note claims `Shell entry point (Resources/web/glassroad-shell/main.js) and the engine fetch are absent: the rt-race-shell and engine lanes must land first, so no app launch reaches the shell yet.`
- **Verified Avalonia/Core on `sync/73-linux` (`be9ccf902a`):**
  - Shell entry point exists at `Assets/web/glassroad-shell/main.js:1` and is packaged to `Resources/web/glassroad-shell/main.js` by `CCP.Avalonia/CCP.Avalonia.csproj:199`.
  - Engine fetch is implemented in `CCP.Core/Services/Race/RaceEngineFetcher.cs:15-34`, `CCP.Core/Services/Race/RaceEngineManifest.cs:12-23`, and `CCP.Avalonia/Platform/RaceEngineDownload.cs:12-75`, and seeded at startup in `CCP.Avalonia/App.axaml.cs:960-962`.
  - Launch path is wired from `CCP.Avalonia/Views/Games/GameWindow.cs:106,117,172` -> `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:125` (`StartRaceShell`) -> `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:35-52` (`TryLaunch`).
- **Verified WPF on `origin/main` (`19cf63a29d`):** `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:85,147,225,327` (`Launch`, `Close`, `OnProcessFailed`, `OpenPrizeCounter`).
- **Remaining real gaps:** None in host wiring; only live X11/Wayland desk verification (not a `wired` blocker).
- **Open PRs (not claimed):** `#6140` (focus shell after kept Escape), `#6211` (cancel engine fetch on exit).

### 2. `views-companion-chat-threshold` (L357, L363, L370)
- **Recommended status:** `wired` (from `stub` on all 3 rows; keep duplicate rows intact per rules)
- **Stale gaps in ledger:**
  - L357 claims `BrowserMedia AvatarLink session claim before navigation/release on embedded-browser failure`, `playlist autoplay and its media claim`, and `the browser media service` remain missing.
  - L363 claims `BrowserMedia AvatarLink session takeover/release and native autoplay/fullscreen` remain unported.
  - L370 claims `the link chip (CompanionLinkIndex + CompanionLinkLauncher) and CompanionWheelRelay` are absent.
- **Verified Avalonia/Core on `sync/73-linux` (`be9ccf902a`):**
  - Hosted live in Her Room: `CCP.Avalonia/Views/Controls/Companion/CompanionRoomView.axaml:112` and `CCP.Avalonia/Views/Controls/Companion/CompanionRoomView.axaml.cs:37` (`ChatThresholdViewModel.CreateLive()`).
  - Link chips, launcher, remote-control/offline guards, HTTPS fallback, native scroll chaining, dormant shimmer, and thinking dots: `CCP.Avalonia/Views/Controls/Companion/ChatThresholdView.axaml.cs:34-36,156-161,167-192,428,437`; `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs:12-35`.
  - `BrowserMediaSession` with `AvatarLink` claim/release, heartbeat timeout, hard-stop timer, and `ForceEnd`: `CCP.Core/Services/Browser/BrowserMediaSession.cs:13-210`; claimed/released in `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs:372-385`.
  - Native video autoplay (`VideoAutoPlayScript`), BambiCloud playlist autoplay (`IsBambiPlaylist`, `PlaylistAutoPlayScript`), and always-on page media reporter: `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs:163-201,388-389`; `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserMedia.cs:15-137`.
- **Verified WPF on `origin/main` (`19cf63a29d`):**
  - `ConditioningControlPanel/Views/Controls/Companion/Runtime/CompanionLinkLauncher.cs:48,59`
  - `ConditioningControlPanel/Views/Controls/Companion/ChatThresholdView.xaml.cs:38,217,247`
  - `ConditioningControlPanel/Services/Browser/BrowserMediaService.cs:196,333,383`
  - `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:438,1142,1243`
- **Remaining real gaps:** None on `ChatThresholdView` itself (note `MainShellWindow.Browser.cs:184` keeps `BrowserPlaybackCapEnforced = false` for Autonomy `appDriven` cuts, not user `AvatarLink` watch chips; open PR `#6019` adds iframe media reporting for Home browser).

---

## Section 2: Confirmed Stale Rows (Status Stays `stub`)

### 3. `win-bubble-count` (L237)
- **Recommended status:** `stub`
- **Stale gap:** `Still missing: synchronized targets and cadence across monitors`
- **Verified Avalonia/Core (`be9ccf902a`):** `CCP.Avalonia/Views/Windows/BubbleCountWindow.axaml.cs:438,462-478,516` (`AdoptRealDuration` updates `_targetBubbleCount`, `_sharedTargetCount`, every window in `_allWindows` at `:473`, and `_bubbleSpawnTimer.Interval` at `:475-477`; mirrors copy `_sharedTargetCount` at `:438,516`).
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Windows/BubbleCountWindow.xaml.cs:743-764` (`AdoptRealDuration`, `_allWindows` loop at `:753`, `_bubbleSpawnTimer.Interval` at `:761`).
- **Remaining real gaps:** `InteractionQueue.ExtendTimeout` (WPF `:765`; open PR `#6099` for InteractionQueue recovery), browser-child click suppression, non-X11 bubble ordering (`BubbleCountWindow.axaml.cs:1264-1285`).
- **Open PRs (not claimed):** `#6094` (hide from Alt+Tab), `#6178` (mirror browser keys), `#6204` (browser audio sink), `#6309` (strict lockdown keys).

### 4. `win-emi-desk` (L249)
- **Recommended status:** `stub`
- **Stale gaps:** Earlier Part B lists `pixel small/flat faces` and `chain body moves` as missing (`EmiDeskWindow.axaml.cs:793 (small/flat), :942 (moves)`), and sentence 64 still says `alive gaze` missing (already superseded by sentence 65).
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Small/flat faces: `CCP.Avalonia/Views/Windows/EmiDesk/EmiFace.cs:42-43` and `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs:818-832`.
  - Chain body moves (`bounce`, `thud`, `nod`, `droop`, `shiver`): `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Move.cs:15-30` wired at `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs:976`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Services/EmiDesk/EmiFace.cs:304,316`; `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.xaml.cs:1097,1112`.
- **Remaining real gaps:** Prop plate stubs (`EmiDeskWindow.axaml.cs:2755,2758`), Alive approach/linger/fidgets/stretch (`EmiDeskWindow.Alive.cs`), bubble voice, live Arcademy Locker push (no registered Arcademy host), backSoon/weekend/bedtimeBroken/dismissed beats and nudge machine.
- **Open PRs (not claimed):** `#5168` (bubble voice), `#5280`/`#5946` (prop plate), `#6016` (Alive approach/linger), `#6202` (exit/app moments), `#6255` (Arcademy farewell), `#6316` (mute prompt topmost).

### 5. `win-feature-intro` (L253)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `WPF release notes provider ... still missing` / `Part B: supply WPF release content`
  - `Part B: enqueue What's New and invoke cancellation on panic (MainShellWindow.UpgradeIntro.cs:37); the self-polling path remains`
  - `Missing: possession rules card/bark`
  - `Missing: immediate premium-rise card/fanfare`
  - `Missing: remote-media empty-assets offer/callers` and `Still missing: the wallpaper ... callers ... neither surface is on this head`
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Release notes provider: `CCP.Core/ReleaseNotes.cs:4` wired at `CCP.Avalonia/App.axaml.cs:912` (`CoreReleaseContent.PatchNotesProvider = () => ReleaseNotes.Current`).
  - What's New modal enqueue and panic cancellation (no self-polling): `CCP.Avalonia/Views/Windows/MainShellWindow.UpgradeIntro.cs:60,104`.
  - Possession rules card and bark: `CCP.Avalonia/Views/Windows/MainShellWindow.Possession.cs:619-643`.
  - Immediate premium-rise celebration card and profile bubble burst/glow fanfare: `CCP.Avalonia/Views/Windows/MainShellWindow.Patreon.cs:298-345`.
  - Remote-media Assets consent intro caller and Linux Wallpaper empty-pool offer: `CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs:210`; `CCP.Core/Services/Video/WallpaperHost.cs:51` and `CCP.Avalonia/Platform/DesktopWallpaper.cs:114`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Update/UpdateService.cs:29`
  - `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:345`
  - `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs:1104`
  - `ConditioningControlPanel/MainWindow/MainWindow.Patreon.cs:1247,1273,1349-1356`
  - `ConditioningControlPanel/MainWindow/MainWindow.Assets.cs:2473`
  - `ConditioningControlPanel/Services/Video/WallpaperService.cs:203`
- **Remaining real gaps:** Armed `descent-vat` intro trigger in `CCP.Avalonia/Views/Windows/MainShellWindow.ProfileVat.cs`; first-run assets prompt caller.
- **Open PRs (not claimed):** `#5973` (panic closes intro cards), `#6124` (bullet typography), `#6134` (one-account CTA).

### 6. `win-launcher` (L264)
- **Recommended status:** `stub`
- **Stale gaps:** Historical and mid-note `Still missing` blocks list `embers layer`, `perimeter comets`, `odometer/bar tweens`, `gear/media dialog`, `shortcuts`, and `wordmark sheen` as missing (wordmark sheen is noted at the end, but embers, comets, odometer tweens, shortcuts, and media dialog are already ported without superseding those missing lists).
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Embers layer: `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs:195` (`AmbientFxLayers.Embers`).
  - Perimeter comets: `CCP.Avalonia/Views/Windows/LauncherWindow.Comets.cs` hooked at `LauncherWindow.Fx.cs:124,164,217,232,372-373,456`.
  - Odometer/XP tweens: `CCP.Avalonia/Views/Windows/LauncherWindow.Stats.cs:9-34`.
  - Shortcuts and media dialog: `CCP.Avalonia/Views/Windows/LauncherWindow.Links.cs:76,117`.
  - Wordmark sheen: `CCP.Avalonia/Views/Windows/LauncherWindow.Depth.cs:43-122` and `LauncherWindow.axaml:240-254`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Fx.cs:41-43,230,264`; `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Choreo.cs:46,402,637`.
- **Remaining real gaps:** Cursor sparkle trail (`LauncherWindow.Fx.cs`), Back Room / Arcademy / Goon destinations (`GameWindow.cs:79-81` unregistered), Goon open-table badge/join, edge resize chrome (`#5954`), hover underline, update press, mod menu cue, wallet gem, mystery card, GrantsChanged redraw.
- **Open PRs (not claimed):** `#5252`, `#5367`, `#5954`, `#6020`, `#6022`, `#6150`, `#6201`, `#6339`.

### 7. `win-mod-creator` (L313)
- **Recommended status:** `stub`
- **Stale gap:** Sentence 83 (`Art Framing` note) still lists `Barks base pickers and audio` as missing, contradicting sentences 64-70 and the live code on `be9ccf902a` (also `ModCreatorWindow.axaml.cs:71` doc comment still calls Art Framing editor deferred even though `ModCreatorWindow.ArtFramingEditor.cs` is ported and noted in L313).
- **Verified Avalonia/Core (`be9ccf902a`):** `CCP.Avalonia/Views/Windows/ModCreatorWindow.Barks.cs:63-394` (base pickers, override restore, mp3 attach, preview, export copy); `CCP.Avalonia/Views/Windows/ModCreatorWindow.ArtFramingEditor.cs:75-308`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Windows/ModCreatorWindow.Barks.cs:52-83,433`.
- **Remaining real gaps:** Portraits import validation and simple author UI (`ModCreatorWindow.Portraits.cs:1-65` is round-trip preservation only; open PR `#5962`), original-text browser (`#5776`), draft store/save gate (`#6232`), single-window reuse (`#6222`), framing readout (`#5882`), modding guide link (`#6153`).

### 8. `win-tutorial-overlay` (L330)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `Part B: monitor-wide owner-relative satellite, host exclusion, mixed-scale geometry, focus, click absorption, lifecycle coverage ... remain missing`
  - `EMI tour narration blocked: ... desk moment bus is missing, speech is unported, and the book offer service and opener are unwired. Part B: connect start, step pool and fallback, finish and skip, and delayed book offer`
  - `Still stub ... sidebar door expansion ... WPF 300/200 ms fade timing`
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Monitor-wide owner-relative Windows/X11 dim satellite, host exclusion, and mixed-scale geometry: `CCP.Avalonia/Views/Windows/TutorialOverlay.Monitor.cs:21-55` hooked from `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs:31,65,103,250,268`.
  - EMI tour narration and delayed book offer: `CCP.Avalonia/Tours/EmiTourPresence.cs:11-34` and `CCP.Avalonia/Tours/TutorialHead.cs:116`.
  - Sidebar door expansion: `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs:356,492-507` and `CCP.Avalonia/Tours/TutorialService.cs:262,543-548`.
  - 300/200 ms fade timing: `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs:47-48,208`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Windows/TutorialOverlay.xaml.cs:52,108,370,698,1324`
  - `ConditioningControlPanel/Services/EmiDesk/EmiTourNarrator.cs:61,101,148,195`
- **Remaining real gaps:** Floating the tutorial card on the monitor outside the host window (open PR `#6014`), `?` panel StartGuide rows, Mod Creator section navigation, keyword demo, waiting-for-window card presentation, native Windows/X11 desktop check.

### 9. `views-settings-emidesk` (L349)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `Explicitly missing: avatarSpeaking and awarenessReaction hold/release wiring and their 20 s tails; intakeRunning hold/release wiring; ... lockdownCountdown producers/releases`
  - Final sentence (`Coderain part A`) still lists `spiral ... painters, and spiral ... and rain tap effects remain missing` (contradicting the preceding `Restack r2-b023` Spiral glass entry and `EmiOffers` rain entry).
- **Verified Avalonia/Core (`be9ccf902a`):**
  - `avatarSpeaking` and `awarenessReaction` holds: `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:102,107`.
  - `intakeRunning` hold/release: `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:37,40`, `CCP.Avalonia/Views/Tabs/GradedIntakeTabView.axaml.cs:235`, `CCP.Avalonia/Views/Windows/IntakeHostWindow.cs:31`.
  - `lockdownCountdown` moment/release in Core bridge: `CCP.Core/Services/EmiDesk/EmiBarkBridge.cs:112,114`.
  - Spiral channel and tap + rain offer: `CCP.Avalonia/Views/Windows/EmiDesk/EmiChannels.Spiral.cs:11`, `EmiDeskWindow.Glass.cs:25,58,74,259`, `EmiOffers.cs:8`, `EmiGifRain.cs:13`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:132,143`
  - `ConditioningControlPanel/Services/Quiz/IntakeHostService.cs:125,1401`
  - `ConditioningControlPanel/Services/EmiDesk/EmiChannels.cs:34,136`
  - `ConditioningControlPanel/Services/EmiDesk/EmiOffers.cs:34,300,416,507`
- **Remaining real gaps:** Video and burst glass channels and offers (open PRs `#5978`, `#5979`, `#5895`, `#6196`), shrink/packs/assets/tours offers, `attentionCheckShown` and `emergencyExitOpened` hold wiring.

### 10. `views-settings-performance` (L352)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `ChkAutoPerformance (AutoPerformanceMode), ChkUnifiedOverlay (UnifiedOverlayHost) and ChkVideoHwDecode (VideoForceHardwareDecoding) only save a value, because nothing on this head reads them`
  - `the lockdown pulse is not stopped on motion Off because nothing on this head starts it yet`
  - `chrome FX is not re-read on a motion change ... MainShellWindow.ChromeFx.cs has no refresh entry point yet`
- **Verified Avalonia/Core (`be9ccf902a`):**
  - `AutoPerformanceMode` reader: `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1420-1421` (`PerformanceTierRule.Resolve`).
  - `VideoForceHardwareDecoding` readers: `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:396,484`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:163,194`, `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:234`.
  - `UnifiedOverlayHost` readers across all 5 overlays: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:429,851`, `PinkFilterOverlay.cs:143`, `BubbleOverlay.cs:304`, `SubliminalOverlay.cs:68,172`, `SpiralOverlay.cs:310` (with `CCP.Core/Services/Compositor/CompositorLayers.cs`).
  - `LockdownPulse` start/stop and motion gating: `CCP.Avalonia/Views/Windows/MainShellWindow.Animations.cs:44-109`, `MainShellWindow.AmbientFx.cs:88`, `CCP.Core/Services/UI/LockdownPulse.cs:6`.
  - `ChromeFx` motion-gate subscription: `CCP.Avalonia/Views/Windows/MainShellWindow.ChromeFx.cs:56-57,66` (`Env.MotionGateChanged += ApplyChromeFxLoops`).
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/PerformanceProfile.cs:13,47`
  - `ConditioningControlPanel/Services/Video/VideoService.cs:3161,3667`
  - `ConditioningControlPanel/Views/Controls/AppSettings/PerformanceSettingsSection.xaml.cs:107-109`
  - `ConditioningControlPanel/MainWindow/MainWindow.Animations.cs:83,121`
  - `ConditioningControlPanel/MainWindow/MainWindow.UiUpdates.cs:2596`
- **Remaining real gaps:** `PnlGentlePending` stays hidden (`PerformanceSettingsSection.axaml:146`; open PR `#5161` reveals it), Wayland foreground DND detection, full WPF `CompositorEngine` parity beyond `SharedOverlayHost`, Auto Performance live ambient loop refresh (`#5871`).

### 11. `views-companion-awareness-privacy` (L356, L362, L369)
- **Recommended status:** `stub` (update all 3 duplicate rows without deleting rows)
- **Stale gaps:**
  - L356 and L362 claim `v2 observer/ledger/projection (AwarenessObserver, AwarenessLive, ActivityLedger, AwarenessProjection)` are missing, `so no live wire line or JSON, no known-apps row/forget, retention does not prune (no ledger)`, and `seen apps lack the keyword-trigger ring and ledger transitions`.
  - L369 claims `v2 observer/arbiter/platform capture`, `X11 foreground and Linux input probes, app-state probe and observer composition`, and `actual live frames/JSON` remain missing.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Core v2 `AwarenessObserver`, `ActivityLedger`, `AwarenessProjection`, `AwarenessLive`, `ReactionArbiter`, and Linux/Win32 probes installed at startup: `CCP.Core/Services/Awareness/AwarenessObserver.cs:766`, `CCP.Avalonia/App.axaml.cs:124-175,1123-1129` (`CreateAwarenessObserver`, `InstallPrivacyLedger`, `X11ForegroundProbe`, `X11AwarenessInputProbe`, `AwarenessMicrophoneProbe`, `Win32Awareness*`, `AwarenessAppStateProbe`).
  - Live wire line, live JSON, `KnownApps` + `Forget`, retention pruning, wipe, and seen-app ledger transitions: `CCP.Avalonia/Views/Controls/Companion/AwarenessPrivacyViewModel.cs:198-200,238-239,286-316,350-357,432-433,497`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/App.xaml.cs:2463,2519`
  - `ConditioningControlPanel/Views/Controls/Companion/Runtime/AwarenessPrivacyRuntimeVm.cs:266,442,717,790`
- **Remaining real gaps:** V2 observer speaker and line-source wiring plus `AwarenessRouting.Attach` (`App.axaml.cs:126-140` passes `null` speaker/line-source so arbiter stays silent); older-pipeline band hiding/review button (`IsLegacyPipeline`, open PR `#6007`; open PR `#5715` on `port/7.2`).

### 12. `views-deeper-editor-window` (L399)
- **Recommended status:** `stub`
- **Stale gaps:** Earlier sentences claim `waveform peaks (AudioWaveformCache)` missing (sentence 1), `editor Preview still only heals IDs and logs` (sentence 29), and `hover time` missing (sentence 50); embedded enhancement extraction on media relink is also ported.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Waveform peaks: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:1116` (`AudioWaveformCache.LoadAsync`).
  - Live Preview: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.RuleEditor.cs:1585` (`BtnPreview_Click`).
  - Hover time tip: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:392,1504,1738-1749` (`UpdateHoverTimeTip`).
  - Embedded enhancement extraction on relink: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:3096-3105`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Views/Deeper/DeeperEditorWindow.xaml.cs:1216,1570,1812,4182,4892`.
- **Remaining real gaps:** Preview fullscreen stubs (`DeeperEditorWindow.axaml.cs:3516-3539`), item context menu, duplicate, library media matching dialog, save feedback toast/measured duration, active pet-name tooltip (`DeeperEditorWindow.axaml:1268` still literal `'good girl'`, open PR `#5892`), preview accelerators, interactive tutorial Part 2 / coachmarks.
- **Open PRs (not claimed):** `#5892`, `#6144`, `#6147`, `#6148`, `#6152`, `#6166`, `#6167`, `#6319`.

### 13. `views-deeper-enhancement-player` (L400)
- **Recommended status:** `stub`
- **Stale gap:** Final sentence claims `Host binding and non-speech effects remain missing (WPF :1186)`.
- **Verified Avalonia/Core (`be9ccf902a`):** `CCP.Avalonia/Views/Deeper/EnhancementPlayerWindow.Speak.cs:18-51` instantiates and starts `EnhancementEngine` with `PlayerTimeSource`, `EnhancementHostService.WebcamProvider`, `RecordingActionDispatcher`, `SpeakActionDispatcher`, and `BrowserEnhancementDispatcher` (`CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs:15-65`: audio, flashes, subliminals, playback actions). Only `Overlay` and `Haptic` actions are filtered out at `EnhancementPlayerWindow.Speak.cs:32,38`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Services/Deeper/EnhancementHostService.cs:190`; `ConditioningControlPanel/Services/Deeper/IActionDispatcher.cs:185` (`RealActionDispatcher`); `ConditioningControlPanel/Views/Deeper/EnhancementPlayerWindow.xaml.cs:30,81,183`.
- **Remaining real gaps:** `Overlay` and `Haptic` actions excluded (`EnhancementPlayerWindow.Speak.cs:32,38`), player gaze video rectangle, completion achievements (`#6228`), failed video navigation status (`#5953`), local overlay bands (`#5951`, `#6065`), paused-session Escape, dual-monitor hosting.

### 14. `views-tab-assets` (L406)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `BLOCKED remainder: clip playback ... this head never sets RemoteFlashSource.ClipConsumer ... Chaos flash wash ... picks local files only ... Chaos gif cascade ... picks local files only`
  - `Part B remains: ... spent notice (WPF MainWindow/MainWindow.OnlineMeter.cs:497; Avalonia Views/Windows/MainShellWindow.OnlineMeter.cs:91)`
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Remote flash clip consumer: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:816` (`RemoteFlashSource.ClipConsumer = true`).
  - Chaos flash wash remote stills + Scrolller credit: `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:260,301`.
  - Chaos gif cascade remote stills + Scrolller credit: `CCP.Avalonia/Views/Chaos/ChaosGifCascadeOverlay.cs:343,432`.
  - Online meter spent hover card and OnlineLicence card: `CCP.Avalonia/Views/Windows/MainShellWindow.OnlineMeter.cs:25,56,78-179`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:4520`
  - `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:265`
  - `ConditioningControlPanel/Chaos/ChaosGifCascadeOverlay.cs:354,431`
  - `ConditioningControlPanel/MainWindow/MainWindow.OnlineMeter.cs:215,464`
- **Remaining real gaps:** Dormant content packs strip handlers/preview/download (open PRs `#6143`, `#6157`, `#6257`), remote video credit outro end card (`MandatoryVideoOverlay.cs`).

### 15. `views-tab-available-subjects` (L407, L425)
- **Recommended status:** `stub` (update both duplicate rows)
- **Stale gaps:**
  - L407 (sentences 8, 11, 32, 36) and L425 claim `Remote claim/join`, browser launch, and refresh remain missing/disabled.
  - L425 additionally claims `Service-backed subject discovery and request actions are not wired` and omits card hover lift (already ported in L407).
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Remote row claim, browser launch, refresh, `DoorAvailable` for `LobbyGame.Remote`, and Become a Subject: `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml.cs:227-259,304`.
  - Card hover lift and sheen: `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.Fx.cs:30-50`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Lobby.cs:228-268`
  - `ConditioningControlPanel/MainWindow/MainWindow.RemoteControl.cs:499`
  - `ConditioningControlPanel/Views/Tabs/AvailableSubjectsTabView.xaml.cs:60`
- **Remaining real gaps:** Goon host/join doors disabled until Goon host registers (`GameWindow.cs:79`; open PRs `#6020`, `#6022`), shared page/rail/launcher Lobby badge lease (`#5122`, `#5395`).

### 16. `views-tab-chaster` (L415, L429)
- **Recommended status:** `stub` (update both duplicate rows)
- **Stale gaps:**
  - L415 (sentence 371) still claims `receipt tug` remains missing.
  - Duplicate row L429 still claims `ground (spiral/glow/ambient), hero art, paper tag, tonight's calendar tag, ... the row trailer ... calendar draw-in` are missing.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Receipt paper tag tug (`FxTagTug`): `CCP.Avalonia/Views/Tabs/ChasterTabView.TagFx.cs:95-106`, `ChasterTabView.Numbers.cs:23`, `ChasterTabView.Tag.cs:15`.
  - Ground/spiral/hero drift, paper tag, tonight calendar tag/draw-in, trailer: `CCP.Avalonia/Views/Tabs/ChasterTabView.Ground.cs:23`, `ChasterTabView.Tag.cs:15`, `ChasterTabView.TagFx.cs:16`, `ChasterTabView.CalendarFx.cs`, `ChasterTabView.Trailer.cs`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Views/Tabs/ChasterTabView.Fx.cs:32,670,790,810`
  - `ConditioningControlPanel/Views/Tabs/ChasterTabView.xaml.cs:203,264`
- **Remaining real gaps:** Switch/consent/preset/key/menu-row/booking bursts, arrival card rise, button press feedback (open PRs `#5894`, `#6081`, `#6089`, `#6098`, `#6109`, `#6132`), Natasha trigger weight slider, hero clock glow and count-up, cap bloom.

### 17. `views-tab-exclusives` (L420)
- **Recommended status:** `stub`
- **Stale gaps:**
  - `Untiered accent rim and teaser rim still literal (needs ShiftHue in Core)`
  - `Missing: I just subscribed and live tier activation; Account and Plans inline PlansMode, scroll handoff and See Premium; ... breakout, ... dtrh`
  - `Sign sheen, entrance and click burst/press stay Part B`
- **Verified Avalonia/Core (`be9ccf902a`):**
  - `ShiftHue` rim coloring: `CCP.Avalonia/Views/Tabs/ExclusivesTabView.axaml.cs:417`.
  - `JustSubscribed_Click` + live `EntitlementRefresh.CheckAsync()`: `CCP.Avalonia/Views/Tabs/ExclusivesTabView.axaml.cs:177-193,307,332`.
  - `PlansMode`, `PlansActive`, `BtnSeePremium`, `SeePremium_Click`: `CCP.Avalonia/Views/Tabs/ExclusivesTabView.axaml.cs:136,144,164,618`.
  - Sign sheen, vault entrance stagger, and click particle burst: `CCP.Avalonia/Views/Tabs/ExclusivesTabView.SignSheen.cs:37`; `ExclusivesTabView.Entrance.cs:20`; `ExclusivesTabView.Flair.cs:36`.
  - `breakout` and `dtrh` doors are active; only `backroom`, `goon`, `arcademy` remain gated on `GameWindow.Games.ContainsKey(key)` (`ExclusivesTabView.axaml.cs:613`).
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.Exclusives.cs:134,236-241`
  - `ConditioningControlPanel/Views/Tabs/ExclusivesTabView.xaml.cs:55-69,133,143,175`
  - `ConditioningControlPanel/MainWindow/MainWindow.Exclusives.Flair.cs:96,128,198,252`
- **Remaining real gaps:** Locked invite rewards still dim only (`CCP.Avalonia/Views/Controls/Invites/InvitePanel.cs:186`, no greyscale); `backroom`, `goon`, `arcademy` hosts unregistered.

### 18. `views-tab-friends` (L431)
- **Recommended status:** `stub`
- **Stale gaps:** Sentence 5 (`Missing part B`) still lists `animated sheen`, `picker/copy bursts and Add/Accept shockwaves`, `cached avatar photos`, `tier plates`, `lock-day chip`, and `drawer sound cues` as missing.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Cached avatar photos, tier plates, and lock-day chip: `CCP.Avalonia/Views/Controls/FriendsDrawer.Parity.cs:24,35,69-82`; `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:254,397,1035`.
  - Drawer sound cues: `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:486-799`; `FriendsDrawer.Feed.cs:142,235`; `FriendsDrawer.Link.cs:157-159`.
  - Hover sheen sweep and pop/shockwave effects: `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:680,699`; `FriendsDrawer.Link.cs:176`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Controls/Friends/FriendsLook.cs:175,244`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs:311,559,724-980`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Juice.cs:93,104,156,209`
- **Remaining real gaps:** Goon invite / open-table Join (no registered Goon host), Lobby badge lease (`#5122`), drawer shadow/header gradient/pill hover (`#5988`), foldable feed/leash (`#6075`, `#6115`, `#6149`).

### 19. `views-tab-leash` (L432, L442)
- **Recommended status:** `stub` (update both duplicate rows)
- **Stale gaps:**
  - L432 (sentence 1) claims `sheet persistence across hide and rebind` is missing.
  - Duplicate row L442 still claims `Missing (feat-leash): LeashDrawerSection (offers, own card with the cut, held cards), the "?" explainer (2855cbc01), OnShown repaint`.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Held-card sheet persistence across polls, offers, own card, held cards, bind/detach lifecycle, and explainers: `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs:26,42-126` (`_holders` dictionary at `:26,103-107`); `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs:76,281`; `LeashSelfCard.cs:59`; `LeashExplainWindow.cs`; `LeashHolderIntro.cs`.
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Controls/Leash/LeashDrawerSection.cs:26,144,260`.
- **Remaining real gaps:** Offer row sender look omitted (`LeashTabView.axaml.cs:126`), ask/snap sender avatar photos (`LeashAskCard.cs:62`, open PR `#6010`), drawn explainer art (`#6012`), level chip pop (`#6013`), holder card swing/stagger/tug (`#5975`), gate card FX (`#6112`), self card details (`#6113`).

### 20. `views-tab-lockdown` (L433, L443)
- **Recommended status:** `stub` (update both duplicate rows)
- **Stale gaps:**
  - Both L433 and L443 claim `LockdownImageGlow/ImgLockdownFeature art` is missing.
  - Duplicate row L443 additionally still claims `Possession haunt/readout/rules-first-time ... blocked on shell-possession: no PossessionDirector/RungChanged on this head` and `Dose keeper (LockdownDoseKeeper: starts the engine and switches wall features on; not started)`.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - `LockdownImageGlow` and `ImgLockdownFeature` art: `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:602-607` and `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml.cs:108`.
  - Possession rung readout and first-run rules: `CCP.Avalonia/Views/Windows/MainShellWindow.Possession.cs:562-645`.
  - Dose keeper engine half: `CCP.Avalonia/Views/Windows/MainShellWindow.LockdownDose.cs:18-89`.
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:575-590`
  - `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs:688,884,1104`
  - `ConditioningControlPanel/Services/Haptics/LockdownDoseKeeper.cs:142,328,397`
- **Remaining real gaps:** Dose keeper feature conscription (`LockdownDoseRules.PickConscripts` unused in `MainShellWindow.LockdownDose.cs:1-89`), recovery journal write, conscription bark, Windows system-key hook, Emergency Exit press animation style.
- **Open PRs (not claimed):** `#6133`, `#6299`, `#6324`, `#6329`.

### 21. `views-tab-play` (L434, L444)
- **Recommended status:** `stub` (update both duplicate rows)
- **Stale gaps:**
  - L434 (sentences 17, 23) still lists `full Breakout` among disabled/unavailable game buttons.
  - Duplicate row L444 still claims `full Breakout` is disabled with `exclusives_not_on_this_build`, `Focus Gaze toggle inert (GazeFocusService)`, and `webcam chip/needs-tracker/card dimming not painted (no WebcamTrackingService)`.
- **Verified Avalonia/Core (`be9ccf902a`):**
  - Full Breakout button enabled and wired: `CCP.Avalonia/Views/Tabs/PlayTabView.axaml.cs:313` (`BtnPlayBreakout_Click` -> `Owner?.LaunchPlayBreakout()`; only `goon`, `backroom`, `arcademy` disabled at `:288-290`).
  - Focus Gaze toggle wired: `CCP.Avalonia/Views/Tabs/PlayTabView.axaml:640-642`; `CCP.Avalonia/Views/Tabs/PlayTabView.axaml.cs:62,240`.
  - Webcam status chip and card dimming wired: `CCP.Avalonia/Views/Tabs/PlayTabView.axaml.cs:51,59-60,91-95` (`Platform.WebcamTracker.Instance`, `WebcamStatusPresentation.Paint`).
- **Verified WPF (`19cf63a29d`):**
  - `ConditioningControlPanel/Views/Tabs/PlayTabView.Cards.cs:45-48,90-91`
  - `ConditioningControlPanel/MainWindow/MainWindow.PlayTab.cs:60-61,139`
  - `ConditioningControlPanel/MainWindow/MainWindow.LabTab.cs:375,936`
- **Remaining real gaps:** `goon`, `backroom`, and `arcademy` hosts unregistered and buttons disabled (`PlayTabView.axaml.cs:288-290`), hover lift/ChromeFx entrance stagger.
- **Open PRs (not claimed):** `#5489`, `#5743`, `#5770`-`#5773`, `#5947`.

### 22. `views-tab-she-listening` (L445)
- **Recommended status:** `stub`
- **Stale gap:** `Still stub, follow-up wire-views-tab-she-listening-b: shell voice action/grammar seams (video pause/resume, spiral, pink, wipe, quiz, keywords, count, shake, deeper, session pause/resume, volume/mute)`
- **Verified Avalonia/Core (`be9ccf902a`):** All 11 listed shell voice action seams are wired in `CCP.Avalonia/Views/Windows/MainShellWindow.VoiceCommands.cs:124-170`:
  - `video_pause` / `video_resume` (`:130-131`), `deeper` (`:132`), `shake_once` (`:133`), `pause` / `resume` (`:134-135`), `spiral_on` / `spiral_off` (`:142-143`), `pink_on` / `pink_off` (`:144-145`), `wipe_once` (`:146`), `quiz_once` (`:147`), `count_once` (`:148`), `keyword_off` / `keyword_on` (`:151,154-158`), `mute` / `unmute` / `louder` / `quieter` (`:164-167`).
- **Verified WPF (`19cf63a29d`):** `ConditioningControlPanel/Services/AutonomyService.VoiceCommands.cs:248-272,368-414,441-567,620-710`.
- **Remaining real gaps:** Sherpa KWS capture, native runtime, `TxtSL_WakeEngineStatus` Active state, and five-utterance calibration UI (`CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:313-315`; open PRs `#5181`, `#5221`).
- **Open PRs (not claimed):** `#5181`, `#5221`, `#6119`, `#6125`, `#6332`.

---

## Section 3: Confirmed Still Accurate / Not Stale (Leave Untouched)

### 23. `views-tab-graded-intake` (L422)
- **Status:** `stub` (accurate)
- **Why not stale:** All closed gaps (EMI Desk `intakeRunning` Fire/ReleaseHold, native `BrowserProcessFailed` recovery, Lockdown `OpenPricedCard` guard, root-relative `AssetsBase`, tab-visit weekly-pass refresh, loopback `audioSrc.js`) are already documented in L422. Native pre-hide veto remains absent in `CCP.Avalonia/Views/Controls/WebHost.axaml.cs`.
- **Open PRs (not claimed):** `#6068` (grace close refresh), `#6158` (85% default frame).

### 24. `host-wallpaper-service` (L427)
- **Status:** `stub` (accurate)
- **Why not stale:** Remote trigger/stop and empty-pool remote offer are already documented in L427. On `be9ccf902a`, `CCP.Core/Services/Video/WallpaperHost.cs:43-51` still reads only the local folder (no remote media pool, no neutral cover), and `CCP.Avalonia/Platform/DesktopWallpaper.cs:114` still omits EMI Desk `noMediaYet`.
- **Open PRs (not claimed):** `#5276` (EMI Desk `AnnounceEmptyLibrary`), `#5478` (remote media pool).
