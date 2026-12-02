# Row: `agy/s20-flake-chaos-timing`

## Outcome (2026-12-02)
- Worker (`ff30a69e5a5d9a1dcac0a9265c94fb9d`) completed both Chaos timing flake fixes in `/home/antigravity/worktrees/s20-flake-chaos-timing` on branch `agy/s20-flake-chaos-timing` starting from `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.
- Diff as of `7a63c9ef9`: 5 files changed, 179 insertions(+), 26 deletions(-) (205 lines; under 300-line cap).
- Commits:
  1. `af80c257d` `fix(chaos): make spawn-tick treat test deterministic and stop spawn timer`
  2. `7a63c9ef9` `fix(chaos): step video restack kicks and clear floating state on video close`

## Root Causes Diagnosed (2026-12-02, as of `ab1886865d`)
1. `ChaosRunHostTests.Spawn_ticks_fill_the_field_a_pop_scores_and_panic_clears_it`:
   - Unseeded bonus rolls (`ChaosRunHost.Rng` golden roll, `ChaosBubbleVariants.Rng` darter roll) plus unfiltered first non-null, non-popping bubble selection let a telegraphing darter (`held.Y == y`) or `RainDown` golden (`held.Y > y`) become `held` or `b` (matching and extending PR #5957).
   - Omitted `FreshMeta()` and `BubbleOverlay.Field.Bubbles.Clear()`, leaking `ChaosMeta.State` (private setter, not snapshotted by `TestIsolation`) and leftover `AmbientTrigger` bubbles across test orders.
   - `ChaosRunHost.StopTimerForTests()` stopped `_runTimer` but left `_spawnTimer` (800 ms) running.
2. `ChaosDvdVideoRestackTests.VideoEventsAndFourthPlayingTickRaiseEveryVisibleLogo` (and sibling `VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles`):
   - `MandatoryVideoOverlay.WireChaosTimerStacking` hard-coded `DispatcherTimer.RunOnce(Kick, 60 ms)`, while tests waited with `Task.Delay(120)` and left `BackdropEnabled = true` and live `TopLevelFrameSource` starving the UI dispatcher so `Task.Delay(120)` resumed before `Kick` fired (reproduced 3/3 on baseline).
   - `MandatoryVideoOverlay.ClosePrimary(retire: false)` never reset `Floating = false`, and `TestIsolation` did not snapshot `MandatoryVideoOverlay.Floating`; after a floating video test, `Build(null, false)` skipped `w.Show()` leaving `video.IsVisible == false`.
   - Test did not pin `ChaosDvdOverlay.SpankerRedirect = () => false`.

## Baseline Failures Observed (2026-12-02)
- `ChaosDvdVideoRestackTests.VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles` failed 3/3 on baseline (`Collection: []`, expected `"watch"`), fixed by commit `7a63c9ef9`.
- `ChaosWaveTimerWindowTests.Video_birth_and_click_raise_the_watch_only_in_a_pinned_run` failed once on baseline line 85 (`await Task.Delay(120); Assert.True(raises > 0);`) for the same unstepped 60 ms kick pattern. Out of scope for this row; logged for final report.

## Verification and Push Status (2026-12-02)
- Chaos Timing Verifier (`07d680554c6a597798668ebf5a818916`) verified all code, diff hygiene (205 changed lines, 0 warnings), and Release tests (`ChaosDvdVideoRestackTests` 3/3 x 3 seeds, `MandatoryVideoFloatingTests` 3/3, targeted `ChaosRunHostTests` 3/3 x 3 seeds, full `ChaosRunHostTests` 107/107 on seed 42).
- Verifier caught corrupted `~/.gitconfig` author/committer metadata on commits `af80c257d` and `7a63c9ef9` (JSON 403 error from VM provisioning).
- Rewrote author/committer to `Antigravity <noreply@github.com>` preserving identical tree `1fabfccc029efb1c1f1801ca300af3ad6aff0b67` (`92bf401c3`, `7a06c2bd0`).
- Pushed `agy/s20-flake-chaos-timing` to `fork` at `7a06c2bd0754cce620227d192ee2cc3fb2c335bf` on 2026-12-02.
