# Build Serialization: `flock` and Roslyn VBCSCompiler (2026-12-08)

- On 2026-12-08, Worker N19 discovered that running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (close fd before exec) or `-p:UseSharedCompilation=false` allows the persistent Roslyn `VBCSCompiler` server process to inherit the open `/tmp/dotnet.lock` file descriptor and hold the lock for up to 10 minutes after `dotnet` exits.
- Mitigation: always run serialized `dotnet` commands with `flock -o /tmp/dotnet.lock` and `-p:UseSharedCompilation=false` (e.g., `flock -o /tmp/dotnet.lock dotnet test ... -c Release -p:UseSharedCompilation=false --filter ...`).
