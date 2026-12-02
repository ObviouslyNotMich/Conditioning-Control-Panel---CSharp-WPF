# Skia ICustomDrawOperation Fallback Rules

Date: 2026-12-02
Source: Verifier Row 4 review of `agy/s14-ambient-vault-plus` (`4cd670b1dd`).

1. **Render-thread brush safety**: `ICustomDrawOperation.Render(ImmediateDrawingContext)` executes on Avalonia's render/compositor thread. Never allocate `AvaloniaObject`-derived brushes (`RadialGradientBrush`, `SolidColorBrush`, `MakeDot`) inside `Render`; either pre-build `IImmutableBrush` on the UI thread when creating the draw op or construct `ImmutableRadialGradientBrush` / `ImmutableSolidColorBrush` directly.
2. **PushOpacity before PushPreTransform**: `PushOpacity(opacity, Bounds)` evaluates `Bounds` in the current local coordinate space. Wrapping `PushPreTransform` inside `PushOpacity(..., Bounds)` prevents negative local coordinates (centered geometry) from being clipped to `(0, 0, w, h)`.
