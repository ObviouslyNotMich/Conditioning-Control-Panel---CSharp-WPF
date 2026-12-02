# Lane Plan: agy15-browser-video

## Environment and Base Verification (2026-12-02)
- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@f0a4c8a1b1143dd11994bcdb347ba3be7d4f14c5` (`origin/avalonia-port/agy-s14-video-browser-noactivate`) as local branch `agy/base`.
- Added remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-02, `git ls-remote fork 'refs/heads/agy/s16-bvs-*'` returned empty; none of the five target branches were taken.
- Extracted skills from `origin/chore/agents-skills-port` into `~/.agents/skills` and `~/.gemini/skills`.
- Toolchain verified on 2026-12-02: `dotnet` 10.0.115, `node` v22.23.5, 2 CPUs, 7.8 GiB RAM, 76 GiB free disk.
- On 2026-12-02, `gh api` hit GitHub REST rate limit (HTTP 403); use `git ls-remote` and `git fetch` instead of `gh` API calls for the remainder of the lane.

## Open PR Overlap Audit (2026-12-02)
Inspected open PRs listed in the brief (`#6091`, `#5978`, `#5971`, `#5226`, `#6067`, `#6050`, `#6045`, `#5336`, `#6019`) plus additional open PRs touching `MandatoryVideoOverlay`, `BrowserVideoSurface`, `Assets/web/player`, or `VideoMetadataCache` (`#5342`, `#6197`, `#6200`, `#6203`, `#6204`, `#6206`, `#6208`, `#6209`, `#6214`) as of `origin/sync/73-linux@ab1886865`:
- Row 1 (`agy/s16-bvs-meta-duration-cache`): No open PR implements browser-engine meta duration backfill to `VideoMetadataCache`.
- Row 2 (`agy/s16-bvs-min-loop-fill`): `#5336` (`origin/avalonia-port/cloud-r72-s73-video-min-core@795921c70`, commit `fcbb5d609`) moves `VideoMinFill.cs` and `VideoMinLoop.cs` and their tests into `CCP.Core`. `#5342` (`42ca2d7a7`) wires LibVLC loop only, not browser `LoopUntilMs` / `FillUrls`. Row 2 starts from `origin/avalonia-port/agy-s15-bvs-attention-dom@a9d2f6102` and can cherry-pick the Core rules from `fcbb5d609` (or stack cleanly while preserving START as ancestor).
- Row 3 (`agy/s16-bvs-blurred-background`): No open PR implements browser blurred background fill.
- Row 4 (`agy/s16-bvs-gentle-visuals`): No open PR implements browser Gentle Visuals (`PlaybackRate` + `FadeInMs`) or lifts the `!GentleVisuals.On` gate in `BrowserFits()`.
- Row 5 (`agy/s16-bvs-strict-media-session`): No open PR implements strict-mode Media Session pause blocking in `BrowserVideoSurface.cs`.

## Row Execution Plan (2026-12-02)
All five rows edit the `shell-video-playback` row in `docs/avalonia-parity.html` (preserving START as ancestor).
1. `agy/s16-bvs-meta-duration-cache` from `origin/avalonia-port/agy-s14-video-browser-noactivate` (`f0a4c8a1b`).
2. `agy/s16-bvs-min-loop-fill` from `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`).
3. `agy/s16-bvs-blurred-background` from `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`).
4. `agy/s16-bvs-gentle-visuals` from `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`).
5. `agy/s16-bvs-strict-media-session` from `origin/avalonia-port/agy-s15-bvs-attention-dom` (`a9d2f6102`).

## Resource Serialisation
- All `dotnet build` and `dotnet test` commands run under `flock /tmp/dotnet.lock`.
- Always use filtered tests (`--filter "FullyQualifiedName~<Class>"`) or `node --test`.
