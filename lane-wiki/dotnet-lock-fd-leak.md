# Lesson: MSBuild/VBCSCompiler fd leak with `flock /tmp/dotnet.lock` (2026-12-01)

Discovered during Row 4 (`s14-quests-open-sfx`, commit `96f750acff`) on 2026-12-01.

## Problem
Running `flock /tmp/dotnet.lock dotnet test ...` passes the open lock file descriptor to child processes. .NET spawns persistent MSBuild and VBCSCompiler server processes that stay alive after `dotnet test` exits and inherit the lock fd, keeping `/tmp/dotnet.lock` locked until the idle timeout expires (~15 minutes) and blocking sibling workers.

## Fix
Always invoke serialized dotnet commands with `flock -o` (`--close`, closes the lock fd before exec) and disable persistent build servers:
```bash
flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers -p:UseSharedCompilation=false --filter "FullyQualifiedName~<TestClass>"
```
