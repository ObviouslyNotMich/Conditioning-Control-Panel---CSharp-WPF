# Setup and Scope (2026-12-02)

## Base and Remotes
- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9cd7b1cdb8ddf774a5878f8796db020` (branch `avalonia-port/agy-s22-winter-core`, PR #6165) as local branch `agy/base`.
- On 2026-12-02, added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-02, `git ls-remote fork 'refs/heads/agy/s22-winter-snowfall'` returned empty (row not taken).
- On 2026-12-02, installed skills from `CC-Labs-it/Conditioning-Control-Panel@chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.
- On 2026-12-02, baseline filtered tests on `agy/base` (`a62a8e15f9`): `WinterSeasonTests` 13 passed / 0 failed; `WinterSettingsCardTests` 6 passed / 0 failed. No pre-existing failures observed on `agy/base` in these suites.

## Open PR Audit (2026-12-02)
- Checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `CCP.Core/Services/Season/` or `WinterLayer`:
  - PR #6165 (`avalonia-port/agy-s22-winter-core`): START branch; ports `WinterSeason`, `SeasonCues`, `WinterAudio`, and `WinterSettingsCard`. Does not port snowfall or `WinterLayer`.
  - PR #6070 (`avalonia-port/main-20261202`) and PR #5908 (`release/7.4.3`): contain winter sound assets only, no snowfall port.
  - PR #6170 (`avalonia-port/agy-s22-radio-service-b`) and PR #6036 (`avalonia-port/agy-s14-season-advanced-restore`): unrelated to snowfall or `WinterLayer`.
- Conclusion on 2026-12-02: `s22-winter-snowfall` is not already done in any open PR.

## Technical Findings at `a62a8e15f9`
- As of `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`:
  - `ConditioningControlPanel/Services/Season/SnowFall.cs` (396 lines), `SnowSprites.cs` (229 lines), and `SnowSplat.cs` (94 lines) have no `System.Windows.*` references and depend only on `SkiaSharp`.
  - `CCP.Core/Properties/AssemblyInfo.cs` grants `InternalsVisibleTo` to `ConditioningControlPanel`, `ConditioningControlPanel.Tests`, `CCP.Core.Tests`, `CCP.Avalonia`, and `CCP.Avalonia.Tests`.
  - `docs/avalonia-main-sync-20261202.html` line 393 states for `s22-winter-snowfall`: pure files go to Core by `git mv`.
  - `CCP.Core/CCP.Core.csproj` pins `SkiaSharp` 2.88.8 (matching WPF `SkiaSharp.Views.WPF` 2.88.8), while `CCP.Avalonia/CCP.Avalonia.csproj` pulls SkiaSharp 3.119.4 via `Avalonia.Skia` 12.2.0 (recorded in `docs/avalonia-decisions.html` line 98). Runtime tests in both `CCP.Core.Tests` and `CCP.Avalonia.Tests` must exercise `SnowSprites`, `SpriteBatch`, and `SnowSplat` to verify no runtime ABI break (`MissingMethodException`) across SkiaSharp versions.
  - Separate later lanes own ledges (`s22-winter-snow-ledges-a`, `s22-winter-snow-ledges-b`) and frost/lights (`s22-winter-frost-lights`). This lane owns pure snowfall logic (`SnowFall`, `SnowSprites`, `SnowSplat`) and the Avalonia `WinterLayer` overlay host for snowfall (click-through, non-focus-stealing, `WinterSeason` stand-down, panic hide/clear).
