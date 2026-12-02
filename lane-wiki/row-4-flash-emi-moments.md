# Row 4: s16-flash-emi-moments (2026-12-02)

- Status: done (verified PASS and pushed to `fork`)
- Branch: `agy/s16-flash-emi-moments`
- START: `origin/avalonia-port/agy-s12-flash-natasha-dodge` (`ad7690b5531913017879da38ba3a513c2677a9a7`)
- Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@0587c7d83a44657be60b00d4a192c46fffcb471a`
- Diff size: 4 files changed, 164 insertions(+), 1 deletion(-) (165 changed lines)

## Decisions and Findings
- On 2026-12-02, verified no open PR (`#6005`, `#6006`, `#5997`, `#5977`, `#6202`, `#6229`, `#6194`, `#5931`) already implemented `flashesStarted`, `flashesStopped`, or `firstFlashEver`.
- Added UTC run-start tracking (`_runStartedUtc` under `Gate`), `RunMinutes(DateTime?)`, `EmiMomentProvider`, and `UtcNow` seam to `CCP.Core/CoreFlash.cs` to emit `flashesStarted` on false-to-true `Start()` transition and `flashesStopped` with `new { minutes = RunMinutes(startedUtc) }` on `Stop()`.
- Wired `CoreFlash.EmiMomentProvider` from `FlashOverlay.SeedCore` to `EmiDeskService.Instance.Fire` and emitted `firstFlashEver` in `FlashOverlay.Paid()` inside `if (s.HydraLinkedTiming || hydraGeneration == 0)` immediately after `TrackFlashImage()` when `TotalFlashImages == 1` (excluding remix mirrors).
- Verified tests on 2026-12-02: `FlashCuesTests` 10/10 pass; `CoreFlashScheduleTests` 14/14 pass.
- WPF references checked on `origin/main` (`5c1cbd82f`): `ConditioningControlPanel/Services/Flash/FlashService.cs:509-521,525-533,553,588-589,2205,2210-2224` and `ConditioningControlPanel/docs/emi-desk/lines/feature-a.json:181,260-304`.
