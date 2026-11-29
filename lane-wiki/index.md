# Lane `agy-add-a` Wiki Index

Started 2026-11-29. Coordinator memory for lane `agy-add-a` (porting missing fork items into 6 open PRs on `CC-Labs-it/Conditioning-Control-Panel` targeting `port/7.2`, base `8e67dba1da0ccda94eab9aab9eaaca014b928a35`).

## Decisions & Conventions
- [lane-conventions.md](lane-conventions.md) — Port rules, serialization lock (`/tmp/dotnet.lock`), ledger rules, and worktree workflow.

## Row Logs
- [row-add-5892.md](row-add-5892.md) — **DONE & PUSHED** (`5fe7b1171`, 593 lines vs base, 7/7 `DeeperEditorPartBTests` + 11/11 `DeeperEditorParityTests` + 26/26 interaction).
- [row-add-5867.md](row-add-5867.md) — **DONE & PUSHED** (`a2058b858`, 398 lines vs base, 4/4 `DeeperTabPartBTests` + 12/12 `DeeperHubTests` + 5/5 browser/sandbox).
- [row-add-5890.md](row-add-5890.md) — **DONE & PUSHED** (`7d5c38166`, 490 lines vs base, 11/11 Core + 24/24 Avalonia tests).
- [row-add-5719.md](row-add-5719.md) — **DONE & PUSHED** (`ecfd109e1`, 491 lines vs base, 5/5 `LeashTabViewTests` + 16/16 `LeashAskTests` + 48/48 related).
- [row-add-5894.md](row-add-5894.md) — **DONE & PUSHED** (`17003d356`, 596 lines vs base, 4/4 `ChasterHoverAndClockFxTests` + 3/3 press/arrival/ground).
- [row-add-5878.md](row-add-5878.md) — **DONE & PUSHED** (`acebe6d40`, 266 lines vs base, 23/23 `MainWindowThemeParityTests` + 9/9 popup/chrome/P82).

## Recurring Problems & Lessons
- [dotnet-flock-deadlock.md](dotnet-flock-deadlock.md) — `VBCSCompiler` inherits `/tmp/dotnet.lock` and stalls workers for 10 min unless `-p:UseSharedCompilation=false -nr:false` is passed.

## Retrospectives
- [retro.md](retro.md) — Retro on `Worker add-5892` (worst session: 100 min, `VBCSCompiler` lock deadlock + 850→593 line squeeze) with 5 ranked environment improvements.
