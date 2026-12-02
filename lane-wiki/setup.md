# Lane Setup (`agy6-deeper-editor-n2`)

- On 2026-12-01, repo `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` was checked out to local branch `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`).
- On 2026-12-01, remote `fork` was configured to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-01, `origin` had single-branch refspec `+refs/heads/main:refs/remotes/origin/main`; explicit tracking refs were fetched:
  - `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` = `fd50c5c0fa52c86251ef369948d6e1860bac7aa5` (PR #5892, START ref for all 6 rows; PR base `port/7.2`).
  - `origin/port/7.2` = `8e67dba1da0ccda94eab9aab9eaaca014b928a35`.
  - `origin/avalonia-port/cloud-r72-s12-theme-inputs-1` = `f59a8598074ff29b7ce666c6f5809157162fdda8` (PR #5891, styles `HeroEffectMenu` only).
  - `origin/main` = `3e548931e9b4a8315efaa509e1ff16026adb3c36`.
- On 2026-12-01, `git ls-remote fork 'refs/heads/agy/*'` showed none of the 6 `agy/s14-deeper-*` branches exist on `fork`.
- On 2026-12-01, open PR audit on `CC-Labs-it/Conditioning-Control-Panel` showed PR #5892 (START) and PR #5891 (HeroEffectMenu only) are the only open PRs touching `DeeperEditorWindow*` or `MainShellWindow.Tray.cs`.
- On 2026-12-01, `git diff` between PR #5892 (`fd50c5c0fa`) and `origin/main` (`3e548931`) showed `ConditioningControlPanel/Services/Deeper/EnhancementLibrary.cs`, `MainWindow.WindowChrome.cs`, and `DeeperEditorWindow.xaml.cs` differ from `origin/main`. Workers MUST read WPF specs from `origin/main` (`git show origin/main:<path>`) and cite `origin/main` line numbers.
- On 2026-12-01, localization files on PR #5892 are the 10 files at `CCP.Core/Localization/Languages/{de,en,es,fr,it,ja,ko,pt-BR,ru,zh-CN}.json`.
- On 2026-12-01, skills were extracted to `~/.agents/skills/` and copied to `~/.gemini/skills/`. Never commit `.agents/` into any `agy/*` branch.
- On 2026-12-01, host has 2 CPUs, 8 GB RAM, .NET SDK 10.0.115. All `dotnet` commands MUST be serialized via `flock /tmp/dotnet.lock`.
