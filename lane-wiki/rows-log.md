# Row Outcomes & Decisions (`agy6-deeper-editor-n2`)

## Row 1: `s14-deeper-force-close` (2026-12-01)
- Branch: `agy/s14-deeper-force-close` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `086c2da2e393b8eb8df2d37b2b15724852ff2701` (`fix(deeper): force-close open Deeper editors on shell shutdown, as WPF`).
- Diff stat: `5 files changed, 228 insertions(+), 2 deletions(-)` (230 changed lines).
- Verifier: first pass REJECT (`f5e883f925865317b2787387583ec9cf`) caught Avalonia 11 `OwnerWindowClosing` firing before `MainShellWindow.OnClosing` on direct `Close()`, tray hide, and Lockdown (see [avalonia-closing-order.md](avalonia-closing-order.md)); second pass PASS (`5b750f823ebdbb1e80f723a158284b2c`); `DeeperEditorForceCloseTests` 4/4 passed (plus 23/23 `ShellTrayTests` in worker run).
- Key lesson: deferring `WindowCloseReason.OwnerWindowClosing` when `!_suppressDirtyPromptOnClose && Owner is MainShellWindow` (without cancelling or tearing down) lets `MainShellWindow.OnClosing` decide first, matching WPF so real exit runs `ForceCloseAll()` + teardown while tray hide and Lockdown cancel cleanly with the editor intact.

## Row 2: `s14-deeper-preview-reset` (2026-12-01)
- Branch: `agy/s14-deeper-preview-reset` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `af60f230407f0c87fe0529f5b653fa4e81980a4a` (`fix(deeper): reset preview duration, playhead, and local media in TeardownPreview`).
- Diff stat: `3 files changed, 234 insertions(+), 19 deletions(-)` (253 changed lines).
- Verifier: PASS (`2576ad2698194e6501d8ed4bb0ca8d73`); `DeeperEditorPreviewResetTests` 3/3 passed (plus 75/75 across `DeeperEditorPartBTests`, `DeeperEditorParityTests`, `DeeperRowsTests` in worker run).
- Key lesson: unguarded `IDeeperLocalAudio.Dispose()` throws inside `DisposeLocalAudio()` can escape `async void Window_Closing` and abort the headless test host; guarding `a.Dispose()` protects both `TeardownPreview` and `DisposePlayback`.
- Friction: first worker `dotnet test` run deadlocked `/tmp/dotnet.lock` (see [dotnet-lock.md](dotnet-lock.md)); cold Release compile in verifier exceeded 240s, so standard timeout was bumped to 360s.

## Row 3: `s14-deeper-select-sync` (2026-12-01)
- Branch: `agy/s14-deeper-select-sync` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `84a2d21deedd9a613b24706d96b8ba0fc3867c66` (`fix(deeper): sync selection, deletion, and curve reset state, as WPF`).
- Diff stat: `6 files changed, 253 insertions(+), 33 deletions(-)` (286 changed lines).
- Verifier: PASS (`057e13131e0d6c7b44d83045c77c251d`); `DeeperEditorSelectSyncTests` 6/6 passed (plus 39/39 across `DeeperEditorInteractionTests` and `DeeperEditorPartBTests` in worker run).
- Key lesson: centralizing haptic removal in `RemoveHapticFromModel(HapticEvent)` keeps single and bulk delete consistent on dropping empty `"primary"` tracks while preserving named tracks; `RefreshSelectionVisuals()` is the single sync point for Ctrl+Click, rubber-band, and SelectAll.

## Row 6: `s14-deeper-scrollbar` (2026-12-01)
- Branch: `agy/s14-deeper-scrollbar` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `004fa7dd119638c8ecf75d9ad3165d06c08ed58e` (`port(deeper): accent-tinted ScrollBar chrome in DeeperEditorWindow, as WPF`).
- Diff stat: `3 files changed, 251 insertions(+), 7 deletions(-)` (258 changed lines).
- Verifier: PASS (`6d2871df7ea3750e403212bd3c9c39e2`); `DeeperEditorScrollBarChromeTests` 2/2 passed (plus 16/16 regression in worker run).
- Key lesson: placing `DeeperScrollBarRepeat`, `DeeperScrollBarThumb`, and implicit `{x:Type ScrollBar}` `ControlTheme`s at the top of `DeeperEditorWindow` `<Window.Resources>` scopes them to the editor without leaking to other windows and avoids any merge conflict with PR #5891 (`HeroEffectMenuPresenter` at bottom of `<Window.Resources>`).

## Row 4: `s14-deeper-file-ops` (2026-12-01)
- Branch: `agy/s14-deeper-file-ops` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `8e818129a` (`fix(deeper): delegate editor file ops to App.DeeperLibrary, toast on export success, and reset clean validation tooltip`).
- Diff stat: `3 files changed, 255 insertions(+), 39 deletions(-)` (294 changed lines).
- Verifier: PASS (`db686974142374bbf990f6ee3651b06c`); `DeeperEditorFileOpsTests` 3/3 passed (plus 21/21 across `DeeperEditorPartBTests` and `DeeperEditorParityTests` in worker run).
- Key lessons:
  - In headless Avalonia tests mocking `IStorageProvider` via `AvaloniaLocator`, bind the storage provider BEFORE constructing `DeeperEditorWindow` (`TopLevel` resolves `IStorageProviderFactory` during construction).
  - Keeping static fallbacks when `App.DeeperLibrary == null` preserves standalone headless tests (`DeeperEditorPartBTests`, `DeeperEditorParityTests`) and sibling callers (`MainShellWindow.DeeperHub.cs`, `NewEnhancementDialog.axaml.cs`, `EnhancementPlayerWindow.axaml.cs`) while delegating desktop/library sessions to `App.DeeperLibrary`.

## Row 5: `s14-deeper-menu-chrome` (2026-12-01)
- Branch: `agy/s14-deeper-menu-chrome` stacked on `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fd50c5c0f`).
- Commit: `94f419184` (`port(deeper): style File and timeline menus to match WPF chrome`).
- Diff stat: `3 files changed, 266 insertions(+), 13 deletions(-)` (279 changed lines).
- Verifier: PASS (`2ab778f3659b5505f76f7db60523c612`); `DeeperEditorMenuChromeExtraTests|DeeperEditorMenuChromeTests` 4/4 passed (plus 17/17 across `InputMenuThemeTests` and `DeeperEditorPartBTests` in worker run).
- Key lessons:
  - `Application.Styles` (`Theme/InputMenus.axaml:11-25`) beats `<ControlTheme>` setters/triggers on `ContextMenu MenuItem` and `MenuItem MenuItem`; overriding row properties in `<Window.Styles>` alongside `<ControlTheme>` templates is required so rounded pink hover and `Opacity=0.45` do not win.
  - Preserving `PART_Popup`/`PART_LayoutRoot`/`PART_HeaderPresenter`/`PART_ItemsPresenter` keeps trunk `InputPopupFx` fade and `PanicSurfaces.CloseAllForPanic()` attached.
  - Headless `new DeeperEditorWindow()` starts with `_totalSeconds = 180` (vs `new DeeperEditorWindow(new Enhancement(), null)` starting at `0`), allowing real rule pin layout without reflection.
