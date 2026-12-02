# Avalonia 12.2.0 Immutable Brush and Pen API

Verified on 2026-12-02 against `Avalonia 12.2.0` (`Avalonia.Base.dll`, `net10.0`) restored from `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.

## Already Immutable (No Change Needed)

- `Brush.Parse(string)` returns `Avalonia.Media.Immutable.ImmutableSolidColorBrush` (`AvaloniaObject = false`, `IImmutableBrush = true`). Static fields initialised via `Brush.Parse("#...")` are already thread-safe and do not need editing.
- `Brushes.*` (e.g. `Brushes.White`, `Brushes.Transparent`) return `ImmutableSolidColorBrush` (`AvaloniaObject = false`, `IImmutableBrush = true`).
- `DashStyle.Dash` (and other static presets on `DashStyle`) return `ImmutableDashStyle` (`AvaloniaObject = false`).

## Mutable (Must Convert for Static Fields)

- `new SolidColorBrush(...)` and `SolidColorBrush.Parse(...)` return `SolidColorBrush` (`AvaloniaObject = true`).
- `new Pen(...)` returns `Pen` (`AvaloniaObject = true`).
- `new LinearGradientBrush`, `new RadialGradientBrush`, `new ConicGradientBrush` inherit `AvaloniaObject`.
- `new DashStyle(...)` inherits `AvaloniaObject`.

## Exact Immutable Constructors (`using Avalonia.Media.Immutable;`)

- `new ImmutableSolidColorBrush(Color color, double opacity = 1, ImmutableTransform? transform = null)`
- `new ImmutableSolidColorBrush(uint color)`
- `new ImmutablePen(IImmutableBrush? brush, double thickness = 1, ImmutableDashStyle? dashStyle = null, PenLineCap lineCap = PenLineCap.Flat, PenLineJoin lineJoin = PenLineJoin.Miter, double miterLimit = 10)`
- `new ImmutablePen(uint color, double thickness = 1, ImmutableDashStyle? dashStyle = null, PenLineCap lineCap = PenLineCap.Flat, PenLineJoin lineJoin = PenLineJoin.Miter, double miterLimit = 10)`
- `new ImmutableDashStyle(IEnumerable<double>? dashes, double offset)`
- `new ImmutableGradientStop(double offset, Color color)`
- `new ImmutableLinearGradientBrush(IReadOnlyList<ImmutableGradientStop> gradientStops, double opacity = 1, ImmutableTransform? transform = null, RelativePoint? transformOrigin = null, GradientSpreadMethod spreadMethod = GradientSpreadMethod.Pad, RelativePoint? startPoint = null, RelativePoint? endPoint = null)`
- `new ImmutableRadialGradientBrush(IReadOnlyList<ImmutableGradientStop> gradientStops, double opacity = 1, ImmutableTransform? transform = null, RelativePoint? transformOrigin = null, GradientSpreadMethod spreadMethod = GradientSpreadMethod.Pad, RelativePoint? center = null, RelativePoint? gradientOrigin = null, RelativeScalar? radiusX = null, RelativeScalar? radiusY = null, ImmutableTransform? relativeTransform = null)`
- Also 8-arg `ImmutableRadialGradientBrush(..., double radius = 0.5)`.

## Traps to Avoid

1. **GradientStop parameter order is reversed**: mutable `new GradientStop(Color, double offset)` takes `(color, offset)`, while `new ImmutableGradientStop(double offset, Color color)` takes `(offset, color)`.
2. **Avoid `new MutableBrush { ... }.ToImmutable()` in static initialisers**: use direct `new Immutable*` constructors so static `.cctor` execution off the dispatcher thread never allocates an `AvaloniaObject`.
3. **ImmutablePen requires `IImmutableBrush?`**: if a static brush field or helper is passed into `new ImmutablePen(...)`, type the field/helper as `IImmutableBrush` or `IImmutableSolidColorBrush` (both implement `IBrush`), or pass a `new ImmutableSolidColorBrush(...)` directly.
4. **Preserve exact colours, alpha, opacity, thickness, dash styles, line caps, line joins, start/end points, centers, origins, and radii.**
5. **ImmutableRadialGradientBrush overload disambiguation** (discovered on 2026-12-02 in `HouseScenesA.cs`): when omitting optional radius parameters, the 8-arg `double radius = 0.5` overload and the 10-arg `RelativeScalar? radiusX = null, RelativeScalar? radiusY = null` overload can be ambiguous; pass explicit `radiusX: new RelativeScalar(0.5, RelativeUnit.Relative), radiusY: new RelativeScalar(0.5, RelativeUnit.Relative)` (or the exact radius used by the original brush) to disambiguate cleanly.
