# Retrospective: Worker Session for `s22-winter-snowfall` (2026-12-02)

Session reviewed: `Snowfall Port Worker` (`653a929d2ac629d616e27d36ec27d4e1`), verified by `Snowfall Diff Verifier` (`2ca365b26c0d5d6fcb5f6e2b7ccb6a3b`) on `CC-Labs-it/Conditioning-Control-Panel` (base `a62a8e15f9`, initial worker commit `60eb737002`, final verified commit `adc5f69e3a`).

## Candidates for Improvement (Ordered by Severity)

### 1. Automated Checks: Guard SkiaSharp 2.88 vs 3.x ABI Breaks in `.github/scripts/core-guards.sh` (High)
- **What happened:** On 2026-12-02 (`60eb737002`), moving `SnowSplat.cs` into `CCP.Core` compiled against Core's pinned `SkiaSharp` 2.88.8 and passed `CCP.Core.Tests`, then threw `MissingMethodException` at runtime in `CCP.Avalonia.Tests` (SkiaSharp 3.119.4) because `SKPixmap.GetPixelSpan()` changed its return type from `ReadOnlySpan<byte>` to `Span<byte>`.
- **Existing guardrail inspected:** `.github/scripts/core-guards.sh` Guard 1 already blocks compile-safe, runtime-breaking APIs in `CCP.Core` (`DllImport`, `pack://`, `GetManifestResourceStream`, etc.) with a ratchet baseline, but has no SkiaSharp ABI checks.
- **Concrete change:** Add a mechanical grep check in `.github/scripts/core-guards.sh` Guard 1 banning `.GetPixelSpan(` (and any future known SkiaSharp 2.88/3.x signature breaks) inside `CCP.Core/`, pointing authors to `SKPixmap.GetPixels()`.

### 2. Coding Standards / Review Rule: Require Default-Clock Assertion Whenever Tests Inject a Fake Clock (Medium)
- **What happened:** At `60eb737002`, `WinterLayer` initialized `SnowFall` at `now = 0` (`_gNext = 4..8` s) while defaulting `Clock` to `Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency` (monotonic uptime since boot). Every unit test injected a synthetic `Clock`, so all 15 Core + 8 Avalonia tests passed while the production default fired an immediate gust on frame 1 (`Actual: 10798.97` s uptime caught in TDD red phase before `adc5f69e3a`).
- **Classification:** Judgement call (cannot be fully replaced by a syntactic ban because `Stopwatch.GetTimestamp()` is valid for deltas).
- **Concrete change:** Add a review rule to the port verifier checklist: when a class exposes an injectable test clock, verify that (a) the default clock epoch matches the simulation's initial timestamp (matching WPF `Stopwatch.StartNew()`) and (b) at least one test exercises the default clock without overriding it.

### 3. Tool Economy: Document `--disable-build-servers` and Skip Full WPF Build on Linux (Medium)
- **What happened:** Worker pass 1 took 54 minutes on the 2-CPU / 8 GB VM with repeated Release builds; pass 2 with `--disable-build-servers` finished in 14 minutes. The verifier also spent 120 seconds on a canceled `ConditioningControlPanel.csproj` Release build (ReadyToRun overhead on Linux).
- **Concrete change:** Put `--disable-build-servers` directly in the lane brief's `dotnet test` command template, and note explicitly in verifier briefs to run `bash .github/scripts/core-guards.sh` + filtered `CCP.Core.Tests` and `CCP.Avalonia.Tests` rather than attempting a Linux Release build of the WPF head.

### 4. Scope Splitting Under the 300-Line Cap (Low)
- **What happened:** Fitting `git mv` + SkiaSharp ABI fix + `WinterLayer.cs` + shell wiring + Core tests + Avalonia tests + two ledger files into 297 changed lines required tight single-line packing (noted by verifier as a style smell) and left no line margin for extra `Detach` post-close and background-thread `Panic` assertions.
- **Concrete change:** For future lanes that combine a `CCP.Core` move with a new Avalonia overlay and two test files, default early to the two-part split (Part 1: Core + `CCP.Core.Tests`, Part 2: Avalonia overlay + `CCP.Avalonia.Tests`) whenever clean formatting plus full safety test coverage would exceed ~260 lines.
