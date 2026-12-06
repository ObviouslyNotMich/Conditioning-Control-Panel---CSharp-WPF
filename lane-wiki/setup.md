# Setup and Environment (2026-12-05)

- On 2026-12-05, checked out `CC-Labs-it/Conditioning-Control-Panel` commit `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`origin/sync/73-linux`) as local branch `agy/base`.
- On 2026-12-05, `origin/main` was `19cf63a29d66d4f54285c4a4170502e4cf887481`. Created a detached read-only reference worktree at `/home/antigravity/wt-wpf-main` for checked `file:line` WPF citations.
- On 2026-12-05, configured remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`. Checked `git ls-remote fork 'refs/heads/agy/s21-loc-windows*'` and confirmed empty (no prior branches taken).
- On 2026-12-05, extracted `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills` and copied to `~/.gemini/skills/`.
- Note on parallel `git fetch`: running two `git fetch` calls concurrently in the same repo caused a `FETCH_HEAD` race during initial setup. Always run `git fetch` sequentially or target explicit refspecs.
- Machine limits: 2 CPUs, 8 GB RAM. All `dotnet build` and `dotnet test` commands must be serialized with `flock /tmp/dotnet.lock` and always filtered to `FullyQualifiedName~WindowsLocTests`.
- On 2026-12-05, open PRs touching `CCP.Avalonia/Views/Windows` relevant to localization:
  - PR #6308 (`avalonia-port/agy-s20d-titlebar-pills-loc`): localizes Takeover, Mic, Camera pills and tooltips in `MainShellWindow.axaml`. Explicitly excluded by lane brief.
  - PR #6263 (`avalonia-port/agy-s21-a11y-icons-a`): adds `AutomationProperties.Name` and WPF tooltip keys in `EmiBookWindow.axaml`, `EmiDeskWindow.axaml`, `MainShellWindow.Inbox.cs`, `MainShellWindow.Remember.cs`, `MainShellWindow.SessionRun.cs`, `MainShellWindow.axaml` (`BtnMinimize`, `BtnMaximize`, `BtnClose`, `BtnInbox`, `BtnRemember`, `BtnStartMenu`), `ModCreatorWindow.axaml`, `SessionEditorWindow.axaml`, `WebcamCalibrationWindow.axaml`. Avoid duplicating those exact edits.
  - PR #6276 (`avalonia-port/agy-s21-loc-games-a`) and PR #6286 (`avalonia-port/agy-s21-loc-games-b`): cover games and overlays.
  - PR #6293 (`avalonia-port/agy-s21-loc-controls-a`) and PR #6297 (`avalonia-port/agy-s21-loc-controls-b`): cover `Views/Controls` and `Views/Features` (good pattern reference).
