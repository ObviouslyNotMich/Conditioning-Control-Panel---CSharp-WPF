# Environment Gotchas (2026-12-02)

## Corrupted ~/.gitconfig on VM start
- On 2026-12-02, Verifier 1 caught that `/home/antigravity/.gitconfig` contained a GitHub API rate-limit JSON error in `user.name` and `user.email`, which got baked into commit `fa4678db00`.
- Fixed via `git config --global user.name "Mich"` and `git config --global user.email "39614847+ObviouslyNotMich@users.noreply.github.com"`, matching `4886f5ae20`.
- Part 1 was amended to `2f3ab430e70ac26cfd9ff610f6f2c41da1b0deb7` and pushed cleanly.

## flock /tmp/dotnet.lock held by VBCSCompiler
- On 2026-12-02, running `flock /tmp/dotnet.lock dotnet test ...` allowed the spawned Roslyn `VBCSCompiler` daemon to inherit fd 3 (the lock file), blocking subsequent `flock` callers even after `dotnet` exited.
- Fix for all workers and verifiers: pass `--disable-build-servers -p:UseSharedCompilation=false` to every `dotnet build` / `dotnet test` invocation under `flock -o /tmp/dotnet.lock` so child daemons never inherit the lock fd.

## Cross-checking WPF compilation on Linux
- On 2026-12-02, Verifier 1 verified WPF `ConditioningControlPanel` and `Tests/ConditioningControlPanel.Tests` compile on Linux with `-p:EnableWindowsTargeting=true -p:ValidateExecutableReferencesMatchSelfContained=false` (0 errors, 0 warnings in `Snow*` / `WinterLayer*`).

## Avalonia Visual.IsVisible vs IsEffectivelyVisible
- On 2026-12-02, Verifier 2 caught that `SnowEdges.BoundsIn`, `WinterLayer.StepLedges`, and `SnowSilhouette.MarkWords` used `Visual.IsVisible` (local property) instead of `IsEffectivelyVisible` (ancestor-aware, matching WPF `FrameworkElement.IsVisible`).
- Because `MainShellWindow.TabNavigation.cs:194` hides inactive tabs with `panel.IsVisible = false`, local `IsVisible` stays `true` on descendants. Any Avalonia visual-tree walker or geometry tracker ported from WPF `IsVisible` must check `IsEffectivelyVisible`.
