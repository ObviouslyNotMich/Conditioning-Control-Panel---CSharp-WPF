# Row 2: s16-flash-window-fade-ramp (2026-12-02)

- Status: done (verified and pushed to `fork`)
- Branch: `agy/s16-flash-window-fade-ramp`
- START: `origin/avalonia-port/agy-s12-flash-natasha-dodge` (`ad7690b5531913017879da38ba3a513c2677a9a7`)
- Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@be0ba3694fd5d9a4d0716f1768ba3524ed0ed729` (author-amended from verified commit `cee8715d3c893b11675f36e6cd7f3a3120ef1d5e`)
- Diff size: 4 files changed, 277 insertions(+), 19 deletions(-) (296 changed lines)

## Decisions and Findings
- On 2026-12-02, verified no open PR (`#6005`, `#6006`, `#3999`, `#5977`, `#6194`, `#6229`) already implemented live opacity/fade ramping or fixed the mid-fade-in `Expire()` race on `FlashOverlayWindow`.
- Replaced uncancelled `DispatcherTimer.RunOnce` fade closures with a single 16 ms `_fadeTimer` (`FadeFrame`) reusing `Closed`, `BeginExit`, `TryBeginShatter`, and `TryBeginDeckShatter` teardown paths.
- Implemented WPF `ShouldWriteAlpha` (1/32 step with exact target and 0 terminals), live `FlashOpacity`/`FadeDuration`/`GentleVisuals` sync, and monotonic fade-out reversal on mid-fade-in `Expire()`.
- Safety test (`FlashExitTests.Expire_during_fade_in_reverses_from_current_alpha_without_brightening_and_closes`) proved red before the fix (`alpha brightened after Expire: 0.246 -> 0.277 (peak 0.246)`).
- Verified tests on 2026-12-02: `FlashExitTests` 5/5 pass; `Sync7bGentleTests` 12/12 pass.
- WPF references checked on `origin/main` (`5c1cbd82f`): `ConditioningControlPanel/Services/Flash/FlashService.cs:3496-3502,3555-3647,5914,5921`.
- Non-blocking follow-up noted by verifier: `FlashOverlay.cs:147-153` snapshots `alpha`/`fade` before the 300 ms per-image stagger; left untouched to avoid overlapping open PRs and stay within the 300-line budget.
