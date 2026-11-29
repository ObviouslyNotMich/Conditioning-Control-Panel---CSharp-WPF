# Row `add-5950` (PR #5950 — `chaos-hub-window`)

- Date: 2026-11-29
- Status: **done** (verified PASS, pushed `agy/add-5950`)
- START ref: `origin/avalonia-port/cloud-r72-s12-chaos-hub-window-1` (`5737c9b14`)
- Pushed commit: `b08b39e5b43dbcdec48c756f729cc1beaca3f63b` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@b08b39e5b`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Diff vs merge-base: `6 files changed, 373 insertions(+), 29 deletions(-)` (402 changed lines, under ~600 budget)

## Key Decisions (2026-11-29)
- Reused PR #5950's `ChaosOverlayWindow.ChaosTips.Attach` + `AttachLessonTip` seam via a 6-line `AttachChaosTip` wrapper in `CCP.Avalonia/Views/Chaos/ChaosHubWindow.axaml.cs:836-841`, matching WPF `ChaosTips.cs:17-59` (`#F2151226` bg, `#55FF69B4` border, White fg, `10,8` padding, 250 ms delay, 30 s auto-close) and avoiding window-wide `ToolTip` styles per WPF `App.xaml:36-43` (unlike `fork/agy/chaos-hub-window@42f305a47`).
- Ported rich hover cards across habits shelf (icon + toggle), boons shelf (unlocked + rank-locked mystery + `ToolTip.SetShowOnDisabled(held, true)`), loadout pockets/bag (`LoadoutTile`, updating `ChaosHubRevealTests.cs:154`), bench (`BenchRow` rank-short `DeeperTip` + `RankSpecifics`, unlocked gold title, `HazyRow`), seen mantras (`MantraRow` with flavor), and codex (`CodexRow` + `ArtIcon` rounded 39x39 clipped bubble art with `IconGlyph` fallback and unseen `?` / no-tooltip gating).
- Preserved PR #5950's `ChaosHubHabitTipTests.cs` untouched and isolated `ChaosHubPolishTests` state via in-memory `ChaosMeta.State` swap + restore in `finally`.
- Tests verified (2026-11-29): `ChaosHub` filter — 97/97 passed (`ChaosHubPolishTests` 3/3, `ChaosHubHabitTipTests` 1/1, `ChaosHubRevealTests` 10/10); red-before-green confirmed (3/3 failed before production edits).
- Ledger: `docs/avalonia-parity.html` line 583 (`chaos-hub-window`) updated only; status kept `stub`; `docs/avalonia-test-plan.html` untouched since PR START.
