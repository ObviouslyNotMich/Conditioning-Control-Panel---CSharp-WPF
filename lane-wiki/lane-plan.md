# Lane `agy-add-b` Plan

Date initialized: 2026-11-29
Base commit: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`, local branch `agy/base`).

## Environment & Serialisation
- Observed on 2026-11-29: 2 CPUs, 7.8 GiB RAM, .NET SDK `10.0.115`.
- All `dotnet build` / `dotnet test` invocations across workers and verifier MUST be serialised with `flock /tmp/dotnet.lock`.
- Always run filtered tests (`dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~<TestClass>"`). Never run the full `CCP.Avalonia.Tests` suite.
- Worktrees live under `/home/antigravity/worktrees/<row-id>`.

## Row Queue (Ordered)
1. `add-5942` — START `avalonia-port/cloud-r72-s12-feat-companion-brain-1` (PR #5942, base `port/7.2`), fork source `agy/feat-companion-brain`, push `agy/add-5942` — **done** (`83367163e`, 2026-11-29)
2. `add-5887` — START `avalonia-port/cloud-r72-s12-feat-video-1` (PR #5887, base `port/7.2`), fork source `agy/feat-video-views`, push `agy/add-5887` — **partial** (`140f09298`, 2026-11-29; #5091 blocked on #5342/#5336)
3. `add-5449` — START `avalonia-port/cloud-r72-row8-chaos-estim-overlay--estim-electrified-rabbits-burst` (PR #5449, base `port/7.2`), fork source `agy/chaos-estim-overlay`, push `agy/add-5449` — **done** (`f9b3bdc9b`, 2026-11-29)
4. `add-5950` — START `avalonia-port/cloud-r72-s12-chaos-hub-window-1` (PR #5950, base `port/7.2`), fork source `agy/chaos-hub-window`, push `agy/add-5950` — **done** (`b08b39e5b`, 2026-11-29)
5. `add-5226` — START `avalonia-port/cloud-r72-row8-feat-bubble-pop--bubble-avatar-egg` (PR #5226, base `port/7.2`), fork source `agy/avatar-tube-window`, push `agy/add-5226` — **blocked** (already 684 changed lines vs merge-base before additions; exceeds ~600 cap, 2026-11-29)
6. `add-5478` — START `avalonia-port/cloud-r72-s9-host-wallpaper-service-1` (PR #5478, base `port/7.2`), fork source `agy/host-wallpaper-service`, push `agy/add-5478` — **done** (`e04916ec5`, 2026-11-29)
