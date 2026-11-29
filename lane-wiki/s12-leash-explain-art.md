# Row: s12-leash-explain-art (2026-11-29)

- Branch: `agy/s12-leash-explain-art` (started from `origin/sync/73-linux` at `ab1886865dc0654fd70e156242bf79562fd8ac83`).
- Commit: `83b448895a9ec47a0b2aff9a20b53f7f2d03182f`, pushed to `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` (`fork`) on 2026-11-29.
- Status: `done` (verified PASS by independent verifier subagent).
- Diff size: 6 files changed, 260 insertions(+), 12 deletions(-) (272 changed lines, under the 300-line cap).

## Design Decisions (as of `83b448895a9ec47a0b2aff9a20b53f7f2d03182f`)
- Added `CCP.Avalonia/Views/Controls/Leash/LeashExplainArt.cs` porting WPF `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainArt.cs:21-287` (120x80 flat static vector scenes for Offer, PutOn, SeeAndSteer, Cut; zero per-frame blur or drop shadow) and `LeashExplainCard.cs:266-390` entrance motion (stagger-in, bars pop, eye blink, scissors snip with joined-then-recoil leash halves, panel 4 thud, 6-dot mint/gold burst gated on `AmbientFxCanvas.Env.AllowParticles`).
- Wired `LeashExplainArt` into `LeashAskCard.Explainer` (`LeashAskCard.cs:213-260`) so both the 2x2 ask card grid and `LeashExplainWindow` (`LeashExplainWindow.cs:62`) 4x1 help row render drawn art instead of static `IconGlyph`s.
- Left `LeashHolderIntro.cs` untouched to keep `FriendLeashOfferTests` unbroken and remain under the 300-line diff cap.
- Motion runs on `BeatLoop`; `MotionLevel.Off`, `GentleVisuals`, and `RenderProof.Rendering` snap cleanly to the resting state with no timer started; `DetachedFromVisualTree`, `TopLevel.Closed`, and `MotionGateChanged` to Off call `StopMotion()` to unhook all handlers.
- Added one D6 entry to `Tests/CCP.Avalonia.Tests/IconGuard.allow.txt` and updated only line 686 (`feat-leash`, kept `stub`) in `docs/avalonia-parity.html`.

## Verification Evidence (2026-11-29)
- Baseline before changes: 76 passed, 0 failed (`LeashAskTests`, `LeashCardsTests`, `FriendLeashOfferTests`, `IconGuardTests`).
- Red TDD run (`LeashExplainArtTests` before production edits): 3 failed, 0 passed (all 4 panels still had `IconGlyph`; no explainer motion loop on ask card or help window).
- Green post-fix runs (worker and verifier): 79 passed, 0 failed (`LeashExplainArtTests`, `LeashAskTests`, `LeashCardsTests`, `FriendLeashOfferTests`, `IconGuardTests`); 34 passed, 0 failed (`LeashIncomingAskTests`, `LeashGateCardTests`).

## Non-Blocking Follow-Ups Noted by Verifier
- Pinning `SoftwareRender.DevOverride = false` in `LeashExplainArtTests` would force the visible-burst branch unconditionally.
- `LeashExplainArt.MotionFrame` and `LeashHolderIntro.MotionFrame` share the same motion timeline and could be unified in a future cleanup (~30 lines).
