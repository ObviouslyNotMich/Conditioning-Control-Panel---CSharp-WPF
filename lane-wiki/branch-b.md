# Branch B: `agy/s21-leaks-overlays-b` (2026-12-06)

- Base: `agy/s21-leaks-overlays-a` (`fd62d1e14706e124c7154ecb6c2614d3a370f785`)
- Commit: `4dea0c540e16f3aae00315e4f7d46c6f0b2980af` (pushed to `fork/agy/s21-leaks-overlays-b`)
- Worker: `worker-leaks-b` (`a192167b615d016800babbe2c5b4234c`)
- Verifier: `verifier-b` (`2d1821959c963e8550da44cae4f1bd8f`) - FAIL on first commit `e72a562924` (board #14), PASS on amended commit `4dea0c540e` (board #18)
- Diff stat (`agy/s21-leaks-overlays-a..HEAD`): `13 files changed, 270 insertions(+), 9 deletions(-)` (279 total changed lines, < 300)
- Fixed types (10 items / 11 types across `Views/Controls`):
  1. `SeasonRecapWindow` (stop `_statusTimer`, detach `PART_CardHost.Child` on `Closed`)
  2. `CompanionRoomPreviewWindow` (detach `Content` on `Closed`)
  3. `LeashAskWindow` (detach `Content` on `Closed` so `LeashAskCard._readTimer` stops)
  4. `DailyQuestCard` (stop `_clock` on `OnDetachedFromVisualTree`)
  5. `FriendsDrawer` & `FriendsRailChip` (close/unsubscribe on detach, call `FeedFolded()`, stop `_linkNoteTimer`, dispose `_copyReset` & `_resultTimers`, clear `_linkNoteText`, `_linkNote`, and `_results`)
  6. `DevicesSettingsSection` (+ `.Voice.cs`) (cancel active panic, pause, and PTT key captures on `OnDetachedFromVisualTree`)
  7. `AwarenessPrivacyView` (stop `_blink` & `_refresh`, disarm wipe, unobserve VM on `OnDetachedFromVisualTree`; re-observe on attach)
  8. `InboxFlyout` (unsubscribe `CollectionChanged` & clear `ItemsInbox.ItemsSource` on `OnDetachedFromVisualTree`, restoring on attach)
  9. `CompanionTranscriptWindow` (clear static `LastShown` on `OnClosed`)
  10. `LeashHoldRing` (clear static `_open` on `OnClosed`)
- Deferred `Views/Chaos` (5 files / 6 types, budget reached 279/300): `ChaosEStimOverlay`/`ChaosEStimGlow`, `ChaosGifCascadeOverlay`, `ChaosVibeTrailOverlay`, `ChaosPopText`, `ChaosDvdOverlay`
- Tests: `OverlayLifetimeLeakTests` 21/21 passed (10/10 new tests verified red->green); 14 regression classes 90/90 passed; post-fixup re-run 45/45 passed.
- Verifier catch (#14): `FriendsDrawer.Unsubscribe()` stopped `_linkNoteTimer` and `_resultTimers` without clearing `_linkNoteText`/`_results`, which would have left stale banners stuck forever on reopen. Fixed in `4dea0c540e` with a regression assertion.
