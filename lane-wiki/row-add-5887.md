# Row `add-5887` (PR #5887 — `feat-video`)

- Date: 2026-11-29
- Status: **partial** (verified PASS, pushed `agy/add-5887`; Test button stuck-interaction-queue force-reset + 10-language prompt keys ported cleanly; #5091 browser minimum fill / short-clip loop blocked on #5342/#5336 prerequisites absent from `origin/port/7.2` and 600-line budget)
- START ref: `origin/avalonia-port/cloud-r72-s12-feat-video-1` (`f6ab84ed331f9a51dd560b6f5a01da3d6e97f5cf`)
- Pushed commit: `140f092987df1d8321c8383ce64cb1f3cda696e0` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@140f09298`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Diff vs merge-base: `22 files changed, 566 insertions(+), 33 deletions(-)` (599 changed lines, under ~600 budget)

## Key Decisions (2026-11-29)
- Preserved PR #5887's floating reveal implementation untouched.
- Ported from `769799a8d..fork/agy/feat-video-views`:
  - `MandatoryVideoScheduler.TryFloatingTestTrigger()` (WPF `VideoService.FloatingInstances.cs:882-904`).
  - `MandatoryVideoOverlay.CloseMessages()`.
  - `LockCardWindow.HasPendingInteraction`, `FirstPendingInteractionName`, `ActiveInteractionName`, `ForceResetInteractionQueue` (preserving Lockdown and strict LockCards).
  - `VideoFeatureControl.ConfirmForTestAsync` (tracked in `VideoFeatureControl.TestErrors` so `PanicSurfaces["video-test-error"]` dismisses it on panic), `ForceResetVideoAndInteractions` (preserving Lockdown / `BubbleCountStrictLock`), `TestVideoAsync` (guarding prompt on `TopLevel.GetTopLevel(this) is Window promptOwner` so unhosted `VideoFeatureControl` still passes `BubbleCountQueueTests.VideoTestNowWaitsForTheBubbleRound`, fixing a fork regression).
  - 10-language localization keys `title_please_wait` and `msg_another_interaction_in_progress_0` across `de/en/es/fr/it/ja/ko/pt-BR/ru/zh-CN`.
- Omitted browser minimum fill / short-clip loop (#5091): confirmed `AppSettings.MandatoryVideoLoopShortClips`, `AppSettings.MandatoryVideoFillShortWithOthers`, `VideoMinLoop.cs`, and `VideoMinFill.cs` (#5342/#5336) are absent on `origin/port/7.2@8e67dba1da`, and `MandatoryVideoOverlay.cs:951-955` already arms `SafetyDeadline.Arm(Now, _playback.Length / 1000.0)` once `_playback.Length > 0`. Adding #5091 + prerequisites would exceed ~835 changed lines (far over 600).
- Tests verified (2026-11-29): 23/23 C# (`VideoFeatureCompletionTests|BubbleCountQueueTests.VideoTestNowWaitsForTheBubbleRound|VideoFeatureLeftoverTests.A_Test_click_that_throws_tells_the_user|FloatingVideoRevealTests`), 11/11 Node (`BrowserVideoScript.test.mjs`), `.github/scripts/core-guards.sh` passed; red-before-green confirmed.
- Ledger: `docs/avalonia-parity.html` line 532 (`feat-video`) updated only; status kept `stub`.
