# Open PR Checks

Checked on 2026-12-06 against `CC-Labs-it/Conditioning-Control-Panel` open PRs.

## Perf / Alloc PRs
- No open or merged PR on `CC-Labs-it/Conditioning-Control-Panel` targets `s21-perf-overlay-alloc` or per-frame render-loop allocations in always-on overlays (`BubbleOverlay`, `FlashOverlay`, `SpiralOverlay`, `ChaosOverlayWindow`, `TintOverlayWindow`, or sibling overlays).

## Related Open PRs Touching Overlay Files (Avoid Conflicts / Note Conventions)
- **#6292** (`avalonia-port/agy-s20-static-brushes-d`): makes *static* brushes and pens immutable in `BubbleOverlay.cs`, `ChasterBookedPop.cs`, `GazeDebugCursor.cs`, `KnockCard.cs`, `SpeakCueOverlay.cs`. Convention to follow: prefer `ImmutableSolidColorBrush` / `ImmutablePen` for static or cached immutable Avalonia brushes and pens.
- **#6285** (`avalonia-port/agy-s20-static-brushes-b`): same immutable static brush/pen cleanup in HelpLoops and Chaos (`ChaosPopText.cs`, `ChaosToyButtonWindow.cs`, `ChaosWaveTimerWindow.cs`, etc.).
- **#6362** (`avalonia-port/agy-s21-leaks-overlays-a`): releases timers, events, and static refs on close in `SpiralOverlay.cs`, `BouncingTextOverlay.cs`, `ChaosFieldFxOverlay.cs`, `ChaosSkiaFxOverlay.cs`, `WhirlpoolOverlay.cs`, `KeywordHighlightOverlay.cs`, etc.
- **#6294** (`avalonia-port/agy-s19-chaos-spiral-warm`): warms spiral frames at run start in `ChaosRunHost.cs` and `SpiralOverlay.cs`.
- **#6313** (`avalonia-port/agy-s21-sp-bubbles`), **#6290** (`avalonia-port/agy-s19-bubble-missed-bark`): non-render changes in `BubbleOverlay.cs`.
- **#6269** (`avalonia-port/agy-s16-flash-window-fade-ramp`), **#6275** (`avalonia-port/agy-s16-flash-raiseall-shared`), **#6268**, **#6284**: functional FlashOverlay / FlashOverlayWindow changes on `avalonia-port/agy-s12-flash-natasha-roll`.
- **#6304** (`avalonia-port/agy-s19-overlays-screen-refresh`): screen-change refresh in `BouncingTextOverlay.cs`.
- **#6367** (`avalonia-port/agy-s23-sp-chaos-overlayhub`): blindfold screen-busy windows in ChaosOverlayWindow.
