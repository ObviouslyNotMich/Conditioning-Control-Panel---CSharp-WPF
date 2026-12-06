# Accessibility Icon Button Conventions

Recorded on 2026-12-05 from sibling PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`, commit `fb3caac5e70a8fec3a56a003ddbca161fe3dbdb8` on `CC-Labs-it/Conditioning-Control-Panel`).

## XAML Pattern
- Use `{loc:Str <key>}` for both `ToolTip.Tip` and `AutomationProperties.Name` when WPF uses a Loc key.
- Only add tooltips or names to controls where WPF gives a tooltip or name (XAML or code-behind at runtime). No new copy.
- When WPF uses a literal string with no Loc key, match WPF without inventing new copy (for example, `WebcamCalibrationWindow.xaml:77`).

## Code-Behind Pattern
- For dynamic or code-created controls with Loc keys, bind both `ToolTip.TipProperty` and `global::Avalonia.Automation.AutomationProperties.NameProperty` using `(Binding)new StrExtension(key).ProvideValue(serviceProvider)` (passing a null service provider) so both follow runtime language switches.
- Alternatively, if code creates a control or sets static/runtime text, verify how WPF updates it on language change and match WPF.

## Headless Test Pattern (`IconButtonNameTests2`)
- Place test in `Tests/CCP.Avalonia.Tests/IconButtonNameTests2.cs`.
- Run on UI thread with `AvaloniaTestDispatcher.RunAsync(...)`, calling `EnsureApp()` (`UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting()` and `LocalizationManager.Instance.SetLanguage("en")`).
- Assert both `ToolTip.GetTip(control)` and `AutomationProperties.GetName(control)` equal `Loc.Get(key)` (and verify language switch where live-bound, restoring `"en"` in `finally`).
- Lesson (2026-12-05, verifier `d2bd6be77284ce615259a1a30a7f6440` on `f8c5f3f6be`): before choosing a language (such as `"de"`) for a language-switch assertion, verify that language's JSON file under `CCP.Core/Localization/Languages/` actually defines the tested keys instead of falling back to English (for example, `deeper_editor_help_*` are translated in `it.json` and `zh-CN.json`, not `de.json`). Always assert `Assert.NotEqual(enValue, translatedValue)` so the test cannot pass vacuously.
- Clean up any mutated settings and close created windows in `finally`.
- Serialize all `dotnet test` / `dotnet build` invocations with `flock -o /tmp/dotnet.lock` (see [dotnet-flock.md](dotnet-flock.md)) and always filter:
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~IconButtonNameTests2"`
