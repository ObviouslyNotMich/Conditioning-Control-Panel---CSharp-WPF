# Swarm Report — `agy-s20-free`

- **Date:** 2026-11-29
- **Base (`agy/base`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`, branch `sync/73-linux`)
- **Upstream:** `CC-Labs-it/Conditioning-Control-Panel`
- **Fork:** `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`

## Rows

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass / Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s20-browser-fullscreen-screen` | `agy/s20-browser-fullscreen-screen` | `37a1aef8b1b21b7d08f23621b1fa199d17fd5c5b` | done | `CCP.Core/Services/Browser/BrowserFullscreenScreen.cs` (git mv from WPF), `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserFullscreen.cs`, `Tests/CCP.Core.Tests/BrowserFullscreenScreenTests.cs`, `Tests/CCP.Avalonia.Tests/BrowserEmbeddedFullscreenTests.cs`, `docs/avalonia-main-sync-20261125.html` (+69/-8 vs START `dcd8b9836`; +627/-22 vs `ab1886865d`) | `BrowserFullscreenScreenTests`: 6 pass / 0 fail; `BrowserEmbeddedFullscreenTests` + `TakeoverFullscreenRetryTests`: 21 pass / 0 fail | Fast-forward on PR #5905; red-before-green verified (CS0103 Core red; 2/5 Avalonia red before fix); verifier PASS; live multi-monitor & Windows WPF build pending. |
| `s20-lang-relabel` | `agy/s20-lang-relabel` | `6f49683839c6503a1181f395e9fc00e9723bdbbb` | done | `CCP.Avalonia/Views/Controls/SectionTabStrip.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs`, `CCP.Avalonia/Views/Controls/AppSettings/GeneralSettingsSection.axaml.cs`, `Tests/CCP.Avalonia.Tests/OpenPageRelabelTests.cs`, `docs/avalonia-main-sync-20261125.html` (+396/-4 vs START `6ff4dd4c5`; +473/-14 vs `ab1886865d`) | `OpenPageRelabelTests` + `PanelDoorLinkShellTests` + `WindowConfirmationParityTests` + `SectionStripWindowTests` + `AppSettingsRefreshTests` + `SyncHealthTitleTests`: 33 pass / 0 fail | Fast-forward on PR #5674; red-before-green verified (3/4 failed before fix, including Lockdown Games-pill relabel); `5c660cad5e` needed test-only pin in Avalonia (`IconLabel` / `{loc:Str}` already hold bindings); verifier PASS. |
| `s20-mod-creator-draft` | `agy/s20-mod-creator-draft` | *(not pushed)* | blocked | — | — | Stopped per rule 5 (exceeds ~600-line cap) and PR #5776 base mismatch (`port/7.2` lacks `sync/73-linux` files & loc keys). |

## Skipped / Blocked Rows

- **`s20-mod-creator-draft` (blocked, START `avalonia-port/cloud-r72-s11-win-mod-creator-2`, PR #5776 @ `a1f9086e5`):**
  1. **Line-budget overflow (rule 5):** Against its merge-base `origin/port/7.2` (`8e67dba1da`), PR #5776 already carries `17 files changed, 1134 insertions(+), 2 deletions(-)` (1,136 changed lines) before adding `s20-mod-creator-draft` (~400+ lines for `ModCreatorDraftStore`, `ModCreatorDraftGate`, `ModCreatorWindow.Draft`, `ModManagerDialog`, and atomic-save tests), which would put the PR around ~1,550+ changed lines (well over the ~600-line cap).
  2. **PR base mismatch (`port/7.2` vs `sync/73-linux`):** PR #5776 targets `port/7.2` and does not contain `sync/73-linux` (`ab1886865d`). The WPF source files to `git mv` (`ConditioningControlPanel/Services/ModCreatorDraftStore.cs`, `ConditioningControlPanel/Services/ModCreatorDraftGate.cs`), `docs/avalonia-main-sync-20261125.html`, and the five `mod_draft_*` localization keys (`btn_mod_draft_restore`, `btn_mod_draft_discard`, `mod_draft_strip`, `mod_draft_restored`, `mod_draft_restore_failed`) do not exist on `a1f9086e5` or on `origin/port/7.2`. Rule 6 permits merging only `origin/<PR base>` (`origin/port/7.2`), not `origin/sync/73-linux`.
  3. **Unblock path:** Merge PR #5776 first and start `s20-mod-creator-draft` cleanly from `sync/73-linux`, or restack PR #5776 onto `sync/73-linux` with an explicit waiver on the 600-line cap.

## Tests That Already Failed on `agy/base`

- None observed across the filtered test classes run on `agy/base`-descended PR heads (`BrowserFullscreenScreenTests`, `BrowserEmbeddedFullscreenTests`, `TakeoverFullscreenRetryTests`, `PanelDoorLinkShellTests`, `WindowConfirmationParityTests`, `SectionStripWindowTests`, `AppSettingsRefreshTests`, `SyncHealthTitleTests`). Per resource rules, the full `CCP.Avalonia.Tests` suite was not run on this 2-CPU / 8 GB VM.

## Lane Wiki & Retrospective

- See `lane-wiki/index.md` and `lane-wiki/retro.md` (retrospective on the worst worker session `s20-lang-relabel`, including the `flock /tmp/dotnet.lock` `VBCSCompiler` fd-inheritance deadlock fix `flock -o ... --disable-build-servers`).
