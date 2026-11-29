# Swarm Report: agy2-emi-alive

- Date: 2026-11-29
- Base: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- WPF reference checked on `origin/main` at `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- PR overlap checked: `#5889` (Wayland portal hotkey), `#3956` (tutorial summon), `#5168` (bubble voice), `#5280` (stale-base prop plate host without `RunPropBeat` or Alive wave A). None already ported Alive wave A.
- Split rationale: Alive wave A exceeded the 300-line per-PR cap as a single patch, so it was split into three stacked, independently verifiable rows (each strictly under 300 changed lines against its START ref): approach and hover linger -> fidget wheel, stretch, and Glass beat -> prop plate host and live `RunPropBeat`.

## Rows

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| `s12-emi-alive-wave-a` (part 1: approach & hover linger) | `agy/s12-emi-alive-wave-a` | `8483399489da30a2bc08a312bc6fd7e4a25ec3e3` | done | 4 (`EmiDeskWindow.Alive.cs`, `EmiDeskWindow.axaml.cs`, `EmiDeskAliveTests.cs`, `docs/avalonia-parity.html`; +257/-2 = 259 lines vs `origin/sync/73-linux`) | `EmiDeskAliveTests`: 6 passed, 0 failed | Approach perk/glance (30 s cooldown, 1.2 DIP/ms threshold), hover linger/lingerAway (2 s / 4 s, pat cancel), `CanPerk()` hold/safety gate (WPF `Alive.cs:80-96,155-207,251-293,367-449,751-762`). |
| `s12-emi-alive-wave-a-fidgets` (part 2: fidget wheel, stretch & Glass beat) | `agy/s12-emi-alive-wave-a-fidgets` | `7baa674d231da51d17ea4ca2a7fa8f2fe6bba7a6` | done | 6 (`EmiDeskWindow.Alive.cs`, `EmiDeskWindow.Glass.cs`, `EmiDeskWindow.axaml.cs`, `EmiDeskAliveFidgetTests.cs`, `EmiDeskAliveTests.cs`, `docs/avalonia-parity.html`; +271/-15 = 286 lines vs Row 1) | `EmiDeskAliveTests`, `EmiDeskAliveFidgetTests`, `EmiDeskGlassTests`: 16 passed, 0 failed | 25-50 s fidget wheel (Twitch, WeightShift, Glance, Prop seam, Screen with one-retry fallback), 20-40 min stretch, gaze nudge, `GlassRestedFor`/`TryFlipGlassNow`/`GlassMayFlip`, null-cursor Wayland ticks (WPF `Alive.cs:52-112,140-274,305-358,458-681`, `Glass.cs:229-290`); verifier caught missing `CancelWobbleSettle()` and weak nudge-expiry check, fixed and re-verified PASS. |
| `s12-emi-alive-wave-a-props` (part 3: prop plate host & live `RunPropBeat`) | `agy/s12-emi-alive-wave-a-props` | `121c34c9ab78333eb103e628ca8cf808a0be4342` | done | 6 (`EmiDeskWindow.Props.cs`, `EmiDeskWindow.axaml`, `EmiDeskWindow.axaml.cs`, `EmiDeskWindow.Alive.cs`, `EmiDeskPropTests.cs`, `docs/avalonia-parity.html`; +274/-25 = 299 lines vs Row 2) | `EmiDeskPropTests`, `EmiDeskAliveTests`, `EmiDeskAliveFidgetTests`, `EmiDeskGlassTests`: 19 passed, 0 failed | Clean `sync/73-linux` port of `EmiDeskWindow.Props.cs` (`PropUp`, `LayoutProp`, `ShowProp`, `HideProp`, `RunPropRise`, `RunPropBeat`), `PropImage` transforms, `PlayChain`/`StopAlive`/`StopChainForPanic` teardown, and live `EmiFidget.Prop` execution without PR #5280's stale-base regressions (WPF `Props.cs:43-332`, `xaml:149-162`, `xaml.cs:544,1062,1952,1979`, `Alive.cs:200`). |

## Skipped Rows

None. All work for the assigned row `s12-emi-alive-wave-a` was completed across the three stacked rows above.

## Tests That Already Failed on `agy/base`

None among the baseline suite checked on `agy/base` (`ab1886865d`):
- `EmiDeskAliveTests` and `EmiDeskGlassTests`: 11 passed, 0 failed, 0 skipped (`dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~EmiDeskAliveTests|FullyQualifiedName~EmiDeskGlassTests"`).

## Lane Wiki and Retro

Included under `lane-wiki/`:
- `lane-wiki/index.md`
- `lane-wiki/plan-split.md`
- `lane-wiki/emi-alive-spec.md`
- `lane-wiki/lessons.md`
- `lane-wiki/retro.md` (retrospective on Row 2 Worker `34c4a50b`)
