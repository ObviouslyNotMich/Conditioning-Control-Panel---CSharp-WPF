# Retrospective: Row A Worker Session (agy/s20-static-brushes-a)

Date: 2026-12-02
Target session: Row A Worker (`conversationId: 1adf6304120f32e3b1bf07bd3a3e4ad5`, commit `dcdc122580d27ab0ae3c84d51598775fa6f74b3a` on `agy/s20-static-brushes-a`).
Primary sources: task logs `task-32.log`, `task-50.log`, `task-62.log`, `task-70.log`, `task-86.log`, `task-96.log`, `task-103.log`, `task-114.log`, `CCP.Avalonia/CCP.Avalonia.csproj`, `.github/workflows/build.yml`, and `CLAUDE.md` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`.

Row A took 55 minutes (12:19 to 13:14 UTC), roughly 3x longer than Rows B through E (16 to 23 minutes each). Findings below are ordered by severity.

## 1. Tool Economy: `flock /tmp/dotnet.lock` Held by `VBCSCompiler` (High)

- **Evidence:** Three consecutive `dotnet test` invocations in Row A waited almost exactly 10 minutes each (`task-32` 12:30 -> `task-50` 12:40 -> `task-62` 12:51 -> `task-86` 13:02), burning roughly 30 minutes idle. `dotnet` spawns `VBCSCompiler` as a detached build server that inherits open file descriptors, including the `flock` descriptor on `/tmp/dotnet.lock`, and keeps it open for its 10-minute server idle timeout.
- **What worked once fixed:** Passing `--disable-build-servers` (recorded on 2026-12-02 in `testing-conventions.md`) eliminated every lock stall on Rows B, C, D, and E.
- **Recommended environment improvement:** Always include `--disable-build-servers` (or `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1` plus `--disable-build-servers`) in lane briefs and any shared `flock` wrapper script, or run `flock` with `-o` (`--close`, which closes the lock fd before exec so child daemons cannot inherit it).

## 2. Automated Checks: No Mechanical Guardrail for Static `AvaloniaObject` Fields (High)

- **Evidence:** As of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, neither `CCP.Avalonia/CCP.Avalonia.csproj` nor `.github/workflows/build.yml` runs a Roslyn analyzer or reflection guard banning mutable static `AvaloniaObject` fields (`SolidColorBrush`, `Pen`, `LinearGradientBrush`, `RadialGradientBrush`, `DashStyle`, `StreamGeometry`, `DrawingGroup`). In Row A, `WheelArtView` failed twice after all brushes were fixed (`task-86` on `DrawingGroup`/`GeometryDrawing.get_Pen()`, then `task-103` on `StreamGeometry.get_Transform()`), and Row B hit the same pattern in `IntensityRampLoop` (`ClimbCurve`/`FallCurve`).
- **Recommended environment improvement:** Because this is a mechanical rule (static fields of types assignable to `AvaloniaObject` in `CCP.Avalonia` should be immutable or UI-thread-lazy), enforce it with a deterministic check rather than prose: add a reflection test in `Tests/CCP.Avalonia.Tests/` (or a Roslyn analyzer / `BannedSymbols` rule) that scans `CCP.Avalonia` static fields for `IMutableBrush`, `Pen`, `DashStyle`, `Drawing`, and `Geometry` outside an explicit allowlist.

## 3. Information Access: Avalonia 12 `ImmutableRadialGradientBrush` Overload Ambiguity (Medium)

- **Evidence:** `task-50.log` failed with `CS0121` in `HouseScenesA.cs:894` because omitting the radius argument is ambiguous between the 8-parameter `double radius = 0.5` constructor and the 10-parameter `RelativeScalar? radiusX = null, RelativeScalar? radiusY = null` constructor in Avalonia 12.2.0.
- **What worked once fixed:** Recording the exact disambiguation (`radiusX: new RelativeScalar(...), radiusY: new RelativeScalar(...)`) in `avalonia-12-immutable-api.md` prevented `CS0121` in Rows D and E (`BubbleOverlay.cs`, `GazeDebugCursor.cs`, `FirstShowEffects.cs`).
- **Recommended environment improvement:** Keep the Avalonia 12 immutable constructor traps (`ImmutableGradientStop(offset, color)` order and `ImmutableRadialGradientBrush` explicit `radiusX`/`radiusY`) in a short repo doc pointed to from `CLAUDE.md` so future porting lanes do not rediscover them.

## 4. Navigation: Regex Inventory Missed Helper-Initialised Sibling Classes (Medium)

- **Evidence:** The initial ripgrep scan looked for inline `new SolidColorBrush` / `new LinearGradientBrush` on `static` lines and missed two sibling classes inside `HouseScenesA.cs` (`RemixHouseArt.TileFace` and `WebAppHouseArt.FingerBrush`, typed as `Brush` and built inside helper methods). Row A Worker caught both only by inspecting the whole file.
- **Recommended environment improvement:** Pair syntax grep with a reflection scan over the compiled `CCP.Avalonia.dll` (inspecting `FieldInfo.FieldType` and runtime values of static fields) whenever auditing a codebase for a type-level invariant.

## 5. Tool Economy: Repeated Cold Builds Across Isolated Worktrees (Low)

- **Evidence:** Each of the 5 stacked worktrees started with empty `bin/` and `obj/` folders, paying a 3 to 5 minute cold XAML/C# compile per worktree on 2 CPUs.
- **Recommended environment improvement:** No change needed to git worktree isolation (it keeps diffs clean), but passing `/p:RestoreLockedMode` or `--no-restore` on repeat test runs within a worktree saves 10 to 20 seconds per TDD cycle.

## 6. Navigation / Steering Files: `CLAUDE.md` Size and Missing Pointer (Low)

- **Evidence:** `CLAUDE.md` is 299 lines at `ab1886865d` and has zero mentions of Avalonia 12 immutable brushes or `AvaloniaObject` static thread affinity.
- **Recommended environment improvement:** Do not inline a long guide into `CLAUDE.md`; add a one-line pointer to the Avalonia 12 immutable-static rule once the automated reflection/analyzer check is merged.
