# Swarm Report: agy2-flash

Base branch `agy/base` checked out at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`). Open PRs `#5977`, `#5931`, `#5327`, `#3999`, and `#5724` were checked before coding; none implemented Natasha red flash roll or dodge booking.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-flash-natasha-roll` | `agy/s12-flash-natasha-roll` | `e70b900c101e2b496f5fba8fac2db3b6bb93e812` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.Deck.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs`, `docs/avalonia-parity.html` | `FlashNatashaTests` 3/0 (verifier run `FlashNatashaTests\|FlashLuckyTests\|FlashWireTests` 28/0) | Rolls 1-in-10 clickable red flashes with blinking red halo, 4 s draining ring, Flicker Deck exclusion, and `DodgeMinLifetimeMs` floor (286 changed lines; WPF `origin/main` citations checked). |
| `s12-flash-natasha-dodge` | `agy/s12-flash-natasha-dodge` | `863ad3badb50f9ed4d84311b1b738707fb1fa050` | done | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs`, `docs/avalonia-parity.html` | `FlashNatashaTests` 7/0 (verifier run `FlashNatashaTests\|FlashFinishTests\|FlashSharedStageTests\|PanicSurfacesTests` 40/0) | Stacked on `e70b900c10`; flinging red flash opens 3x bounds + 700 ms fade without booking, ring expiry books 5:00 via `NoteAt("natasha", centre, unprompted: true)`, panic/stop/pop cancel booking (250 changed lines). |

## Safety Path Failure Proof (`s12-flash-natasha-dodge`)

1. Pre-fix TDD red run (`FlashNatashaTests`, before production edits): 4 failed, 3 passed. `Natasha_panic_and_stop_before_ring_expiry_cancel_timer_and_book_nothing` failed with `Assert.Single() Failure: The collection was empty` (no dodge timer scheduled).
2. Panic-guard mutation check: temporarily bypassing the panic/up guard in `FlashOverlay.StartNatashaDodge` (`var up = true`) caused `Natasha_panic_and_stop_before_ring_expiry_cancel_timer_and_book_nothing` to fail 1/1 with:
   `Assert.Empty() Failure: Collection was not empty`
   `Collection: [Tuple ("natasha", TabBooking { AppliedSeconds = 300, Refusal = None, Booked = True, Unprompted = True }, ScreenPoint { X = 0.5, Y = 0.5 })]`
   Restoring the guard returned the test to 7/7 passing.

## Skipped Rows

None. Both assigned rows completed, passed independent verification, and pushed cleanly to `fork`.

## Tests Already Failing on `agy/base`

None observed in the filtered suites run for this lane (`FlashNatashaTests`, `FlashLuckyTests`, `FlashWireTests`, `FlashFinishTests`, `FlashSharedStageTests`, `PanicSurfacesTests` all passed 0 failures). Full `CCP.Avalonia.Tests` suite was not run per lane resource rules.
