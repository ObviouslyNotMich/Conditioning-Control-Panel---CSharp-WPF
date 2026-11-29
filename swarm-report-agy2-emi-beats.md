# Swarm Report: agy2-emi-beats

- Date: 2026-11-29
- Base commit (`agy/base`, `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`
- WPF reference (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-emi-summon-beats` | `agy/s12-emi-summon-beats` | `5ebca3f7bcc05a1271aa710c6168243e5add385f` | done | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSummonBeatsTests.cs`, `docs/avalonia-parity.html` (+185/-4, 189 lines) | `EmiDeskSummonBeatsTests` 11 pass / 0 fail; related EmiDesk 55 pass / 0 fail; `TestIsolationTests` 77 pass / 0 fail | Ported `backSoon`, `weekend`, `bedtimeBroken`, and silent `dismissed` with `_lastDismissUtc`; red proof 5 fail / 6 pass before fix; passed verifier on pass 1. |
| `s12-emi-nudges` | `agy/s12-emi-nudges` | `d345ce1ab8b516bd3da5c9379bf83301f541c02d` | done | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Nudges.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Ring.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskNudgesTests.cs`, `docs/avalonia-parity.html` (+269/-19, 288 lines) | `EmiDeskNudgesTests` 8 pass / 0 fail; combined EmiDesk regression 21 pass / 0 fail | Ported onboarding nudge machine (`StartNudges` 5 s poll, `NudgeQuiet`, `SpeakNudge`/`DrawNudge`, `NoteRingOpened`, `ResetOnboarding` re-arm, dismiss/panic/close teardown); passed verifier pass 2 after fixing `_summonGen` reads in `MaybeAskAboutMuting` and `EmiDeskWindow.Ring.cs:65` citation. |

## Safety and Teardown Red Proofs

For `s12-emi-nudges` (with `StartNudges` and `NoteRingOpened` wired but `StopNudges()` omitted from `Dismiss`, `PanicSilence`, and `win.Closed`):
- `TeardownStopsPollAndCancelsPendingPinNudge(route: "dismiss")`: failed `Assert.False(desk.NudgesArmed)` (`Expected False, Actual True` at `EmiDeskNudgesTests.cs:196`).
- `TeardownStopsPollAndCancelsPendingPinNudge(route: "panic")`: failed `Assert.False(desk.NudgesArmed)` (`Expected False, Actual True` at `EmiDeskNudgesTests.cs:196`).
- `TeardownStopsPollAndCancelsPendingPinNudge(route: "close")`: failed `Assert.False(desk.NudgesArmed)` (`Expected False, Actual True` at `EmiDeskNudgesTests.cs:196`).
- `StopWinsOverQueuedSummonStart(panic: True)` and `StopWinsOverQueuedSummonStart(panic: False)`: failed `Assert.False(desk.NudgesArmed)` (`Expected False, Actual True` at `EmiDeskNudgesTests.cs:225`).

## Skipped Rows

None. Both assigned rows were confirmed untaken via `git ls-remote fork` and verified clear against open PRs `#5889`, `#3956`, `#5276`, `#4645`, and `#4373` (see `lane-wiki/pr-checks.md`).

## Tests That Already Failed on agy/base

None observed. Baseline `EmiDeskSummonBeatsTests` on `agy/base` (`ab1886865dc0654fd70e156242bf79562fd8ac83`) passed 4 / 4 (0 failed, 0 skipped, 8 s). The unfiltered `CCP.Avalonia.Tests` suite was not run per machine resource limits.

## Lane Wiki and Retrospective

The full dated lane wiki (`lane-wiki/index.md`, `setup.md`, `worker-rules.md`, `pr-checks.md`, `row-s12-emi-summon-beats.md`, `row-s12-emi-nudges.md`, and `retro.md`) is committed alongside this report.
