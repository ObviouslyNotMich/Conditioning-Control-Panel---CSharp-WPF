# Lane Retrospective — `agy8-s22-radio-service`

- **Date:** 2026-12-02
- **Reviewed session:** Worker `2fe26985ed0854e1f354330ba44161b2` on branch `agy/s22-radio-service` (base `CC-Labs-it/Conditioning-Control-Panel@8b0c655157`, Round 1 commits `1cf1769bc4` + `7f126db8e8`, Round 2 pushed HEAD `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@563d9f2295`).
- **Related wiki pages:** [index.md](index.md), [setup-and-plan.md](setup-and-plan.md), [s22-radio-service.md](s22-radio-service.md), [dotnet-flock-gotcha.md](dotnet-flock-gotcha.md).

## Session Baseline (2026-12-01 – 2026-12-02)

- Round 1 (`1cf1769bc4`, `7f126db8e8`) took ~50 minutes, including ~10 minutes lost to a `flock /tmp/dotnet.lock` hang caused by `VBCSCompiler` inheriting the lock FD ([dotnet-flock-gotcha.md](dotnet-flock-gotcha.md)).
- Verifier Round 1 (`bd466848a13fea62af5191bb0a736d5e`) failed `7f126db8e8` on 2 blocking bugs (`.part` delete while `File.Create` handle remained open; anonymous-lambda subscription to `CoreMods.Service.ModChanged` instead of named handler on `CoreMods.ModChanged` unsubscribed in `Shutdown()`) plus 2 cleanup items (`VlcRadioPlayer` native `Media` leak on constructor throw + non-`volatile` cross-thread fields; dead `_hookedSettings != null` branch in one-shot `EnsureStarted()`). See [s22-radio-service.md](s22-radio-service.md).
- Worker Round 2 (`563d9f2295`) fixed all 4 items in ~6 minutes; Verifier Round 2 passed (`15/15` Core, `22/22` Avalonia, `28/28` SandboxNet, `core-guards.sh` green).

## Audit of Existing Guardrails & Steering at `CC-Labs-it/Conditioning-Control-Panel@8b0c655157`

- **`.github/scripts/core-guards.sh` (wired in CI `core-guards` at `.github/workflows/build.yml:600-605`):** Enforced two guards — Guard 1 (`CCP.Core/` forbidden Win32/WPF APIs with an exact `file:line` stale-entry ratchet) and Guard 2 (`ConditioningControlPanel/*.xaml` `clr-namespace:` tripwire). Checked zero patterns in `CCP.Avalonia/`.
- **`.github/workflows/build.yml`:** Ran `core-guards.sh`, `avalonia_docs.py` ledger checks (`613-626`), `core-linux`, `avalonia-linux` (sharded), and `avalonia-windows` (`507-542`). No local `.githooks/` directory existed; `.git/hooks/` held only default `.sample` scripts.
- **Compiler & analyzer config:** `CCP.Core/CCP.Core.csproj:42` and `CCP.Avalonia/CCP.Avalonia.csproj:23` escalated only `CA1416` to error. No `.editorconfig` or `Directory.Build.props` existed at repo root.
- **Steering docs:** `CLAUDE.md` (300 lines) sat at repo root; no `AGENTS.md` and no `CODING_STANDARDS.md` existed. `CONTRIBUTING.md` (101 lines) covered WPF-head conventions only (`83-90`).

---

## Ranked Improvement Candidates

Ordered by severity (time lost, production/Windows bug risk, and repeat probability across upcoming Avalonia port lanes). Every violation is classified **Mechanical** (gets a deterministic check/wrapper) or **Judgement** (belongs in reviewer-stage `CODING_STANDARDS.md`, not always-loaded `CLAUDE.md`).

### 1. [P1 — Tool economy] Close the `flock` FD before `exec` and bake `--disable-build-servers` into a wrapper script

- **Category:** Tool economy (harness / build runner).
- **Classification:** Mechanical (environment wrapper; do not rely on agents remembering CLI flags).
- **Observed cost (2026-12-01):** Worker `2fe26985ed0854e1f354330ba44161b2` lost ~10 minutes (~20% of Round 1) because `flock /tmp/dotnet.lock dotnet test ...` spawned a persistent `VBCSCompiler` server that inherited the open lock FD ([dotnet-flock-gotcha.md](dotnet-flock-gotcha.md)). As of `CC-Labs-it/Conditioning-Control-Panel@8b0c655157`, neither `.github/scripts/cloud-test-env.sh` nor any script in `.github/scripts/` handled `flock` or build-server isolation.
- **Proposed change:** Add a small wrapper (in the swarm harness or `.github/scripts/dotnet-locked.sh`) that invokes `flock --close /tmp/dotnet.lock` (`-o`, closing the lock FD before `exec` so no child daemon can inherit it) and passes `--disable-build-servers` with `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1`. Point worker/verifier briefs at that single command instead of hand-assembled `flock` one-liners.

### 2. [P1 — Automated checks] Add an Avalonia/Core guard banning `CoreMods.Service.ModChanged` and anonymous `CoreMods.ModChanged += (`

- **Category:** Automated checks (mechanical coding-standard enforcement).
- **Classification:** **Mechanical** — fixed syntactic patterns (`CoreMods\.Service\??\.ModChanged` and `CoreMods\.ModChanged\s*\+=\s*\(`). Per `retro`, deterministic checks replace prose rules.
- **Observed bug (2026-12-02):** At `7f126db8e8`, `CCP.Avalonia/Platform/RadioService.cs:148` translated WPF's `App.Mods.ModChanged += (_, _) => OnModChanged()` (`ConditioningControlPanel/Services/Radio/RadioService.cs:83`) into `CoreMods.Service.ModChanged += (_, _) => OnModChanged()`. This bypassed `CCP.Core/CoreMods.cs:250,261-263` (which forwards `mods.ModChanged` onto the static `CoreMods.ModChanged` event so views, services, and tests work regardless of attachment order) and prevented unsubscription in `Shutdown()`. Fixed in `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@563d9f2295` (`RadioService.cs:143,300,306`).
- **Feasibility verified at `563d9f2295`:** A repo grep found `0` remaining `CoreMods.Service?.ModChanged` subscriptions and only `2` pre-existing anonymous-lambda `CoreMods.ModChanged += (` sites (`CCP.Avalonia/Platform/Win32Window.cs:109` and `CCP.Core/Services/Flash/FlashVoicePool.cs:36`).
- **Proposed change:** Extend `.github/scripts/core-guards.sh` (already wired into CI `core-guards` at `.github/workflows/build.yml:605`) with a Guard 3 scanning `CCP.Avalonia/` and `CCP.Core/` for:
  1. `CoreMods\.Service\??\.ModChanged` (zero baseline — always fail, message pointing to `CoreMods.ModChanged`).
  2. `CoreMods\.ModChanged\s*\+=\s*\(` (using the script's existing exact `file:line` baseline ratchet on the 2 pre-existing sites, message requiring a named handler unsubscribed on teardown).

### 3. [P2 — Automated checks & Information access] Surface Windows delete-while-open failures locally on Linux

- **Category:** Automated checks + Information access.
- **Classification:** **Hybrid** — mechanical check + test-seam information access.
- **Observed bug (2026-12-02):** At `7f126db8e8`, `CCP.Avalonia/Platform/RadioService.cs:396-399` called `TryDelete(part)` inside `await using (var dst = File.Create(part))`. On Linux devboxes, POSIX unlinks open files cleanly so local `dotnet test` stayed green; on Windows (`FileShare.None`), `File.Delete` throws `IOException` (swallowed by `TryDelete`), leaking `.part` files until `avalonia-windows` CI (`.github/workflows/build.yml:507-542`) catches it post-push. Fixed in `563d9f2295` (`RadioService.cs:394-397`) with a stream-closed assertion in `Tests/CCP.Avalonia.Tests/RadioServiceTests.cs:161-168` (`Assert.False(failedDst!.CanWrite)`). As of `8b0c655157`, 10+ `.part`/`.partial` staging call sites existed across `CCP.Core/` and `CCP.Avalonia/` (`ShowcaseCache.cs`, `ShowcaseState.cs`, `ScrolllerDiskCache.cs`, `RaceEngineFetcher.cs`, `TransferCompressionService.cs`, `RadioService.cs`).
- **Proposed change:**
  1. *Shared helper (best cause-level fix):* Provide a small atomic-download staging helper in `CCP.Core` that owns `File.Create(part)` -> close -> verify -> `File.Move(part, dest, overwrite: true)` and deletes `part` only after stream disposal, so new ports stop hand-rolling `.part` cleanup.
  2. *Local information access:* In `Tests/`, provide a tiny test stream/file-guard helper (or assert `!dst.CanWrite` before any cleanup check) so Linux runs catch open-handle deletes without waiting for `avalonia-windows` CI.

### 4. [P2 — Coding standards] Introduce reviewer-only `CODING_STANDARDS.md` for Avalonia/LibVLC judgement calls

- **Category:** Coding standards.
- **Classification:** **Judgement** — cross-thread visibility, native handle ownership across throwing constructors, and dead defensive branches cannot be caught reliably by regex greps. Per `retro`, coding standards belong in a reviewer-stage `CODING_STANDARDS.md`, not implementation-stage `CLAUDE.md`.
- **Observed bugs (2026-12-02):** As of `8b0c655157`, no `CODING_STANDARDS.md` existed; `CONTRIBUTING.md:83-90` covered only WPF conventions. In Round 1 (`7f126db8e8` -> `563d9f2295`), Verifier Round 1 caught three judgement issues in `CCP.Avalonia/Platform/RadioService.cs` that the worker missed under context pressure:
  - `VlcRadioPlayer.Open` assigned `_media = media` only *after* `new MediaPlayer(media)` (`7f126db8e8`), leaking native `Media` if `MediaPlayer` threw, while `Stop()` returned early when `mp == null` without disposing `_media`.
  - `_mp`, `_gain`, and `_paused` were shared across UI and LibVLC callback/ThreadPool threads without `volatile` or local snapshots (`_mp is not { } mp`).
  - `EnsureStarted()` (already guarded by `if (_started) return;`) contained an unreachable `if (_hookedSettings != null)` branch.
  As of `8b0c655157`, `CCP.Avalonia/` contained 10+ `new Media(` / `new MediaPlayer(` sites across `Platform/` and `Views/`.
- **Proposed change:** Create `CODING_STANDARDS.md` (loaded by `code-review` / verifier agents, not workers) phrased positively around concrete review checks:
  - **LibVLC handle ownership & threading:** Record native `Media` on the owner field before constructing `MediaPlayer(media)` so cleanup disposes it on constructor failure; dispatch `Stop()`/`Dispose()` off LibVLC event threads via `ThreadPool.QueueUserWorkItem`; mark fields shared across UI and callback threads `volatile` and snapshot into locals before null checks.
  - **File-handle closure before unlink/rename:** Confirm every `File.Create`/`File.OpenWrite` stream is disposed before any `File.Delete`/`TryDelete`/`File.Move` on the same path (Windows `FileShare.None` safety).
  - **Static/service event teardown:** Confirm every subscription to `CoreMods.*`, `AppSettings.PropertyChanged`, or other longer-lived objects uses a named handler with matching `-=` in `Shutdown()`/`Dispose()`/`Closed`.
  - **One-shot initialisation hygiene:** Keep one-shot `if (_started) return;` entrypoints free of unreachable re-entry cleanup branches.

### 5. [P3 — Navigation & `CLAUDE.md` pruning] Remove stale `net8.0` sediment from `CLAUDE.md` and add branch-triggered pointers for Avalonia platform seams

- **Category:** Navigation + Global `CLAUDE.md` / No-ops & Sediment.
- **Classification:** Context-load & navigation hygiene (per `writing-for-agents`: single source of truth, progressive disclosure, branch-triggered pointers).
- **Observed friction & sediment at `CC-Labs-it/Conditioning-Control-Panel@8b0c655157`:**
  - **Stale environment cache in `CLAUDE.md`:** Lines `13-19`, `36`, `68`, and `84-85` claimed projects target `net8.0` and require `export DOTNET_ROLL_FORWARD=Major` because no 8.0 runtime is installed. All five `.csproj` files (`CCP.Core.csproj:16`, `CCP.Avalonia.csproj:17`, `CCP.LinuxSmoke.csproj:21`, `CCP.VR.csproj:16`, `ConditioningControlPanel.csproj:8`) and `.github/workflows/build.yml:34-36` targeted `net10.0`. (`CONTRIBUTING.md:9` likewise still listed `.NET 8 SDK`.)
  - **Missing service-port navigation pointers:** `CLAUDE.md` spent 130 lines (`121-250`) on WPF *view* porting and the 183-file UI bucket table (loaded on every turn even during pure service ports like `s22-radio-service`), while containing zero references to the Avalonia *platform-service* seams: `CCP.Core/CoreMods.cs` (`CoreMods.ModChanged`), `CCP.Avalonia/Platform/LibVlcAudio.cs` (`Shared`, `NoVideo`, `VlcVolume`, `ApplyPreferredDevice`), `CCP.Avalonia/Views/Windows/PanicSurfaces.cs` (`PanicSurfaces.All`), and `CCP.Avalonia/App.axaml.cs` (`OnDesktopExit` teardown before `LibVlcAudio.Instance?.Shutdown()`).
- **Proposed change:**
  1. Delete the stale `net8.0` / `DOTNET_ROLL_FORWARD=Major` instructions from `CLAUDE.md` (`.csproj` and `.github/workflows/build.yml` are the single source of truth).
  2. Disclose `CLAUDE.md:121-250` into `docs/agents/avalonia-view-porting.md` behind one branch-triggered pointer ("When porting a WPF `.xaml` view to Avalonia, read `docs/agents/avalonia-view-porting.md`.").
  3. Add a compact `docs/agents/avalonia-platform-seams.md` behind one branch-triggered pointer in `CLAUDE.md` ("When porting a WPF service to `CCP.Avalonia/Platform/`, read `docs/agents/avalonia-platform-seams.md` for `CoreMods.ModChanged`, `LibVlcAudio.Shared`, `PanicSurfaces.All`, and `App.OnDesktopExit` ordering.").

### 6. [P4 — Automated checks] Add a fast local pre-push check script covering `core-guards.sh` and port-doc validation

- **Category:** Automated checks (guardrail wiring).
- **Classification:** Mechanical.
- **Observed gap at `CC-Labs-it/Conditioning-Control-Panel@8b0c655157`:** CI's `core-guards` job (`.github/workflows/build.yml:600-628`) ran `core-guards.sh`, `test_avalonia_coverage.py`, `test-plan-coverage.sh`, and `avalonia_docs.py` ledger checks in seconds, but no `.githooks/pre-push` or single local entrypoint invoked them automatically before push.
- **Proposed change:** Provide a `<2s` local script (e.g., `.github/scripts/local-guards.sh` or optional `.githooks/pre-push`) running `core-guards.sh` and the `avalonia_docs.py` single-line table check so both workers and verifiers run the exact CI static checks with one command before pushing.

---

## Classification Summary

| Rank | Candidate | Category | Type | Target |
|---|---|---|---|---|
| P1 | `flock --close` + `--disable-build-servers` wrapper | Tool economy | Mechanical | Harness / `.github/scripts/dotnet-locked.sh` |
| P1 | Ban `CoreMods.Service.ModChanged` & anonymous `CoreMods.ModChanged += (` | Automated checks | Mechanical | `.github/scripts/core-guards.sh` (Guard 3) |
| P2 | Shared atomic `.part` helper + Linux stream-closed test seam | Automated checks / Info access | Hybrid (Mechanical + Seam) | `CCP.Core` helper + `Tests/` helper |
| P2 | Reviewer checklist for LibVLC ownership, `volatile`, file-close, event teardown | Coding standards | Judgement | New `CODING_STANDARDS.md` (review stage) |
| P3 | Prune `net8.0` sediment; disclose view traps; add platform-seams pointer | Navigation / `CLAUDE.md` | Context hygiene | `CLAUDE.md` + `docs/agents/*.md` |
| P4 | Single local static-guard entrypoint (`core-guards.sh` + `avalonia_docs.py`) | Automated checks | Mechanical | `.github/scripts/local-guards.sh` / `.githooks` |
