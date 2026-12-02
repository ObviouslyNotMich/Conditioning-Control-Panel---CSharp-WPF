# Avalonia `OwnerWindowClosing` Ordering vs WPF

- On 2026-12-01, during Row 1 (`s14-deeper-force-close`) verification on `CC-Labs-it/Conditioning-Control-Panel@fd50c5c0f`, we discovered a critical Avalonia 11 vs WPF closing-order difference:
  - In WPF, `MainWindow.OnClosing` runs BEFORE owned child windows close, so `MainWindow.WindowChrome.cs:297-301` can decide tray hide / Lockdown refusal / real exit, and force-close owned `DeeperEditorWindow` instances only on real exit.
  - In Avalonia 11, calling `MainShellWindow.Close()` fires `Closing(WindowCloseReason.OwnerWindowClosing)` on every owned window (`OwnedWindows`) BEFORE `MainShellWindow.OnClosing` runs. If any owned window sets `e.Cancel = true`, `MainShellWindow.OnClosing` is skipped completely.
- Consequence:
  - If an owned dirty `DeeperEditorWindow` cancels `OwnerWindowClosing` (to show `UnsavedChangesDialog`), it blocks direct X-button exit (no tray), blocks X-to-tray hide, and prevents Lockdown's `EscapeKinds.Close` tripwire from running in `MainShellWindow.OnClosing`.
  - Conversely, if `DeeperEditorWindow` tears down preview/playback on `OwnerWindowClosing` before `MainShellWindow.OnClosing` runs, a tray hide or Lockdown cancellation leaves the editor open with dead playback/preview.
- Safe pattern: defer `OwnerWindowClosing` when `Owner is MainShellWindow` (return early without cancelling or tearing down), letting `MainShellWindow.OnClosing` decide first and call `ForceCloseAll()` only on real exit.
