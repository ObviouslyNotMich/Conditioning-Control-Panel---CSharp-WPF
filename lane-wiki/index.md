# Lane Wiki: agy18-bark-chaos

## Setup and Conventions
- [lane-setup.md](lane-setup.md) - Repo base commits, worktree paths, fork remote, dotnet lock and test commands (dated 2026-12-06).
- [port-rules.md](port-rules.md) - Non-negotiable lane rules, PR duplicate-check process, safety path requirements, text style rules.
- [pr-map.md](pr-map.md) - Snapshot of open and merged PRs touching target files on 2026-12-06.

## Row Logs and Decisions
- [row-1-bark-video-sources.md](row-1-bark-video-sources.md) - Row 1 done and pushed (`dc3cd35c0d`); wired `CoreEngine.Video` lifecycle events into `BarkHead`.
- [row-2-bark-tutorial-completed.md](row-2-bark-tutorial-completed.md) - Row 2 done and pushed (`c78b1312ff`); wired `TutorialCompleted` bark source into `BarkHead`.
- [row-3-deeper-save-achievements.md](row-3-deeper-save-achievements.md) - Row 3 done and pushed (`1f1d962e21`); wired Deeper editor save to `not_a_video_editor` and `mad_scientist`.
- [row-4-chaos-skia-shared-host.md](row-4-chaos-skia-shared-host.md) - Row 4 done and pushed (`29037faea7`); hosted `ChaosSkiaFxOverlay` on `SharedOverlayHost` (`CompositorLayers.Fx`) with `EnsureCreated()` hide-if-visible and lease-release safety test.
- [row-5-chaos-keydown-fallback.md](row-5-chaos-keydown-fallback.md) - Row 5 done and pushed (`85f6101952`); added in-app `KeyDown` fallback for Chaos toy keybinds with panic-key precedence safety test.

## Retrospectives
- [retro.md](retro.md) - Retrospective on highest-friction worker sessions (`chaos-keydown` and Wave 1 `flock` stall during `bark-video`), dated 2026-12-06.
