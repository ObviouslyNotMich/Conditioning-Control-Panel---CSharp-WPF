# Row: `chaos-effect-banner`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-chaos-effect-banner` at commit `c348481d1418dc876ee9abfdb7426d770ef56b5b` (amended after verifier caught 1 blocking PR diff method-name mismatch + 2 citation refinements on initial commit `2301433627`)
- Status: `stub` (verified PASS on re-verification)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Closed previously claimed gaps:
  - Banner overlay + Core strip (`ChaosEffectBannerOverlay.cs`, `ChaosEffectBannerStrip.cs`) including `ScaleTransform` throb (`:190,:235`) and `ResolveArt` (`:192,:251-265`).
  - ALL 17 WPF `ChaosEffectBannerOverlay` call sites (`EnsureCreated`, `CloseActive`, `RaiseActive` above mandatory video at `ChaosRunHost.cs:1137` / `MandatoryVideoOverlay.cs:709`, plus `slowmo`, `freeze`, `vibe`, `dvd`, `estim`, `rabbits`) are wired on `sync/73-linux`.
  - Core darter motion + sine throb + bounce punch + 8 s life (`AmbientBubbles.cs:303-315,378,528-560`; previously blocked on `#3986`, landed via `#5722`).
  - Tail-Plug rabbit trail & 46 px sweep (`ChaosRabbitTrails.cs:15`, `BubbleOverlay.cs:1144,1166-1200`).
- Genuine open gaps retained:
  1. Darter quick-catch active clock & `ChaosDarterCaught` bark - OPEN PR `#5989` (`sync/73-linux <- avalonia-port/agy-chaos-field-fx`).
  2. Darter telegraph flare ring, soft tint glow & slower/larger pop burst (`AmbientBubbles.cs:119,466-467,534`, `BubbleOverlay.cs:1456-1471,1507-1609` vs WPF `BubbleService.cs:3941-3946,4017-4024,5279-5294`) - unblocked, no open PR.
  3. The Pull rabbit cursor homing (`ChaosRunEffects.cs:59`, `AmbientBubbles.cs:535-558` vs WPF `BubbleService.cs:4034-4050`) - unblocked, no open PR.
  4. The Spanker darter smack-instead-of-catch (`ChaosRunEffects.cs:60`, `ChaosRunHost.cs:566-573` vs WPF `BubbleService.cs:4082-4083,4838,4899-4926`; OPEN PR `#5989` adds `AmbientBubble.Spank`/`BubbleOverlay.StepSweeperSweeps` for GG sweepers) - unblocked, no open PR.
  5. Live desktop verification (click-through, compositor refusal, mandatory-video z-stacking on real X11/Win32 desktop).
- Closed/superseded PRs removed from open-gap text: `#4303`, `#4244`, `#3986`.

## Candidate Free Code Gaps (< ~200 lines, not coded)
1. Darter telegraph flare ring + soft tint glow + darter pop burst (~60-90 lines across `AmbientBubbles.cs`, `BubbleOverlay.cs`, tests). Zero overlap with `#5989`.
2. The Pull rabbit cursor homing (~40-60 lines across `AmbientBubbles.cs`, `BubbleOverlay.cs`, tests).
3. The Spanker darter smack wiring (~80-120 lines after `#5989` lands, or ~150 lines standalone).

## Verifier Friction Caught (worth tracking for retro)
- Initial commit `2301433627` failed verification because the worker read PR `#5989`'s description instead of its code diff and attributed WPF's `SpankSweepFromDarter` name to `#5989` (which actually adds `AmbientBubble.Spank`/`BubbleOverlay.StepSweeperSweeps`). Also tightened `ChaosRunHost.cs:435-436` and added WPF `BubbleService.cs:1814-1829`. Fixed cleanly in `c348481d14`.
