# Lane Setup and Open PR Checks (2026-11-29)

## Base References

- On 2026-11-29, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`) as local branch `agy/base`.
- On 2026-11-29, `origin/main` was `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`.
- On 2026-11-29, `git ls-remote fork 'refs/heads/agy/s12-leash-*'` printed nothing for all four assigned row branches: `agy/s12-leash-ask-snap-photo`, `agy/s12-leash-level-chip-pop`, `agy/s12-leash-drawer-owner`, and `agy/s12-leash-keep-sheets`.

## Open PR Overlap Checks (2026-11-29)

Fetched and inspected diffs for the three open PRs referenced by the lane brief:

1. PR #5719 (`origin/avalonia-port/cloud-r72-s10-views-tab-leash-1` at `ecfd109e1236d5ea6ed64fca5bf3a1183878e652`):
   - Touches `LeashTabView.axaml`, `LeashTabView.axaml.cs`, `LeashAskTests.cs`, `LeashTabViewTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-test-plan.html`.
   - Adds `o.From.Look` and `o.From.AvatarUrl` to offer rows in `LeashTabView.axaml.cs`, not `LeashAskCard.cs` or `LeashSnapCard.cs`. Its PR body explicitly lists ask/snap photo loading and ask punishment-chip pop as Part B.
   - Still uses `TopLevel.GetTopLevel(this) as Window` for `Help` and `Look` in `LeashTabView.axaml.cs`.
   - In commit `ecfd109e1236d5ea6ed64fca5bf3a1183878e652`, changed `Unsubscribe()` to `Unsubscribe(bool fold)` and updated `OnShown()` to call `Unsubscribe(fold: false)` so held card sheets stay open on re-subscribe, while keeping `Unsubscribe(fold: true)` on hide, detach, and drawer close to satisfy existing tests (`LeashCardsTests.cs:254`, `LeashCardsTests.cs:370`).
2. PR #5988 (`origin/avalonia-port/agy-ctrl-friends-drawer` at `8ac05c4aa4434ad9a6bb497d30da7a6a12f131c5`):
   - Adds hover lift/squish (`F.Pill` glow argument) to buttons across `FriendsDrawer*.cs`, `LeashAskCard.cs`, `LeashSnapCard.cs`, and `LeashTabView.axaml.cs`.
   - Does not pass `AvatarUrl` in `LeashAskCard.cs` or `LeashSnapCard.cs`, and does not change `SetLevel` in `LeashAskCard.cs`.
3. PR #4060 (`origin/avalonia-port/cloud-r72-row4-views-tab-leash` at `b63035c014a8158e1e32b1fd9bdbea2040b97a48`):
   - Ports incoming ask queue and hold hint (`LeashAskWindow.cs`, `MainShellWindow.LeashAsks.cs`, etc.).
   - Does not pass `AvatarUrl` on ask/snap cards, does not change `SetLevel`, and does not pass `OwnerWindow` into `LeashTabView`.

## Skip Decision: `s12-leash-keep-sheets`

- On 2026-11-29, marked `s12-leash-keep-sheets` (`agy/s12-leash-keep-sheets`) as **skipped (taken by PR #5719)**.
- Reason: The lane brief specifies: "If #5719 already keeps the sheets on re-subscribe, skip as taken." Commit `ecfd109e1236d5ea6ed64fca5bf3a1183878e652` on PR #5719 (`avalonia-port/cloud-r72-s10-views-tab-leash-1`) already changes `LeashTabView.OnShown()` to call `Unsubscribe(fold: false)` to preserve open held-card sheets on re-subscribe.
