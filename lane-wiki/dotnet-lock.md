# Dotnet Build Lock Contention with VBCSCompiler

- On 2026-12-02, during lane `agy15-browser-video` (Row 3 worker `0f814bc13b0ad5db8b07af713549e2ef`), running `flock /tmp/dotnet.lock dotnet test ...` without disabling build servers caused the background `VBCSCompiler` daemon to inherit the open `/tmp/dotnet.lock` file descriptor, stalling queued `dotnet` commands in sibling worktrees until `dotnet build-server shutdown` was executed.
- Verified fix (2026-12-02): Always pass `env DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 dotnet ... --disable-build-servers` under `flock /tmp/dotnet.lock`, so `dotnet` never spawns persistent `VBCSCompiler` or MSBuild server daemons that outlive the `flock` command.
