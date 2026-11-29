# Lane Lessons and Gotchas (2026-11-29)

## Use `flock -o /tmp/dotnet.lock` (close-on-exec)
- Discovered on 2026-11-29 during Row 1 (`agy/s12-emi-alive-wave-a`, commit `84833994`).
- Plain `flock /tmp/dotnet.lock dotnet ...` lets the Roslyn `VBCSCompiler` daemon inherit the lock FD and hold `/tmp/dotnet.lock` for its ~10 minute idle keepalive, stalling subsequent builds/tests.
- Always invoke `flock -o /tmp/dotnet.lock dotnet ...` (or pass `-p:UseSharedCompilation=false` if needed) so the lock FD closes on exec and releases immediately when `dotnet` exits.

## Wayland vs X11 cursor speed continuity
- Recorded on 2026-11-29 in Row 1 (`84833994`).
- On Wayland, `_surfacePointer` reports surface-local DIPs (`bodyX = bodyY = 0`), while X11/Win32 reports screen DIPs (`bodyX = body.X / scale`).
- Storing `_aliveLastCursor` relative to `(bodyX, bodyY)` prevents false speed spikes (`> 1.2 DIP/ms`) when switching between Wayland surface-local and global pointer coordinates.

## `AliveUtcNow` clock domain for `NoteAlivePoke`
- Recorded on 2026-11-29 in Row 1 (`84833994`).
- `PetFromClick()` calls `NoteAlivePoke(AliveUtcNow())` instead of `PatClock.GetUtcNow().UtcDateTime` so tests driving `AliveUtcNow` with synthetic timestamps do not get a wall-clock `_lastPokeAt` in the future that suppresses later linger episodes.

## `StartAlive` / `StopAlive` preserves `_apCoolUntil`
- Verified against `origin/main@3e548931` (`ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Alive.cs:155-207`) on 2026-11-29.
- WPF resets `_aliveLastTick`, `_apInside`, `_lingerFrom`, `_lingerStage`, and gaze on restart, while preserving `_apCoolUntil` and `_lastPokeAt` across hide/show.

## Headless `WaylandSurfacePointerOverridesStaleGlobalAndExpiresOnExit` interaction
- Recorded on 2026-11-29 in Row 1 (`84833994`).
- Entering `BodyRoot` now triggers `PerkChain`, which sets `ChainLive == true` and changes subsequent gaze-ease assertions unless the test explicitly clears the chain (`desk.CancelChain()`) before testing no-chain exit ease.

## Synthetic-clock tests vs `FidgetDue` / `StretchDue`
- Recorded on 2026-11-29 in Row 2 (`850aeaf3`).
- `StartGaze()` schedules `FidgetDue` (25-50 s) and `StretchDue` (20-40 min) on `AliveUtcNow()`. Synthetic-clock tests jumping +31 s (e.g. Row 1 approach cooldown test) will randomly fire a fidget unless they pin `desk.FidgetDue = desk.StretchDue = DateTime.MaxValue` after `Show()`.

## `CancelAsk()` arms `HoldActive` via `askIgnored`
- Recorded on 2026-11-29 in Row 2 (`850aeaf3`).
- `ShowAsk()` updates `_glassActivity = DateTime.UtcNow`, and `CancelAsk()` fires `EmiDeskService.Instance.Fire("askIgnored")`, which arms `EmiLineEngine.Instance.HoldActive` for 1400 ms. Tests checking `CanPerk()` or `TryFlipGlassNow()` after `CancelAsk()` must call `EmiLineEngine.Instance.ResetForTests()` and account for the updated `_glassActivity`.

## Avalonia `Tween` does not auto-replace sibling timers like WPF `BeginAnimation`
- Recorded on 2026-11-29 during Row 2 verification (`850aeaf3` -> `7baa674d`).
- In WPF, `WobbleRotate.BeginAnimation(...)` automatically replaces any prior animation on `RotateTransform.AngleProperty`. In Avalonia, sibling 16 ms `Tween` timers (`_wobbleSettle` and `_weightShiftAnim`) run concurrently unless explicitly cancelled; `RunWeightShift()` must call `CancelWobbleSettle()` alongside `CancelWeightShift()`.

## `StopChainForPanic()` skips chain `done` hooks
- Recorded on 2026-11-29 in Row 3 (`121c34c9`).
- Canceling a running chain in `StopChainForPanic()` does not invoke the chain's `done` callback (`() => HideProp()`), so `StopChainForPanic()` must call `HideProp(false)` directly (alongside `CloseGlassForPanic()`) to clear an active prop immediately on panic. Similarly, `RunPropRise(false)` guards `ClearProp()` on `_propKey == null` so a retiring hide tween cannot clear a newly shown prop.
