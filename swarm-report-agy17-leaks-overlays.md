# Swarm Report: agy17-leaks-overlays

Base commit (`agy/base`, `origin/sync/73-linux`): `be9ccf902a08f0beaad164fef369ffb3eee2e085`
Date: 2026-12-06

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s21-leaks-overlays-a | `agy/s21-leaks-overlays-a` | `fd62d1e14706e124c7154ecb6c2614d3a370f785` | done | 12 (`ChaosFieldFxOverlay.cs`, `ChasterBookedPop.cs`, `TakeoverAnnouncerOverlay.cs`, `SpiralOverlay.cs`, `BouncingTextOverlay.cs`, `WhirlpoolOverlay.cs`, `KeywordHighlightOverlay.cs`, `ChaosHudWindow.axaml.cs`, `ChaosSkiaFxOverlay.cs`, `ChaosOverlayWindow.axaml.cs`, `ChaosEffectBannerOverlay.cs`, `OverlayLifetimeLeakTests.cs`; +255/-15 = 270 lines) | `OverlayLifetimeLeakTests`: 11 passed, 0 failed (5 order seeds); 13 regression classes: 107 passed, 0 failed | Fixed all 7 `Views/Overlays` leaks and top 4 `Views/Chaos` leaks; TDD red-to-green and verifier PASS |
| s21-leaks-overlays-b | `agy/s21-leaks-overlays-b` | `4dea0c540e16f3aae00315e4f7d46c6f0b2980af` | partial | 13 (`SeasonRecapWindow.axaml.cs`, `CompanionRoomPreviewWindow.axaml.cs`, `LeashAskWindow.cs`, `DailyQuestCard.axaml.cs`, `FriendsDrawer.cs`, `FriendsRailChip.cs`, `DevicesSettingsSection.axaml.cs`, `DevicesSettingsSection.Voice.cs`, `AwarenessPrivacyView.axaml.cs`, `InboxFlyout.axaml.cs`, `CompanionTranscriptWindow.cs`, `LeashHoldRing.cs`, `OverlayLifetimeLeakTests.cs`; +270/-9 = 279 lines vs `-a`) | `OverlayLifetimeLeakTests`: 21 passed, 0 failed; 14 regression classes: 90 passed, 0 failed | Stacked on `-a`; fixed all 10 `Views/Controls` items (11 types); verifier FAIL on `FriendsDrawer.Unsubscribe()` stale banner state fixed and re-verified PASS; 5 lower-priority `Views/Chaos` direct-close files deferred to stay under 300 lines per branch |

## Skipped rows

None. Both `agy/s21-leaks-overlays-a` and `agy/s21-leaks-overlays-b` were unclaimed on `fork` (`git ls-remote fork 'refs/heads/agy/s21-leaks-overlays*'`), and no open upstream PR on `CC-Labs-it/Conditioning-Control-Panel` fixed these lifetime leaks (PR #6272 only added `StopTimerForTests()` in `ChaosRunHost.cs` and `MandatoryVideoOverlay.Floating` in `TestIsolation.cs`).

## Remaining deferred work (partial status on `s21-leaks-overlays-b`)

All 7 `Views/Overlays` leaks and all 10 actionable `Views/Controls` leaks (11 types) were fixed and verified within the 300-line per-branch cap. Five lower-priority `Views/Chaos` direct-close overlay files (6 types) from the full 214-file audit remain for a follow-up branch if desired:
- `CCP.Avalonia/Views/Chaos/ChaosEStimOverlay.cs` (`ChaosEStimOverlay` and `ChaosEStimGlow`: `_tick`/`_follow` `FrameClock` and static `_active` on direct `Close()`)
- `CCP.Avalonia/Views/Chaos/ChaosGifCascadeOverlay.cs` (`_frames`, `_hideGrace`, static `_active` on direct `Close()`)
- `CCP.Avalonia/Views/Chaos/ChaosVibeTrailOverlay.cs` (`_follow` `DispatcherTimer`, static `_active` on direct `Close()`)
- `CCP.Avalonia/Views/Chaos/ChaosPopText.cs` (remove closed instance from static `Pool` in `OnClosed`)
- `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs` (`IFrameSource.Subscribe` and static window/pool refs on direct `Close()`)

## Tests that already failed on `agy/base`

None observed. Baseline smoke test `LeakedWindowIsolationTests` passed (2 passed, 0 failed) on `be9ccf902a`, and all 27 targeted regression test classes across both branches passed (197 passed, 0 failed).
