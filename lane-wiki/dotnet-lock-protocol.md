# Dotnet Lock Protocol

## Lesson (2026-12-02)
- During `agy15-tube-window` parallel worker runs (seen on Row 4 `s16-tube-note-clip`, commit `32d0f9779`), running `flock /tmp/dotnet.lock dotnet test ...` without `-o` allowed the persistent Roslyn compiler server (`VBCSCompiler`) to inherit the lock file descriptor (FD 3), holding `/tmp/dotnet.lock` indefinitely after `dotnet test` exited.
- Fix (superseded 2026-12-02): always pass `-o` to `flock` (`flock -o /tmp/dotnet.lock ...`) so `flock` closes the lock FD before exec, or pass `-p:UseSharedCompilation=false` to `dotnet test`.
- Correction (2026-12-02, Row 2 verifier): `flock -o` closes the lock FD before exec, which releases the lock immediately instead of holding it across `dotnet test`. Use plain `flock /tmp/dotnet.lock` with `-p:UseSharedCompilation=false` (no persistent `VBCSCompiler` child to leak FD 3) so builds remain strictly serialized.
- Preferred command template (2026-12-02):
  `flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --no-restore -p:UseSharedCompilation=false --filter "FullyQualifiedName~<TestClass>"`
