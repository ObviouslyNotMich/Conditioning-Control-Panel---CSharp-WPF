# Subsystem Notes — `s22-radio-service`

- **Date:** 2026-12-01
- **Branch:** `agy/s22-radio-service` in `/home/antigravity/worktrees/s22-radio-service` (base `8b0c655157`).
- **Pushed to `fork`:** `563d9f2295b9bbe9c670a918327c2c253faa18a5` (2 commits: `1cf1769bc4` Core `MediaHost` + `RadioCatalog` + `RadioCatalogTests`; `563d9f2295` Avalonia `RadioService` + panic/exit wiring + `RadioServiceTests` + docs).

## Architecture Decisions (2026-12-01, verified at `563d9f2295`)
1. **Core sharing via `git mv`**: Moved `MediaHost.cs` and `RadioCatalog.cs` from `ConditioningControlPanel/Services/` to `CCP.Core/Services/` keeping original namespaces (`ConditioningControlPanel.Services.Content` and `.Radio`) so WPF compiles against `CCP.Core` without duplicate-type collisions; replaced 2 `App.Logger?.Debug` calls in `RadioCatalog.cs` with `Serilog.Log.Debug`.
2. **LibVLC backend**: Implemented `VlcRadioPlayer` behind internal `IRadioPlayer` seam on `LibVlcAudio.Shared` (`:no-video`, `LibVlcAudio.ApplyPreferredDevice`, `LibVlcAudio.VlcVolume`, `RecentSounds.Shared.Note("radio", ...)`), hopping off LibVLC callback threads before `Stop()`/`Dispose()`.
3. **`WinterSeason` absence at `8b0c655157`**: `s22-winter-core` has not landed yet. Panic wired into `PanicSurfaces.All` (`"radio"` before `"engine"` -> `RadioService.StopForPanic()`), exit wired into `App.axaml.cs` (`App.StopRadioOnExit()` in `OnDesktopExit` before `LibVlcAudio.Instance?.Shutdown()`), mute reads `AppSettings.WinterSoundsMuted`, and manifest winter block is exposed via `RadioService.Winter` + `WinterChanged`.

## Verification History (2026-12-01)
- **Round 1 (`7f126db8e8`, verifier `bd466848a13fea62af5191bb0a736d5e` -> FAIL):**
  - Blocking 1: `RadioService.cs` deleted `<id>.mp3.part` inside `await using (var dst = File.Create(part))` before closing the handle (leaks `.part` on Windows).
  - Blocking 2: `RadioService.cs` subscribed to `CoreMods.Service.ModChanged` with an anonymous lambda instead of `CoreMods.ModChanged` with a named handler unsubscribed in `Shutdown()`.
  - Tidy 3 & 4: Assign `_media = media` before `new MediaPlayer(media)`, dispose `_media` in `Stop()` even if `mp == null`, mark `_mp`/`_gain`/`_paused` `volatile`, remove dead `_hookedSettings != null` branch.
- **Round 2 (`563d9f2295`, verifier `bd466848a13fea62af5191bb0a736d5e` -> PASS):**
  - All 4 items fixed and verified with zero warnings.
  - `RadioCatalogTests`: 15/15 passed.
  - `RadioServiceTests` (7) + `PanicSurfacesTests` (12) + `ExitBackstopTests` (3): 22/22 passed.
  - `SandboxNetTests`: 28/28 passed; `core-guards.sh`: passed.
  - Pushed cleanly to `fork` (`agy/s22-radio-service` -> `563d9f2295b9bbe9c670a918327c2c253faa18a5`).
