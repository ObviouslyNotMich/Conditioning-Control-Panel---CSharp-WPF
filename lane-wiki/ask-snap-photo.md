# Row Decision: s12-leash-ask-snap-photo (2026-11-29)

- Commit: `6c911c078ce71dd9646030d38dc35c2217c3b1dd` on branch `agy/s12-leash-ask-snap-photo` (from `origin/sync/73-linux` at `ab1886865d`).
- Change: passed `offer.From.AvatarUrl` in `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs:62` (WPF `ConditioningControlPanel/Controls/Leash/LeashAskCard.cs:78`) and `holder.AvatarUrl` / `leashed.AvatarUrl` in `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs:52,58` (WPF `ConditioningControlPanel/Controls/Leash/LeashSnapCard.cs:57,68`).
- `LeashParse.cs:160` already parsed `o["avatar"]` into `LeashPerson.AvatarUrl`, and `FriendsDrawer.Avatar` already wired photo fetch and preset reservation when `avatarUrl` is non-null.
- Placing the new 4-test suite in a dedicated `Tests/CCP.Avalonia.Tests/LeashAskSnapPhotoTests.cs` avoided merge conflicts with PR #5719 (which edits `LeashAskTests.cs`) and avoided constructing `MainShellWindow`.
- On 2026-11-29, verifier (`7ac5741905e9071ea62ce3b1f102b4b6`) returned ACCEPT (`LeashAskSnapPhotoTests` 4/4 pass) and coordinator pushed `6c911c078ce71dd9646030d38dc35c2217c3b1dd` to `fork/agy/s12-leash-ask-snap-photo`.
