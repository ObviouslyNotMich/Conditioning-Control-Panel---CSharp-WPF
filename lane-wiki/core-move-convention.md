# Core Move Convention (`InternalsVisibleTo`)

Dated: 2026-11-29 (observed on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` and PR #5905 `9d2e36219`).

- `CCP.Core/Properties/AssemblyInfo.cs` declares `[assembly: InternalsVisibleTo(...)]` for `ConditioningControlPanel`, `ConditioningControlPanel.Tests`, `CCP.Core.Tests`, `CCP.Avalonia`, and `CCP.Avalonia.Tests`.
- Pure logic files moved from WPF (`ConditioningControlPanel/...`) to `CCP.Core/...` with `git mv` keep their `ConditioningControlPanel.*` namespace so WPF and Avalonia both see the type directly with zero duplicate wrapper (e.g., `9d2e36219` moved `TakeoverFullscreenRetry.cs` with 0 insertions/0 deletions).
- Keeping a same-named class in WPF causes a type collision because of `InternalsVisibleTo` (documented at `CCP.Core/Services/Reset/UiThreadExit.cs:5`).
- Only change `internal` to `public` if an assembly outside `InternalsVisibleTo` needs it; otherwise `git mv` alone is cleanest and minimizes diff size.
