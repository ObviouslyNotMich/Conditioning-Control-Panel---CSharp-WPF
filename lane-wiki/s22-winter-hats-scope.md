# Row Scope: s22-winter-hats

Date: 2026-12-02

## Setup and Base
- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9cd7b1cdb8ddf774a5878f8796db020` (`avalonia-port/agy-s22-winter-core`) as local branch `agy/base`.
- On 2026-12-02, verified `refs/heads/agy/s22-winter-hats` does not exist on `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`).
- Worktree created at `/home/antigravity/worktrees/s22-winter-hats` on branch `agy/s22-winter-hats` from `origin/avalonia-port/agy-s22-winter-core`.

## Open PR Overlap Check
- On 2026-12-02, queried open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `SparkleWallet.axaml`, `EmiDeskWindow.axaml.cs`, `LauncherWindow.axaml`, or winter/hat/dress files.
- Open PRs touching target files include `#6016`, `#6017`, `#5978`, `#5979`, `#5168` (`EmiDeskWindow.axaml.cs`), `#5896`, `#5367`, `#5313`, `#5170`, `#5252` (`LauncherWindow`), and `#5397`, `#5986` (`SparkleWallet.axaml.cs`). None of them ports `WinterHats` or `WinterDress`.
- No open PR currently targets `avalonia-port/agy-s22-winter-core`.

## WinterDress Removal Finding
- As of `CC-Labs-it/Conditioning-Control-Panel@85975d8059cb5b6c0ec95265e66f8fabffd15eaf`, `ConditioningControlPanel/Services/Season/WinterDress.cs` was deleted from WPF.
- Commit `85975d8059` explains that Baubles became a user-selectable free skin on the Bubbles page (`AppSettings.BubbleBaubles`) with no automatic season swap, and `WinterDress` was removed.
- As of `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`, `docs/avalonia-main-sync-20261202.html` (line 402) assigns Baubles drawing and Bubbles page selection to a separate lane `s22-baubles-skin`.
- Decision (2026-12-02): `s22-winter-hats` does not port `WinterDress` (obsolete since `85975d8059`). It ports `WinterHats` and its three placements (SparkleWallet croupier EMI, EmiDeskWindow pixel hat, LauncherWindow square logo) plus runtime `WinterSeason.Look` toggling, tests, and ledger updates.

## WPF Reference Pointers
- `ConditioningControlPanel/Services/Season/WinterHats.cs` (351 lines at `a62a8e15f9`)
- `ConditioningControlPanel/Controls/SparkleWallet.xaml` (around line 36)
- `ConditioningControlPanel/App.xaml.cs` (line 2977: `Services.Season.WinterHats.Wire();`)
- `Tests/ConditioningControlPanel.Tests/WinterCroupierHatTests.cs`
- Reference commits in git history: `c23078535f`, `bb204d669a`, `d3ae2f30a2`, `5a319bfafe`, `77f345556e`, `9154518d9e`.

## Ledger Rows Owned by This Lane
- `docs/avalonia-parity.html`: row `s22-winter-hats` (line 896 at `a62a8e15f9`)
- `docs/avalonia-main-sync-20261202.html`: commit rows `c23078535f` (253), `9154518d9e` (264), `bb204d669a` (288), `d3ae2f30a2` (289), `5a319bfafe` (308), `77f345556e` (309). Note that `c23078535f`, `9154518d9e`, and `5a319bfafe` are shared with other lanes (`s22-baubles-skin`, `s22-winter-sounds`/`s22-radio-pill`, `s22-winter-frost-lights`), so only update status to `ported` for rows wholly owned by `s22-winter-hats` (`bb204d669a`, `d3ae2f30a2`, `77f345556e`) and annotate shared rows truthfully without marking other lanes done.

## Outcome and Verification (2026-12-02)
- Worker (`484ec4902b55a65d08c3a4205b21cd41`) committed `b087c1f214d4060d2c286965258105ed3efb95b1` on `agy/s22-winter-hats` (`6 files changed, 287 insertions(+), 8 deletions(-)`, 295 changed lines against `a62a8e15f9`).
- Design decision: used `Control.LoadedEvent.AddClassHandler<Window>` plus `ConditionalWeakTable<Window, object>` in `CCP.Avalonia/Views/Overlays/WinterHats.cs` wired from `App.SeedWinter()`, avoiding direct edits to `EmiDeskWindow.axaml.cs` and `LauncherWindow.axaml` (minimizing merge conflicts with open PRs `#6016`, `#6017`, `#5978`, `#5979`, `#5168`, `#5896`).
- Verifier (`b6949c75c570082a136f885b612d2f8e`) returned `PASS` with 0 blocking issues and 2 non-blocking nits (`Scope.Dispose` does not unset `AllowAmbientLoopsProvider`/`MotionGateChanged`; off-UI-thread `RaiseChanged` and hide/reshow verified by inspection rather than dedicated tests). Independent run: `WinterHatsTests` 4/4 passed, cross-check `WinterHatsTests|WinterSettingsCardTests|SparkleWallet` 16/16 passed, `core-guards.sh` passed.
- Pushed `b087c1f214d4060d2c286965258105ed3efb95b1` to `fork` as `refs/heads/agy/s22-winter-hats`.

