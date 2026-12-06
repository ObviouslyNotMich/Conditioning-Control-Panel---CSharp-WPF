# Part A Notes and Test Hygiene Rules (2026-12-05)

Lessons from Part A (`agy/s21-loc-windows-a`) review on 2026-12-05 (commit `796d4d944eed`, reviewed before final fix):

1. **Private `SettingsService` isolation is mandatory in `WindowsLocTests`:** Never mutate shared `CoreSettings.Current` directly in tests. Swap `CoreSettings.ServiceProvider` to a private temp-path `SettingsService` (matching `OfflineModeShellTests` / `ControlsLocTests`), call `SettingsService.DisarmAllPendingSaves()`, and restore `CoreSettings.ServiceProvider` in `finally`.
2. **Guard against silent English fallback:** `LocalizationManager.SetLanguage` falls back to English if a language file fails to load (`LocalizationManager.cs:105-114`). Every UI test must assert `Assert.NotEqual(englishLiteral, Loc.Get(key))` right after switching to `de`/`fr` so assertions cannot pass tautologically.
3. **No empty `catch { }` blocks:** `ConditioningControlPanel/CLAUDE.md:155` forbids empty catches in new code. Use a typed catch with `/* swallow: reason */` or omit unnecessary `try/catch`.
4. **Prove `LanguageChanged` hooks directly:** When adding a `LanguageChanged` handler (like `MainShellWindow.OfflineMode.cs`), assert a control that actually depends on that handler (not only a `{Binding}` control that would update without it).
5. **IconGuardTests ratchet:** Replacing or deduplicating icon-emoji literals (like `●` in `MainShellWindow.OfflineMode.cs`) triggers `IconGuardTests` ratchet (`Tests/CCP.Avalonia.Tests/Baselines/icon-emoji.count`). Always run `IconGuardTests` alongside `WindowsLocTests`.
6. **`LocalValue` binding vs local assignment:** In `MainShellWindow.OfflineMode.cs`, assigning `status.Text` directly was overwritten by `SettingsTabView.BrowserCard.cs`'s `LocalValue` binding on `LanguageChanged`. Using `status.Bind(TextBlock.TextProperty, ...)` with `StringFormat` fixes it cleanly.
