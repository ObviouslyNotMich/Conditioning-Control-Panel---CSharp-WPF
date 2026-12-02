# Setup and Plan — `agy8-s22-radio-service`

- **Date:** 2026-12-01
- **Base commit:** `CC-Labs-it/Conditioning-Control-Panel@8b0c6551575b0f2b648921354bc89ef9ef849ab4` (`avalonia-port/main-20261202-compat`), checked out locally as `agy/base`.
- **Fork remote:** `fork` -> `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`.
- **Skills fetched:** On 2026-12-01, fetched `origin/chore/agents-skills-port` `.agents/skills` into `~/.agents/skills` and copied to `~/.gemini/skills/`.

## Availability & Open PR Check (2026-12-01)
- `git ls-remote origin 'refs/heads/avalonia-port/*' | grep -F -- 's22-radio-service'` -> empty (free).
- `git ls-remote fork 'refs/heads/agy/*' | grep -F -- 's22-radio-service'` -> empty (free).
- `gh pr list` on both `CC-Labs-it/Conditioning-Control-Panel` and `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` -> zero open PRs touching `MediaHost.cs` or any Radio file.

## Row Scope: `s22-radio-service`
- **Branch:** `agy/s22-radio-service` (worktree `/home/antigravity/worktrees/s22-radio-service`).
- **WPF reference commits (already present in `ConditioningControlPanel/` at `8b0c655157`):**
  - `e48f153f32` (`feat(radio): CC Labs Radio service, title-bar pill and list, publish script`)
  - `01d2e8489e` (`feat(media): radio manifest and T&C's left-out music on the media host (Cloudflare R2)`)
- **WPF files:**
  - `ConditioningControlPanel/Services/Content/MediaHost.cs` (26 lines)
  - `ConditioningControlPanel/Services/Radio/RadioCatalog.cs` (164 lines)
  - `ConditioningControlPanel/Services/Radio/RadioService.cs` (456 lines)
  - `Tests/ConditioningControlPanel.Tests/MediaHostTests.cs` (87 lines)
- **Avalonia targets:**
  - `CCP.Core/Services/Content/MediaHost.cs`
  - `CCP.Core/Services/Radio/RadioCatalog.cs`
  - `CCP.Avalonia/Platform/RadioService.cs`
  - Panic & exit wiring via existing trunk stop calls (`CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `CCP.Avalonia/App.axaml.cs`).
  - Tests: `Tests/CCP.Core.Tests/RadioCatalogTests.cs` and `Tests/CCP.Avalonia.Tests/RadioServiceTests.cs` (no network: fake stream / injectable backend).
  - Docs: update `docs/avalonia-parity.html` (`s22-radio-service` row) and `docs/avalonia-decisions.html` (any deliberate difference from WPF, e.g., `WinterSeason` absence on `8b0c655157`, LibVLC instead of NAudio).
- **Pre-existing Core scaffolding at `8b0c655157`:**
  - `CCP.Core/Models/AppSettings.cs:6014-6022` already defines `RadioPlaylist`, `RadioVolume`, and `RadioAutoStart`.
  - `WinterSeason` does not exist yet in `CCP.Core` or `CCP.Avalonia` (owned by `s22-winter-core`; `s22-radio-service` has no lane dependency on it in `docs/avalonia-main-sync-20261202.html`).
- **Execution plan:**
  1. Delegate `s22-radio-service` to a fresh worker subagent in `/home/antigravity/worktrees/s22-radio-service` with strict `ponytail` + `tdd` discipline, serialising all `dotnet` commands with `flock /tmp/dotnet.lock`, and committing cleanly in two logical commits on `agy/s22-radio-service` (1: Core `MediaHost` + `RadioCatalog` + `RadioCatalogTests`; 2: Avalonia `RadioService` + panic/exit wiring + `RadioServiceTests` + docs) while keeping total diff tight (~600 lines target, or check size carefully).
  2. Delegate verification to a fresh verifier subagent running `ponytail-review` + `code-review` + filtered `dotnet test` + red-test check on panic/exit.
  3. Push `agy/s22-radio-service` to `fork`.
  4. Run `retro` on the worst worker session (or the worker session) into `~/lane-wiki/retro.md`.
  5. Write `swarm-report-agy8-s22-radio-service.md` and push orphan branch `agy/report-agy8-s22-radio-service` with `lane-wiki`.
