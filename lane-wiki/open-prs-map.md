# Open PRs Map (`agy3-scout2`)

Diff-verified open PRs on `CC-Labs-it/Conditioning-Control-Panel` (from pages 1–5 snapshot fetched 2026-11-29, PRs `#5999`–`#1519`) that take gaps or establish prerequisites for our 16 rows.

## Batch 1 Rows (Verified 2026-11-29)
- **`chaos-bubble-host`**:
  - `#5856` (`avalonia-port/cloud-r72-s12-chaos-bubble-host-1`): TAKES `SharedOverlayHost.RaiseLive()` + call in `ChaosRunHost.RaiseGameLayerAboveVideo()`.
  - `#5285` (cross-row): `OverlayZOrder.cs` only pins pink/spiral/corner-gif/brain-drain below video, not attention-layer shared host recovery.
- **`chaos-gif-cascade`**:
  - `#5972` (`avalonia-port/agy-chaos-gif-cascade -> sync/73-linux`): TAKES `ChaosGifCascadeOverlay.RunWhenClear` + `BubblePayloadHost` deferral + `ChaosPinOnTop` stacking.
  - `#5662` (`avalonia-port/cloud-r72-s10-chaos-gif-cascade-1`): TAKES remote clip playback (`FlashClipPlayer.TryStart`), `MotionLevel.Off` freeze, `ReleaseRemote` slot return (misleading title says "posters").
  - `#3553` (prerequisite): introduces `GameWindow.BackRoom.cs` (without `Deps.Fx = RoomEffects`).
  - `#5885` (cross-row): TAKES `ChaosLessonHooks` `BUSY_CASCADE_SEC` 8 s window.
- **`chaos-toy-button`**:
  - `#5976` / `#3768`: TAKES Rabbit Caller `ChaosCursorGlowOverlay.EnsureCreated()` + dual disarm, and Freeze Trigger capstone `BubbleOverlay.DefuseAllLive()` snap burst.
  - `#5884`: TAKES `ChaosRunHost.OnPanicKeyDuringRun` (and adds `X11Overlay.SetPassive` to `ChaosHudWindow`, not `ChaosToyButtonWindow`).
  - `#5989`: TAKES darter quick-catch bonus.
  - `#5449`: TAKES E-Stim wave-clear hop cancel + electrified rabbits.
  - `#5883`: TAKES `ChaosCursorGlowOverlay` `ChaosPinOnTop` birth.
- **`feat-bubble-count`**:
  - `#5886`: TAKES AvatarTube `GameCompleted`/`GameFailed`/`ForceCleaned` reactions.
  - `#5285`: TAKES `HoldsEffects` overlay z-order pinning (note: anchors `BubbleCountWindow.OpenWindows` only, omits `BubbleCountResultWindow.OpenWindows`).
  - `#3524`: TAKES direct lock-card deferral preserving game-owned mercy (`ShowGameMercy`).
  - `#5980`: TAKES `BubbleCountScheduler.RefreshVideosPath()` + Assets Refresh.
  - `#5971`: TAKES Remote preview `LastCorrectAnswer`/`LastAnswer`.
  - `#4280`: TAKES browser media queue handoff.
  - `#5794`: Live Preview Core foundation (prerequisite; `#5800` is docs-only; `#5801` covers other scenes).

## Batch 2 Rows (Verified 2026-11-29)
- **`feat-friends-open-tables`**:
  - `#5489`: TAKES basic Goon offline host (`RegisterGoon`).
  - `#5988`: TAKES Join & FriendNotices pill hover backgrounds.
  - `#5437` / `#5395`: TAKES Launcher Lobby chip seen-state opacity & Social nav badge sync.
  - `#5864`, `#5872`, `#4601`: docs-only blocker notes in `docs/avalonia-parity.html`.
- **`game-dtrh`**:
  - `#5287`: TAKES `DtrhMetaBridge` + `RevealService.Sync`.
  - `#5257`: TAKES `payload-state`, `mute-state`, audio-only `fire-payload`.
  - `#5132`: TAKES 31-event `DtrhBarkRoute`, `sfx`, `vn-speaking`.
  - `#5865`: TAKES `--autoplay-policy=no-user-gesture-required` + dedicated profile.
  - `#5749`: TAKES `OwnedByMainWindow` / restack above panel for `DtrhId`.
  - `#5715`: TAKES `AwarenessAppStateProbe.BlockingSurfaceActive` checking `IsDtrh`.
  - `#5767` (partial overlap): race-only `ccp.mod/` route; does NOT port `DtrhModContent`.
- **`rt-linux-host`**:
  - `#5866` (and `#5229` fallback): TAKES persistent shell storage origin (`ccp-race://game` proxy).
  - `#5128`: TAKES bounded engine sandbox & licence probe helper (`LinuxRaceHost.ProbeEngineAsync`, unwired).
  - `#5789`: TAKES own-media ("My files") & `_server` capture on `StartRaceShell` (note: watch `ccp-race://game` origin compatibility with `#5866`).
  - `#4578`: obsolete duplicate of post-install launch already on `agy/base`.
- **`shell-companion-room`**:
  - `#5715`: TAKES Awareness v2 mouth routing (`AwarenessV2Routing`), speaker/line-source wiring, SMTC/MPRIS/Wayland probes, `AwarenessAppState`.
  - `#5948` (re-cut of `#5329`): TAKES keyword comment external-line report to active v2 arbiter.
  - `#5974`: TAKES Awareness v2 stop-safe cancel (`SilentOnCancel`) and dropping queued awareness speech on stop/panic/exit.
  - `#5359`: TAKES Engine Room `OllamaHost` validation & normalization.
  - `#5983` (`#5775`), `#5897`: docs-only ledger notes; `#3518` superseded by BYO key storage already on `agy/base`.

## Batch 3 Rows (Verified 2026-11-29)
- **`shell-login`**:
  - `#5890`: TAKES top-level `lifetime_points_spent` reconciliation, sync reply `patreon_is_whitelisted`, AND `UpdateAvatarForLevel` (diff broader than title/body).
  - `#5647`: TAKES wallet reconciliation against sent `skill_points` (`sentSp`).
  - `#5259`: TAKES 7 sync reply scalar account flags.
  - `#5230`, `#5914`, `#5929`: TAKE merged-account recovery for Piece by Piece, ArcademyPresence, and TC Save respectively.
  - `#5144`: TAKES 2xx sync reply login-streak pair adopt + in-`try` deferred break settlement (4xx & 2xx parse-fallback remain FREE).
- **`shell-possession`**:
  - `#5987` (supersedes `#5177`): TAKES `MeltEffect` only (`DissolveEffect` remains FREE despite `#5177` branch name).
  - `#5876`: TAKES `XpDrainEffect`.
  - `#5944`: TAKES `DeleteDialogEffect` companion portrait & trash-icon fallback.
  - `#5943` (re-cut of `#5312`): TAKES `StealCardEffect` `IsWindowChrome` guard only (tube flight remains FREE despite branch name).
  - `#5179`: TAKES `PossessionSceneBase` immediate-release foundation (`RailSweepScene`, `TheCountScene`, animated release remain FREE).
- **`shell-sparkle-wallet`**:
  - `#5397` / `#5460`: TAKE wallet pill -> `LaunchPrizeCounter("wallet")`.
  - `#5460` / `#5248`: TAKE boot & `ProfileLoaded` background wallet read.
  - `#5986`: TAKES DEBUG shop preview header wallet balance & tooltip.
  - `#3553`: TAKES Visit door -> Back Room host (`GameWindow.BackRoom`).
- **`shell-webview2-hosts`**:
  - 19 diff-verified open PRs: `#5852`/`#5854` (Home browser WebView2 policy/chrome), `#5905` (`TakeoverFullscreenRetry`/`BrowserFullscreenScreen`), `#5888`, `#5874`, `#5653`, `#4621`, `#4655`, `#4609`/`#4280`, `#4048`, `#3523`, `#5749`, `#5881`, `#5853`, `#5228`, `#5960`, `#5658`, `#5166`, `#5877`.

## Batch 4 Rows (Verified 2026-11-29)
- **`theme-main-window`**:
  - `#5878`: TAKES `CollapsibleCard` outer 15 px pink glow, `BlinkTrainerGradientSlider` 8 px pink thumb glow, AND non-animated combo popup regression test.
- **`views-settings-performance`**:
  - `#5671`: TAKES moving `CmbMotionLevel` to first setting row.
  - `#5161`: TAKES removing `PnlGentlePending IsVisible="False"` wrapper to reveal Gentle Visuals.
  - `#5871` (NOT taking): misleading title says "refresh ambient loops on auto performance changes", but diff asserts `0` gates and adds only a ledger note; `RaiseMotionGateChanged()` remains FREE.
- **`views-tab-graded-intake`**:
  - `#5881`: TAKES Windows native owner-cascade pre-hide veto (`WM_SHOWWINDOW`/`SW_PARENTCLOSING`) + deferred `Web.RepairWindowsRenderVisibility()`.
  - `#5875`: TAKES mod art framing (`ModArtFramingRegistry.SurfaceIntakeStrip`) for `GradedIntakeHeroArtHost`.
  - `#5853`: TAKES Windows WebView2 microphone permission handler + banked-deny repair on `HostedPageSink = true` hosts.
- **`win-bubble-count`**:
  - `#5658`: TAKES `BrowserProcessFailed` handling + shared 2-strike `BrowserVideoSurface.RecordProcessFailure()`.
  - `#5166`: TAKES browser child pointer-click reporting (`{type:'click'}` -> `QueueBubbleRestack()`).
