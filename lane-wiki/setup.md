# Lane Setup and Pre-Check (2026-12-01)

## Base Repository and Refs
- On 2026-12-01, checked out `CC-Labs-it/Conditioning-Control-Panel` commit `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`) to local branch `agy/base`.
- As of 2026-12-01, `origin/main` is at `3e548931e9b4a8315efaa509e1ff16026adb3c36` (v7.4.2). Workers check WPF line citations against `origin/main` (via `git show origin/main:<path>` or line numbers verified on `origin/main`).
- Added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Installed `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.
- Note on git config: the initial clone had single-branch fetch (`+refs/heads/main:refs/remotes/origin/main`), so explicit refspec fetches were used to populate `origin/sync/73-linux` and `origin/main`.

## Fork Branch Availability (2026-12-01)
`git ls-remote fork` returned nothing for all four row branches and the report branch:
- `agy/s14-billboard-link-copy`
- `agy/s14-deeper-hub-stale`
- `agy/s14-deeper-tab-retire`
- `agy/s14-bark-playeyes-alias`
- `agy/report-agy6-shell-nav-billboard-n2`

## Open PR Overlap Pre-Check (2026-12-01)
Checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching the target files:
- PR #6018 (`avalonia-port/agy-s12-billboard-live-card` -> `sync/73-linux`): adds `LiveCardsProvider` and lobby lease in `MainShellWindow.DashboardBillboard.cs`. Does not implement Link clipboard fallback (`ShowLinkCopiedAsync`).
- PR #6039 (`avalonia-port/agy-s14-billboard-launch` -> `sync/73-linux`): implements `BillboardActionKind.Launch` in `MainShellWindow.DashboardBillboard.cs`. Does not touch Link clipboard fallback.
- PR #5867 (`avalonia-port/cloud-r72-s12-shell-deeper-tab-1` -> `port/7.2`): touches `OpenDeeperLibraryFolder` and `UpdateDeeperWelcomeCardVisibility`, keeps `BtnDeeper_Click` and `HasSeenDeeperTab`. Does not cover stale editor handles, `OpenDeeperFile`/`OpenDeeperBundledDemo` dialogs, or retiring `HasSeenDeeperTab`/`BtnDeeper_Click`.
- PR #5993 (`avalonia-port/gap-app-startup` -> `sync/73-linux`): only changes the `"fyp"` branch in `MainShellWindow.TabNavigation.cs`. Does not touch `"playeyes"`, `BarkTabAliases`, or `"deeper"`.

## Build and Test Serialization
- Machine has 2 CPUs and 8 GB RAM.
- All `dotnet build` and `dotnet test` invocations across workers and verifier must be wrapped in `flock /tmp/dotnet.lock ...`.
- Always filter tests: `dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<TestClass>"`.
