# Lane `agy-add-b` Wiki

Maintained per `~/.agents/skills/chief-of-staff/SKILL.md`. Every claim is dated and cites repo/commit where relevant.

## Lane Status & Operations
- [lane-plan.md](lane-plan.md) — Row queue, START refs, target push branches, status tracking, and environment constraints for lane `agy-add-b`.
- [fork-base.md](fork-base.md) — Common parent `769799a8d` for all 6 fork source branches and baseline PR diff sizes against `port/7.2`.
- [dotnet-flock.md](dotnet-flock.md) — Why every `dotnet` call must use `flock -o /tmp/dotnet.lock ... -p:UseSharedCompilation=false` to avoid `VBCSCompiler` holding the lock FD.

## Decisions & Port Findings
- [row-add-5942.md](row-add-5942.md) — PR #5942 (`feat-companion-brain`): ported SpiralCommand/HypnoTubeSurface/external-browser leak guard/browser busy legs (`83367163e`, 503 lines, 22/22 tests PASS).
- [row-add-5887.md](row-add-5887.md) — PR #5887 (`feat-video`): ported Test-button stuck-queue force-reset + 10-language keys (`140f09298`, 599 lines, 23/23 C# + 11/11 Node PASS); #5091 blocked on #5342/#5336 absent from `port/7.2`.
- [row-add-5449.md](row-add-5449.md) — PR #5449 (`chaos-estim-overlay`): ported spanked sweeper mowing, shared `GentleVisuals` bolt routing, and hop cancel/throttle guards on PR's `BodyBuzz` seam (`f9b3bdc9b`, 498 lines, 20/20 tests PASS).
- [row-add-5950.md](row-add-5950.md) — PR #5950 (`chaos-hub-window`): ported `ChaosTips` rich cards across hub/bench/loadout/mantras/codex and seen codex bubble `ArtIcon` (`b08b39e5b`, 402 lines, 97/97 tests PASS).
- [row-add-5226.md](row-add-5226.md) — PR #5226 (`bubble-avatar-egg`): **blocked** per Rule 5 — PR already starts at 684 changed lines (`+659/-25`) vs merge-base before adding ~85–110 lines of extras+tests.
- [row-add-5478.md](row-add-5478.md) — PR #5478 (`host-wallpaper-service`): ported synchronous `_purgeGen` off-switch/shutdown discard and failed-local-rotation neutral cover (`e04916ec5`, 562 lines, 11/11 Core + 13/13 Avalonia tests PASS).

## Friction & Retro
- [retro.md](retro.md) — Retrospective on highest-friction session (`Worker add-5887` / `Verifier add-5887`) across all 7 `retro/SKILL.md` categories (`2026-11-29`).
