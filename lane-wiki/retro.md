# Retrospective: Row 1 Worker Session (`s14-assets-packs-strip`, 2026-12-01)

Target session: Row 1 worker (`1da574842dc3f0af9e69d00af2ffcd07`) on branch `agy/s14-assets-packs-strip`, base `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`), initial commit `cf51c33cba` (rejected by verifier `3deba9d4f3cf29bdc7e363d210fb1036`), final verified commit `706e427957e3784fde28c8e42e69b84c6463f0d3` (`partial`, 297 changed lines, 15/15 filtered tests passing).

Why this session went worst across the 4 lane workers:
- Hit ~40+ minutes of `/tmp/dotnet.lock` starvation caused by sibling MSBuild/VBCSCompiler server processes.
- Scope exceeded the 300-line PR diff cap, requiring mid-run splitting into Part 1a (297 lines) and deferred Part 1b (`BtnPackDownload_Click`).
- Only row rejected on first verification pass (3 lifecycle/test findings requiring a fix-and-reverify cycle).

## Improvement Candidates (Ordered by Severity)

### 1. Tooling and Build Serialization: Replace raw `flock /tmp/dotnet.lock` with a locked wrapper script (High)
- **What happened**: All 4 workers launched `flock /tmp/dotnet.lock dotnet test ...` per the lane instructions. .NET spawns persistent `MSBuild` and `VBCSCompiler` background nodes that inherit fd 3 on `/tmp/dotnet.lock` and stay alive after `dotnet test` exits (~15 min idle timeout), starving sibling workers for ~40-50 minutes until workers individually diagnosed the fd leak and switched to `flock -o` plus `--disable-build-servers -p:UseSharedCompilation=false`.
- **Environment fix**: Add a small repo or runner helper script (for example `.github/scripts/dotnet-locked.sh`) containing:
  ```bash
  set -euo pipefail
  export MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1
  exec flock -o /tmp/dotnet.lock dotnet "$@" --disable-build-servers -p:UseSharedCompilation=false
  ```
  Reference that script in the lane brief instead of raw `flock /tmp/dotnet.lock dotnet`.

### 2. Automated Checks and Coding Standards: Catch Avalonia tab static-event leaks mechanically and in review (High)
- **What happened**: In `cf51c33cba`, the Row 1 worker subscribed to static `ContentPackService.Current` in the `AssetsTabView` constructor, unsubscribed only in `Unloaded`, and re-subscribed after `await svc.GetAvailablePacksAsync()` without checking `VisualRoot == null`. That leaked both unshown tabs (like `AssetsTabView` in `MainShellWindow.axaml:1958`, which starts `IsVisible="False"`) and tabs closed while an async fetch was in flight. The verifier caught all three issues and the follow-up test proved 2 leaked 401 notifications before the fix (`706e427957`).
- **Existing checks checked**: `.github/scripts/core-guards.sh` (at `ab1886865d`) enforces forbidden APIs in `CCP.Core/` and XAML `clr-namespace` rules with a ratchet baseline, but has no Avalonia view lifecycle check. No `CODING_STANDARDS.md` exists in the repo, and `CLAUDE.md` (18.5 KB, 297 lines) does not point workers or reviewers to the `AttachedToVisualTree`/`DetachedFromVisualTree` + `VisualRoot == null` tab pattern (`LeashTabView.axaml.cs:44`, `DiscordTabView.axaml.cs:78`, `SettingsTabView.axaml.cs:68,248`).
- **Environment fix**:
  - **Mechanical check** (in `.github/scripts/core-guards.sh` or a sibling `avalonia-guards.sh` using the same ratchet-baseline pattern): flag static-service `+=` subscriptions inside `CCP.Avalonia/Views/Tabs/` constructors paired with `Unloaded` instead of `DetachedFromVisualTree`.
  - **Review judgement rule** (add a short `CODING_STANDARDS.md` read by verifiers, keeping `CLAUDE.md` lean): require checking every `await` and `Dispatcher.UIThread.Post` callback in Avalonia views for `if (VisualRoot == null) return;` before touching UI state or re-subscribing to static services.

### 3. Information Access: Surface `.github/scripts/cloud-test-env.sh` and avoid inferring test breakage from historical ledger prose (Medium)
- **What happened**: In its first completion report, Row 1 skipped running `AssetsTabTests` pack-card cases on the assumption that `MainShellWindow` failed font creation (`Segoe UI Black`) on headless Linux based on historical notes in `docs/avalonia-parity.html`. In reality, both Row 2 (`23/23` in `AssetsTabTests`) and Row 1's verifier (`7/7` in `AssetsTabTests.PackCard*`) ran cleanly without font failures. Moreover, `.github/scripts/cloud-test-env.sh` already exists in the repo for cloud fontconfig issues, but workers had no pointer to it.
- **Environment fix**: Add a one-line pointer in worker briefs (or `CLAUDE.md` Build section) noting `.github/scripts/cloud-test-env.sh` when font errors occur, and instruct workers to run targeted sibling test filters directly rather than skipping based on older parity-ledger notes.

### 4. Task Decomposition and Tool Economy: Pre-split rows exceeding ~150 WPF spec lines before dispatch (Medium)
- **What happened**: Row 1 pointed to ~250 lines of WPF code (`MainWindow.Assets.cs:50-73,92-104,161-178,296-385,405-413,459,2043-2188` plus `AssetsTabView.xaml:75-81`). Fitting production code, headless tests, and parity ledger under the 300-line PR cap was not possible without splitting Part 1a (292 -> 297 lines) from Part 1b (`BtnPackDownload_Click`), leaving only 3 lines of budget headroom during verifier rework and forcing dense test formatting.
- **Environment fix**: When slicing lane rows upfront, keep each row's WPF source footprint under ~150 lines (for example splitting `packs-strip-binding` from `packs-strip-download`) so workers have ~100 lines of test and review-fix headroom inside the 300-line cap.
