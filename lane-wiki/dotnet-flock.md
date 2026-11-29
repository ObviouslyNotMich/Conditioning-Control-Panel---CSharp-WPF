# Dotnet Flock Operational Note (2026-11-29)

On 2026-11-29, Worker 1 (`s12-flash-natasha-roll`) observed that running `dotnet test` under `flock /tmp/dotnet.lock` without `-o` and `--disable-build-servers` can allow a lingering `VBCSCompiler` daemon to inherit the lock file descriptor and hold `/tmp/dotnet.lock`.

Standard invocation for all workers and verifiers in this lane:

```bash
flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~<YourTestClass>"
```

Related: [row-plan.md](row-plan.md).
