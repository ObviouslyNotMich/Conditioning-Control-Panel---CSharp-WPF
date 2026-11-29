# Row: `views-tab-discord`

- Date: 2026-11-29
- Base: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`origin/sync/73-linux`)
- Branch pushed to `fork`: `agy/rescout-views-tab-discord` at commit `65ab36e2b4bd99507e28ad5104978ad2b54f1d18`
- Status: `stub` (verified PASS on first review by independent verifier)

## Key Findings (as of `ab1886865d`, 2026-11-29)
- Closed previously claimed "inert" surfaces (all wired on `sync/73-linux`):
  - Vat (`MainShellWindow.ProfileVat.cs:54,88,157,197,239`, `MainShellWindow.axaml.cs:151`)
  - Faucet (`MainShellWindow.ProfileFaucet.cs`, `.ProfileFaucetAmbient.cs`, `.ProfileFaucetFeedback.cs`)
  - Wardrobe & Cosmetics (`MainShellWindow.ProfileWardrobe.cs`, `.ProfileCosmetics.cs`, `DiscordTabView.axaml.cs:225,259-260,285,290,511`)
  - Spiral plate (`MainShellWindow.ProfileSpiral.cs`, `DiscordTabView.axaml.cs:502-507`)
  - Customize (`MainShellWindow.ProfileWardrobe.cs:179,216`, `DiscordTabView.axaml.cs:487`)
  - Login/Discord notice, Discord handle open/clipboard, display name/delete, privacy/gear, share, back-to-me/search/clear, help, tab FX.
- Genuine open gaps retained:
  1. Own-card `BtnProfileLinkDiscord` + post-link `RefreshPrivacyActions()` - OPEN PR `#5958` (`sync/73-linux <- avalonia-port/s21-discord-tab-a`). Note: `#5958` proposes flipping the row to `wired`, so merging both should keep gaps (2)-(4) until they land.
  2. `BtnProfileShare` missing `ToolTip.ShowOnDisabled="True"` (`DiscordTabView.axaml:580-591` vs WPF `DiscordTabView.xaml:690`) - unblocked, no open PR.
  3. `TxtProfileEquippedTitle` missing `StretchDirection="DownOnly"` `Viewbox` + hover tooltip (`DiscordTabView.axaml:484-486` vs WPF `DiscordTabView.xaml:571-578`) - unblocked, no open PR.
  4. `TxtProfileNextUp` ("Next up" showcase line) unconditionally hidden (`MainShellWindow.ProfileCard.cs:166-175` vs WPF `MainWindow.ProfileCard.cs:328-341,357-367`, even though `CCP.Core/Models/Achievement.cs:68` already exists) - unblocked, no open PR.
- Closed/merged PRs removed from open-gap text: `#3557` (CLOSED), `#5275` (MERGED).

## Candidate Free Code Gaps (< ~200 lines, not coded)
1. `BtnProfileShare` `ToolTip.ShowOnDisabled="True"` in `DiscordTabView.axaml:580-591` (~1 line + test).
2. `TxtProfileEquippedTitle` `DownOnly` `Viewbox` + tooltip in `DiscordTabView.axaml:484-486` (~8 lines + test).
3. `TxtProfileNextUp` / `FindNextAchievementName` in `MainShellWindow.ProfileCard.cs:166-175` (~15 lines + test).
