# Setup and Port Rules (agy6-shell-small-n2)

Recorded on 2026-12-01.

## Base Refs
- Repository: `CC-Labs-it/Conditioning-Control-Panel` at `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`.
- Fork remote `fork`: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- As of 2026-12-01, `agy/base` and `origin/sync/73-linux` are at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.
- As of 2026-12-01, `origin/avalonia-port/agy-win-feature-intro` (PR #5973 head) is at `CC-Labs-it/Conditioning-Control-Panel@c16618b7276f5237fe5e7ef775ebf6dc7165e5cc` (2 commits ahead of `ab1886865`).
- As of 2026-12-01, `origin/main` (WPF spec reference) is at `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36`.

## Pre-Run Checks (2026-12-01)
- Fork check (`git ls-remote fork`): none of the 5 row branches (`agy/s14-banner-timers-dispose`, `agy/s14-sparkles-adopt-ledger`, `agy/s14-lockdown-poss-exclude`, `agy/s14-intro-one-account`, `agy/s14-intro-bullet-type`) existed on `fork`.
- Upstream open-PR scan (614 open PRs on `CC-Labs-it/Conditioning-Control-Panel`):
  - PR #5268 touches `MainShellWindow.ServerBanners.cs` (only passes `BoardService.Shared.OnMarquee` to `GetMarqueeMessageAsync`; does not dispose startup timers or guard closed shell).
  - No open PR touches `SparklesHead.cs`.
  - PR #5651 touches `LockdownTabView.axaml` (only adds 40/50 minute duration ComboBox items; does not set `PossessionTree.Exclude`).
  - PR #3954 touches `FeatureIntroPopup.axaml.cs` (only localizes `remotemedia` copy).
  - PR #5973 touches `FeatureIntroPopup.axaml.cs` (adds panic close and generation guard; does not change `one-account` CTA or `BuildBullets` typography).
- Conclusion: all 5 rows are unclaimed and not already implemented.

## Machine Constraints and Build Serialization
- Machine has 2 CPUs and 8 GB RAM.
- All `dotnet build` and `dotnet test` commands MUST be serialized under `flock -o /tmp/dotnet.lock` with `--disable-build-servers` (so `VBCSCompiler` does not inherit the lock FD or linger; see [dotnet-flock-build-servers.md](dotnet-flock-build-servers.md)):
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~<TestClass>"`
- Never run the full `CCP.Avalonia.Tests` suite.

## Mandatory Port Rules
1. WPF (`ConditioningControlPanel/`) is the spec; also check runtime hooks in `ConditioningControlPanel/App.xaml.cs` and services, not only XAML.
2. Smallest complete change, reusing existing trunk seams (one lock, one hook, one cancel path).
3. TDD: write a failing headless test first (red), then implement the minimal fix (green). For safety paths, record the exact pre-fix failure output.
4. Keep diff under 300 changed lines against START ref (tests included).
5. Only update `docs/avalonia-parity.html` if the PR/row already edits a ledger row there; touch no other rows, and never set "verified".
6. Never rebase or squash existing commits on stacked branches (e.g., PR #5973).
7. Commit message format: `fix(<area>): ...` or `port(<area>): ...`.
8. Plain punctuation in docs, comments, commit messages, and strings: no em dashes, no en dashes, no exclamation marks. Every new user string goes into all 10 language files. Cite WPF as `file:line` checked on `origin/main`.
9. Never commit `.agents/` into any row branch.
