# Setup — Lane `agy-recut`

- **Date**: 2026-11-29
- **Upstream base**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`, checked out locally as `agy/base` in `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`).
- **Fork remote**: `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- **Availability check (2026-11-29)**: `agy/recut-5108`, `agy/recut-5724`, and `agy/recut-5429` were all absent on `fork` (`FREE`).
- **Skills**: Extracted from `origin/chore/agents-skills-port` into `~/.agents/skills/` and mirrored to `~/.gemini/skills/` on 2026-11-29. Never committed into row branches.
- **Worktrees**: Created under `~/worktrees/recut-5108`, `~/worktrees/recut-5724`, `~/worktrees/recut-5429` from `origin/port/7.2` (`8e67dba1da0ccda94eab9aab9eaaca014b928a35`).
- **Build/test serialization**: 2 CPUs / 8 GB RAM (.NET SDK 10.0.115). All `dotnet build` / `dotnet test` commands serialized with `flock /tmp/dotnet.lock`, always filtered by `--filter "FullyQualifiedName~<TestClass>"` in `-c Release`.
  - **Lesson (2026-11-29, observed during `recut-5108` / `recut-5724`)**: Plain `flock /tmp/dotnet.lock dotnet test` allows background `VBCSCompiler` server processes to inherit the lock FD and stall subsequent workers. Always use `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers -p:UseSharedCompilation=false`.
