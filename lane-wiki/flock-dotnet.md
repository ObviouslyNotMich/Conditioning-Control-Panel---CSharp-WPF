# Serialising dotnet builds with flock (2026-12-02)

- On 2026-12-02, during `s22-winter-sounds` worker run (`eca7331b21a44f17fdaa4c7f0d00d1e1` at `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`), plain `flock /tmp/dotnet.lock dotnet test ...` leaked the lock file descriptor into the persistent Roslyn `VBCSCompiler` server process, which held `/tmp/dotnet.lock` for its idle lifetime (10 minutes) and stalled subsequent `dotnet` invocations.
- Fix: always invoke `flock -o /tmp/dotnet.lock ...` (or `--close`), so `flock` closes the lock fd before execing `dotnet` (actually, wait: `-o` closes the fd before executing the command so child processes do not inherit it, releasing the lock when `flock` exits, not when `VBCSCompiler` exits).
- Alternative safeguard: combine `flock -o /tmp/dotnet.lock` with `/p:UseSharedCompilation=false` if needed, though `-o` alone keeps the build server fast without leaking the lock.
