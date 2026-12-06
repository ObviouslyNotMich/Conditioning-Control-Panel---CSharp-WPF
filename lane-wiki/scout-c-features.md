# Scout C Report: Bucket `C_features_chaos` (35 Unique Stub IDs)

- Audited on: 2026-12-05
- Avalonia / Core base (`sync/73-linux`, local `agy/base`): `be9ccf902a08f0beaad164fef369ffb3eee2e085`
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- CB exclusions honoured: skipped all Brain Drain and Super/V2 areas; no repo files modified.
- Open PR cross-check: checked `/tmp/open_prs.json` (500 open PRs); no open docs/rescout PR covers bucket C rows, and unmerged feature PRs are explicitly listed under remaining gaps (never claimed as ported).

## Summary

| Category | Count | IDs |
| --- | ---: | --- |
| Candidates for `stub` -> `wired` | 2 | `theme-controls`, `feat-companion-ai-cloud-chat` |
| Stale primary `stub` rows (stay `stub`) | 24 | `feat-bubble-count`, `feat-bubble-pop`, `feat-spiral`, `feat-subliminal`, `feat-video`, `ctrl-ambient-fx-canvas` (L568), `ctrl-friends-drawer`, `chaos-hub-window`, `chaos-hud-window`, `chaos-overlay-window`, `chaos-toy-button`, `chaos-skia-fx`, `chaos-pop-text`, `chaos-field-fx`, `chaos-dvd-overlay`, `chaos-cursor-glow`, `chaos-bubble-host`, `chaos-webview-host`, `avatar-tube-window`, `feat-companion-brain`, `feat-fyp-host`, `theme-main-window`, `feat-leash`, `feat-first-show` |
| Primary accurate, duplicate row(s) stale (stay `stub`) | 4 | `feat-flash`, `chaos-gif-cascade`, `chaos-estim-overlay`, `lab-gaze-minigame` |
| Confirmed accurate / not stale (stay `stub`) | 5 | `ctrl-friends-rail-chip`, `chaos-flash-overlay`, `theme-inputs`, `feat-friends-open-tables`, `sparkles-claim` |
| **Total** | **35** | |

---

## 1. Candidates for `stub` -> `wired` (2 IDs)

### `theme-controls` (L641, L679) -> `wired`
- **Stale claim**: L641 still marks `stub` and points to L679; L679 already states "Nothing remains open on this row from the spark" yet still has status `stub`.
- **Avalonia/Core (`be9ccf902a`)**: Every `x:Key` style and animation from WPF `Controls.xaml` is ported in `CCP.Avalonia/Theme/Styles.xaml:155-610,1486-1558` (`VelvetCardBorderBrush`, `SettingCardStyle`, `ActionButton`, `SecondaryButton`, `ColorButton`, `ColorButtonLarge`, `ToggleStyle`, `DotCheckBoxStyle`, `PinkButton`, `DangerButton`, `ItemCheckBox`, `OutlineButton`, `DeeperRoundButton`, `DeeperRoundIconButton`, `DeeperRoundIconToggleButton`), plus `CCP.Avalonia/Theme/ToggleKnob.cs:11-38`, `CCP.Avalonia/Theme/ToggleSpark.cs:13-65`, and `CCP.Avalonia/Controls/HudPlank.cs`. Merged in `CCP.Avalonia/App.axaml` and live across the shell.
- **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/Resources/Theme/Controls.xaml:17-655` (`ToggleStyle` :224-333, `HudPlank` triggers :105-149,380-424, `DeeperRound*` :563-654).
- **Remaining real gaps**: None in source (desktop side-by-side verification is what separates `wired` from `verified`).
- **Recommendation**: Raise both L641 and L679 from `stub` to `wired` (do not delete duplicate row).

### `feat-companion-ai-cloud-chat` (L646, L683) -> `wired`
- **Stale claim**: L646 claims local/OpenAI-compatible providers, the Ollama wizard, and the CCBill `ModerationLog` stay unseeded. L683 already records all of those plus BYO API key OS-secret store and Patreon Bearer token, with only manual live cloud/DPAPI/keyring checks left, yet still has status `stub`.
- **Avalonia/Core (`be9ccf902a`)**:
  - `CCP.Core/Services/AiService.cs:62,504`, `CCP.Core/Services/AIService/AiServiceStrategy.cs:22`, `LocalAiService.cs`, `OpenAiCompatibleService.cs`, `OllamaSetupService.cs`, `BambiSprite.cs`, `PersonalityService.cs`, `CompanionLinkIndex.cs`
  - `CCP.Avalonia/App.axaml.cs:587` (`App.Ai`), `:731-733` (`CoreModerationLog.{CounterProvider,GuardProvider,InstanceProvider}`), `:751-753,1513` (`LocalAiService` hooks)
  - `CCP.Avalonia/Platform/MergedAccountRecoveryHead.cs:57` (`AiService.MergedAccountHook`)
  - `CCP.Avalonia/Platform/AccountSeed.cs:79` (`CoreAccount.PatreonAccessTokenProvider`)
  - `CCP.Avalonia/Platform/SecretStore.cs:42` (`OpenAiCompatibleService.ApiKeyUnprotect = CompanionApiKey.Read`)
  - `CCP.Avalonia/Views/Controls/Companion/EngineRoomVm.cs:30-31,91,137,211-253` (Cloud, LocalOllama probe + wizard offer, Custom BYO key + sampler dialog)
- **WPF (`origin/main` `19cf63a29d`)**: `ConditioningControlPanel/App.xaml.cs:564,2362-2381,4178` (`ModerationLog`, `Ai = new AiServiceStrategy()`, `MergedAccountRecovery`).
- **Remaining real gaps**: None in source (real cloud account, Ollama install, DPAPI/keyring runtime are manual verification checks, matching `wired`).
- **Recommendation**: Raise both L646 and L683 from `stub` to `wired`.

---

## 2. Confirmed Stale Primary `stub` Rows (Stay `stub`, 24 IDs)

### `feat-bubble-count` (L525, L533) -> stays `stub`
- **Stale gaps**:
  1. L525 claims global FIFO coordination for lock cards due during a game is missing (`LockCardWindow.axaml.cs:1065-1080`). Now ported in `CCP.Avalonia/Views/Windows/LockCardWindow.axaml.cs:1249-1285` (`OtherInteractionActive`, `DeferQuiz`, `DeferVideo`, `DeferBubble`, `Defer`, `EnqueueOrRun`, `RetryPendingCard`).
  2. L525 omits the BubbleCount stuck-ceiling extension already recorded on L533 (`CCP.Core/Services/BubbleCountScheduler.cs:208-209,298-306,357-369,378-381`; `CCP.Avalonia/Views/Windows/BubbleCountWindow.axaml.cs:460-479`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/LockCard/LockCardService.cs:215-261` (`ResolveBlockedCardAction`, `InteractionQueue.TryStart`).
- **Remaining real gaps**: AvatarTube BubbleCount result reactions (`CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs:13-85` only hooks achievements and video; open PR #6260); shared stuck-interaction recovery for video, lock cards, and quizzes (open PR #6099).

### `feat-bubble-pop` (L526) -> stays `stub`
- **Stale gaps**:
  1. Claims `Part B is not in this tree` for `Rain/Spiral In/Mix and ownership/motion-level UI`. Now ported at `CCP.Avalonia/Views/Features/BubblePopFeatureControl.axaml.cs:172,189-215` and `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:404-408` (`BubbleMotionRoll.Resolve` with `BubbleRain`/`BubbleSpiralIn`).
  2. Lists `melt` one-shot host as missing. `BrainDrainMeltPayload` is handled at `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:133`.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Features/BubblePopFeatureControl.xaml.cs:164,334-338` (`CmbMotion` FloatUp/Rain/SpiralIn/Mix); `ConditioningControlPanel/Services/BubbleService.cs:1314` (`AmbientBubbleMotion.RollForSpawn`), `:1270` (`BrainDrainMeltPayload`).
- **Remaining real gaps**: Natasha red bubble and avatar egg (`BubbleOverlay.cs:46`), whisper/HT-link/bouncing-text one-shot hosts in `BubblePayloadHost.cs:141-145`, achievement milestone popup (`AchievementService.cs:401`). (Brain Drain skipped as CB area.)

### `feat-spiral` (L543) -> stays `stub`
- **Stale gaps**:
  1. Claims `Deeper integration and ramp/pulse holds remain missing`. Both are now ported:
     - Deeper sustained/timed/session-opacity integration: `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs:137,161,167` -> `CCP.Avalonia/Views/Overlays/SpiralOverlay.cs:168,244` (`SetSustained`, `ApplySessionOpacity`, `ShowTimed`).
     - Pulse and ramp holds: `CCP.Avalonia/Views/Overlays/OverlayPulse.cs:29,31,59` -> `CCP.Avalonia/Views/Overlays/SpiralOverlay.cs:180-241` (`PulseOpacity`, `SetPulse`, `App.Sessions?.SpiralOpacity` at `:195`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Notifications/OverlayService.cs:674-685` (`PulseOverlays`), `:1325,1371-1408` (`SetSustainedOverlayOpacity`).
- **Remaining real gaps**: AI spiral surface with engine off (`CompanionEffects.cs` has `PinkCommand` only), `ApplyFeatureArt` on `SpiralFeatureControl.axaml.cs`, and unmerged fixes (open PRs #6072 pulse honoring AI/remote runs, #6082 close with owner, #6092 timed overlay desk moment, #6327 retire pending holds).

### `feat-subliminal` (L545) -> stays `stub`
- **Stale gaps**:
  1. Ends with `Still missing: ... tint, GIF spirals and bubbles on the shared stage` (and earlier `Missing: tint and spirals on that stage`). Both bubbles and GIF spirals are now on `SharedOverlayHost`:
     - `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:14-60` (refcounted per-screen stage)
     - Bubbles: `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:1282,1339` (`SharedOverlayHost.Acquire(stageBounds)`)
     - GIF spirals: `CCP.Avalonia/Views/Overlays/SpiralOverlay.cs:45,382` (`SharedOverlayHost.Acquire(bounds)`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Compositor/CompositorLayers.cs:16-21` (`Flash=30`, `Subliminal=40`, `Spiral=60`).
- **Remaining real gaps**: Tint on the shared stage (`PinkFilterOverlay.cs` still uses `TintOverlayWindow`), clickable/gazed/moving/glowing/animated flashes on shared stage, Back Room host FX connection (`GameWindow.BackRoomRain.cs:39`).

### `feat-video` (L547) -> stays `stub`
- **Stale gaps**:
  1. Claims `count/together/keep-sound rows on the card` are missing. Ported at `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:77-94,260-262,303-305` (`CmbFloatingCount`, `ChkFloatingTogether`, `ChkFloatingKeepSound`).
  2. Claims `blur fill on joined windows` / `joined blur` is missing. Ported at `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:179,249` (`UpdateFloatingFill`).
  3. Claims `floating reveal` is missing. Ported at `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs:10-41` and `MandatoryVideoOverlay.FloatingInstances.cs:273-282` (`RevealInstance`, `VideoReveal` fade).
  4. Claims `independent WebVideo interaction-queue claim remains missing`. Ported at `CCP.Avalonia/Views/Windows/LockCardWindow.axaml.cs:1231-1251` (`BeginWebVideoTakeover`, `NoteWebVideo`, `WebVideoClaimed`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:100-105,212-238`; `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:514,603`; `ConditioningControlPanel/Services/Video/VideoService.cs:3091`.
- **Remaining real gaps**: Test button interaction-conflict prompt & reset (`VideoFeatureControl.axaml.cs:578-580`), floating close animation and floating drift/motion, browser minimum fill & blurred background (open PRs #6280, #6281), browser attention targets (open PRs #6209, #6310).

### `ctrl-ambient-fx-canvas` (L561 accurate; L568 stale) -> stays `stub`
- **Stale gaps (L568)**:
  1. Claims `Open: AmbientFxCanvas.Env has no automatic tier or OS reduced-motion detection`. Both are ported at `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1415-1423,1436-1441` (`PerformanceTierRule.Resolve`, `HeavyElementCount`, `WithSoftwareFloor`) and `:1463-1465` + `CCP.Avalonia/Platform/UiMotionPreference.cs:10-47` (`SPI_GETCLIENTAREAANIMATION` on Windows).
  2. L568 also omits the FogPlus Skia Plus layer (`CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs:25`, already noted on L561).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/PerformanceProfile.cs:29-50`; `ConditioningControlPanel/Services/MotionFx.cs:36-51`; `ConditioningControlPanel/Controls/AmbientFxCanvas.cs:672-674,768-769`.
- **Remaining real gaps**: Other ambient layers and VaultMotes still use DrawingContext rather than additive Skia Plus (open PRs #6161, #6142).

### `ctrl-friends-drawer` (L578, L579) -> stays `stub`
- **Stale gaps**:
  1. Both L578 and L579 claim `Part B: remote photos (WPF FriendsDrawer.cs:538,760)... remain`. Now ported at `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:392,674,1035` calling `PaintPhotoAsync` in `CCP.Avalonia/Views/Controls/FriendsDrawer.Parity.cs:71`.
  2. Duplicate divergence: L578 carries the 2026-12-02 add-code styling/copy feedback note while L579 carries the 2026-12-02 popup Escape tunneling note.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs:547,760` (`FriendsLook.Avatar(..., f.AvatarUrl, ...)`).
- **Remaining real gaps**: Presence/entrance/avatar hops juice, button hover colours and lift, popup shadow and header gradient, responsive add label and menu skin, Goon room invite (`GameWindow.cs:79` unimplemented), foldable feed/leash sections (open PRs #6075, #6115, #6149).

### `chaos-hub-window` (L599, L635, L656) -> stays `stub`
- **Stale gaps**:
  1. L599 claims `Part B: boon and loadout cues, shelf and codex art, banner and backdrop remain missing`. Banner and backdrop art are ported at `CCP.Avalonia/Views/Chaos/ChaosHubWindow.axaml.cs:156-159` (`ChaosArt.MenuImage("banner.png")`, `ChaosArt.Resolve("hub", "backdrop")`), and boon unlock/deepen cues (`ui_denied`, `ui_deepen`) are ported at `ChaosHubWindow.axaml.cs:896,1159-1171`.
  2. L635 and L656 are stale duplicates still claiming purchase reveal flashes, menu art/FX, wordmark logo, and live HUD loadout sidebar are missing (all ported and recorded on L599).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosHubWindow.xaml.cs:115,520,842,859-861,2227`.
- **Remaining real gaps**: Shelf and codex sprites still fall back to glyph squares (`ChaosHubWindow.axaml.cs:681,873`), Lab opener still omitted (`MainShellWindow.Lab.cs:41`), bench non-pocket/denied unlock cues.

### `chaos-hud-window` (L600, L602, L636, L657) -> stays `stub`
- **Stale gaps**:
  1. All 4 rows claim pre-run sidebar lifecycle, loadout sync, and actions remain missing (`ChaosHubWindow.axaml.cs:1819, ChaosHudWindow.axaml.cs:842,1153`). All are now ported in `CCP.Avalonia/Views/Chaos/ChaosRunHost.Sidebar.cs:15-98` (`ShowLoadoutSidebar`, `CloseLoadoutSidebar`, `SidebarPocketClicked`, `SidebarFallIn`, `SidebarClose`, `RefreshSidebarLoadout`).
  2. L602, L636, and L657 are stale duplicates missing left-button-only strip expand and side switch (recorded on L600).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:596-608` (`ShowLoadoutSidebar`).
- **Remaining real gaps**: Native Wayland desktop pointer source (`X11Pointer.cs:15`), pocket tile left-press restriction (open PR #6215), HUD hover card 250 ms delay and 30 s auto-dismiss (open PR #6137).

### `chaos-overlay-window` (L601, L603, L604) -> stays `stub`
- **Stale gaps**:
  1. All 3 rows claim `Part B: wave clear, act, bubbles and defuse, focus, boon, freeze, combo and ending barks remain`. All are ported in `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:587` (`ChaosFreezeCaught`), `:650` (`ChaosBenignPopped`), `:741` (`ChaosBubbleDefused`), `:837` (`ChaosBubbleDetonated*`), `:893,902` (`ChaosComboBig`/`ChaosComboMilestone`), `:1192` (`ChaosFocusLow`), `:1203` (`ChaosEndingSoon`), `:1235` (`ChaosWaveCleared`), `:1332,1362,1368` (`ChaosBoonSkipped`/`ChaosCursePicked`/`ChaosBoonPicked`), `:1384` (`ChaosActChanged`).
  2. All 3 rows claim `darters, Echo and Bound` are missing. Bound pairs are ported at `ChaosRunHost.cs:346-362,528-534` (`BuildBoundPair`, `SpawnBoundPair`, `OnBoundEnraged`), and Rabbit Caller darters spawn at `ChaosRunHost.Toys.cs:80,94,255`.
  3. All 3 rows claim `vibe_popping` is missing. Ported at `ChaosRunHost.Toys.cs:31,110` and `ChaosRunHost.cs:291` (`ChaosVibeTrailOverlay`), plus `blindfold` rain lesson tick at `ChaosRunHost.cs:722`.
  4. L601 and L603 lack the 2026-12-02 normal-run-end channel banking note present on L604.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:455,1039,1076,1299,1473,1578,2044,2398,2704,3098,3117`.
- **Remaining real gaps**: Brittle and popup heart spawns/payouts (`ChaosRunHost.cs:47`), Echo, natural darter spawns, story conversation routing and narrator voice/ducking, treat-pop and rabbit spank lesson hooks, perf governor and onboarding teaches (open PRs #6080, #6116, #6223, #6225).

### `chaos-toy-button` (L607, L659) -> stays `stub`
- **Stale gaps**:
  1. L607 claims `Rabbit Caller dispatch is absent (ChaosRunHost.Toys.cs:73)` and `Only Rabbit Caller stays inert`; L659 claims freeze, rabbits, and charged e-stim are missing. All six toys are now ported in `CCP.Avalonia/Views/Chaos/ChaosRunHost.Toys.cs:31,44-101,110-189,250-258` (`ToyEffectPorted` includes `vibe_popping`, `snap_field`, `porn_dvd`, `e_stim`, `freeze_trigger`, `rabbit_caller`).
  2. Both L607 and L659 claim `RaiseToTopmost over mandatory video absent`. Ported at `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1110,1146` (`KeepChromeTopmost` raises every `_toyButtons` window, called from `RaiseGameLayerAboveVideo`).
  3. Both L607 and L659 claim `tooltip has default chrome`. Custom styled chrome is ported at `CCP.Avalonia/Views/Chaos/ChaosToyButtonWindow.cs:131-142` (`ChaosTips.Attach` + styled `ToolTip`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:745,788,2758,3029`; `ConditioningControlPanel/Chaos/ChaosToyButtonWindow.cs:183`.
- **Remaining real gaps**: Summoned Rabbit Caller darters still use `RoamBounce` without darter telegraph/three-bounce escape, classic cursor-glow halo pre-create (`ChaosModeService.cs:452`) is missing, Windows `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE` (`ChaosToyButtonWindow.cs:193-203`) is not explicitly set via Win32, and Wayland key-listener limit remains.

### `chaos-skia-fx` (L608, L673) -> stays `stub`
- **Stale gaps**:
  1. L608 claims `Missing: rabbit/sweeper trails and shimmer, bolts, ripples, Tease risk burst, Rabbit-Caller cursor routing, ... and mandatory-video re-stacking`. All six are ported on `sync/73-linux`:
     - Escort shimmer & rabbit/sweeper trails + 46 px trail pops: `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:1145-1200`
     - Bolts: `CCP.Avalonia/Views/Chaos/ChaosRunHost.BodyBuzz.cs:49`, `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:506,895`
     - Ripples: `CCP.Avalonia/Views/Chaos/ChaosRunHost.BodyBuzz.cs:24`, `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:446,561`
     - Tease risk burst: `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:620`
     - Rabbit-Caller cursor routing: `CCP.Avalonia/Views/Chaos/ChaosRunHost.Toys.cs:49,60,70`
     - Mandatory-video re-stacking: `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1138`
  2. L673 is a stale duplicate still claiming `no caller emits yet`.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/BubbleService.cs:440,478,494,1764,1777,1854,4151,4199,5019`; `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:745,2863`.
- **Remaining real gaps**: Natural darter spawns and telegraph/three-bounce motion (trails currently emit on Rabbit Caller / storm darters only), unified per-monitor compositor.

### `chaos-pop-text` (L609, L660) -> stays `stub`
- **Stale gaps**:
  1. Both L609 and L660 claim `Still missing: RaiseActive for visible pop text (WPF ChaosPopText.cs:74, ChaosModeService.cs:745)`. Ported at `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1139` (`foreach (var w in ChaosPopText.Pool.All) Raise(w);` inside `RaiseGameLayerAboveVideo`).
  2. L609 claims `pre-cast ripple tutorial` and `Hub entry` remain missing. Ripple teach is ported at `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:138-142` (`SeenRippleTeach` / `Chaos_Ripple_Teach`), and hub entry is ported via `GameWindow.Dtrh.cs:263` (`ChaosHubWindow.OpenAt()`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosPopText.cs:74`; `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:745,2613-2615`.
- **Remaining real gaps**: Frozen-field ripple cast gate (`ChaosRunHost.cs:127` does not check `_freezeRemainingSec > 0`), darter flinging, ENRAGED/TIME SLOW/SPANKED/FLUNG/brittle labels and prerequisite mechanics, first-run guaranteed golden bubble.

### `chaos-field-fx` (L613, L663) -> stays `stub`
- **Stale gaps**:
  1. L613 claims `Still missing: re-raise above a mandatory video / No re-raise above mandatory video`. Ported at `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1137` (`ChaosFieldFxOverlay.RaiseActive()`).
  2. L613 claims `It stays idle in a real run until darters spawn and move on this head`. Rabbit Caller and Rabbit Storm spawn live darters in real runs (`CCP.Avalonia/Views/Chaos/ChaosRunHost.Toys.cs:80,94,255`).
  3. L663 is a stale duplicate missing Body Buzz shockwave, Tail-Plug part B, and mandatory-video re-raise.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:745,2758`.
- **Remaining real gaps**: Attention targets in their own window above the gameplay band, natural darter spawns and telegraph/three-bounce escape, Spanker/Pull.

### `chaos-dvd-overlay` (L619, L665) -> stays `stub`
- **Stale gaps**:
  1. L619 claims `The thought-sweep snap gap noted above remains` (claiming `Snap()` deflates instead of bursting). Now ported at `CCP.Core/Services/AmbientBubbles.cs:181-187` (`Snap()` sets `Popping = true`, comment `#3502: a swept Pop bursts; only a held defuse deflates`) and `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:983` (`SnapBurst(b)`).
  2. L665 is a stale duplicate missing #5098 immediate raise after reshowing a pooled logo or shared host while video plays (`ChaosDvdOverlay.cs:131,216`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/BubbleService.cs:4893` (`_isPopping = true` on swept pop).
- **Remaining real gaps**: `LogoWindows` omitted from `ChaosDvdOverlay.Windows` for shared-host restack (open PR #6141) and forwarding window topmost in `ChaosDvdOverlay.PrepareWindow` (open PR #6154).

### `chaos-cursor-glow` (L621) -> stays `stub`
- **Stale gaps**:
  1. Claims `Still missing (stub): ... video re-stack coordinator (WPF ChaosModeService.cs:745-760)`. Ported at `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1129-1147` (`RaiseGameLayerAboveVideo`, raising `ChaosCursorGlowOverlay.Active` at `:1143` and `ChaosSkiaFxOverlay.Active.Hosts` at `:1138`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:745`.
- **Remaining real gaps**: Darter telegraph/three-bounce escape and lifetime, classic halo pre-create (`EnsureCreated`, WPF `ChaosModeService.cs:452`) and arm re-stack, native Wayland pointer (`X11Pointer.cs:15`).

### `chaos-bubble-host` (L623, L668) -> stays `stub`
- **Stale gaps**:
  1. L623 claims `Part B: shared flash and card hosting, stacking repair and general owner refcount remain missing`; L668 also claims Free Desktop non-topmost demotion and disc hit regions are missing.
  2. Now ported on `sync/73-linux`:
     - General owner-refcounted shared stage: `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:14-60` (`Acquire` per screen)
     - Shared stage hosting for bubbles (`BubbleOverlay.cs:1282,1339`), subliminal cards (`SubliminalOverlay.cs:47,61`), passive flashes (`FlashOverlay.cs:346,376,386`), spirals (`SpiralOverlay.cs:45,382`), and afterglow lines (`AfterglowLineOverlay.cs:40,150`)
     - Free Desktop pin-off birth (`BubbleOverlay.cs:205`) and clipped disc input regions (`BubbleOverlay.cs:463`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosBubbleHostOverlay.cs:28,49-51,148-154`; `ConditioningControlPanel/Services/Compositor/CompositorLayers.cs:16-21`.
- **Remaining real gaps**: Clickable/gazed/moving/glowing/animated flashes and tint on shared stage, pinned/unpinned shared-host z-order recovery and Free Desktop demotion (open PRs #6176, #6177), unused shared-host toggle in Chaos hub (open PR #6199).

### `chaos-webview-host` (L628, L630, L671) -> stays `stub`
- **Stale gaps**:
  1. All 3 rows claim the process-failure signal and shared sink routing (and on L628/L671, WebView2 microphone permission and Chromium switches) remain missing.
  2. Now ported on `sync/73-linux`:
     - Process-failure signal: `CCP.Avalonia/Views/Controls/WebHost.axaml.cs:62,71,623-633`, subscribed in `CCP.Avalonia/Views/Games/GameWindow.cs:282-286` (DtRH, JustDrop, FYP, Loom, Race, Glassroad).
     - Shared audio sink routing + Windows WebView2 microphone permission: `CCP.Avalonia/Views/Controls/WebHost.Sink.cs:13-51`, `WebHost.axaml.cs:962`, `GameWindow.cs:281` (`HostedPageSink`).
     - Shared Chromium switches & devtools off (already on L630; missing on L628 & L671).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:72,1253-1389,1603-1617,1679-1681`.
- **Remaining real gaps**: Main-window ownership for remaining games (open PR #6162), default monitor sizing (`WPF ChaosWebViewHost.cs:271-274`), shared queue-until-ready, complete `ccp.content` origin.

### `avatar-tube-window` (L629, L631, L672) -> stays `stub`
- **Stale gaps**:
  1. L629 and L631 claim `Part B: browser pause remains hidden at AvatarTubeWindow.QuickMenu.cs:57 (WPF ChatInput.cs:1383)`. Now ported at `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.QuickMenu.cs:179-203,260-261` (`SetBrowserPausedFromWorkshopAsync`, `SyncPauseBrowserUI`, `SetBrowserPaused`, `UpdateQuickMenuState`).
  2. L629, L631, and L672 claim `Folded from views-companion-picker-card: the picker card's Look combo needs a pickable-sets list and a SelectAvatarSet(set) door on this tube` and Circe emotes show as stills. Now ported at `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarSets.cs:123` (`SelectAvatarSet`) and `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.RainPlayback.cs:54-140` (Circe WebP/GIF emote playback & crossfade).
  3. L631 omits the 2026-12-02 companion switch greeting and level-up phrases (present on L629); L672 is a stale duplicate missing portrait chrome, quick menu, descent fuse, RainPlayback, AvatarSets, reactions, and greetings.
- **WPF (`origin/main`)**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:1383,1569`; `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Avatar.cs:933`.
- **Remaining real gaps**: Bubble egg (`BubbleOverlay.cs:41`), double-click custom triggers (open PR #6086), ambient service reactions & EngineStop silencing (open PR #6260), legacy GIF avatar loop (open PR #6265), V1/V2 generation pill (open PR #6266), uninterruptible note clips & easter egg (open PR #6277), tube Z-order stand-down (open PR #6163), Escape preview (open PR #6314).

### `feat-companion-brain` (L648, L689, L695) -> stays `stub`
- **Stale gaps**:
  1. L648 claims `Still missing: the AI spiral surface and AI pink with the engine off`. AI pink with the engine off is ported at `CCP.Avalonia/CompanionEffects.cs:108,124-153` (`ApplyPink` with `PinkFilterOverlay.AiHold = true`, rollback on refusal, and `SpiralOverlay.Refresh`).
  2. L648 claims `still missing: the browser media, Deeper session and running Takeover busy gates`. The Deeper session busy gate is ported at `CCP.Avalonia/App.axaml.cs:702-703` (`EnhancementPlayerWindow.IsAnyEnhancementRunning || BrowserEnhanceHost.IsRunning`).
  3. L648 claims `no observer/arbiter is built or attached on this head`. `CreateAwarenessObserver` and `InstallPrivacyLedger` now construct and attach `ReactionArbiter` and `AwarenessObserver` at `CCP.Avalonia/App.axaml.cs:129-141,169-208,1123-1126` (though speech speaker at `:139` is still `null` and `AwarenessV2Routing.Attach` / `BarkEngine.AwarenessArbiter` remain unwired).
  4. L689 and L695 are stale duplicates still claiming bark echo, AI effect commands, Mind Wipe player, and session cards are missing.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Commands/PinkCommand.cs:28-33`; `ConditioningControlPanel/Services/Companion/Asks/CompanionAskService.cs:259-275`; `ConditioningControlPanel/App.xaml.cs:2444-2510`.
- **Remaining real gaps**: AI spiral command surface (`SpiralCommand.Surface`), `AwarenessObserver` speech speaker wiring (`null` at `App.axaml.cs:139`) + `AwarenessV2Routing.Attach(arbiter)` + `BarkEngine.AwarenessArbiter`, browser media and Takeover busy legs in `App.axaml.cs:698-706`, possession director/escape context. (Brain-drain favourite skipped as CB area.)

### `feat-fyp-host` (L649, L650, L651, L690, L696) -> stays `stub`
- **Stale gaps**:
  1. L649 claims `Still missing on Windows: SC_MINIMIZE/hide veto and heal (WPF FypHostService.cs:695, :721), the diagnostics/topmost re-assert tick... the open X11 topmost re-assert lane (fyp-ghost-topmost-reassert) does not cover Windows`. Both `SC_MINIMIZE`/hide veto+heal and the Windows+X11 topmost re-assert tick are now ported at `CCP.Avalonia/Views/Games/GameWindow.FypGhost.cs:110,118,172` (`ReassertFypGhost`) and `:202,210-224` (`HealFypGhostSource`, `WM_SYSCOMMAND`/`SC_MINIMIZE`).
  2. L650, L651, L690, and L696 are stale duplicates still claiming eye control, ghost mode, and stand-downs are missing (all ported and recorded on L649).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Fyp/FypHostService.cs:845-849,994-1020,1113-1127`.
- **Remaining real gaps**: Ghost render kick on exit/heal (open PR #6155), atomic off-screen park & 5 s diagnostics (open PR #6160), main-window glue suspend (open PR #6162), autonomy WebVideo hold (`MainShellWindow.Autonomy.cs:150`).

### `theme-main-window` (L681) -> stays `stub`
- **Stale gaps**:
  1. Claims `Remaining gaps (part B): implicit TreeView chrome (WPF Resources/Theme/MainWindow.xaml:502)`. Now ported at `CCP.Avalonia/Theme/Styles.xaml:1037-1053` (`<ControlTheme x:Key="{x:Type TreeView}" TargetType="TreeView">`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/MainWindow.xaml:509-522`.
- **Remaining real gaps**: Card glow (`Styles.xaml:1315`), combo popup Slide (`Styles.xaml:1143`), Blink trainer thumb glow (`Styles.xaml:931`), rest of skill-tree scroll viewer theme.

### `feat-leash` (L709, L710) -> stays `stub`
- **Stale gaps**:
  1. Both L709 and L710 claim `other gaps above remain, including LeashFx and the timed explainer`. The timed explainer (visible read clock) is now ported at `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs:2,110-143` (`StartReadClock`, `ReadTick`, `IsReadyForAnswer`) and `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs:19-98`.
  2. Duplicate divergence: L709 has 2026-12-02 `s14-leash-sound-gate` while L710 has 2026-12-02 Ask/snap action gradients and cut recap colors.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainCard.cs:48-75,232-259`.
- **Remaining real gaps**: Holder card status/colors/photo/wobble (open PR #6079), gate card FX (open PR #6112), self card details & cut sparks (open PR #6113), offer Escape preview (open PR #6334), LeashFx button hover/press motion.

### `feat-first-show` (L716) -> stays `stub`
- **Stale gaps**:
  1. Claims `Stub because: EMI bleepese speech (EmiVox WPF-only), Help/book replay doors, bubble pops on the click-through stage, brain drain blurs a desktop capture on Windows only`.
  2. Three of those are now ported on `sync/73-linux`:
     - EMI bleepese speech: `CCP.Avalonia/Views/Windows/WelcomeShow/FirstShowAudio.cs:37-49` (`EmiVox.WriteWav(EmiVox.RenderBurst(EmiVox.MakeScore(text, mood)))`)
     - Help & book replay doors: `CCP.Avalonia/Views/Windows/MainShellWindow.Settings.cs:166-170` (`BtnFirstShowReplay_Click`) and `CCP.Avalonia/Views/Windows/EmiDesk/EmiBookWindow.axaml.cs:325-331` (`BtnFirstShow`)
     - Click-through stage bubble pops: `CCP.Avalonia/Views/Windows/WelcomeShow/FirstShowStageWindow.cs:169-170,568-573` (`X11Overlay.SetInputRects`, `_effects?.Pop(...)`) and `CCP.Avalonia/Views/Windows/WelcomeShow/FirstShowEffects.cs:237-281`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/FirstShow/FirstShowAudio.cs:19-31`; `ConditioningControlPanel/MainWindow/MainWindow.xaml:2758`, `MainWindow.xaml.cs:1541-1546`; `ConditioningControlPanel/Windows/EmiDesk/EmiBookWindow.xaml.cs:230-235`; `ConditioningControlPanel/Services/FirstShow/FirstShowDesktopWindow.cs:114`.
- **Remaining real gaps**: Linux desktop capture backdrop (uses milky veil; Windows uses `FirstShowCapture`), guaranteed cue stop-before-play (`LibVlcAudio.cs`).

---

## 3. Primary Row Accurate, Duplicate Row(s) Stale (Stay `stub`, 4 IDs)

### `feat-flash` (L530 accurate; L529 & L536 stale duplicates) -> stays `stub`
- L530 accurately records the off-thread 2-permit gated decode, `ComputeDecodeMaxDim`, and 4096x4096 source guard (`CCP.Avalonia/Views/Overlays/FlashOverlay.cs:984,1107`, `FlashOverlay.Deck.cs:38,44,268`), leaving Natasha red dodge/booking, avatar `FlashPre` pre-announcement, gaze pop/linger, and non-passive shared-stage flashes (open PRs #6268, #6269, #6275, #6284, #6298, #6326).
- L529 lacks the decode sizing / 4096x4096 / off-thread gated decode update; L536 additionally lacks brightness sync, bounded remote clips, and clicked flash reaction.

### `chaos-gif-cascade` (L610 accurate; L661 stale duplicate) -> stays `stub`
- L610 accurately reflects `sync/73-linux` (remote stills #5101 landed; remote clip playback, Back Room host callers, and `RunWhenClear` remain).
- L661 is stale (still claims Emi rain, trigger-bubble callers, remote stills, mandatory-video quarantine, and AnimatedWebp decode bounds are missing).

### `chaos-estim-overlay` (L664 accurate; L615 & L617 stale duplicates) -> stays `stub`
- L664 (Closeout s21 2026-11-28) accurately confirms every WPF strike, halo, re-stack, and teardown caller is wired except the Electrified Rabbits discharge (verified still absent in `BubbleOverlay.cs`; note open PR #6078 guards ambient trigger pops).
- L615 and L617 are stale duplicates still claiming mandatory-video re-stack and free-synergy discharges remain missing.

### `lab-gaze-minigame` (L632 accurate; L674 stale duplicate) -> stays `stub`
- L632 accurately lists remaining gaps (Brain Drain pulse, CB area; bounded GIF 120-frame / 50 ms cap in `GazeRoundImage.cs`).
- L674 is stale (still claims video rounds, animated GIF frames, and reward-audio clip folder are missing).

---

## 4. Confirmed Accurate / Not Stale (Stay `stub`, 5 IDs)

1. **`ctrl-friends-rail-chip` (L580)**: All previously listed gaps in L580 (tier plate, face/pill border & glow, inactive-owner code-box activation) are already marked superseded in-row. However, checking `origin/main:ConditioningControlPanel/Controls/Friends/FriendsRailChip.cs:204,212,297` shows an unrecorded genuine WPF gap: `OwnProfileLook.Changed += OnOwnLook` and `_drawer.MeLook()` own frame/picture (`CCP.Avalonia/Views/Controls/FriendsRailChip.cs:71,112,276` passes `FriendsDrawer.Avatar(name, 40, null)`). Must stay `stub`, not `wired`.
2. **`chaos-flash-overlay` (L612)**: Back Room room host still missing, `GameWindow.BackRoomRain.cs:40` still passes an empty deal so `gif-full` has no dealt media (open PR #6084 unmerged).
3. **`theme-inputs` (L644)**: MenuItem top-level roles and submenu headers (open PRs #6077, #6118), Deeper local File/timeline/hero menu chrome (open PR #6144), and combo popup Slide animation remain unported.
4. **`feat-friends-open-tables` (L718)**: `RegisterGoon` unimplemented (`CCP.Avalonia/Views/Games/GameWindow.cs:79`), `JoinTable` null (`CCP.Avalonia/Views/Controls/FriendsDrawer.Tables.cs:38,121`), launcher Goon tile and open-count badge absent.
5. **`sparkles-claim` (L726)**: `RegisterGoon` and `RegisterArcademy` unimplemented (`CCP.Avalonia/Views/Games/GameWindow.cs:79,81`), keeping Goon match-result and Arcademy Honors/grading claims blocked.
