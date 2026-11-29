# Row `add-5942` (PR #5942 — `feat-companion-brain`)

- Date: 2026-11-29
- Status: **done** (verified PASS, pushed `agy/add-5942`)
- START ref: `origin/avalonia-port/cloud-r72-s12-feat-companion-brain-1` (`2b38c4aaa637078e880d19a3415a3a1d50753833`)
- Pushed commit: `83367163e319e7afb3be83ba3e2fa93877e8dbd3` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@83367163e`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Diff vs merge-base: `11 files changed, 487 insertions(+), 16 deletions(-)` (503 changed lines, under ~600 budget)

## Key Decisions (2026-11-29)
- Kept PR #5942's single autonomy busy hook (`CompanionCore.AutonomyActionInProgress` in `CCP.Avalonia/App.axaml.cs:706` & `MainShellWindow.Autonomy.cs:157-158,194`), dropping `fork/agy/feat-companion-brain`'s duplicate `MainShellWindow.IsAutonomyActionInProgress` flag. Matches WPF `ConditioningControlPanel/Services/AutonomyService.cs:127,1004,1146` and `App.xaml.cs:807`.
- Ported from `769799a8d..fork/agy/feat-companion-brain`:
  - `SpiralCommand.Surface` (`ApplySpiral` with rollback, stale-stop guards, `SpiralOverlay.IsActiveOrDecoding`, `_wantedPath = null` on empty want, remote-stop `PinkFilterOverlay.Stop()` under `GentleVisuals`).
  - `MediaCommand.HypnoTubeSurface` (`PlayHypnoTube` -> `PlayHypnoTubeFromAi`, `playerAskedFor: true` length-cap exemption, external-browser leak guard `userInitiated &&` on `NavigateToUrlInBrowser`).
  - Browser-media busy legs (`BrowserMediaSession.Shared.IsPlaying`, `.IsTakeover`) in `App.axaml.cs:703-704`.
- Tests verified (2026-11-29): `CompanionEffectsTests|TubeChatParityTests|TakeoverTests.AskCardsWaitForTakeoverActionAndPanicClearsIt` — 22/22 passed; red-before-green confirmed for browser-media busy leg, missing `SpiralCommand.Surface`, and non-user external-browser leak guard.
- Ledger: `docs/avalonia-parity.html` line 672 (`feat-companion-brain`) updated only; status kept `stub`.
