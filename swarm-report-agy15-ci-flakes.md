# Swarm Report: `agy15-ci-flakes`

Base ref: `sync/73-linux` (`agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83`, "Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door").
Date: 2026-12-02.

## Row Summary

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | one line of notes |
| --- | --- | --- | --- | --- | --- | --- |
| s20-flake-chaos-timing | `agy/s20-flake-chaos-timing` | `7a06c2bd0754cce620227d192ee2cc3fb2c335bf` | done | `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/TestIsolation.cs`, `Tests/CCP.Avalonia.Tests/ChaosRunHostTests.cs`, `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs` (5 files, 179+/26-) | `ChaosDvdVideoRestackTests`: 3/3 passed x 5 worker seeds + 3 verifier seeds (0 failed); `ChaosRunHostTests`: 107/107 passed x 5 worker seeds + verifier seed 42 (0 failed); `MandatoryVideoFloatingTests`: 3/3 passed (0 failed); targeted 6 tests x 5 repeats: 6/6 passed each | Stopped `_spawnTimer` in `StopTimerForTests`, seeded RNGs + isolated `ChaosMeta`/field bubbles + treat selection, added `MandatoryVideoOverlay.ScheduleChaosRestack` and `Floating` reset/snapshot; 2 commits (`92bf401c3`, `7a06c2bd0`). |
| s20-flake-ui-timing | `agy/s20-flake-ui-timing` | `50e5de21c12875305f8f06ac26816ac48b313f92` | done | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.PossessionGlide.cs`, `CCP.Avalonia/Views/Tabs/DiscordTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/PossessionGlideTests.cs`, `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs`, `Tests/CCP.Avalonia.Tests/FlashClipPlayerTests.cs`, `Tests/CCP.Avalonia.Tests/ProfilePrivacyCompletionTests.cs` (6 files, 43+/13-) | `PossessionGlideTests`: 7/7 passed x 6 seeds; `TabTransitionsTests`: 19/19 passed on default and seeds 1, 42, 1337, 99999 (18/19 on seed 7 due to baseline first-test failure below); `FlashClipPlayerTests`: 10/10 passed x 6 seeds (real LibVLC, 0 skipped); `ProfilePrivacyCompletionTests`: 8/8 passed x 6 seeds; verifier combined 4 classes: 44/44 passed on seeds 1, 42, 1337; 4 target tests: 6/6 passed x 4 runs | One commit per candidate (`23d12242c`, `49b5aff3e`, `d56fb0984`, `50e5de21c`): added `PossessionStepDelay` and `CopyFeedbackDelay` seams, froze `TabClock` and `CompositorTime` before `ShowTab`, awaited LibVLC frame/teardown signals and drained UI dispatcher. |

## Skipped Rows

None. Both assigned rows were verified untaken on `fork` and not already solved by open upstream PRs (PR #5957 only addressed the darter/golden filter in `ChaosRunHostTests.cs` on `port/7.2` without fixing `_spawnTimer`, `ChaosMeta` isolation, or `ChaosDvdVideoRestackTests.cs`).

## Tests That Already Failed on `agy/base` (`ab1886865d`)

1. `TabTransitionsTests.HiddenOutgoingTabStillDrawsUntilFadeCleanup` (`Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs:329`): fails deterministically whenever it executes as the first test in a fresh process (observed on `CCP_TEST_ORDER_SEED=7` and when run standalone: `Expected the outgoing magenta page, got 040203`), and passes whenever another `TabTransitionsTests` test runs earlier in the same process. Left untouched as out of scope for `s20-flake-ui-timing`.
2. `ChaosDvdVideoRestackTests.VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles` (`Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs:173`): failed 3/3 times on `agy/base` (`Collection: []`, expected `"watch"`) due to UI-thread render starvation against `Task.Delay(120)` and the unstepped 60 ms restack timer. Fixed as part of `agy/s20-flake-chaos-timing` (`7a06c2bd0`).
3. `ChaosWaveTimerWindowTests.Video_birth_and_click_raise_the_watch_only_in_a_pinned_run` (`Tests/CCP.Avalonia.Tests/ChaosWaveTimerWindowTests.cs:85`): failed once during baseline caller sanity checks (`await Task.Delay(120); Assert.True(raises > 0);`) from the same unstepped 60 ms kick pattern. Left out of scope for this lane; it can reuse `MandatoryVideoOverlay.ScheduleChaosRestack` in a follow-up.
