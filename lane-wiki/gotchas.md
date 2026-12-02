# Engineering Gotchas and Recurring Lessons

## 2026-12-02 (Learned during Part A `agy/s21-loc-controls-a` @ `33899f8bd`)

1. **`flock` + Roslyn `VBCSCompiler` lock leak**:
   - Plain `flock /tmp/dotnet.lock dotnet test ...` passes the lock FD to the persistent `VBCSCompiler` build server, which holds `/tmp/dotnet.lock` for 10 minutes after `dotnet test` exits.
   - Always use: `flock -o /tmp/dotnet.lock dotnet test --disable-build-servers Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<TestClass>"`.

2. **Avalonia headless `Loaded` ordering masks missing `LanguageChanged` subscriptions**:
   - `host.Show()` queues `Loaded` asynchronously on the UI dispatcher.
   - Always call `Dispatcher.UIThread.RunJobs()` right after `host.Show()` and BEFORE `LocalizationManager.Instance.SetLanguage("de")`, otherwise `Loaded` runs after the language switch and hides a broken live-update path.

3. **Keys identical in `en.json` and `de.json`**:
   - Some keys (`label_flash`, `label_allow_subliminal`, `option_flash_exit_glitch`, `setting_video`, `label_lvl_0`) have the exact same text in `en.json` and `de.json`.
   - Assert those controls against `ru` as well as `de` in `ControlsLocTests` so assertions cannot pass vacuously on hardcoded English.

4. **Button and CheckBox `_` access-key parsing in Avalonia**:
   - Use `<TextBlock Text="{loc:Str key}"/>` or `<fx:IconLabel Key="key"/>` inside `<Button>` and `<CheckBox>` instead of `Content="{loc:Str key}"` so Avalonia does not strip underscores as access keys.

5. **Corrupted `~/.gitconfig` author/committer metadata (caught by Verifier on 2026-12-02)**:
   - VM provisioning wrote a GitHub API rate-limit JSON payload into `/home/antigravity/.gitconfig` `user.name`/`user.email`, corrupting commit `33899f8bd`.
   - Fixed globally to `Mich <39614847+ObviouslyNotMich@users.noreply.github.com>`. Verify `git log -1 --format="%an <%ae>"` before every push.

6. **`FeatureCard` `LanguageChanged` lifecycle (caught by Verifier on 2026-12-02)**:
   - `FeatureCard` must refresh lock text (`ApplyLockState()`) on `Loaded` in case language changed while unloaded/detached, and guard `OnLanguageChanged`'s `Dispatcher.UIThread.Post` with `if (IsLoaded)` so a queued callback cannot flip `_activeGlow.Opacity` back on after `Unloaded`.

## 2026-12-02 (Learned during Part B `agy/s21-loc-controls-b` @ `a58152fba`)

7. **`WebHost.NoEngineReason` is asserted by `WebHostProbeTests`**:
   - Keep `NoEngineReason` as a `const string`; skip overwriting `_txtReason.Text` in constructor when `reason == NoEngineReason` so `{loc:Str webhost_unavailable_no_engine}` stays live while probe tests remain green.

8. **`DevicesSettingsSection.PopulateMicDevices()` system default entry**:
   - `PulseMicSource`/`WinMmMicSource` supply `SpeechInputDevice(-1, "System default")`. Map `dev.Index < 0` to `Loc.Get("set2_mic_system_default")` and refresh `Tag < 0` `ComboBoxItem.Content` in `OnLanguageChanged` (guarded by `IsLoaded`) to preserve `Tag` and `SelectedIndex` without firing `SelectionChanged`.

9. **Avalonia UI-thread affinity in tests (`WorkshopAccordion`)**:
   - Instantiate controls like `WorkshopAccordion` inside `AvaloniaTestDispatcher.RunAsync`, not on the xUnit thread.
