# Retrospective: Lane agy6-chaos-fx-n2

Date: 2026-12-02
Worst worker session: Row 4 (`s14-ambient-vault-plus`, branch `agy/s14-ambient-vault-plus`, first commit `4cd670b1dd`, fixed commit `e101029d80`), plus lane-wide `flock` stalls affecting Rows 1 to 4.

## What Happened

1. Row 4 (`s14-ambient-vault-plus`) passed its own Skia headless tests (`VaultMotesTests`, 3/3) at `4cd670b1dd`, then failed first verification on three issues:
   - `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs:266-271`: `PushPreTransform` wrapped `PushOpacity(..., Bounds)`, clipping the left and top arms of the fallback 4-point glint in post-transform coordinates.
   - `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs:242`: the non-Skia `ImmediateDrawingContext` fallback inside `ICustomDrawOperation.Render` called `MakeDot` and `new SolidColorBrush(c).ToImmutable()`, which construct UI-thread `AvaloniaObject` instances on Avalonia's render thread.
   - `docs/avalonia-parity.html:546`: cited `AmbientFxCanvas.Vault.cs:128` after edits moved `DrawVault` to `:133`.
   All three were fixed in `e101029d80` (288 changed lines, 5/5 tests passing).

2. Across Rows 1 to 4, early `flock /tmp/dotnet.lock dotnet test ...` runs without `-o` and `-p:UseSharedCompilation=false` leaked `/tmp/dotnet.lock` into `VBCSCompiler`, stalling queued workers for roughly 45 to 50 minutes until idle timeouts expired. When an earlier queued run timed out, orphaned `dotnet test` children also kept running outside the lock.

## Improvement Candidates (Ordered by Severity)

### 1. Tool Economy and Build Serialization (High)
- **Finding**: Plain `flock /tmp/dotnet.lock dotnet test` leaks the lock file descriptor to Roslyn `VBCSCompiler` and MSBuild server processes, blocking all other workers on a 2-CPU host for up to 10 minutes per build.
- **Change**: Put the exact safe command in the lane setup and worker brief (or a small repo wrapper script):
  `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false`
  and pass `--no-restore` on repeat runs in the same worktree (and `--no-build` in verifiers when the worktree already built the verified commit). Run the command in its own process group (`setsid` or `timeout -k`) so cancellation never leaves orphaned `dotnet` processes competing for RAM.

### 2. Automated Checks for Render-Thread Fallback Paths (High)
- **Finding**: Headless Avalonia always initializes `ISkiaSharpApiLeaseFeature`, so every `ICustomDrawOperation.Render` non-Skia fallback branch is dead code during headless test runs. Both must-fix bugs in Row 4 lived exclusively in that untested fallback branch.
- **Change**:
  - Add a deterministic guardrail (analyzer or test-time reflection/source check) flagging `AvaloniaObject`-derived brush allocations (`RadialGradientBrush`, `SolidColorBrush`, `MakeDot`) inside `ICustomDrawOperation.Render` methods; prefer `ImmutableRadialGradientBrush` / `ImmutableSolidColorBrush` or pre-built `IImmutableBrush` fields.
  - Extract fallback drawing in `AmbientFxCanvas` draw ops into a testable internal helper (or allow forcing the fallback path in tests) so fallback geometry and `PushOpacity`/`PushPreTransform` nesting are exercised directly in headless tests.

### 3. Automated Check for Parity Ledger Citations and Duplicate Tables (Medium)
- **Finding**: `docs/avalonia-parity.html` at `ab1886865d` has duplicate tables (`ctrl-ambient-fx-canvas` at lines 546 and 553; `chaos-dvd-overlay` at lines 598 and 642), requiring manual inspection to avoid editing stale rows. In addition, Row 4 cited `:128` after edits moved `DrawVault` to `:133`, and Row 3 cited `:1170-1290` while `CollectBurst` ended at `:1306`.
- **Change**: Add a small mechanical lint check in CI or pre-commit that verifies `file:line` references in modified `docs/avalonia-parity.html` lines point to non-empty lines within the cited file and flags duplicate row IDs.

### 4. Test Isolation on `agy/base` (Low-Medium)
- **Finding**: On `agy/base` (`ab1886865d`), running `ChaosDvdVideoRestackTests` in the same `dotnet test` process as `AmbientFxAdditiveTests` and `VaultMotesTests` caused `VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles` to fail (`Assert.Contains("watch", [])`), whereas running `ChaosDvdVideoRestackTests` alongside only ChaosDvd test classes passed cleanly.
- **Change**: Investigate shared static/clock/Avalonia state leaked between `AmbientFx*` tests and `ChaosDvdVideoRestackTests` so multi-class filtered test runs are order-independent.

### 5. Information Access (Low)
- **Finding**: Worker subagent transcripts were not persisted on disk in this environment, limiting retro analysis to git commits, verifier reports, and process snapshots.
- **Change**: Keep structured worker handoff reports (command lines, timings, red/green logs) as part of the standard worker completion contract so retros still have exact evidence when transcripts are unavailable.
