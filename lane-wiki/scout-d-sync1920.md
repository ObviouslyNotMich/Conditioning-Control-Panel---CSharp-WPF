# Scout D Report: Bucket D_main_sync_19_20 (`s19-*` and `s20-*`, 66 unique stub IDs)

- Audited date: 2026-12-05
- Base audited: `sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`)
- WPF reference: `origin/main` (`19cf63a29d66d4f54285c4a4170502e4cf887481`)
- Open PRs cross-checked: `/tmp/open_prs.json` (no unmerged PR is claimed; note open PR #6340 `avalonia-port/agy-sync-ledger-totals` edits `docs/avalonia-main-sync-20261124.html` and `docs/avalonia-main-sync-20261125.html`, so our edits stay strictly in `docs/avalonia-parity.html`).
- Repo untouched (read-only scout).

## Summary Counts (66 unique IDs)

- **18 confirmed stale rows ready to promote `stub` -> `wired`** (8 in `s19-*`, 10 in `s20-*`; includes `s20-invite-dates` which was verified NOT to be CB's #5608 invite-copy lane, flagged below so coordinator can include or skip it).
- **5 confirmed stale notes (partially ported; update note, keep status `stub`)** (3 in `s19-*`, 2 in `s20-*`).
- **5 skipped CB-owned 7.4 lanes** per `setup-and-rules.md:25` and `docs/avalonia-main-sync-20261124.html:62` (one of which, `s20-quest-video-copy`, was already merged via PR #5802; still skipped per exclusion rule and noted below).
- **38 confirmed still accurate / not stale (keep `stub`)** (1 already updated by PR #5677: `s19-dares-core-wire`; 37 genuinely unported or only in open unmerged PRs).
- Total: 18 + 5 + 5 + 38 = **66**.

---

## 1. Confirmed Stale -> Promote `stub` to `wired` (18 rows)

All listed commits for each lane are merged on `sync/73-linux` (`be9ccf902a`), verified in `CCP.Avalonia/` or `CCP.Core/`, and backed by tests. Never set to `verified`.

### Sync #19 (`s19-*`, 8 rows)

1. **`s19-deeper-heatmap`** (`docs/avalonia-parity.html:825`, ledger `6ba25c71bc`, merged via PR #5644 `9fb4db5d9`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Deeper/EffectHeatMap.cs:16-46` (`EffectHeatMap.ResolveDuration`, `Compute`), `CCP.Avalonia/Views/Controls/DeeperHeatStrip.cs:9-42` (`DeeperHeatStrip.Render`); tests `Tests/CCP.Core.Tests/EffectHeatMapTests.cs`, `Tests/CCP.Avalonia.Tests/DeeperHeatStripTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Deeper/EffectHeatMap.cs:16-46`, `ConditioningControlPanel/Controls/DeeperHeatStrip.cs:13-42`.
   - **Notes**: Shared heat map calculation and read-only strip control are ported; Play view hosting belongs to the separate `s19-deeper-play-view` lane.

2. **`s19-wallet-sent-sp`** (`docs/avalonia-parity.html:831`, ledger `bb8ced0f27`, merged via PR #5647 `f5b4ca3bb`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Account/SyncPush.cs:394,489,646-673` (passes `sentSp` when level and bubble stats are sent; reset replies remain raise-only via `V2WalletNet.Decide`); test `Tests/CCP.Core.Tests/SyncWalletSentTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:1891,2050-2058,4009-4014`.

3. **`s19-toast-stagger`** (`docs/avalonia-parity.html:832`, ledger `32a30d30d1`, merged via PR #5648 `2ab39b509`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Helpers/NotificationService.cs:40-75,98-120` (`ReplayGap` 900 ms queue timer and sticky key deduplication); test `Tests/CCP.Avalonia.Tests/NotificationServiceTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Notifications/NotificationService.cs:36-70,89-141`.
   - **Notes**: Other halves of `32a30d30d1` are Core `AfterglowLineDraw` (CB-owned host) and Dares settle help (ported in `s19-dares-rules`).

4. **`s19-lockdown-lengths`** (`docs/avalonia-parity.html:834`, ledger `ed0bc67396` `954611501e`, merged via PR #5651 `a8b7f116d`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:239-240` (40 and 50 minute `ComboBoxItem` options); test `Tests/CCP.Avalonia.Tests/LockdownTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:193-194`.

5. **`s19-vlc-volume`** (`docs/avalonia-parity.html:836`, ledger `97252027e1`, merged via PR #5652 `01fbece76`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Overlays/VlcVolumePump.cs:10-165` (off-UI-thread ordered volume/mute worker and stop/disposal handoff), `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Controls.cs:58-59`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:33`; test `Tests/CCP.Avalonia.Tests/VlcVolumePumpTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Video/VideoService.cs:1741-1796`.
   - **Notes**: Native playback desktop check remains for `verified`.

6. **`s19-lockcard-foreground`** (`docs/avalonia-parity.html:837`, ledger `0819a0c043`, merged via PR #5697 `6bfba133c`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Platform/ForegroundGrab.cs:11-90` (`Take`, `RecheckSoon`, `CancelPending`), `CCP.Avalonia/Views/Windows/LockCardWindow.axaml.cs:148,320,1164-1167`, `CCP.Avalonia/Views/Windows/BubbleCountResultWindow.axaml.cs:215-218`, panic cancellation in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`; test `Tests/CCP.Avalonia.Tests/ForegroundGrabTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/UI/ForegroundGrab.cs:20-115`, `ConditioningControlPanel/Windows/LockCardWindow.xaml.cs:474,633,1794-1797`, `ConditioningControlPanel/Windows/BubbleCountResultWindow.xaml.cs:157-159`.
   - **Notes**: Live X11/Wayland focus verification remains for `verified`.

7. **`s19-justdrop-host-a`** (`docs/avalonia-parity.html:842`, ledger `58c5f96b0b` `580f972720` `4c84e8e3c4`, merged via PR #5676 `dde6aa690`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/JustDrop/JustDropBridge.cs:11-95`, `CCP.Core/Services/Haptics/JustDropHapticDirector.cs:22-85` (`Ready` checks master haptics switch), `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:137-161,302-386` (caps-request, haptic envelope, `haptics-changed`, safety stops on session-exit/complete/disconnect/close/panic); tests `Tests/CCP.Core.Tests/JustDropBridgePortTests.cs`, `Tests/CCP.Avalonia.Tests/JustDropHostBridgeTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:47,271-355`, `ConditioningControlPanel/Services/Haptics/JustDropHapticDirector.cs:21-50`.
   - **Notes**: Host-A scope is complete (checks current document URL rather than per-frame source); asset counts and serving belong to `s19-justdrop-host-b` (open PR #5736).

8. **`s19-dares-rules`** (`docs/avalonia-parity.html:848`, ledger `4b8024f486` `6ad60d5f67` `723303870b` `9cfd141b48` `32a30d30d1`, merged via PR #5734 `b4bf46f1f`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Dares/DareSlipRules.cs:68-495` (composer order, sentence assembly, camera chip, settle help), `CCP.Core/Services/Dares/DareCardRules.cs:16-249` (debt labels, consent steps, 60% camera bar `CameraRunning`/`CameraSettled`), `CCP.Core/Services/Dares/DareGrammar.cs:26`; tests `Tests/CCP.Core.Tests/DareCameraRulesCoreTests.cs` plus migrated UI rules tests in `Tests/CCP.Core.Tests/CCP.Core.Tests.csproj`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Controls/Dares/DareSlipRules.cs:68-495`, `ConditioningControlPanel/Controls/Dares/DareCardRules.cs:16-249`.
   - **Notes**: All Core rules for this lane are ported; UI consumers are tracked in `s19-dares-slip-window`, `s19-dares-cards`, and `s19-dares-drawer`.

### Sync #20 (`s20-*`, 10 rows; 9 clearly non-CB + 1 `s20-invite-dates` verified non-CB)

9. **`s20-pink-comfort`** (`docs/avalonia-parity.html:870`, ledger `91938be4d0`, merged via PR #5926 `ab1886865` commit `747c0e44a`)
   - **Recommended status**: `wired`
   - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Safety/PinkComfortLimit.cs:11-18`, `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:100-104`, `CCP.Avalonia/Views/Overlays/SteamOverlay.cs:145,232`, `CCP.Avalonia/Views/Overlays/TintOverlayWindow.cs:67`, `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml:196-217`, `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml.cs:102-105,170-196` (including live `PinkFilterOverlay.Refresh(this)`), `CCP.Avalonia/Views/Features/PinkFilterFeatureControl.axaml:86`, `CCP.Avalonia/Views/Features/PinkFilterFeatureControl.axaml.cs:94,111-126,158`; test `Tests/CCP.Avalonia.Tests/PinkComfortLimitAvaloniaTests.cs`.
   - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Safety/PinkComfortLimit.cs:11-18`, `ConditioningControlPanel/Services/Compositor/PinkTintLayer.cs:23,117,150`, `ConditioningControlPanel/Services/Compositor/SteamLayer.cs:121`, `ConditioningControlPanel/Views/Controls/AppSettings/PerformanceSettingsSection.xaml:199-216`, `ConditioningControlPanel/Features/PinkFilterFeatureControl.xaml:94`, `ConditioningControlPanel/Features/PinkFilterFeatureControl.xaml.cs:72,87-101,133`.

10. **`s20-attention-end`** (`docs/avalonia-parity.html:871`, ledger `f53d5fa0c5`, merged via PR #5790 `dfd00bee1`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Video/AttentionSchedule.cs:28-84` (`LatestSpawn`, `Plan`, `CutShort`, `Judged`, `Passed`), `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:219-224,731-732`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:1133,1143,1178,1210-1223,1522`; tests `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoGentleTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Video/AttentionSchedule.cs:16-71`, `ConditioningControlPanel/Services/Video/VideoService.cs:5786,6203-6213`.

11. **`s20-haptics-connect`** (`docs/avalonia-parity.html:872`, ledger `a3fcd59edd` `fbd1e7b37f` `7f46cb8c75`, merged via PR #5791 `feb3510e3`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Tabs/HapticsTabView.Connection.cs:74-77` (`HapticConnectFailure`, retained failure across repaints, cleared on early stop, `OnHapticLanguageChanged`), `CCP.Avalonia/Views/Tabs/HapticsTabView.axaml.cs:55,65`; test `Tests/CCP.Avalonia.Tests/HapticsHeadTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/MainWindow/MainWindow.Haptics.cs:150,296-320,728-732`.

12. **`s20-invite-dates`** (`docs/avalonia-parity.html:874`, ledger `a23042e2f9`, merged via PR #5792 `72c4b8cc8`) *[CB-ownership check noted below]*
    - **Recommended status**: `wired` (coordinator call: `setup-and-rules.md:25` says "s20-invite-dates if CB-owned", referencing `docs/avalonia-main-sync-20261124.html:62` "#5608 (invite copy)". Checked git history: #5608 / #5607 was the 16-day invite copy change `c2f204d8f8` / `0fa8bdd62`, whereas `a23042e2f9` is `fix(invites): the reset and pass dates follow the app's language, not the OS` and PR #5792 `avalonia-port/cloud-r72-s20-invite-dates` already landed on `sync/73-linux`. Safe to update unless coordinator prefers to keep it skipped conservatively.)
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Controls/Invites/InvitePanel.cs:108,365` (`Loc.Date` for reset and redeem pass dates); test `Tests/CCP.Avalonia.Tests/InvitePanelTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Controls/Invites/InvitePanel.cs:118`, `ConditioningControlPanel/Controls/Invites/InviteRedeemBox.cs:92`.

13. **`s20-keyword-ocr-sound`** (`docs/avalonia-parity.html:879`, ledger `903d01f0f6`, merged via PR #5805 `eb6ad9efd`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Platform/KeywordTriggerHead.cs:460-478` (only triggers owning new OCR highlights fire); test `Tests/CCP.Avalonia.Tests/KeywordAudioRuntimeTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/KeywordTriggerService.cs:1121,1281` (`TriggersWithNewHighlights`).

14. **`s20-race-own-media`** (`docs/avalonia-parity.html:883`, ledger `39e5d2c569`, merged via PR #5789 `dbcf49d13`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Core/Services/Glassroad/GlassroadOwnMediaRules.cs:37-86`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs:53-86` (`OnGlassroadOwnMediaList`, loopback asset URLs, `own-media` frame); tests `Tests/CCP.Core.Tests/GlassroadOwnMediaSelectionTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.Glassroad.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/Glassroad/GlassroadOwnMediaRules.cs:18-86`, `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.OwnMedia.cs:13-48`.

15. **`s20-pbp-wardrobe-back`** (`docs/avalonia-parity.html:884`, ledger `acd8ba7dc3`, merged via PR #5938 `8159f479b`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Games/GameWindow.Pbp.Wardrobe.cs:89-108` (`PullPbpStock`), `CCP.Avalonia/Views/Games/GameWindow.Pbp.cs:137,198,223-228,286` (page-ready and `OnPbpCounterClosed` hooks); test `Tests/CCP.Avalonia.Tests/GameWindowTests.PbpStock.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/PieceByPiece/PieceByPieceHostService.Wardrobe.cs:119,129-151`.

16. **`s20-exit-gifs`** (`docs/avalonia-parity.html:885`, ledger `1018d7ce4f`, merged via PR #5793 `b775b81d3`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Windows/EmergencyExitWindow.cs:124,157-173` (`ActiveGifs` filters `DisabledAssetPaths` before sampling); test `Tests/CCP.Avalonia.Tests/EmergencyExitGifTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Services/EmergencyExit/EmergencyExitHostService.cs:280,338-365`.

17. **`s20-launcher-fit`** (`docs/avalonia-parity.html:886`, ledger `a6ec29bebf` `75f458fa76`, merged via PR #5936 `9d6cd8a0b` + Core/loc merge)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Windows/LauncherWindow.Doors.cs:554-572` (Continue pill `DockPanel`, `CharacterEllipsis`, `MaxWidth = 560`; test `Tests/CCP.Avalonia.Tests/LauncherDoorsTests.cs`); `CCP.Core/Services/Launcher/LauncherGridLayout.cs:45-48,85` (`TextPadSide = 16`, `BlurbFontSize = 14`, `BlurbWidth`); `CCP.Core/Localization/Languages/en.json:8527` (`launcher_game_tc_blurb`); `CCP.Avalonia/Views/Windows/LauncherWindow.axaml.cs:860,874-876` (uses matching `16` side padding, `FontSize = 14`, wrap + `CharacterEllipsis`, `BlurbHeight`; minor non-functional note: uses literals `16`/`14` instead of constant names `TextPadSide`/`BlurbFontSize`).
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Doors.cs:315-352`, `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Tiles.cs:187-208`.

18. **`s20-presets-door`** (`docs/avalonia-parity.html:887`, ledger `43c014f363`, merged via PR #5926 `ab1886865` commit `ae01009c5`)
    - **Recommended status**: `wired`
    - **Avalonia/Core (`be9ccf902a`)**: `CCP.Avalonia/Views/Tabs/PresetsTabView.axaml:508-510,904-916,1144` (Readable Rows `SdDetailRow`/`RowLabel` detail pane, presets apart from sessions, `BtnImportPreset`), `CCP.Avalonia/Views/Tabs/PresetsTabView.axaml.cs:51,712-758` (`BtnImportPreset_Click` -> `HandlePresetDrop`); test `Tests/CCP.Avalonia.Tests/PresetsDoorLiftTests.cs`.
    - **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Views/Tabs/PresetsTabView.xaml:1147-1151,1336-1358,1394-1396`, `ConditioningControlPanel/MainWindow/MainWindow.PresetIO.cs:144-173`.
    - **Notes**: All of `43c014f363` is ported (later 7.4.2 scroll-rail fix `d0cb3d2029` is post-sync-#20).

---

## 2. Confirmed Stale Notes (Partially Ported -> Update note, keep `stub`) (5 rows)

1. **`s19-panel-quiet`** (`docs/avalonia-parity.html:828`, ledger `206eb40a0e` `3e35e32301`, partial merge PR #5671 `255e43a84`)
   - **Recommended status**: `stub`
   - **Ported (`3e35e32301`)**: Motion row moved first in Performance settings: `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml:76-82` (WPF `origin/main` `ConditioningControlPanel/Views/Controls/AppSettings/PerformanceSettingsSection.xaml:87-93`); test `Tests/CCP.Avalonia.Tests/PerformanceSettingsMotionTests.cs`.
   - **Remaining real gap (`206eb40a0e`)**: `MotionFx.PanelQuiet` / `AmbientAllowedByLevel` / `ParticlesAllowedByLevel` (WPF `origin/main` `ConditioningControlPanel/Services/MotionFx.cs:64-120`) and panel ambient chrome stand-down while the show runs remain unported.

2. **`s19-quest-hover`** (`docs/avalonia-parity.html:835`, ledger `bb4858937d`, partial merge PR #5902 `bd7ac1b1f`)
   - **Recommended status**: `stub`
   - **Ported**: Daily quest card `GoHint` hover cue in `CCP.Avalonia/Views/Controls/DailyQuestCard.axaml:77` and `CCP.Avalonia/Views/Controls/DailyQuestCard.axaml.cs:98,118-119,321-352` (WPF `origin/main` `ConditioningControlPanel/Views/Controls/DailyQuestCard.xaml:105`); test `Tests/CCP.Avalonia.Tests/DailyQuestCardMotionTests.cs`.
   - **Remaining real gap**: Weekly quest card hover cue (`WeeklyGoHint`/`WeeklyHoverRim`, WPF `origin/main` `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml:380,454`; open unmerged PR #6139) and `QuestSfx.Open` click sound (WPF `origin/main` `ConditioningControlPanel/Services/Progression/QuestSfx.cs:19-35`; open unmerged PR #6146).

3. **`s19-dares-look-a`** (`docs/avalonia-parity.html:849`, ledger `c2cf10de4d` `8d480c7d3f`, partial merge PR #5737 `0973cb4ac` + `89a6ed031`)
   - **Recommended status**: `stub`
   - **Ported**: Part A in `CCP.Avalonia/Views/Controls/Dares/DareLook.cs:14-97` (`ToneColor`, Fluent `ToneIcon`, square-cornered `Choice` button matching `8d480c7d3f`; WPF `origin/main` `ConditioningControlPanel/Controls/Dares/DareLook.cs:36`); test `Tests/CCP.Avalonia.Tests/DareLookTests.cs`.
   - **Remaining real gap**: Part B of `c2cf10de4d` (chips, tiles, `(?)` helps, stamp motion, desk shell and remaining `DareLook` helpers).

4. **`s20-promo-card-a`** (`docs/avalonia-parity.html:868`, ledger `ed06686285` `b7c2e73e5d` `475b88904e`, partial merge PR #5788 `215bfbe02`)
   - **Recommended status**: `stub`
   - **Ported**: `PromoCardRules` and `PromoCountdown` moved to Core in `CCP.Core/Services/Announcements/PromoCard.cs:43-219` (WPF `origin/main` `ConditioningControlPanel/Services/Announcements/PromoCard.cs:43-219`); test `Tests/CCP.Core.Tests/PromoCardRulesTests.cs`.
   - **Remaining real gap**: `AnnouncementDismissal.cs`, marquee announcement response parsing/routing in `CCP.Avalonia/Views/Windows/MainShellWindow.Marquee.cs`, and `475b88904e` (first Escape closes card even when a game pauses on it).

5. **`s20-rows-parts-a`** (`docs/avalonia-parity.html:888`, ledger `bb40f9edba` `26e7b33aa4` `4511e6e4c5` `3d646a89f0` `5ed0725ee6`, partial merge PR #5926 `ab1886865` commit `0e7b3dda8`)
   - **Recommended status**: `stub`
   - **Ported**: `CCP.Avalonia/Controls/Rows/RowLabel.cs:14,68,89-94` (wrapping labels `4511e6e4c5`), `RowValue.cs:16-81`, `OptionEmblem.cs:18-106` (switchable sticker edge `26e7b33aa4`), `RowHue.cs:16-108` (`Hue`, `TintSliders`, `SliderFill`, `Edge`, `RowFonts.Nunito`), bundled `Assets/fonts/nunito/Nunito-{Bold,ExtraBold}.ttf`; test `Tests/CCP.Avalonia.Tests/RowPartsTests.cs`. WPF `origin/main` `ConditioningControlPanel/Controls/Rows/{RowLabel.cs:14,59,106, RowValue.cs:15, OptionEmblem.cs:15, RowHue.cs:14,102}`.
   - **Remaining real gap**: `OptionSection` (WPF `origin/main` `ConditioningControlPanel/Features/OptionSection.cs:35,197-205`) is absent in `CCP.Avalonia`, and `CCP.Avalonia/Theme/Styles.xaml:879-952` slider template does not bind `PART_DecreaseButton` to `RowHue.SliderFill` (`3d646a89f0`/`5ed0725ee6`).

---

## 3. Skipped CB-Owned 7.4 Lanes (5 rows, Do NOT Touch)

Per `setup-and-rules.md:25` and `docs/avalonia-main-sync-20261124.html:62`:

- `s20-friends-fold` (line 867) - CB 7.4 #5560; also open unmerged PRs #6075, #6115, #6149.
- `s20-notification-history` (line 875) - CB 7.4 #5582; also open unmerged PR #5937.
- `s20-import-progress` (line 876) - CB 7.4 #5582; also open unmerged PR #5939.
- `s20-quest-video-copy` (line 877) - CB 7.4 #5582. Excluded per `setup-and-rules.md:25` (for coordinator awareness only: PR #5802 `14c26640a` did already merge `CCP.Core/Models/QuestVideoCopy.cs:11`, `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:205-206,272-273`, and `DailyQuestCard.axaml.cs` onto `sync/73-linux`).
- `s20-webcam-close` (line 878) - CB 7.4 #5584; also open unmerged PR #5804.

---

## 4. Confirmed Still Accurate / Not Stale (38 rows, keep `stub`)

- **`s19-dares-core-wire`** (line 844): Note already updated by PR #5677 (`fbec26ae2`); `DaresService.cs` still lives only in WPF `ConditioningControlPanel/Services/Dares/DaresService.cs:48`, so `stub` and current note remain accurate.
- **Unported with open unmerged PRs in `/tmp/open_prs.json`** (24 rows):
  - `s19-deeper-play-view` (826, PR #5735)
  - `s19-camera-held-off` (829, PR #5646)
  - `s19-takeover-fullscreen` (830, PR #5905)
  - `s19-games-pill-lockdown` (838, PR #5674)
  - `s19-bambicloud-header` (839, PR #5653)
  - `s19-justdrop-host-b` (843, PR #5736)
  - `s19-dares-meter` (845, PR #5733)
  - `s19-dares-host` (846, PR #5738)
  - `s19-dares-preview` (847, PRs #5741, #5911)
  - `s19-dares-slip-window` (851, PR #5739)
  - `s19-dares-cards` (852, PRs #5742, #5912, #5917)
  - `s19-dares-drawer` (853, PR #5935)
  - `s19-sync17-recut` (854, PR #5654)
  - `s20-tc-host` (862, PR #5916)
  - `s20-tc-media` (863, PR #5931)
  - `s20-tc-feel` (864, PR #5930)
  - `s20-tc-save` (865, PR #5929)
  - `s20-tc-expo` (866, PR #5932)
  - `s20-promo-card-b` (869, PRs #5940, #5941)
  - `s20-mod-creator-draft` (881, PR #6232)
  - `s20-rows-companion` (894, PR #5897)
  - `s20-preview-host` (895, PR #5794)
  - `s20-preview-scenes-a` (896, PR #5800)
  - `s20-preview-scenes-c` (898, PR #5801)
- **Unported with no open PR in `/tmp/open_prs.json`** (13 rows):
  - `s19-browser-zoom` (840, `BrowserZoomStep.cs` and dashboard +/- buttons absent)
  - `s19-installer-signing` (841, owner/signing infra; no `SignTool`/`SignedUninstaller` in `installer-avalonia.iss`)
  - `s19-dares-look-b` (850, slip mockup look absent from `DareLook.cs`)
  - `s20-lang-relabel` (873, `GeneralSettingsSection` startup video and `SectionChrome` crumb/pills/emoji title relabel absent)
  - `s20-browser-fullscreen-screen` (880, `BrowserFullscreenScreen.cs` absent)
  - `s20-flash-bubble-motion` (882, `BubblePayloadHost.cs:124` still calls `ChaosFlashOverlay.Show`)
  - `s20-rows-parts-b` (889, `RowFraction`, `RowComboFit`, `DoorLabel` absent)
  - `s20-rows-studio-r1` (890, feature controls not yet on Readable Rows)
  - `s20-rows-studio-r2` (891, feature controls not yet on Readable Rows)
  - `s20-rows-tabs` (892, tab views not yet on Readable Rows)
  - `s20-rows-settings` (893, settings sections not yet on Readable Rows)
  - `s20-preview-scenes-b` (897, `CCP.Avalonia/Controls/Preview/` absent)
  - `s20-preview-tabs` (899, `CCP.Avalonia/Controls/Preview/` absent)
