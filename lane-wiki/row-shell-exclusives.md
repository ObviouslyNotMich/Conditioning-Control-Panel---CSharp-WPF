# Row `shell-exclusives` — Rescout Findings (2026-11-29)

- **Base:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`)
- **Branch / Commit:** `agy/rescout-shell-exclusives` @ `d5b7e892a7fe68032d673f4dc8f929d4d2bcfac5`
- **Status:** `stub` (verified PASS by `Verifier shell-exclusives` after 1 fix round)
- **Worker friction:** Initial commit (`b40b7e651a`) used nonexistent shorthand `Flair.cs:...` (4x) instead of `MainWindow.Exclusives.Flair.cs:...`, swapped `TabNavigation.cs:128,133` order, and ended 4 `:A-B` ranges on blank/mid-method lines. Caught by verifier; fixed in `d5b7e892a7`.

## Key Stale Claims Retired
- All non-host vault chrome/flair/PlansMode work is landed on `ab1886865d`: `RetintVaultChrome` (`ExclusivesTabView.axaml.cs:335,406-429,732`), `FxTheme` (`App.axaml.cs:570,578`), vault hero art, header `PremiumSpark`, Account & Plans `PlansMode` copy, `VaultMotes`, group-sign sheen (`#4666` merged), entrance stagger (`#5120` merged), card click burst/squish, `DailyFree`/`VaultCardAura` (`#3659` merged), and 14/17 `ExclusiveFeature.All` live doors.

## Open Gaps Remaining on `ab1886865d`
1. Back Room host (`GameWindow.cs:74,80,83` unregistered, no kept-Escape in `GameWindow.Escape.cs:23-32`) — open PR `#3553`.
2. Goon host (`GameWindow.cs:73,79` unregistered; `GameWindow.Goon.cs:1-99` has watchdog + cache/inbox/heartbeat/pong only; no kept-Escape) — open PRs `#5489` (registration/offline practice) and `#5947` (online media).
3. Arcademy host (`GameWindow.cs:75,81` unregistered; `GameWindow.Arcademy.cs:1-118` has heartbeat + partial message handler only; card hidden by `ExclusiveFeature.cs:278`) — open PR `#5770` (stacked follow-ups `#5771`–`#5773`, `#5782`, `#5914`).

## Free Code Gap Candidates (<200 LOC)
None. All non-host `MainWindow.Exclusives.cs` / `.Flair.cs` / `.PremiumSpark.cs` behaviors are ported; the only 3 open items are full WebView game hosts (>400 LOC each, all owned by open PRs).
