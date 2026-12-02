# Testing Conventions for Static Brush Thread Affinity

Recorded on 2026-12-02 against `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.

## Serialisation and Filtered Runs

- Machine has 2 CPUs and 8 GB RAM: serialise every `dotnet build` and `dotnet test` with `flock /tmp/dotnet.lock`.
- Always pass `--disable-build-servers` so `VBCSCompiler` does not inherit the `flock` file descriptor and hold `/tmp/dotnet.lock` idle for 10 minutes (discovered on 2026-12-02 during Row A).
- Always run filtered tests:
  ```bash
  flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~StaticBrushThreadTests"
  ```
- Never run the full `CCP.Avalonia.Tests` suite.

## Why Mutable Static Brushes Poison Renders

In Avalonia 12.2.0, `SolidColorBrush`, `Pen`, `LinearGradientBrush`, `RadialGradientBrush`, and `DashStyle` inherit `AvaloniaObject` and bind to the thread that first constructs them. When a static class initialiser runs on a non-dispatcher thread (e.g. a dedicated `new Thread(...)` or xUnit worker thread), every static mutable brush/pen on that class becomes bound to that non-dispatcher thread. Rendering any control or `DrawingContext` that references those static brushes/pens on `Dispatcher.UIThread` then throws `InvalidOperationException` ("Call from invalid thread").

## Headless Test Structure (`Tests/CCP.Avalonia.Tests/StaticBrushThreadTests.cs`)

Each part adds one headless `[Fact]` test in `StaticBrushThreadTests`:
1. Ensure the headless Avalonia platform is running (`AvaloniaTestDispatcher.Run(ShellTestPlatform.Ensure)`).
2. On a dedicated background `Thread` (not `Dispatcher.UIThread`), read every converted static field for that part via reflection (`BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic`), triggering each class's `.cctor` off the dispatcher thread and collecting every `IBrush` / `IPen` / `Drawing` instance (including elements of `IBrush[]` / `IPen[]` arrays and any static caches like `BubbleOverlay.TintCache`).
3. On `AvaloniaTestDispatcher.Run(...)`, render a live control (e.g. a `Control` / `Window` hosting the real control where cheap to instantiate like `SuperBox`, `SuperCorner`, `ChasterRailChip`, plus a probe `Control` whose `Render(DrawingContext)` draws every collected `IBrush`, `IPen`, and `Drawing`) via `Window.Show()` + `HeadlessRendering.RenderLiveTree(window)` (which commits the composition batch and triggers `Brush.OnReferencedFromCompositor`).
4. Verify TDD red-green: on the START commit before the conversion, the new test must fail with the invalid-thread exception (either during off-thread `.cctor` or during on-dispatcher render); after converting to immutable types, it passes.
5. Check `Tests/CCP.Avalonia.Tests/` for any existing `Assert.IsType<SolidColorBrush>` / `Assert.IsType<Pen>` / `Assert.IsType<LinearGradientBrush>` or concrete casts against the converted controls' brushes/pens (discovered on 2026-12-02 in Row C on `FriendsDrawer.Hover`); widen them to `ISolidColorBrush`/`IPen`/`ILinearGradientBrush` if needed and run those filtered test classes too.
