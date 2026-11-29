# Row 3: `agy/add-5890` (`shell-login`, PR #5890)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s12-shell-login-1` (`e5b0ca4c9`)
- **Final commit**: `7d5c38166c27e45a9baa0559a10c2da690bb13a8` (`port(shell-login): add sync reply whitelist and avatar level auto-switch`)
- **Diff vs merge-base `8e67dba1da`**: `12 files changed, 481 insertions(+), 9 deletions(-)` (490 changed lines)
- **Fork reference**: `fork/agy/shell-login` (`fadfa919f`)

## Key Decisions
- **Lifetime spend reconcile overlap**: Kept PR #5890's single-dispatch implementation inside `SyncPush.ApplyStats` (reconciling `lifetime_points_spent` strictly before `SyncStats.Merge`, matching WPF `ProfileSyncService.cs:1919-1922` ordering before raw stats adoption) rather than the fork's separate `ReconcileLifetimeSpend` method.
- **Extras carried over**:
  1. `SyncPush.ApplyWhitelist` (`patreon_is_whitelisted`, sticky-true, `EntitlementTierRule.ExtendPremiumTo(s, UtcNow().AddHours(25))`, session/account-guarded UI dispatch) + `AccountSeed.NewSync` wiring `WhitelistGranted = () => Patreon?.SetWhitelistStatus(true)`.
  2. `AvatarTubeWindow.UpdateAvatarForLevel` (`_maxUnlockedSet` initialized in ctor, `GetAvatarSetForLevel => 7` with `AvatarSetForLevel` test seam, shared `SwitchToAvatarSet` helper without bark on auto-switch) wired into `MainShellWindow.ProfileLoaded.cs` and `MainShellWindow.HeroMoments.cs`.

## Verification
- **Pre-fix RED**: `SyncReplyHeadTests` failed (`Expected: 2026-08-16T13:00:00.0000000Z, Actual: null`); `AvatarLevelAutoSwitchTests` failed (`Expected: 2, Actual: 1`).
- **Post-fix GREEN**: Verifier independently confirmed 11/11 Core tests (`SyncReplyWhitelistAndSpendTests` + `SyncProgressionReplyTests`) and 24/24 Avalonia tests (`SyncReplyHeadTests` + `AvatarLevelAutoSwitchTests` + `ProfileLoadedRepaintTests` + `HeroMomentsTests`) and PASS.
