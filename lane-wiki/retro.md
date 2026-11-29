# Retrospective: Worker Session `s12-leash-level-chip-pop` (2026-11-29)

Primary sources inspected:
- Worker `b4030962a9fa62960d5ccdf0c7ab00d7` (`s12-leash-level-chip-pop`, 16:29 to 17:39 UTC, 10 background tasks, commit `ceb4cbed07ffc750b2957f8214e5c0d597f9ad58` on `agy/s12-leash-level-chip-pop`).
- Task logs `task-41.log`, `task-56.log`, `task-68.log`, `task-76.log`, `task-82.log`, `task-86.log`, `task-98.log`, `task-106.log`, `task-112.log`, `task-120.log`, plus coordinator baseline `task-26.log` and sibling worker `5ba29090c70ff4ce980464e6eb211a6c` report.
- Verifier `eb6246440947f144e098924e6bb73d95` review.
- Repo steering file `CLAUDE.md` (as of `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`).

All candidates are ordered from highest to lowest severity.

## 1. Tool Economy and Environment: `/tmp/dotnet.lock` Leaked by `VBCSCompiler` and Broad Test Filters (Critical)

- **Observed friction**: `s12-leash-level-chip-pop` waited through two 10-minute lock stalls (`task-56.log` empty after timeout, `task-68.log` and `task-76.log` delayed) before its first red test ran at 17:06 (`task-86.log`). Two root causes compounded:
  1. The coordinator ran a broad baseline filter (`FullyQualifiedName~Leash`) that hung `testhost` past the 10-minute command timeout, leaving orphaned PIDs (`5255`, `5287`, `12565`, `12592`, `12787`) holding `/tmp/dotnet.lock`.
  2. Plain `flock /tmp/dotnet.lock dotnet ...` keeps the lock file descriptor open across `exec`, so Roslyn's persistent `VBCSCompiler` server inherited the fd and held `/tmp/dotnet.lock` for its ~10-minute idle timeout even after `dotnet` exited (`PID 16599`, then `PID 20488`).
- **Environment improvement**:
  - Always serialize dotnet commands with `flock -o /tmp/dotnet.lock timeout -k 15 300 dotnet ... -p:UseSharedCompilation=false` (`-o` closes the lock fd before `exec`; `-p:UseSharedCompilation=false` prevents persistent `VBCSCompiler` processes; `timeout` guarantees a hung test host releases the lock before the harness kills the wrapper).
  - Never run broad `--filter "FullyQualifiedName~Leash"`; restrict every run to one test class.

## 2. Navigation and Traps: `TimeProvider.TimestampFrequency` Is 1 GHz on Linux vs 10 MHz on Windows (High)

- **Observed friction**: In `task-106.log`, the worker's first green test run failed 2 of 5 tests (`Expected: 1.09, Actual: 1.001791`) because its custom `StepClock` stepped `BeatLoop.Time` by `TimeSpan.TicksPerMillisecond` (10,000 ticks/ms) instead of `TimeProvider.TimestampFrequency / 1000.0` (1,000,000 ticks/ms on Linux). At 100x slower simulated time, 100 ms became 1 ms (`1 + 0.09 * (1 - 0.99^2) = 1.001791`), costing an extra build and test cycle (`task-112.log`, `task-120.log`).
- **Environment improvement**:
  - Extract a single shared `FakeBeatClock` / `StepTimeProvider` in `Tests/Shared/` that scales milliseconds by `TimestampFrequency / 1000.0`, and point to it from `CLAUDE.md` under "Traps that compile clean and fail later" so future motion tests reuse it instead of hand-rolling `TimeProvider` subclasses.

## 3. Tool Economy: Repeated Full Builds Inside `dotnet test` (Medium)

- **Observed friction**: In `task-98.log` (322 KB), `dotnet test` recompiled all three projects and emitted hundreds of pre-existing warnings, whereas `task-120.log` split compilation from execution and ran `LeashAskLevelChipPopTests` (5 tests) in 5 s and `LeashAskTests` (15 tests) in 2 m 20 s without rebuilding.
- **Environment improvement**:
  - When running multiple filtered test classes against the same code, build once (`dotnet build Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release -p:UseSharedCompilation=false`) and pass `--no-build` to each filtered `dotnet test` invocation.

## 4. Automated Checks: Parity HTML Line-Number Drift (Low)

- **Observed friction**: Verifier `eb6246440947f144e098924e6bb73d95` noted that `docs/avalonia-parity.html:686` cited `LeashAskCard.cs:183` (closing brace of `PaintLevel`) instead of `LeashAskCard.cs:185` (`SetLevel`).
- **Environment improvement**:
  - Verify final `file:line` references with `nl -ba <file>` after the last code edit before updating `docs/avalonia-parity.html` (or add a lightweight check script that validates symbol line numbers cited in the diff).
