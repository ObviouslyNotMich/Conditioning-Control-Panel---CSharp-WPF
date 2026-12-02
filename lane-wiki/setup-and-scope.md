# Setup and Scope (`agy8-s22-winter-core`)

- **2026-12-02 UTC**: Checked out `CC-Labs-it/Conditioning-Control-Panel@8b0c6551575b0f2b648921354bc89ef9ef849ab4` (`avalonia-port/main-20261202-compat`) as local branch `agy/base`.
- **2026-12-02 UTC**: Added remote `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`).
- **2026-12-02 UTC**: Verified row `s22-winter-core` is untaken on both `origin` (`refs/heads/avalonia-port/*`) and `fork` (`refs/heads/agy/*`).
- **2026-12-02 UTC**: Audited open PRs on `CC-Labs-it/Conditioning-Control-Panel` (200-PR scan): none touch `CCP.Core/Services/Season/` or `WinterSettingsCard` (PR #6036 only touches profile backup `SeasonAdvanced`).
- **2026-12-02 UTC**: Installed agent skills from `origin` (`chore/agents-skills-port` / `port/7.2`) into `~/.agents/skills` and `~/.gemini/skills` (kept outside git branches).
- **2026-12-02 UTC**: Row `s22-winter-core` ledger references in `docs/avalonia-main-sync-20261202.html` and `docs/avalonia-parity.html` (as of `CC-Labs-it/Conditioning-Control-Panel@8b0c6551575b0f2b648921354bc89ef9ef849ab4`):
  - WPF commits on `origin/main`: `f4b6705ea6`, `5c5b420dbc`, `30a8e20b7a`, `a61ff6b878`.
  - WPF reference files: `ConditioningControlPanel/Services/Season/WinterSeason.cs`, `SeasonCues.cs`, `WinterAudio.cs`, `Views/Controls/AppSettings/WinterSettingsCard.xaml(.cs)`, `Views/Controls/AppSettings/GeneralSettingsSection.xaml`, `App.xaml.cs`.
  - Avalonia targets: `CCP.Core/Services/Season/WinterSeason.cs`, `SeasonCues.cs`, `WinterAudio.cs` (pure logic, no WPF/Avalonia refs), `CCP.Avalonia/Views/Controls/AppSettings/WinterSettingsCard.axaml(.cs)`, `GeneralSettingsSection.axaml`, `App.axaml.cs` (or startup wiring), all 10 language JSON files if needed.
  - Tests: `Tests/CCP.Core.Tests/WinterSeasonTests.cs` (date window & toggle), `Tests/CCP.Avalonia.Tests/WinterSettingsCardTests.cs` (card bind).
  - Downstream lanes (`s22-winter-sounds`, `s22-winter-snowfall`, `s22-winter-hats`, `s22-winter-gift`) depend on `s22-winter-core`; keep API WPF-shaped.
