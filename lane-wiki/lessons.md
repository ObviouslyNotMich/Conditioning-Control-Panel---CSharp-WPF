# Problems and Lessons

## 2026-12-06: `flock /tmp/dotnet.lock` leaked into `VBCSCompiler`
- Source: `worker-a` board message #4 on `agy/s21-perf-overlay-alloc-a`.
- Problem: Running `flock /tmp/dotnet.lock dotnet test ...` passes the open lock file descriptor to the Roslyn `VBCSCompiler` server process, which stays alive for ~10 minutes after `dotnet` exits and holds `/tmp/dotnet.lock` the entire time.
- Fix: Always run `dotnet` under `flock` with `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` and `-p:UseSharedCompilation=false`. This releases the lock immediately on exit and prevents idle compiler servers from consuming RAM on this 2-CPU / 8 GB machine.

## 2026-12-06: Never cache per-window delegates or window references in static fields
- Source: `verifier` review #7 on `agy/s21-perf-overlay-alloc-a` (`13979982e8`), fixed in `fa26045ae4`.
- Problem: Caching `RequestAnimationFrame` callback and window in static fields on `BouncingTextOverlay` kept closed `BouncingTextOverlayWindow` instances alive after `Stop()`.
- Fix: Store per-window/per-control caches as instance fields on the window/control (matching `BubbleOverlayWindow.FrameCallback`), and always `.Clear()` any static scratch `List<T>` containing window/control references at the end of the tick (or in `finally`).

## 2026-12-06: Isolate static clock and settings state in Avalonia headless tests
- Source: `verifier` review #15 on `agy/s21-perf-overlay-alloc-b` (`efa6ad7b63`), fixed in `96035be4ba`.
- Problem: `ChaosOverlayAllocTests` mutated process-wide statics (`CoreSettings.Current`, `BeatLoop.Time`, `FlashOverlay._lastPoolTick`) without `[Collection(RunsAloneCollection.Name)]`, and advancing `FlashOverlay._lastPoolTick` caused `FlickerDeckOverlayTests` to compute a negative `dt` (-16.7 s) and fail on 3 of 5 `CCP_TEST_ORDER_SEED` orderings.
- Fix: Put any headless test touching shared static singletons or clocks in `[Collection(RunsAloneCollection.Name)]`, save and restore private static timestamps in `finally`, clamp elapsed `dt` non-negative (`Math.Clamp(..., 0, 0.1)`), and verify across multiple `CCP_TEST_ORDER_SEED` values with `--no-build`.
