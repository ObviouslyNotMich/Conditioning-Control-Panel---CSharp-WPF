# Retrospective: Worker Session `f092f424eb940acc6fb8fe2128845d10` (2026-12-02)

Session reviewed: `RadioPill Port Worker` (`f092f424eb940acc6fb8fe2128845d10`) on row `s22-radio-pill`, branch `agy/s22-radio-pill` (`4bd90587cd` -> `3387d364f7` -> `a2c7c9ff61`).
Primary sources: worker execution reports and factual friction log (00:06 to 00:58 initial pass, 01:05 to 01:10 polish pass), verifier reports (`5ddd4ffc7f6451fd454d799924bf0c98`), and repo guardrails at `CC-Labs-it/Conditioning-Control-Panel@4bd90587cd` (`CLAUDE.md`, `.github/workflows/build.yml`, `Tests/CCP.Avalonia.Tests/IconGuardTests.cs`).

Findings are ranked by severity (time lost or defect risk).

## 1. Tool economy: `flock` without `-o` leaked `/tmp/dotnet.lock` into `VBCSCompiler` (High, ~10 min lost)
- **What happened**: The lane instructions suggested `flock /tmp/dotnet.lock` to serialise `dotnet` builds on the 2-CPU VM. Without `-o` (`--close`), the child Roslyn compiler server (`VBCSCompiler`) inherited the open lock file descriptor and kept `/tmp/dotnet.lock` locked after `dotnet test` exited. The next build (`task-78`) blocked until the 10-minute timeout. Running `dotnet build-server shutdown` and switching to `flock -o /tmp/dotnet.lock` cleared the stall for all later runs.
- **Improvement**: Update lane/worker build templates and swarm runner scripts to always pass `flock -o /tmp/dotnet.lock` (or wrap `dotnet` in a helper script that passes `-o` and `-p:UseSharedCompilation=false` on 2-CPU boxes).

## 2. Tool economy: 6 full Release rebuilds cost ~25 min of a 52-minute run (High, ~25 min elapsed)
- **What happened**: Each Release rebuild of `CCP.Avalonia` + `CCP.Avalonia.Tests` took 2 to 8 minutes (5.5 min cold red run, 8 min compile retry, plus four 2 to 3.5 min incremental builds). Later, adding `--no-build` for the `OnlineMeterSurfaceTests` regression pass cut a test run to 45 s.
- **Improvement**: Split compile verification (`dotnet build -c Release --no-restore` once restored) from filtered test passes (`dotnet test -c Release --no-build --filter ...`) whenever code did not change between filters. For fast TDD loops during development, keep a single build step per edit rather than invoking `dotnet test` (which re-evaluates restore and build targets) separately per filter.

## 3. Automated checks: `IconGuardTests` checks glyphs but not `AutomationProperties.Name`, and `CS8602` is not gated (Medium)
- **What happened**:
  - `CLAUDE.md:155` requires every icon-only button using `IconGlyph` to set `AutomationProperties.Name`, because `IconGlyph` defaults to decorative `AccessibilityView.Raw`. WPF `RadioPill.cs:79` only named `_volume`, so the worker missed `_mute`, `_play`, and `_next` on pass 1. `Tests/CCP.Avalonia.Tests/IconGuardTests.cs` enforces the `IconGlyph` rule mechanically but does not check `AutomationProperties.Name`.
  - `CCP.Avalonia/Views/Controls/RadioPill.cs:48` introduced a `CS8602` nullable warning on pass 1. Because `CCP.Avalonia` was already up-to-date during the final test build (`task-131`), its warnings were absent from that log and slipped past the worker's log grep.
- **Improvement**:
  - Add a deterministic check to `IconGuardTests` (or a headless accessibility test) asserting that icon-only `Button` controls hosting `IconGlyph` set `AutomationProperties.Name` (mechanical violation, deterministic check beats a prose rule).
  - Check warnings explicitly on the `CCP.Avalonia` project build (`dotnet build CCP.Avalonia/CCP.Avalonia.csproj -c Release -t:Rebuild` or `/warnaserror:CS8602` on changed files) rather than grepping a `dotnet test` log where `CCP.Avalonia` skipped compilation.

## 4. Navigation: missing pointers to `CLAUDE.md:155` and Avalonia `Views/Controls` gotchas (Medium)
- **What happened**: The worker brief pointed to `docs/avalonia-decisions.html` but omitted `CLAUDE.md:155`, and the worker lost a full compile cycle discovering three undocumented Avalonia seams by trial and error:
  1. `ConditioningControlPanel.Avalonia.Views.Controls.AppSettings` sub-namespace collides with `Models.AppSettings` inside `CCP.Avalonia/Views/Controls/` (`CS0118`).
  2. `IconKind` is a `global using` in `CCP.Avalonia` only, not in `CCP.Avalonia.Tests` (`CS0103`).
  3. Avalonia 12 `InputElement.LostFocusEvent` uses `FocusChangedEventArgs`, not `RoutedEventArgs`.
  4. Combining `ShouldUseOverlayLayer = true` (`MainShellWindow.OnlineMeter.cs:100`) with `TopLevel.GetTopLevel(...) is WindowBase` (`FriendsRailChip.cs:243`) returns the host window itself unless guarded with `!ReferenceEquals(wb, TopLevel.GetTopLevel(this))`.
- **Improvement**: Add a short `CLAUDE.md` pointer in every Avalonia UI worker brief (specifically pointing to the Fluent icon / `AutomationProperties.Name` rules at `CLAUDE.md:155`), and cache the `Views/Controls` namespace collision and overlay-layer `TopLevel` pitfall in the lane wiki so follow-up UI lanes (`s22-winter-gift`, `s22-winter-hats`) do not pay the same compile-cycle tax.

## 5. Process: 300-line diff cap vs 321-line WPF source forced 3 compaction rewrites (Low, ~6 min)
- **What happened**: `ConditioningControlPanel/Services/Radio/RadioPill.cs` is 321 lines on its own. Fitting the control, `MainShellWindow.axaml` wiring, `RadioService.CheckSession` fix, parity ledger update, and headless tests under 300 changed lines (final: 297 lines) required 3 compaction passes and multi-statement lines in `RadioPill.cs`.
- **Improvement**: When a WPF control exceeds ~220 lines and tests plus ledger edits are required, decide upfront in the coordinator recon whether to budget a single compact PR (planning helper structure from draft 1) or split cleanly into part 1 (control + wiring + core tests) and part 2 (popup/polish) instead of drafting at 494 lines and rewriting three times.
