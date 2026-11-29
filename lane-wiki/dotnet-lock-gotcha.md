# Dotnet Lock and Headless Test Gotchas

- On 2026-11-29 (discovered during `agy/s12-billboard-featured-match` at `CC-Labs-it/Conditioning-Control-Panel@7bbc682488`), running `flock /tmp/dotnet.lock dotnet ...` without `-o` (`--close`) leaks the lock file descriptor to the background `VBCSCompiler` daemon, which holds the lock after `dotnet` exits and blocks later `flock` callers until `dotnet build-server shutdown`.
  - Fix: always run `flock -o /tmp/dotnet.lock dotnet ... --disable-build-servers`.
- On 2026-11-29, confirmed in `CCP.Avalonia` headless tests that `AppSettings.AuthToken` reads from `CoreSecrets.Retrieve(CoreSecrets.AuthToken)` rather than a plain field; tests simulating a signed-in user for `FriendsHead.Identity()` must seed `CoreSecrets.RetrieveProvider` (and `GameWindow.Server` when invoking `GameWindow.OpenChessLobby`).
- On 2026-11-29, cross-compiling `ConditioningControlPanel.csproj` with `-p:EnableWindowsTargeting=true` timed out after 10 minutes on this 2-CPU VM; verify WPF call sites statically across `ConditioningControlPanel/` whenever moving or editing shared Core types.
