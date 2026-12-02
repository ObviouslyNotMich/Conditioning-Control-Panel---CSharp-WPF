# Lane Wiki: agy15-browser-video

Index of pages for lane `agy15-browser-video`, maintained under `chief-of-staff` rules.

## Planning and Setup
- [lane-plan.md](lane-plan.md) - Lane setup, HEAD verification, open PR overlap audit, and row execution plan (2026-12-02).
- [dotnet-lock.md](dotnet-lock.md) - VBCSCompiler lock fd inheritance fix (`--disable-build-servers`, `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1`) (2026-12-02).

## Rows and Decisions
- [row-1-meta-duration-cache.md](row-1-meta-duration-cache.md) - Row 1 (`agy/s16-bvs-meta-duration-cache`, `e088b7e43`): DONE after Verifier 1 caught and Worker 1 fixed `LibVlcAudio.Shared` transition flush race (2026-12-02).
- [row-2-min-loop-fill.md](row-2-min-loop-fill.md) - Row 2 (`agy/s16-bvs-min-loop-fill`, `d65fceb3c`): DONE after Verifier 2 caught and Worker 2 fixed scheduler LibVLC gate, final `postTime()`, `len > 0` guard, and `fail()` teardown (2026-12-02).
- [row-3-blurred-background.md](row-3-blurred-background.md) - Row 3 (`agy/s16-bvs-blurred-background`, `17f13913b`): DONE and verified (2026-12-02).
- [row-4-gentle-visuals.md](row-4-gentle-visuals.md) - Row 4 (`agy/s16-bvs-gentle-visuals`, `fc5feb99f`): DONE and verified (2026-12-02).
- [row-5-strict-media-session.md](row-5-strict-media-session.md) - Row 5 (`agy/s16-bvs-strict-media-session`, `0da0ea987`): DONE and verified (2026-12-02).

## Retrospectives
- [retro.md](retro.md) - Retrospective on Row 2 worker (`10cf94eb764f7b8d1b6a90f027134661`): `VBCSCompiler` lock contention, build warning noise, `#5336` follow-up pointer, and verifier parity checks (2026-12-02).
