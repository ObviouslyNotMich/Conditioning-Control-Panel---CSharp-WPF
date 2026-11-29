# Build Serialization Gotcha: flock and VBCSCompiler

- Date: 2026-11-29 (discovered during Row 3 worker run `9fd6499eca7a39948a645932d4867fdc`)

## Problem

Running `flock /tmp/dotnet.lock dotnet test ...` without `-p:UseSharedCompilation=false` spawns a background Roslyn `VBCSCompiler` daemon that inherits the open lock file descriptor from `flock`. When `dotnet test` finishes, `VBCSCompiler` keeps `/tmp/dotnet.lock` locked until its idle timeout expires or `dotnet build-server shutdown` is run, stalling other workers/verifiers waiting on `/tmp/dotnet.lock`.

## Mitigation

- Pass `-p:UseSharedCompilation=false` (or `--disable-build-servers`) to every `dotnet build` and `dotnet test` invoked under `flock /tmp/dotnet.lock`.
- If a lock stall occurs from an earlier command without the flag, run `dotnet build-server shutdown` to release the inherited fd.
