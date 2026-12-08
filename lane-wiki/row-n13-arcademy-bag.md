# Row N13: Arcademy Init Settings Bag

- Date: 2026-12-08
- Branch: `agy/1208-arcademy-bag` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`)
- Commit: `38a7237721918a340906ef2a6f38819d4f95c909`
- Status: done, verified by `verifier` (board #7), pushed to `fork` (`refs/heads/agy/1208-arcademy-bag`).

## Changes (as of `38a7237721`)
- `CCP.Avalonia/Views/Games/GameWindow.ArcademyBridge.cs` (+27 / -4): projected `loomSpirals`, `remoteCatalog`, `subLibrary`, `remoteMediaEnabled`, `remoteConsent`, and `mediaSource` reusing Core seams (`DtrhLoomStore.List()`, `FypOnlineCoordinator.Catalog`, `FypRules.BuildLibraryPayload`, `IntakeRun.RemoteMediaEnabled`). `remoteConsent` is a read-only projection of `HasRemoteMediaConsent` and overwrites any persisted bag value without granting consent.
- `Tests/CCP.Avalonia.Tests/GameWindowTests.ArcademyBridge.cs` (+116): headless tests proving all 6 keys and read-only consent behavior.

## WPF Spec Citations (checked on `origin/main`)
- `ConditioningControlPanel/Services/Arcademy/ArcademyHostService.cs:1503-1564` (`BuildSettingsBag`)
- `ConditioningControlPanel/Services/Arcademy/ArcademyHostService.cs:5462-5471` (`BuildSubLibrary`)
- `ConditioningControlPanel/Services/Arcademy/ArcademyHostService.cs:5651-5655` (`RemoteMediaEnabled`)

## Verification
- Worker red-before-fix (board #5): 2 failed (`Arcademy_InitSettingsBagCarriesAllSixMediaAndLoomKeys`, `Arcademy_InitSettingsBagRemoteConsentIsReadOnlyNeverGranted`).
- Verifier green run (board #7): 9 passed, 0 failed, 0 skipped.
- Diff size: 147 changed lines (under 300 limit); no forbidden files touched.
