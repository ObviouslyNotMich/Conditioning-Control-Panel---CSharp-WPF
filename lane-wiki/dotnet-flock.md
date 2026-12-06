# Dotnet Build and Test Serialization on This Host

Recorded on 2026-12-05 during worker run `9c18af7aa5d267024182987998b78000` on `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a`.

## Problem
- Plain `flock /tmp/dotnet.lock dotnet test ...` passes the open lock file descriptor to child processes.
- `VBCSCompiler` (the persistent Roslyn build server) inherits that file descriptor and stays alive after `dotnet test` exits, holding `/tmp/dotnet.lock` indefinitely and blocking subsequent builds or tests.

## Solution
- Always pass `-o` (`--close`) to `flock` so the lock fd is closed before executing `dotnet`:
  `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<TestClass>"`
- If a stray build server already holds the lock, run `dotnet build-server shutdown` to release it.
