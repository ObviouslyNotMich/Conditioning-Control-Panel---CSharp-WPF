# Row: `agy/s20-flake-ui-timing`

## Outcome (2026-12-02)
- Worker (`c016dd6edafbf2148880a65ef1852d5e`) completed all 4 flake candidates in `/home/antigravity/worktrees/s20-flake-ui-timing` on branch `agy/s20-flake-ui-timing` starting from `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.
- Diff as of `16b7eaea4`: 6 files changed, 43 insertions(+), 13 deletions(-) (56 lines).
- Commits:
  1. `735017f65` `test(possession): cancel glide at a deterministic step instead of a 70 ms timer`
  2. `4edb97d18` `test(tabs): freeze TabClock and compositor clock before ShowTab`
  3. `7ce8498df` `test(flash): await decoded frame and teardown signals in native clip test`
  4. `16b7eaea4` `test(profile): gate Discord copy feedback delay instead of sleeping 1500 ms`

## Root Causes Diagnosed (2026-12-02, as of `ab1886865d`)
- `PossessionGlideTests.CancelledMoveKeepsItsCapturedHome`: wall-clock `new CancellationTokenSource(70)` could expire before `GlidePossessionAsync` entry guard (`AvatarTubeWindow.PossessionGlide.cs:72`), returning early without throwing `OperationCanceledException`. Fixed with `internal Func<TimeSpan, CancellationToken, Task> PossessionStepDelay` seam and deterministic cancellation on step 3.
- `TabTransitionsTests.EntranceRunsOnTheCompositorAndLeavesTheUiThreadIdle`: left `shell.TabClock` on `TimeProvider.System` and froze `CompositorTime` after `ShowTab("quests")`. A >=620 ms stall let `_tabTransitionTimer` call `EndEntrance(settle: false)` via `TabClock`, clearing `EntranceTracks` while leaving the compositor animation running so `RenderAt(1)` read `0.009974` instead of `1`. Fixed by setting `shell.TabClock = new SteppedTime()` and freezing `CompositorTime` before `ShowTab`.
- `FlashClipPlayerTests.NativePlayerDecodesIntoTheWindow`: polled `ReferenceEquals(w.Picture, poster)` for 500 x 10 ms instead of awaiting `VlcFrameSink.Blit` frame presentation and teardown signals, and did not drain `Dispatcher.UIThread.RunJobs()` for `_sink.Free`. Fixed with `TaskCompletionSource` signals wired through `FlashClipPlayer.Create` and `OnDispose`.
- `ProfilePrivacyCompletionTests.FailedDiscordOpenCopiesIdAndRestoresLabelAfter1500Ms`: slept 1000 ms against wall-clock `Task.Delay(1500)` in `DiscordTabView.axaml.cs:442`. Fixed with `internal Func<TimeSpan, Task> CopyFeedbackDelay` seam gated by `TaskCompletionSource`.

## Baseline Failure Discovered (2026-12-02)
- As of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `TabTransitionsTests.HiddenOutgoingTabStillDrawsUntilFadeCleanup` fails deterministically whenever it runs as the first test in a fresh process (e.g. `CCP_TEST_ORDER_SEED=7` or run standalone: `Expected the outgoing magenta page, got 040203`). Passes whenever another `TabTransitionsTests` test runs first. Out of scope for this row; logged for final report.

## Verification and Push Status (2026-12-02)
- UI Timing Verifier (`77a32e42222471a2566cf6df53d3b804`) verified all 4 commits, diff hygiene (56 changed lines, 0 warnings, 0 punctuation violations, WPF parity on 28 ms and 1500 ms delays), and Release tests (`PossessionGlideTests | TabTransitionsTests | FlashClipPlayerTests | ProfilePrivacyCompletionTests`: 44/44 passed across seeds 1, 42, 1337; 6/6 passed on 4 target methods with real LibVLC and 0 skips).
- Verifier caught the same VM-corrupted `~/.gitconfig` author/committer metadata on all 4 commits (`735017f65`, `4edb97d18`, `7ce8498df`, `16b7eaea4`).
- Rewrote author/committer to `Antigravity <noreply@github.com>` preserving identical tree `3de451072fc78bdc1498ad73109ab026c12c10d9` (`23d12242c`, `49b5aff3e`, `d56fb0984`, `50e5de21c`).
- Pushed `agy/s20-flake-ui-timing` to `fork` at `50e5de21c12875305f8f06ac26816ac48b313f92` on 2026-12-02.
