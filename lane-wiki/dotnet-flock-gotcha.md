# Dotnet Flock Deadlock Gotcha

- On 2026-12-01, during Row 2 (`s14-webview-refocus-restore`), `flock /tmp/dotnet.lock dotnet test ...` without `-o` leaked the lock file descriptor into the background `VBCSCompiler` server process, holding `/tmp/dotnet.lock` indefinitely after `dotnet test` exited.
- Fix: always pass `-o` to `flock` (`flock -o /tmp/dotnet.lock`) AND pass `-p:UseSharedCompilation=false` to `dotnet test` / `dotnet build` so no long-lived compiler server inherits the lock FD.
- Standard test command for all workers and verifiers in this lane:
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false --filter "FullyQualifiedName~<TestClass>"`
