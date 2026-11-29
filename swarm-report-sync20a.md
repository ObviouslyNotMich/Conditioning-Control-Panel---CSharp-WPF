# Swarm Report — Lane `sync20a`

- **Base commit (`agy/base`)**: `769799a8dace45bcd8e2387b5219d529c6a571aa` (`avalonia-port/main-20261128-compat`)
- **Remote**: `fork` (`https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`)
- **Lane prefixes**: `s20-tc-`, `s20-friends-`, `s20-promo-`, `s20-pink-`, `s20-attention-`, `s20-haptics-`, `s20-lang-`, `s20-invite-`, `s20-notification-`, `s20-import-`, `s20-quest-`, `s20-webcam-`, `s20-keyword-`, `s20-browser-`, `s20-mod-`, `s20-flash-`, `s20-race-`, `s20-pbp-`, `s20-exit-`, `s20-launcher-`
- **Budget**: **6 / 6 finished rows** verified and pushed (budget reached; all 4 unblocked Safety rows completed first).

## Row Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name & Pass/Fail | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s20-exit-gifs` | `agy/s20-exit-gifs` | `817913158d5d0d05ba65eab7e7ce5ed344e93337` | done | `CCP.Avalonia/Views/Windows/EmergencyExitWindow.cs`, `Tests/CCP.Avalonia.Tests/LockdownEmergencyExitTests.cs`, `docs/avalonia-parity.html` | `LockdownEmergencyExitTests` (15 passed, 0 failed) | Safety; filtered exit GIFs through `IntakeRun.DisabledAssetSet`/`IsAssetActive` against `DisabledAssetPaths` plus partial Fisher-Yates cap 12 matching `1018d7ce4f`. |
| `s20-pink-comfort` | `agy/s20-pink-comfort` | `8df7fc9b01f34f45365badbcaae438d4cfef8cc0` | done | `Tests/CCP.Avalonia.Tests/PinkComfortLimitAvaloniaTests.cs`, `docs/avalonia-parity.html` | `PinkComfortLimitAvaloniaTests` + `SteamOverlayTests` (13 passed, 0 failed) | Safety; audited full port of `91938be4d0` (landed in `747c0e44a1`), added live-repaint, slider-boundary, and rendered `SteamCanvas` pixel-alpha tests, marked `wired`. |
| `s20-invite-dates` | `agy/s20-invite-dates` | `005584fe5ed4d68cfc8b2b4821b8eacc90d951d9` | done | `CCP.Avalonia/Views/Controls/Invites/InvitePanel.cs`, `Tests/CCP.Avalonia.Tests/InvitePanelTests.cs`, `docs/avalonia-parity.html` | `InvitePanelTests` (14 passed, 0 failed) | Formatted invite reset and pass expiry dates via Core `Loc.Date` (app language culture) instead of OS thread culture, matching `a23042e2f9`. |
| `s20-attention-end` | `agy/s20-attention-end` | `2ad6eaaec5c982d77821315ecc09664c3a732913` | done | `CCP.Core/Services/Video/AttentionSchedule.cs` (pure `git mv`), `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `MandatoryVideoOverlay.Gentle.cs`, `Tests/CCP.Core.Tests/AttentionScheduleTests.cs`, `MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoAttentionEndTests.cs`, `docs/avalonia-parity.html` | `AttentionScheduleTests` + `MandatoryVideoSchedulerTests` (137 passed, 0 failed); `MandatoryVideoAttentionEndTests` + `MandatoryVideoGentleTests` + `MandatoryVideoToyInputTests` (14 passed, 0 failed) | Safety; moved `AttentionSchedule` to Core and wired lifespan-capped spawn planning and cut-short target forgiveness matching `f53d5fa0c5` (WPF build + `core-guards.sh` green). |
| `s20-pbp-wardrobe-back` | `agy/s20-pbp-wardrobe-back` | `afde6d0ef2730fd9b33a1122756910f8ac9a0200` | done | `CCP.Avalonia/Views/Games/GameWindow.Pbp.Wardrobe.cs`, `GameWindow.Pbp.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.ChessWardrobe.cs`, `docs/avalonia-parity.html` | `GameWindowTests.ChessWardrobe` / `PieceByPiece` (8 passed, 0 failed); `PbpLookRulesTests` (18 passed, 0 failed) | Wired `GameWindow.PullPbpStock` (`GET /v2/shop/state?caps=chess2` -> `PbpLookRules.StockFrame` -> `pbp:stock`) on board ready and Prize Counter close matching `acd8ba7dc3`. |
| `s20-tc-host` | `agy/s20-tc-host` | `6e6da39e92764cd4bc8ab3705abc1483a751ffe0` | done | `CCP.Core/Services/Tc/{TcRules,TcFrameGate,TcHostRules}.cs` (`git mv`), `CCP.Avalonia/Views/Games/{GameWindow.Tc,GameWindow,GameWindow.Escape}.cs`, `CCP.Avalonia/Views/Windows/{LauncherWindow.axaml,LauncherWindow.Doors,MainShellWindow.PanicKey,MainShellWindow.Patreon}.cs`, `Tests/CCP.Core.Tests/TcHostRulesTests.cs`, `Tests/CCP.Avalonia.Tests/{TcHostWindowTests,CompanionEffectsTests,LauncherDoorsTests,LauncherWindowTests}.cs`, `docs/avalonia-parity.html` | `TcHostRulesTests` (54 passed, 0 failed); `TcHostWindowTests` + `LauncherDoorsTests` + `CompanionEffectsTests` + `EveryHostedGame_EarlyReadyBoots` + `LauncherWindowTests` (83 passed, 0 failed) | Safety; moved pure T&C rules to Core and ported Avalonia `GameWindow.Tc.cs`, disk-gated unlocked launcher tile, frame gate, reload `init`, watchdog/exit, panic `suspend panic`, and `KeptEscapePage.Tc` matching `21899cde85`/`876b22252d`/`f1b7924f4d`/`15d5a5e50a` (WPF build + `core-guards.sh` green). |
| `s20-tc-feel` | - | - | blocked | - | - | Safety; depends on `s20-tc-host` (`GameWindow.Tc.cs` not yet on `agy/base`). |

## Skipped Rows

None. The 6-row budget was filled with the 4 unblocked Safety rows and 2 independent non-Safety rows (`s20-tc-feel` is recorded as `blocked` above due to its dependency on `s20-tc-host`).

## Pre-existing Failures on `agy/base`

None observed across any filtered test suites run during this lane.

## Operational Notes

- Agent skills from `origin/chore/agents-skills-port` were extracted outside all work branches into `~/.agents/skills/` and `~/.gemini/skills/`; no `.agents/` files were committed to any `agy/<row-id>` branch.
- All `dotnet` builds and filtered tests were serialized through `flock /tmp/dotnet.lock` with `--disable-build-servers -p:UseSharedCompilation=false` (avoiding orphaned `VBCSCompiler` lock retention on the 2-CPU / 8 GB machine).
- All temporary git worktrees have been removed; `/home/antigravity/Conditioning-Control-Panel` remains clean on `agy/base` (`769799a8dace45bcd8e2387b5219d529c6a571aa`).
