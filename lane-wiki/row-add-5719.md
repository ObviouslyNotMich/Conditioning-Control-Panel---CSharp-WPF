# Row 4: `agy/add-5719` (`views-tab-leash`, PR #5719)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s10-views-tab-leash-1` (`9f0fac341`)
- **Final commit**: `ecfd109e1236d5ea6ed64fca5bf3a1183878e652` (`port(leash): close LeashTabView visibility, SectionHost, Help, and guard gaps`)
- **Diff vs merge-base `8e67dba1da`**: `6 files changed, 460 insertions(+), 31 deletions(-)` (491 changed lines)
- **Fork reference**: `fork/agy/views-tab-leash` (`843d29c54`)

## Key Decisions
- **Offer avatar look + gold Look pill overlap**: Kept PR #5719's gold Look pill gradient/border/sibling glow styling (`LeashTabView.axaml.cs:162-181`). Verified against WPF (`ConditioningControlPanel/Controls/Leash/LeashDrawerSection.cs:175`) that `OfferRow` passes `o.From.AvatarUrl` alongside `o.From.Look` — so WPF proved the fork's `AvatarUrl` pass-through right (`F.Avatar(o.From.Name, 34, null, o.From.Look, o.From.AvatarUrl)`), and `LeashAskTests` kept all PR #5719 assertions while stubbing `KnockCard.FetchPicture` to throw offline deterministically.
- **Extras carried over (all 4)**:
  1. `IsVisible` hide -> show re-subscribe + repaint + `NoteShown` (`Unsubscribe(bool fold)` avoids folding open holder sheets on rebind).
  2. `SectionHost` `Tag="leash-section" IsVisible="False"` and visibility sync (`SectionHost.IsVisible = cards.Count > 0`).
  3. `internal Button Help { get; }` accessor wired to `HelpHost.Child`.
  4. `SafeRender()` wrapper, null-snapshot fallback, and guarded `NoteShownIfVisible(snap)`.

## Verification
- **Pre-fix RED**: 4/5 `LeashTabViewTests` failed before implementation (uncaught `seen-boom`, missing `leash-section` tag, missing offer row on hide->show without `OnShown`, missing `AvatarUrl` image brush).
- **Post-fix GREEN**: Worker ran 69/69 (`LeashTabViewTests` + `LeashAskTests` + `LeashPageTests` + `LeashCardsTests` + `SocialPagesTests`); verifier independently confirmed 21/21 (`LeashTabViewTests` 5 + `LeashAskTests` 16) and PASS.
