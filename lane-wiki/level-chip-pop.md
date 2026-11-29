# Row Decision: s12-leash-level-chip-pop (2026-11-29)

- Commit: `ceb4cbed07ffc750b2957f8214e5c0d597f9ad58` on branch `agy/s12-leash-level-chip-pop` (from `origin/sync/73-linux` at `ab1886865d`).
- WPF reference on `origin/main`: `ConditioningControlPanel/Controls/Leash/LeashAskCard.cs:231-239` (`SetLevel` pops `:on` chips when `(int)level > (int)_level`) and `ConditioningControlPanel/Controls/Leash/LeashFx.cs:68-73,135-147` (scale peak `1 + 0.18 * k`, 100 ms QuadraticEase EaseOut, 260 ms ElasticEase(1, 4) settle).
- Reuse: `LeashAskCard` reuses `FriendsDrawer.FeedMotionAmount`, `RenderProof.Rendering`, `BeatLoop` (owned by `_allowed` `WrapPanel` so it does not collide with `LeashAskWindow._thud` owned by `Body`), and `EmiTossRules.ElasticOut`.
- Linux test clock pitfall: `TimeProvider.TimestampFrequency` is 1 GHz on Linux (`Stopwatch.Frequency`) vs 10 MHz on Windows, so custom `BeatLoop.Time` test clocks must scale milliseconds by `TimestampFrequency / 1000.0` rather than `TimeSpan.TicksPerMillisecond`.
- On 2026-11-29, verifier (`eb6246440947f144e098924e6bb73d95`) returned ACCEPT (`LeashAskLevelChipPopTests` 5/5 pass) and coordinator pushed `ceb4cbed07ffc750b2957f8214e5c0d597f9ad58` to `fork/agy/s12-leash-level-chip-pop`.
