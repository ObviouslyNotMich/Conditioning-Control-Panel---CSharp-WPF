# Roslyn VBCSCompiler `flock` Lock-FD Inheritance Deadlock (2026-12-01)

## Finding
On 2026-12-01, `Worker s14-bark-playeyes-alias` (`0f07cf871ba3c339f3dca8aa6870247e`) discovered that running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`) causes Roslyn's persistent `VBCSCompiler` build server to inherit the open lock file descriptor (`FD 3` on `/tmp/dotnet.lock`). After `dotnet test` exits, `VBCSCompiler` stays alive for ~10 minutes holding the exclusive `flock`, deadlocking every other worker queued on `/tmp/dotnet.lock`.

## Mitigation
- Always run `flock -o /tmp/dotnet.lock dotnet ... -p:UseSharedCompilation=false` (or `--disable-build-servers`) so the lock FD is closed before `exec` and no persistent build server is spawned.
- If a stale `VBCSCompiler` is already holding `/tmp/dotnet.lock`, run `dotnet build-server shutdown` to release it.
- Coordinator notified all running workers (`d2b6dfbc...`, `7ca30f39...`, `ab21b9bf...`) on 2026-12-01 and will include `flock -o ... -p:UseSharedCompilation=false` in all verifier briefs.
