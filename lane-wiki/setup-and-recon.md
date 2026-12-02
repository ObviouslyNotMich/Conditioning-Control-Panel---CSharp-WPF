# Setup and Reconnaissance (2026-12-02)

## Base Checkout and Remotes
- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@4bd90587cd1380494ed74e6ed5e97b37aea19e5f` (branch `avalonia-port/agy-s22-radio-service-b`) as local branch `agy/base`.
- On 2026-12-02, added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-02, `git ls-remote fork 'refs/heads/agy/s22-radio-pill'` returned empty output, confirming `s22-radio-pill` was not already taken.
- On 2026-12-02, extracted `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills` and copied into `~/.gemini/skills`. Note: running two `git fetch` commands concurrently in the same clone raced on `FETCH_HEAD`; running fetches sequentially resolved it cleanly.

## Open PR Overlap Check
- On 2026-12-02, queried open PRs on `CC-Labs-it/Conditioning-Control-Panel`:
  - Base radio stack PRs: `#6168` (`avalonia-port/agy-s22-radio-core`), `#6169` (`avalonia-port/agy-s22-radio-service`), `#6170` (`avalonia-port/agy-s22-radio-service-b`).
  - Open PRs mentioning `MainShellWindow.axaml`: `#5640` (mod accent), `#5469` (banner beat text glow), `#5713` (Start here Help replay).
  - None of the open PRs ported `RadioPill` or added `WinterTopBarSlot` to `MainShellWindow.axaml`.

## Reference Commits and Existing State at `4bd90587cd`
- As of `CC-Labs-it/Conditioning-Control-Panel@4bd90587cd`:
  - WPF reference commits present in history: `17d26f242d`, `26248ec1f4`, `63e16e4846`, `9154518d9e`.
  - `ConditioningControlPanel/Services/Radio/RadioPill.cs` measured 321 lines.
  - `ConditioningControlPanel/MainWindow/MainWindow.xaml` lines 228-232 placed `RadioPill` and `WinterTopBarSlot` in the title bar.
  - All 10 language JSON files under `CCP.Core/Localization/Languages/` already contained 16 `radio_*` keys (`radio_mute_tip` through `radio_paused_session`) plus `tooltip_winter_sounds`.
  - `docs/avalonia-parity.html` lines 899-900 tracked `s22-radio-service` (status `stub`, waiting for `s22-radio-pill` to make `RadioService.Instance`/`EnsureStarted` reachable) and `s22-radio-pill` (status `stub`, est 300 lines).
  - `docs/avalonia-main-sync-20261202.html` lines 313, 318, 326, 343, 400-401 tracked the four commits and both lane rows.
