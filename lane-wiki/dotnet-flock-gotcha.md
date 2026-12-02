# Dotnet Build Serialization and VBCSCompiler Lock Inheritance

Date: 2026-12-01

## Problem
On 2026-12-01, during parallel worker runs on `agy6-misc-core-n2`, running `flock /tmp/dotnet.lock dotnet test ...` without `--disable-build-servers` allowed Roslyn's persistent `VBCSCompiler` daemon to inherit the open file descriptor for `/tmp/dotnet.lock`. Even after `dotnet test` exited, `VBCSCompiler` kept `/tmp/dotnet.lock` held until its idle timeout (about 10 minutes), stalling other workers and verifiers waiting on `flock /tmp/dotnet.lock`.

## Mitigation
Pass `--disable-build-servers` (and `/p:UseSharedCompilation=false` if needed) to `dotnet test` / `dotnet build` inside `flock /tmp/dotnet.lock`:
```bash
flock /tmp/dotnet.lock dotnet test <csproj> -c Release --disable-build-servers --filter "FullyQualifiedName~<TestClass>"
```
This keeps compilation fast enough on 2 CPUs / 8 GB RAM while preventing `VBCSCompiler` from inheriting `/tmp/dotnet.lock` across runs.
