# Friction Note: `flock /tmp/dotnet.lock` and `VBCSCompiler` (2026-11-29)

- Observed during Row 1 (`79b64402ab0b95981b7a7f6e422090e1`) and Row 2 (`fd580523508398dfd7ac685f82d5601e`) runs on 2026-11-29:
  - Running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`) or `-p:UseSharedCompilation=false` allows the background `VBCSCompiler` server spawned by MSBuild to inherit the `/tmp/dotnet.lock` file descriptor and hold the exclusive lock for up to 10 minutes after `dotnet test` exits.
- Fix applied (2026-11-29):
  - Always invoke dotnet builds/tests with `flock -o /tmp/dotnet.lock dotnet test ... -p:UseSharedCompilation=false`.
  - If an older command already leaked a lock to `VBCSCompiler`, run `dotnet build-server shutdown` once active builds finish.
