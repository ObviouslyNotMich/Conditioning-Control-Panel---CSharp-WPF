# Lane Wiki: agy2-leash

Dated historical record for lane `agy2-leash` on `CC-Labs-it/Conditioning-Control-Panel`.

## Setup and Triage

- [lane-setup.md](lane-setup.md) - Base commit, open PR overlap checks (#5719, #5988, #4060), and skip decision for `s12-leash-keep-sheets`.
- [dotnet-lock.md](dotnet-lock.md) - Orphaned baseline `FullyQualifiedName~Leash` lock-holder incident and per-class filter lesson.

## Row Decisions and Findings

- [ask-snap-photo.md](ask-snap-photo.md) - `s12-leash-ask-snap-photo`: passing `AvatarUrl` in ask and snap cards and isolating card-level photo tests.
- [level-chip-pop.md](level-chip-pop.md) - `s12-leash-level-chip-pop`: `SetLevel` `:on` chip pop via `BeatLoop` and `EmiTossRules.ElasticOut`, plus Linux `TimestampFrequency` test clock pitfall.
- [drawer-owner.md](drawer-owner.md) - `s12-leash-drawer-owner`: dynamic `() => OwnerWindow()` capture, Headless Popup caveat, and out-of-scope follow-ups.

## Retrospective

- [retro.md](retro.md) - Retrospective on `s12-leash-level-chip-pop` (`b4030962`): `flock -o` / `VBCSCompiler` lock leak, Linux 1 GHz `TimestampFrequency` trap, `--no-build` test splits, and parity line checks.
