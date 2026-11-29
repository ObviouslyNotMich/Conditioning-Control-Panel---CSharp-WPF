# Row `agy/recut-5108` — Legacy Personality Startup Migration

- **Date**: 2026-11-29
- **Base**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`)
- **Commit**: `8f420f57523d77e13cf07bf3e79a1a18e1d8304d` (`port(companion): migrate legacy personality on every Avalonia launch`)
- **Branch**: `agy/recut-5108`
- **Status**: Verified PASS (2026-11-29)

## Key Decisions & Lessons (as of `8f420f57`)
- **Every-launch parity without a latch**: `CCP.Avalonia/App.axaml.cs:2056-2064` (`RunLaunchMigrations`, called from `StartDesktop` at `:1129`) invokes `PersonalityService.Shared.MigrateFromLegacy(s)` beside `CompanionService.MigrateFromLegacy` on every launch, matching WPF `ConditioningControlPanel/App.xaml.cs:2787-2798` (`port/7.2`) and `origin/main` `:2198-2204`. No `PersonalityLegacyMigrated` setting and no `docs/avalonia-decisions.html` entry were added.
- **No-startup-save contract on clean returning profiles**: In `CCP.Core/Services/Companion/PersonalityService.cs:380-427`, `MigrateFromLegacy` has only two mutating branches (`SlutModeEnabled` and `CompanionPrompt?.UseCustomPrompt == true`) followed by an unconditional `CoreSettings.Service?.Save()` at `:426`. Guarding the call in `RunLaunchMigrations` with `if (s.SlutModeEnabled || s.CompanionPrompt?.UseCustomPrompt == true)` covers 100% of mutating branches while preserving Avalonia's no-startup-save contract (`LanguageSelectorTests` and `LaunchMigrationsTests`) without altering shared Core/WPF behavior.
- **Profile isolation in tests**: `PersonalityWpfMigrationTests` (4/4 pass) uses in-memory `AppSettings` with `CoreSettings.ServiceProvider = null`; `PersonalityLegacyMigrationTests` (8/8 pass, plus 5/5 `LaunchMigrationsTests`, 2/2 `LanguageSelectorTests`) uses `Directory.CreateTempSubdirectory` and a private `SettingsService(file)`.
- **Minor cleanup note**: `PersonalityLegacyMigrationTests.cs:147-148` defines a 2-line local `RepoRoot` helper instead of reusing `SourceRoots.RepoRoot` (noted by verifier, non-blocking).
