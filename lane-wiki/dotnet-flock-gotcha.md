# Dotnet Build Serialization and `flock` FD Leak

Date: 2026-12-02

## Problem
When running `flock /tmp/dotnet.lock dotnet test ...` without `-o` (`--close`), MSBuild/Roslyn spawns persistent background servers (`VBCSCompiler`, MSBuild server) that inherit the open file descriptor to `/tmp/dotnet.lock`. Even after `dotnet test` exits, `VBCSCompiler` holds the lock until its idle timeout (roughly 10 minutes), stalling all other queued workers.

## Fix
Always run serialized dotnet commands with:
`DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false --filter "..."`

Adding `--no-restore` on subsequent runs in an already-restored worktree further speeds up incremental runs.
