# Lane Setup (2026-12-06)

## Repository and Base Refs
As of 2026-12-06 in `CC-Labs-it/Conditioning-Control-Panel`:
- Local clone: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- `agy/base`: `4e4439da962592d6ec9605fe71f19edbcde23a48` (`origin/avalonia-port/agy-s14-remote-bark-triggers`)
- `origin/avalonia-port/agy-s14-remote-bark-triggers`: `4e4439da962592d6ec9605fe71f19edbcde23a48` (PR #6076, base `sync/73-linux`)
- `origin/avalonia-port/agy-s14-remote-achievements`: `5074f1576a4eb4e0763b8cd62942e07e9d73cbd9` (PR #6117, base `sync/73-linux`)
- `origin/avalonia-port/agy-s14-chaos-run-lifecycle`: `330185a07880ad67332f497f9eb8b97e9c39d047` (PR #6111, merged into `sync/73-linux`)
- `origin/sync/73-linux`: `be9ccf902a08f0beaad164fef369ffb3eee2e085`
- `origin/main`: `19cf63a29d66d4f54285c4a4170502e4cf887481`
- `fork` remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

## Worktree Map (created 2026-12-06)
- Row 1 (`s16-bark-video-sources`): `/home/antigravity/worktrees/s16-bark-video-sources` (branch `agy/s16-bark-video-sources`, from `origin/avalonia-port/agy-s14-remote-bark-triggers`)
- Row 2 (`s16-bark-tutorial-completed`): `/home/antigravity/worktrees/s16-bark-tutorial-completed` (branch `agy/s16-bark-tutorial-completed`, from `origin/avalonia-port/agy-s14-remote-bark-triggers`)
- Row 3 (`s16-deeper-save-achievements`): `/home/antigravity/worktrees/s16-deeper-save-achievements` (branch `agy/s16-deeper-save-achievements`, from `origin/avalonia-port/agy-s14-remote-achievements`)
- Row 4 (`s16-chaos-skia-shared-host`): `/home/antigravity/worktrees/s16-chaos-skia-shared-host` (branch `agy/s16-chaos-skia-shared-host`, from `origin/avalonia-port/agy-s14-chaos-run-lifecycle`)
- Row 5 (`s16-chaos-keydown-fallback`): `/home/antigravity/worktrees/s16-chaos-keydown-fallback` (branch `agy/s16-chaos-keydown-fallback`, from `origin/avalonia-port/agy-s14-chaos-run-lifecycle`)

## Build and Test Serialization
Machine resources on 2026-12-06: 2 CPUs, 8 GB RAM, .NET SDK 10.0.115.
All `dotnet build` and `dotnet test` invocations across the whole machine must hold `/tmp/dotnet.lock` AND pass `--disable-build-servers` (discovered 2026-12-06 by `bark-video`: without `--disable-build-servers`, VBCSCompiler inherits the `flock` fd and holds `/tmp/dotnet.lock` for 10 minutes after exit; if stuck, run `dotnet build-server shutdown`):
- Avalonia tests:
  `flock /tmp/dotnet.lock dotnet test --disable-build-servers Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<YourTestClass>"`
- Core tests (for `AchievementEngineTests` in Row 3):
  `flock /tmp/dotnet.lock dotnet test --disable-build-servers Tests/CCP.Core.Tests/CCP.Core.Tests.csproj -c Release --filter "FullyQualifiedName~<YourTestClass>"`
- Never run the unfiltered `CCP.Avalonia.Tests` suite.
