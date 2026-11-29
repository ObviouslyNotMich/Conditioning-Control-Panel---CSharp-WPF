# Row `add-5449` (PR #5449 — `chaos-estim-overlay`)

- Date: 2026-11-29
- Status: **done** (verified PASS, pushed `agy/add-5449`)
- START ref: `origin/avalonia-port/cloud-r72-row8-chaos-estim-overlay--estim-electrified-rabbits-burst` (`8703de882`)
- Pushed commit: `f9b3bdc9b6aa78db89bc736ebeb4d25f975f5ba0` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@f9b3bdc9b`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Diff vs merge-base: `6 files changed, 470 insertions(+), 28 deletions(-)` (498 changed lines, under ~600 budget)

## Key Decisions (2026-11-29)
- Preserved PR #5449's single `ChaosRunHost.BodyBuzz.cs` seam (`ElectrifiedVictim` + `EStimBurstAt`), instead of duplicating `EStimBurstAt` into `BubbleOverlay.cs` as `fork/agy/chaos-estim-overlay` (`fba23b489`) did.
- Backported WPF gaps from `769799a8d..fork/agy/chaos-estim-overlay`:
  - Spanked/GG-sweeper contact mowing (`AmbientBubbles.IsSpanked`, `SpankGrowth`, `IsRabbitSweeper`, `SpankReachBounds`, `spec.IsSweeper` born spanked, `BubbleOverlay.StepSpankSweeps()` respecting `HoldChaos || FreezeChaos` and immune bubbles).
  - Hop chain entry/tick guards (`IsChaosActive`, `HoldChaos`, `maxArcs/rangePx > 0`, `!AmbientTrigger`, `!IsShielded`) and wave-clear/panic cancellation (`ClearChaos()` -> `ClearEStimHops()` + `ChaosRunHost.ClearBodyBuzzHops()`, `EndChaos`, `ForceShutdown`).
  - Shared `BubbleOverlay.StrikeEStimBolts` (`ChaosSkiaFxOverlay.Enabled && GentleVisuals.AllowFlicker`, else `ChaosEStimOverlay.Strike`) across `TickChaosResidues`, `EStimClick`, and `EStimBurstAt`.
  - Deterministic `BubbleOverlay.Field.Clock()` for the 140 ms `estim_zap` throttle.
- Tests verified (2026-11-29): `ChaosEStimElectrified|ChaosBodyBuzz|ChaosEStimCharge|ChaosAftermathResidue` — 20/20 passed; red-before-green confirmed for all 3 slices including hold/freeze/wave-clear/panic cancel paths.
- Ledger: `docs/avalonia-parity.html` line 596 (`chaos-estim-overlay`) updated only; status kept `stub`.
