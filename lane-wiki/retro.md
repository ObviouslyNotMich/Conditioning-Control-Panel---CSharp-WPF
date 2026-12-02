# Retrospective: Lane agy16-a11y-a (2026-12-02)

Target session: Worker `36ec65d1` on row `s21-a11y-icons-a` (`CC-Labs-it/Conditioning-Control-Panel@ab1886865d` -> `fb3caac5e7`), which required one verifier round-trip (`853e73a5`) before passing.

Ranked by severity.

## 1. Automated Check: Detect LocalValue Shadowing of `{loc:Str}` Bindings and Hardcoded `AutomationProperties.Name` in AXAML

- **Category**: Automated checks
- **Evidence**:
  - Worker `36ec65d1` left `ToolTip.SetTip` and `AutomationProperties.SetName` in `MainShellWindow.Inbox.cs:76-78` alongside `{loc:Str inbox_tooltip}` in `MainShellWindow.axaml:1316-1317`. Because `StrExtension` binds at `BindingPriority.Template` (`CCP.Avalonia/Localization/StrExtension.cs:46`), code-behind `SetTip`/`SetName` wrote `BindingPriority.LocalValue` and silently broke live language switching on `BtnInbox`.
  - `DevicesSettingsSection.axaml:122,338` already carried hardcoded English `AutomationProperties.Name` attributes while `ToolTip.Tip` used `{loc:Str ...}`. Because the worker searched for controls without `AutomationProperties.Name`, it missed those stale hardcoded names until the verifier inspected `Views/Controls`.
  - As of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `.github/workflows/build.yml` has no static AXAML/localization lint catching hardcoded `AutomationProperties.Name` when `ToolTip.Tip` is `{loc:Str ...}` or detecting `SetTip`/`SetName` shadowing an existing `{loc:Str}` binding.
- **Suggested improvement**:
  - Add a fast unit test or Roslyn/XAML lint check in `Tests/CCP.Avalonia.Tests/` that scans `.axaml` files for any element carrying both `ToolTip.Tip="{loc:Str ...}"` and a non-`{loc:Str ...}` literal `AutomationProperties.Name`, and fails CI.
  - Require every localization/a11y headless test to assert at least one non-English language switch (`LocalizationManager.Instance.SetLanguage("de")`) across every control it verifies, not a subset.

## 2. Tooling / Environment: `flock` Without `-o` Leaks Lock FD Into `VBCSCompiler`

- **Category**: Tool economy / Environment
- **Evidence**:
  - The lane brief recommended `flock /tmp/dotnet.lock` to serialize `dotnet test`. During the worker's run, canceling a build left Roslyn's background `VBCSCompiler` server holding the inherited lock file descriptor (FD 3), blocking subsequent `flock` callers until the worker switched to `flock -o /tmp/dotnet.lock` (close FD before exec).
- **Suggested improvement**:
  - Update the lane brief template and setup scripts to specify `flock -o /tmp/dotnet.lock` (or `dotnet test -p:UseSharedCompilation=false` under `flock -o`) so build daemons never hold the serialization lock after a command exits or is canceled.

## 3. Navigation: Document `ButtonAccessibleName` Coverage Boundary Beside `CLAUDE.md:155`

- **Category**: Navigation
- **Evidence**:
  - As of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `CLAUDE.md:155` notes that an icon-only button needs `AutomationProperties.Name`, but does not point to `CCP.Avalonia/Controls/ButtonAccessibleName.cs`, `CCP.Avalonia/Controls/HelpPopover.cs:90`, or `CCP.Avalonia/Localization/StrExtension.cs:46`.
  - Both the worker and the verifier had to spend exploration turns rediscovering which icon buttons `ButtonAccessibleName` covers automatically (pure `Control` content without `TextBlock` descendants) versus which require explicit XAML bindings (string/`TextBlock` glyphs and `ToggleButton`) and how `Template` vs `LocalValue` binding priority behaves.
- **Suggested improvement**:
  - Add a one-line navigation pointer at `CLAUDE.md:155` naming `CCP.Avalonia/Controls/ButtonAccessibleName.cs` and `CCP.Avalonia/Localization/StrExtension.cs` (`Template` priority; do not overwrite with `LocalValue` setters).

## 4. Information Access: Subagent Transcript Path Unavailable in `manage_subagents`

- **Category**: Information access
- **Evidence**:
  - Running `manage_subagents(Action="list")` returned `role`, `type`, `conversationId`, and `state`, without a `transcript` URI, and no `transcript*.jsonl` files were found under `/home/antigravity/.gemini/jetski/brain`. The retrospective had to rely on the worker and verifier summary messages plus git history rather than full tool-call traces.
- **Suggested improvement**:
  - When subagent transcripts are not persisted to disk, ask workers to include a brief "friction / retries" bullet in their completion report so retrospectives still capture wasted exploration or tool retries accurately.
