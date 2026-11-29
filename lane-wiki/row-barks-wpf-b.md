# Row `barks-wpf-b` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-barks-wpf-b` @ `a16bd4076e55fd43b784459a4cb1c42afaaeecf7`
- **Status:** `stub` (verified PASS by `Verifier barks-wpf-b` after 1 fix round)
- **Worker friction:** Initial commit (`c7db32399b`) carried over `ChaosNarrator.cs:25` (class header instead of `IsPlaying` at `:37`) from the stale row and swapped `Seed`/`Stop` order in `BarkHead.cs`. Caught by verifier; fixed in `a16bd4076e`.

## Open Gaps Remaining on `ab1886865d`
1. WPF `BarkService.cs` still runs its own copy of `DecideLocked`/`DispatchIdle`/`ResolvePool`/`EvaluateGate`/`CommitFire`/`Speak` (WPF-head edit; no open PR).
2. Chaos narrator gate absent in Core `BarkEngine.cs:406-437`; blocked on live Chaos narrator source (`ChaosOverlayWindow.axaml.cs:1151,1641-1645`, `ChaosHubWindow.axaml.cs:288,341,2139`, WPF `ChaosNarrator.cs:37`).
3. Awareness v2 arbitration dormant (`App.axaml.cs:127-141` passes null speaker/line source/media watcher and omits `AwarenessV2Routing.Attach`); tracked by open PRs `#5715`, `#5974`.
4. Small Core parity gaps (unblocked candidates below) + DtRH voiceline telemetry (`#5132`, open).

## Free Code Gap Candidates (<200 LOC)
1. Add `"LockdownConscript"` to `CCP.Core/Services/Bark/BarkEngine.cs:42-46` (`WhisperExemptTriggers`) — matches WPF `BarkService.cs:114,1668` (~15 LOC + test).
2. Allow `DispatchIdleCore` dry-run commit without a mouth at `CCP.Core/Services/Bark/BarkEngine.cs:274` (`!DryRun && Speak == null`) — matches `:233` and WPF `BarkService.cs:1165,1196` (~20 LOC + test).
