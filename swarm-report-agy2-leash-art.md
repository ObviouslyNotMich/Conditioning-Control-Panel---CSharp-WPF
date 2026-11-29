# Swarm Report: agy2-leash-art

Base commit (`agy/base` / `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/main`: `3e548931e9b4a8315efaa509e1ff16026adb3c36`).
Date: 2026-11-29.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass / Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s12-leash-explain-art` | `agy/s12-leash-explain-art` | `83b448895a9ec47a0b2aff9a20b53f7f2d03182f` | `done` | `CCP.Avalonia/Views/Controls/Leash/LeashExplainArt.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs`, `Tests/CCP.Avalonia.Tests/LeashExplainArtTests.cs`, `Tests/CCP.Avalonia.Tests/IconGuard.allow.txt`, `docs/avalonia-parity.html` (6 files, 260+, 12-, 272 total) | `LeashExplainArtTests` (3/0, red 0/3 before fix); `LeashAskTests` + `LeashCardsTests` + `FriendLeashOfferTests` + `IconGuardTests` (76/0, combined 79/0); `LeashIncomingAskTests` + `LeashGateCardTests` (34/0) | Ported drawn 120x80 static flat-vector art and BeatLoop entrance motion (stagger, bars, blink, snip, thud, burst; Motion Off snaps, detach/close stops) to both 2x2 ask card and 4x1 help window; checked PRs #5719, #5988, #4060 clear; verifier passed with 0 blocking issues. |

## Skipped Rows
None.

## Tests That Already Failed on `agy/base`
None observed in the targeted leash and icon guard baseline (`LeashAskTests`, `LeashCardsTests`, `FriendLeashOfferTests`, `IconGuardTests`: 76 passed, 0 failed, 0 skipped on `ab1886865dc0654fd70e156242bf79562fd8ac83`).

## Lane Wiki and Retro
Included in `lane-wiki/`:
- `lane-wiki/index.md`
- `lane-wiki/setup.md`
- `lane-wiki/s12-leash-explain-art.md`
- `lane-wiki/retro.md` (top finding: `flock /tmp/dotnet.lock` without `-o` leaked fd 3 into Roslyn `VBCSCompiler`, holding the lock for 600s idle and causing three 10-minute test timeouts; fix is `flock -o` plus `--disable-build-servers`)
