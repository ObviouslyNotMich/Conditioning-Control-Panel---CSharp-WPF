# Lane Wiki Index (agy6-webview-host-n2)

## Setup and Environment
- [setup-and-pr-checks.md](setup-and-pr-checks.md) - Base commit, fork remote, skills install, and open PR overlap audit for all four rows.
- [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md) - Always use `flock -o /tmp/dotnet.lock` with `-p:UseSharedCompilation=false` so `VBCSCompiler` does not hold the lock FD.

## Row Decisions and Findings
- [row1-main-owner.md](row1-main-owner.md) - Row 1 (`agy/s14-webview-main-owner`, `ff669cb894`): main-window ownership for remaining games + FYP ghost glue suspend.
- [row2-refocus-restore.md](row2-refocus-restore.md) - Row 2 (`agy/s14-webview-refocus-restore`, `b62af9feca`): minimized restore + web focus on refocus, plus 85% default frame on IntakeHostWindow.
- [row3-fyp-ghost-render-kick.md](row3-fyp-ghost-render-kick.md) - Row 3 (`agy/s14-fyp-ghost-render-kick`, `7ac123cebd`): ghost exit/heal WebView2 render-visibility kick + un-minimize-before-restore + panic/close guards.
- [row4-fyp-ghost-offscreen.md](row4-fyp-ghost-offscreen.md) - Row 4 (`agy/s14-fyp-ghost-offscreen`, `d0f32490b6`): atomic off-screen Windows ghost parking without flash/chrome strip + 5 s native diagnostics.

## Retrospective
- [retro.md](retro.md) - Retrospective on worst-friction sessions (Row 2 / Row 1 `flock` lock-FD leak) and environment improvement candidates.
