# Swarm Report: `agy-dares`

- **Base (`agy/base`)**: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`CC-Labs-it/Conditioning-Control-Panel`, branch `sync/73-linux`)
- **Fork remote**: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`
- **Date**: 2026-11-29

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `fix-5935` | `agy/fix-5935` (not pushed) | — (already on `origin/avalonia-port/s19-dares-drawer@06bdb0b15` via `d7533f298`) | `skipped` | 0 new (9 files in PR #5935) | `FriendsDrawerDaresTests \| DareCardTests`: 16/16 passed (`FriendsDrawerDaresTests`: 6/6) | P2 (`DareDebtCard.Present` + real-owner non-modal/panic test) already landed upstream in `d7533f298`; verifier returned `PASS-ALREADY-FIXED`. |
| `fix-5733` | `agy/fix-5733` | `9f5b56d914f9509dde9f58ae7fe53e15403059f9` | `done` | 18 files vs PR merge-base (`+503/-84`, 587 changed lines) | `CCP.Core.Tests` (`DareMeter\|SessionRunnerTests`): 56/56 passed; `CCP.Avalonia.Tests` (`DareMeterHeadTests\|PanicSurfacesTests`): 16/16 passed | Part B ported (`DareMeterHooks`, `DareTaps`, `DareCameraCheck`, `SessionRunner` tap, `DareMeterHead`, `PanicSurfaces` + `LockdownDeactivated` stop, row 218 `ported`); `core-guards.sh` + verifier `PASS`. |

## Safety-Path Red-Before-Fix Proof (`fix-5733`)

Before wiring `SessionRunner` tap, `DareMeterHooks.StopCounting`, `PanicSurfaces` (`"dare-meter"`), `LockdownService.Current.LockdownDeactivated`, and `!CoreSession.IsSessionPaused`, the new TDD tests failed as expected:

1. **Session-finished tap (`CCP.Core.Tests`)**:
   - `SessionRunnerTests.DareSessionTapFiresOnlyOnCompletedSession` — `[FAIL]` `Assert.Equal() Failure: Expected: Medium, Actual: null` (1 failed, 9 passed).
2. **Panic stop, Lockdown-end stop, and paused-session guard (`CCP.Avalonia.Tests`)**:
   - `DareMeterHeadTests.Hooks_count_events_and_AppLive_excludes_paused_session` — `[FAIL]` `Assert.False() Failure: Expected: False, Actual: True`
   - `DareMeterHeadTests.Lockdown_end_stops_dare_meter_counting_and_camera` — `[FAIL]` `Assert.False() Failure: Expected: False, Actual: True`
   - `DareMeterHeadTests.Panic_stops_dare_meter_counting_and_camera` — `[FAIL]` `Assert.False() Failure: Expected: False, Actual: True`
   - Summary: `Failed: 3, Passed: 1, Skipped: 0, Total: 4`.

After wiring, verifier re-ran all targeted Release suites: `CCP.Core.Tests` (`DareMeter|SessionRunnerTests`) **56/56 passed**; `CCP.Avalonia.Tests` (`DareMeterHeadTests|PanicSurfacesTests`) **16/16 passed**.

## Skipped Rows

- **`fix-5935`** (`origin/avalonia-port/s19-dares-drawer@06bdb0b15`, PR #5935): **Skipped — already fixed upstream.** Upstream commit `d7533f298b21be1355a4a503ae9365578c98bbc0` (`fix(dares): strip Pay opens the debt card non-modally, as WPF Present does`) already added `DareDebtCard.Present(Window? owner, DareBet bet)`, switched `FriendsDrawer.Dares.cs:153` from `ShowModal` to `Present`, kept `ShowModal` for the startup ladder only (`DaresLanding.cs:98`), and added the real-owner non-modal + panic-close test `Pay_in_the_strip_opens_the_debt_card_beside_the_main_window_not_over_it`. Verifier independently confirmed full WPF parity (`PASS-ALREADY-FIXED`), so no redundant 0-commit branch was pushed.

## Tests Already Failing on `agy/base`

- None observed in the targeted Dares/Panic/Session suites executed on this lane. (Per machine resource rules, the full `CCP.Avalonia.Tests` suite was not executed.)

## Lane Wiki & Retrospective

- See `lane-wiki/index.md`, `lane-wiki/fix-5935.md`, `lane-wiki/fix-5733.md`, and `lane-wiki/retro.md` (retrospective on Worker `fix-5733`, including the root-cause analysis of `flock /tmp/dotnet.lock` leaking its write-lock fd into detached `VBCSCompiler` daemons).
