# Row 4: s14-lobby-tierlock-hold

Date: 2026-12-01
Status: done (verified PASS, pushed)

## Metadata
- Branch: `agy/s14-lobby-tierlock-hold`
- START ref: `origin/avalonia-port/agy-s12-billboard-live-card` (`57257b916119412df15af59fbc72702b9c25f445`, PR #6018 head)
- Commit SHA: `630792170577be20d5fbf5976a9332ae38a975ba`
- Diff stat vs START: 3 files changed, 153 insertions(+), 16 deletions(-) (169 lines)

## What Changed
- `CCP.Core/Services/Lobby/LobbyPoll.cs`: Ported 30-minute `TierLockHold` race tier-refusal cache (`SafeRace()`, `_raceLocked`, `_raceLockedUntilMs`, cleared on first full `Watch()`), added `IsWatched` and `CurrentInterval`, aligned `OnTick()` stop when `!IsWatched`, and unified watcher/disposal/last-round/refusal state under the existing `_gate` lock. Confirmed `WatchBadge()` and `LobbyPollPlan` (`CCP.Core/Services/Lobby/LobbyModel.cs:13-39`) match WPF.
- `Tests/CCP.Core.Tests/LobbyPollTests.cs`: Ported WPF `LobbyPaceTests.cs:13-110` cases (5 new tests covering `TierLockHold`, full-watch hold clear, second-watcher non-reset, and badge/failure pace).
- `docs/avalonia-parity.html`: Appended row 4 note to PR #6018's existing `shell-dashboard-billboard` row (status unchanged, not verified).

## WPF Spec Citations (origin/main)
- `ConditioningControlPanel/Services/Lobby/LobbyService.cs:17-43,60-69,85-155,205-215,235-252`
- `Tests/ConditioningControlPanel.Tests/LobbyPaceTests.cs:13-110`

## Tests
- Pre-fix red: 2 failed, 11 passed (`RaceTierRefusalIsHeldForTierLockHoldThenReasked`, `OpeningFullWatchClearsRaceTierLockHold`).
- Post-fix green (worker and verifier): `LobbyPollTests` 13 passed, 0 failed, 0 skipped.
