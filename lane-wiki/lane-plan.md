# Lane Plan: agy17-a11y-b

## Setup
- On 2026-12-05, configured `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` with `fork` remote `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Target base commit on `sync/73-linux`: `be9ccf902a08f0beaad164fef369ffb3eee2e085` (local branch `agy/base`).
- Verified .NET SDK `10.0.115` is installed.
- Verified `git ls-remote fork 'refs/heads/agy/s21-a11y-icons-b'` returned empty on 2026-12-05 (row not taken).

## Rows
1. `s21-a11y-icons-b`:
   - START: `sync/73-linux` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`)
   - Push branch: `agy/s21-a11y-icons-b`
   - Target folders: `CCP.Avalonia/Views/Chaos`, `CCP.Avalonia/Views/Games`, `CCP.Avalonia/Views/Deeper`, `CCP.Avalonia/Views/Overlays`
   - Test class: `IconButtonNameTests2`
   - Diff budget: under 300 changed lines against START.
   - Status on 2026-12-05 (initial): pending setup fetch completion. (Superseded below.)
   - Status on 2026-12-05 (final): done. Pushed `agy/s21-a11y-icons-b` to `fork` at `d5757aa19394013869257ba68180f63a7164aa00` (3 files, +99/-1 = 100 changed lines, 2/2 passing tests in `IconButtonNameTests2`, verifier PASS).

## Open PR Dedupe Check (2026-12-05)
- Checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` matching `a11y`, `AutomationProperties`, `IconButtonName`, or touching target folders.
- PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`) covers `Views/Windows` and `Views/Controls` only, with `IconButtonNameTests.cs`. It does not touch `Views/Chaos`, `Views/Games`, `Views/Deeper`, or `Views/Overlays`.
- Other open PRs touching `Views/Chaos`, `Views/Games`, `Views/Deeper`, or `Views/Overlays` (such as #6276 `agy-s21-loc-games-a`, #6286 `agy-s21-loc-games-b`, #6271 `agy-s19-owner-restore-on-close`, #6285, #6292) are for localization of strings, static brushes, or behavior ports. Worker will still inspect any overlapping PR diffs for touched files before editing.
