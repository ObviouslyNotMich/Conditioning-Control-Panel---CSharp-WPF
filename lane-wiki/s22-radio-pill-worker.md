# Worker Notes and Decisions: s22-radio-pill (2026-12-02)

## Implementation Checkpoint
- On 2026-12-02, worker `f092f424eb940acc6fb8fe2128845d10` committed `3387d364f746ed464393b1cd8901e4ff7ad3328a` on branch `agy/s22-radio-pill` (diff vs `origin/avalonia-port/agy-s22-radio-service-b` at `4bd90587cd`: 5 files changed, 294 insertions, 3 deletions; 297 total changed lines).
- Files touched at `3387d364f7`: `CCP.Avalonia/Views/Controls/RadioPill.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`, `CCP.Avalonia/Platform/RadioService.cs`, `Tests/CCP.Avalonia.Tests/RadioPillTests.cs`, `docs/avalonia-parity.html`.

## Key Findings and Decisions
- **Bug caught by TDD in `RadioService.CheckSession`**: As of `CC-Labs-it/Conditioning-Control-Panel@4bd90587cd`, `CCP.Avalonia/Platform/RadioService.cs:315` called `PauseCore()` (raising `Changed`) before setting `_pausedForSession = true`, leaving `RadioPill` tooltips displaying `Play` instead of `radio_paused_session`. Fixed at `3387d364f7` by setting `_pausedForSession = true` before `PauseCore()`.
- **Fluent icons and slider choice**: At `3387d364f7`, `RadioPill.cs` used Fluent `IconGlyph` per `docs/avalonia-decisions.html` (`fluent-icons 2026-10-10`) to satisfy `IconGuardTests` (6/6), and used stock Fluent `Slider` (matching `AudioSettingsSection.axaml:14-15`).
- **Build locking gotcha (`flock -o`)**: On 2026-12-02, running `flock /tmp/dotnet.lock dotnet ...` without `-o` risked leaking the lock file descriptor to the background `VBCSCompiler` daemon. Use `flock -o /tmp/dotnet.lock ...` so the fd closes on exec of child daemons.
- **Winter hooks deferred to `s22-winter-core`**: As of `3387d364f7`, mute toggled `AppSettings.WinterSoundsMuted` directly and winter visibility read `RadioService.Winter` with a Dec 15 to Jan 6 fallback until `s22-winter-core` lands.
