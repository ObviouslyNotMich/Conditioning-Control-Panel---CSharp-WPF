# Lifetime Leak Audit (2026-12-05, `be9ccf902a`)

Audited all 214 `.cs` files across `CCP.Avalonia/Views/Overlays` (56), `CCP.Avalonia/Views/Chaos` (39), and `CCP.Avalonia/Views/Controls` (119) at `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`).

## 1. `CCP.Avalonia/Views/Overlays` (7 leaks)

1. `ChaosFieldFxOverlay.cs` (`ChaosFieldFxOverlay : Window`) - No `OnClosed`; direct `Close()` leaves `FrameClock Clock` ticking/subscribed and static `_active` rooting the closed window.
2. `ChasterBookedPop.cs` (`ChasterBookedPop : Window`) - No `OnClosed`; direct `Close()` leaves `FrameClock _clock` running and static `Live` list holding the closed window forever.
3. `TakeoverAnnouncerOverlay.cs` (`TakeoverAnnouncerWindow : Window`) - No `Closed` handler; direct `Close()` leaves static `_window` holding the closed window.
4. `SpiralOverlay.cs` (`SpiralOverlay` / `SpiralOverlayWindow`) - `StartReconciler(host)` never hooks `host.Closed`, so static `_reconcileTimer` keeps ticking and pinning `host`; `SpiralOverlayWindow` has no `Closed` handler to stop `_timer` and remove itself from `Windows`.
5. `BouncingTextOverlay.cs` (`BouncingTextOverlay`) - `Stop(rebuilding: false)` never clears static `_host` and `Start` never hooks `host.Closed`, permanently pinning closed host `Window`.
6. `WhirlpoolOverlay.cs` (`WhirlpoolOverlay`) - `Set(false)` and `Halt()` never clear static `Window[] _raisedOver`, pinning closed `TintOverlayWindow`/`SpiralOverlayWindow` instances.
7. `KeywordHighlightOverlay.cs` (`KeywordHighlightOverlay`) - Highlight `Window`s have no `Closed` handler; direct `Close()` leaves window in static `Windows` dict and keeps `CoreSettings.Service.CurrentReplaced` + `_settings.PropertyChanged` subscribed.

## 2. `CCP.Avalonia/Views/Chaos` (9 files / 10 types)

1. `ChaosHudWindow.axaml.cs` (`ChaosHudWindow : Window`) - Anonymous lambda on `state.PropertyChanged` never unsubscribed on `Closed`; pins closed window and restarts `_streakJitterTimer` if `state.Combo >= 10` after close.
2. `ChaosSkiaFxOverlay.cs` (`ChaosSkiaFxOverlay : Window`) - No `OnClosed`; direct `Close()` leaks `Screens.Changed`, `IFrameSource.Subscribe`, `_hideTimer`, and static `Active`.
3. `ChaosOverlayWindow.axaml.cs` (`ChaosOverlayWindow : Window`) - Local `DispatcherTimer`s `pbTimer` (900 ms) and tally `timer` (33 ms) in `ShowResults`/`AnimateScoreTally` not stored or stopped in `OnClosed`.
4. `ChaosEffectBannerOverlay.cs` (`ChaosEffectBannerOverlay : Window`) - No `OnClosed`; direct `Close()` leaks `_frames` (`FrameClock`) and static `_active`.
5. `ChaosEStimOverlay.cs` (`ChaosEStimOverlay : Window`, `ChaosEStimGlow : Window`) - No `OnClosed`; direct `Close()` leaks `_tick`/`_follow` (`FrameClock`) and static `_active`.
6. `ChaosGifCascadeOverlay.cs` (`ChaosGifCascadeOverlay : Window`) - No `OnClosed`; direct `Close()` leaks `_frames` (`FrameClock`), `_hideGrace` (`DispatcherTimer`), and static `_active`.
7. `ChaosVibeTrailOverlay.cs` (`ChaosVibeTrailOverlay : Window`) - No `OnClosed`; direct `Close()` leaks `_follow` (`DispatcherTimer`) and static `_active`.
8. `ChaosPopText.cs` (`ChaosPopText : Window`) - `OnClosed` stops `_beat` but never removes `this` from static `Pool` (`_all` / `_free`).
9. `ChaosDvdOverlay.cs` (`ChaosDvdOverlay`) - `NewWindow()` attaches no `Closed` handler; direct `Close()` leaks `IFrameSource.Subscribe` and static window/pool references.

## 3. `CCP.Avalonia/Views/Controls` (10 actionable leaks)

1. `SeasonRecapWindow.axaml.cs` (`SeasonRecapWindow : Window`) - `Closed` never stops `_statusTimer` (8 s) and never detaches `_card`, leaving `SeasonRecapCard`'s `CoreMods.ModChanged`, `_foilTimer` (16 ms), `_countTimer`, and `_ambient` animations alive forever.
2. `Companion/CompanionRoomPreviewWindow.axaml.cs` (`CompanionRoomPreviewWindow : Window`) - No `Closed` handler to detach `Room` (`Content = null`), leaving child zones subscribed to `AccountSeed.*`, `CoreMods.ModChanged`, `CompanionCore.*`, `CoreSettings.Service.CurrentReplaced`, and `AwarenessPrivacyView` timers ticking forever.
3. `Leash/LeashAskWindow.cs` (`LeashAskWindow : Window`) - `Closed` never detaches `Body`/`Content`, leaving `LeashAskCard._readTimer` (100 ms) ticking forever if closed before read delay finishes.
4. `DailyQuestCard.axaml.cs` (`DailyQuestCard : UserControl`) - `FrameClock _clock` never stopped on `OnDetachedFromVisualTree`.
5. `FriendsDrawer.cs` (+ `.Tables.cs`, `.Feed.cs`, `.Link.cs`) & `FriendsRailChip.cs` - Missing `OnDetachedFromVisualTree` cleanup; `_linkNoteTimer` (4 s), `_copyReset`, `_resultTimers`, `_feedLive.Changed`, `_tablesTimer`, `GoonOpenTables.Changed`, `_svc.SnapshotChanged`, `_svc.SentTrailsChanged` leak on detach; `Unsubscribe()` misses `FeedFolded()` and neither `OnClosed()` nor `Unsubscribe()` stops `_linkNoteTimer` or disposes `_copyReset`/`_resultTimers`.
6. `AppSettings/DevicesSettingsSection.axaml.cs` (& `.Voice.cs`) - Key capture handlers (`TopLevel` `KeyDown` + `Window.Deactivated`) not cancelled on `OnDetachedFromVisualTree`, pinning the control and leaving `MainShellWindow.CapturingPanicKey`/`CapturingPauseKey` stuck `true`.
7. `Companion/AwarenessPrivacyView.axaml.cs` (`AwarenessPrivacyView : UserControl`) - `_refresh` (1500 ms) and `_blink` (600 ms) timers stopped only in `Unloaded`, not `OnDetachedFromVisualTree`.
8. `InboxFlyout.axaml.cs` (`InboxFlyout : UserControl`) - `StartupLadder.Inbox.Items.CollectionChanged` unsubscribed only in `Unloaded`, not `OnDetachedFromVisualTree`.
9. `Companion/CompanionTranscriptWindow.cs` (`CompanionTranscriptWindow : Window`) - Static `LastShown` never cleared on `Closed`.
10. `Leash/LeashHoldRing.cs` (`LeashHoldRing : Window`) - Static `_open` never cleared on `Closed`.

## Branch Plan (strictly < 300 changed lines per branch)

- **`agy/s21-leaks-overlays-a`** (START `origin/sync/73-linux`): `Views/Overlays` (all 7) + highest-impact `Views/Chaos` (`ChaosHudWindow`, `ChaosSkiaFxOverlay`, `ChaosOverlayWindow`, plus additional Chaos overlays if total diff stays under ~285 lines).
- **`agy/s21-leaks-overlays-b`** (START `agy/s21-leaks-overlays-a`): `Views/Controls` lifetime leaks (prioritizing timers & event subscriptions: `SeasonRecapWindow`, `CompanionRoomPreviewWindow`, `LeashAskWindow`, `DailyQuestCard`, `FriendsDrawer`, `DevicesSettingsSection`, `AwarenessPrivacyView`, `InboxFlyout`, `CompanionTranscriptWindow`, `LeashHoldRing`, plus any remaining `Views/Chaos` if under ~285 lines).
