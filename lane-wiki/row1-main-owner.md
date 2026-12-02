# Row 1: s14-webview-main-owner

- On 2026-12-01, implemented and verified `agy/s14-webview-main-owner` at `ff669cb8948bf34112a9515dfb52a98f6946b21b` based on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Diff: 7 files, 294 changed lines (275 insertions, 19 deletions).
- Scope implemented:
  - `IsOwnedByMainWindow` and `AttachMainWindowOwner` for remaining `OwnedByMainWindow` game hosts (`FypId`, `PrizeCounterId`, `GlassroadId`, `"raceclassic"`, `"backroom"`, `"breakout"`, `BreakoutDemoId`, `"goon"`, `"arcademy"`, plus existing `JustDropId`), leaving `"loom"` unowned per `origin/main` `LoomHostService.cs:44-67`. Left `DtrhId`/`PbpId` and X11 restack to PR #5749.
  - `SuspendMainWindowGlue(bool)` wired in `GameWindow.FypGhost.cs` (suspend on ghost enter, resume on exit/refusal).
  - Idempotent `Detach()` wired on both `Closing` and `Closed`; queued visibility repairs and render resyncs check `_glueAttached`, `_closing`, and `_glueSuspended` so panic/close beats queued repairs.
- Tests: 3 new tests fail-proven before fix; 52/52 passed (`JustDropOwnerTests` + `FypPanicLadderTests`).
- Merge note for downstream integration with PR #5749: reconcile `AttachEligibleGameOwner` (`DtrhId`/`PbpId`) with `IsOwnedByMainWindow` and update PR #5749's `breakoutdemo` negative test to `loom` (`BackRoomHostService.cs:372` shares `OwnedByMainWindow = true` with `BreakoutHostService.cs:10`).
