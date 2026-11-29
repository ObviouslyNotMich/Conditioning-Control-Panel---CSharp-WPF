# Row 2: s12-flash-natasha-dodge (2026-11-29)

- Branch: `agy/s12-flash-natasha-dodge` (pushed to `fork` at `863ad3badb50f9ed4d84311b1b738707fb1fa050`, stacked on Row 1 `e70b900c101e2b496f5fba8fac2db3b6bb93e812`).
- Diff stat (`e70b900c10..863ad3badb`): `4 files changed, 230 insertions(+), 20 deletions(-)` (250 changed lines).
- Files: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs`, `docs/avalonia-parity.html` (line 515).
- Verification: Verifier `PASS` on first try (0 blocking findings); filtered tests `FlashNatashaTests|FlashFinishTests|FlashSharedStageTests|PanicSurfacesTests` 40/40 passed.

## Behaviors Ported (verified against `origin/main` `3e548931e`)

- Fling-as-dodge (`FlashService.cs:3158-3167,6016`): flinging a red flash marks `NatashaDodged`, hides the dodge ring, expands physical-px monitor bounds 3x centered on monitor, schedules a 700 ms fade via `ExpireAfter(700)`, blocks `BoostLifetime`/`SetVoiceLifetime` extension, and books nothing.
- Ring-expiry booking (`FlashService.cs:2171,3176-3200`): `StartNatashaDodge` schedules a one-shot `HostedTimer` for `Math.Max(1, remainingMs)`; on expiry it hides the ring, checks `NatashasFavourite.DodgeBooks(up, w.NatashaDodged)`, and books 5:00 via `ChasterHead.Service?.NoteAt("natasha", centrePx, unprompted: true)` using live physical-px `Active` rect.
- Safety-adjacent panic/stop cancellation: `w.Closed` disposes the dodge timer, and the callback checks `!_closed`, `_generation`, `FlashOwner.IsCancellationRequested`, `Active` membership, and `!IsFadingOut` so `PanicSurfaces` (`"flash"` -> `CloseAll(false)`), `StopOwned`, and `Pop` win over queued or pending dodge timers. Fail-proven by mutation (`var up = true` failed `Natasha_panic_and_stop_before_ring_expiry_cancel_timer_and_book_nothing` with an unwanted 300 s booking).

Related: [row1-natasha-roll.md](row1-natasha-roll.md), [retro.md](retro.md).
