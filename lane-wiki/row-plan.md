# Lane Row Plan (2026-11-29)

Base commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`, local branch `agy/base`).

## Open PR Overlap Check (2026-11-29)

Checked open PRs `#5977`, `#5931`, `#5327`, `#3999`, `#5724` via `gh pr view` and `gh pr diff` (excluding `docs/`):
- `#5977` (`avalonia-port/agy-feat-flash`): decode cap / source guard / off-thread decodes. No Natasha roll/dodge code.
- `#5931` (`avalonia-port/s20-tc-media`): T&C pictures. No Natasha roll/dodge code.
- `#5327` (`avalonia-port/row8-feat-subliminal--subliminal-unified-stage-cards`): subliminal unified stage. No Natasha roll/dodge code.
- `#3999` (`avalonia-port/cloud-r72-row3-feat-flash`): animated scheduled flash images; leaves `natasha: false`.
- `#5724` (`avalonia-port/cloud-r72-s10-feat-flash-1`): avatar burst announcements; comment mentions Natasha as unported.

None of the five PRs implement Natasha red flash roll or dodge booking.

## Rows (in order)

1. `s12-flash-natasha-roll`
   - START: `sync/73-linux` (`ab1886865d`)
   - Push: `agy/s12-flash-natasha-roll`
   - Scope: Natasha red flash roll (~1 in 10 clickable flashes when `ChasterFlashDodge` is on and Natasha can be booked; excluding hydra, remix, preview), blinking red halo, 4 s draining dodge ring, lifetime raised to `DodgeMinLifetimeMs`.
   - WPF spec: `ConditioningControlPanel/Services/Flash/FlashService.cs:1872-1890,1928-1932,1989,2042-2046,2846-2863`.
   - Avalonia targets: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`.

2. `s12-flash-natasha-dodge`
   - START: stacked on `agy/s12-flash-natasha-roll` if Row 1 is pushed (otherwise `sync/73-linux`).
   - Push: `agy/s12-flash-natasha-dodge`
   - Scope: Natasha dodge result (fling counts as dodge: walls open, 700 ms fade, nothing booked; ring expiry while up & not dodged/popped books 5:00 via Chaster `NoteAt("natasha", centre, unprompted:true)`). Safety-adjacent path: panic before ring runs out books nothing, with a test.
   - WPF spec: `ConditioningControlPanel/Services/Flash/FlashService.cs:2162-2164,2801-2843`.
   - Avalonia target: `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`.
