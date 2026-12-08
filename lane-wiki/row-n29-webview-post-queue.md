# Row N29: Chaos WebView Message Post Queue

- Date: 2026-12-08
- Branch: `agy/1208-webview-post-queue` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`)
- Commit: `a0741950e50948598552dd79845a64213baa5664`
- Status: done, verified by `verifier` (board #13), pushed to `fork` (`refs/heads/agy/1208-webview-post-queue`).

## Changes (as of `a0741950e5`)
- `CCP.Avalonia/Views/Games/GameWindow.cs` (+49 / -4): added `_pendingPosts` queue so `Post()` holds wire delivery (`Web.PostJsonAsync` / `RaceShell.Send`) until `IsReady` is true, flushes FIFO in `IsReady`'s setter (`FlushPendingPosts()`) before per-game `ready` init runs (covering `GameWindow.Race.cs` without touching it), and clears on `IsReady = false`, `Closing`, `Closed`, and `CloseAllForPanic()` with `_closing` blocking late `IsReady = true` or flushes. Added `PostNow()` for WPF direct-core bypasses. Left `ccp.content` out.
- `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs` (+2 / -2): used `PostNow()` for early `init` and own-media frames matching WPF.
- `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs` (+2 / -2): used `PostNow()` for pictures feed matching WPF.
- `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs` (+3 / -3): used `PostNow()` for `caps`, `assets`, and `haptics-changed` matching WPF.
- `Tests/CCP.Avalonia.Tests/GameWindowPostQueueTests.cs` (+136): 3 headless tests proving FIFO hold/flush on ready and clear-and-suppress on close and panic.

## WPF Spec Citations (checked on `origin/main`)
- `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:201, 249-250, 801-812, 1724-1728, 1754-1762, 1784`
- `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:321, 335, 352, 358-364`
- `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:23-25, 185-199`
- `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.OwnMedia.cs:31`
- `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.Pictures.cs:140`

## Verification
- Worker red-before-fix (board #11): 3 failed, 0 passed (`PostsBeforeReady_AreHeldAndFlushedFifoOnceReady`, `CloseBeforeReady_ClearsQueuedPosts_AndLateReadyDoesNotFlush`, `PanicBeforeReady_ClearsQueuedPosts_AndLateReadyDoesNotFlush`).
- Verifier green run (board #13): 30 passed, 0 failed, 0 skipped (`GameWindowPostQueueTests` + `JustDropHostBridgeTests` + `GameWindowTests.EveryHostedGame_EarlyReadyBoots`).
- Diff size: 203 changed lines (under 300 limit); `GameWindow.Race.cs`, `docs/avalonia-parity.html`, `ConditioningControlPanel/`, and `.agents/` untouched.
