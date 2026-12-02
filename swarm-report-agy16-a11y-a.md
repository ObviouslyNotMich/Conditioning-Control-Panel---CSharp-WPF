# Swarm Report: agy16-a11y-a

Base commit (`agy/base`, `origin/sync/73-linux`): `ab1886865dc0654fd70e156242bf79562fd8ac83`
WPF spec ref (`origin/main`): `5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a`

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| `s21-a11y-icons-a` | `agy/s21-a11y-icons-a` | `fb3caac5e70a8fec3a56a003ddbca161fe3dbdb8` | done | `CCP.Avalonia/Views/Controls/AppSettings/DevicesSettingsSection.axaml`, `CCP.Avalonia/Views/Controls/Companion/AiPermissionsGrid.axaml`, `CCP.Avalonia/Views/Controls/Companion/AwarenessPrivacyView.axaml`, `CCP.Avalonia/Views/Controls/Companion/MakeHerYoursView.axaml`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiBookWindow.axaml`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml`, `CCP.Avalonia/Views/Windows/MainShellWindow.Inbox.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Remember.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.SessionRun.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`, `CCP.Avalonia/Views/Windows/ModCreatorWindow.axaml`, `CCP.Avalonia/Views/Windows/SessionEditorWindow.axaml`, `CCP.Avalonia/Views/Windows/WebcamCalibrationWindow.axaml`, `Tests/CCP.Avalonia.Tests/IconButtonNameTests.cs` (14 files, +222/-28 = 250 lines) | `IconButtonNameTests` (3 passed, 0 failed; combined with `ButtonAccessibleNameTests` and `RememberButtonTests`: 6 passed, 0 failed) | Added WPF Loc tooltip and `AutomationProperties.Name` bindings for 22 icon-only buttons and toggles in `Views/Windows` and `Views/Controls`, verified red-green across English and German live language switching. |

## Skipped Rows
None.

## Tests Already Failing on `agy/base`
None observed (only targeted filtered tests were run per resource limits: `IconButtonNameTests`, `ButtonAccessibleNameTests`, and `RememberButtonTests`, all passing after the fix).
