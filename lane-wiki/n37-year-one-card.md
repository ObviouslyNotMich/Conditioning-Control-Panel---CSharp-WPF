# Row N37: s22b-year-one (Year One Promo Card)

- On 2026-12-08, `w-n37` committed initial implementation at `4c75284a6b066f59e185a765fdf6a8b7af543586` on `agy/1208-year-one-card` (294 changed lines, 17/17 filtered tests passing in worker run; Wear-them band skipped per brief; all 17 `year_one_card_*` keys already present in all 10 language JSON files at `fc80458e67`).
- On 2026-12-08, `verifier` returned `CHANGES_REQUESTED` on `4c75284a6b` (board #6):
  1. Must fix: setting `ScaleTransform(0.58, 0.58)` directly on `_emi.RenderTransform` is clobbered when `PlayHolidayIn()` calls `PopIn(_emi, 240, 0.7)`; WPF `ConditioningControlPanel/Windows/PromoCardWindow.YearOne.cs:81` scales `HeroBox.LayoutTransform` instead.
  2. Should fix: `YearOneCardTests` leaked `WinterGiftHead` static subscriptions by omitting `WinterGiftHead.Stop()` in `finally` and risked a `Watch` / `RefreshAsync` `_fetching` race.
  3. Nice to have: `_offeredFor` reference equality vs value equality or Inbox check on `HolidayCardHead.cs:185`.
  4. Verifier's test run did not execute due to [dotnet-lock-hang.md](dotnet-lock-hang.md).
- On 2026-12-08, `w-n37` addressed all three items in commit `4b2746ae1463f56e1463f7c6d04f479f24ac274a` (board #8; total diff 299 changed lines across 8 files).
- On 2026-12-08, `verifier` re-verified `4b2746ae1463f56e1463f7c6d04f479f24ac274a` and returned `PASS` (board #9; 17/17 passed for `YearOneCardTests|HolidayCardTests|WinterGiftHeadTests` in 14s).
- On 2026-12-08, coordinator pushed `4b2746ae1463f56e1463f7c6d04f479f24ac274a` to `fork` as `refs/heads/agy/1208-year-one-card`.
