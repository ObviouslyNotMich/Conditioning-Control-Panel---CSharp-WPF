# Swarm Report: agy2-leash

- Date: 2026-11-29
- Base branch: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- Reference WPF commit (`origin/main`): `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- Fork remote: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-leash-ask-snap-photo` | `agy/s12-leash-ask-snap-photo` | `6c911c078ce71dd9646030d38dc35c2217c3b1dd` | `done` | `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs`, `Tests/CCP.Avalonia.Tests/LeashAskSnapPhotoTests.cs`, `docs/avalonia-parity.html` (164+/6-) | `LeashAskSnapPhotoTests` (4/0; red 0/4 before fix); regressions `LeashAskTests` (15/0), `LeashEventsTests` (8/0), `LeashCardsTests` (37/0), `LeashPageTests` (9/0) | Passed `AvatarUrl` on ask sender and snap holder/leashed avatars matching WPF `LeashAskCard.cs:78` and `LeashSnapCard.cs:57,68`; verifier ACCEPT. |
| `s12-leash-level-chip-pop` | `agy/s12-leash-level-chip-pop` | `ceb4cbed07ffc750b2957f8214e5c0d597f9ad58` | `done` | `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`, `Tests/CCP.Avalonia.Tests/LeashAskLevelChipPopTests.cs`, `docs/avalonia-parity.html` (239+/2-) | `LeashAskLevelChipPopTests` (5/0; red 1/4 before fix); regression `LeashAskTests` (15/0) | Popped `:on` punishment chips on level increase via `BeatLoop` and `EmiTossRules.ElasticOut` matching WPF `LeashAskCard.cs:231-239` and `LeashFx.cs:135-147`; verifier ACCEPT. |
| `s12-leash-drawer-owner` | `agy/s12-leash-drawer-owner` | `439fc955e22713d62af5495e263b5b390a2315d8` | `done` | `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`, `Tests/CCP.Avalonia.Tests/LeashDrawerOwnerTests.cs`, `docs/avalonia-parity.html` (236+/6-) | `LeashDrawerOwnerTests` (4/0; red 1/3 before fix); regressions `LeashCardsTests` + `LeashAskTests` + `LeashPageTests` + `FriendsDrawerLeashCutTests` + `FriendsDrawerTests.Rail*` (89/0 combined) | Passed `() => OwnerWindow()` from `FriendsDrawer` into `LeashTabView` for Look and help ownership matching WPF `LeashSurfaces.cs:230-245`; verifier ACCEPT. |
| `s12-leash-keep-sheets` | `agy/s12-leash-keep-sheets` | none | `skipped` | none | none | Taken by open PR #5719 (`avalonia-port/cloud-r72-s10-views-tab-leash-1` at `ecfd109e1236d5ea6ed64fca5bf3a1183878e652`). |

## Skipped Rows

- `s12-leash-keep-sheets` (`agy/s12-leash-keep-sheets`): Skipped as taken per lane rule ("If #5719 already keeps the sheets on re-subscribe, skip as taken."). Open PR #5719 (`origin/avalonia-port/cloud-r72-s10-views-tab-leash-1`, commit `ecfd109e1236d5ea6ed64fca5bf3a1183878e652`) changes `LeashTabView.Unsubscribe()` to `Unsubscribe(bool fold)` and updates `OnShown()` to call `Unsubscribe(fold: false)` so held-card open sheets are preserved on re-subscribe, while keeping `Unsubscribe(fold: true)` on hide, detach, and drawer close to satisfy existing tests (`Tests/CCP.Avalonia.Tests/LeashCardsTests.cs:254`, `:370`).

## Tests That Already Failed on `agy/base`

- None observed in the filtered Leash and FriendsDrawer test classes (`LeashAskTests` 15/15, `LeashEventsTests` 8/8, `LeashCardsTests` 37/37, `LeashPageTests` 9/9, `FriendsDrawerLeashCutTests` and `FriendsDrawerTests.Rail*` passed with 0 failures).
- Note: An initial broad baseline command (`--filter "FullyQualifiedName~Leash"`) timed out after compiling `CCP.Avalonia.Tests.dll` and hung inside `testhost`; all subsequent runs used narrow per-class filters with `flock -o /tmp/dotnet.lock ... -p:UseSharedCompilation=false` (see `lane-wiki/dotnet-lock.md` and `lane-wiki/retro.md`).
