# Row 1: `s12-lockdown-dose-pulse` (2026-11-29)

- **Status:** `DONE` and pushed to `fork` as `agy/s12-lockdown-dose-pulse` (`7fbf6e3e99b9763f4708f5ee6c3b88654944466f`).
- **Base:** `origin/sync/73-linux` (`ab1886865d`).
- **Diff:** `3 files changed, 275 insertions(+), 18 deletions(-)` (293 changed lines, under 300).
- **Open PR check (2026-11-29):** `#5247`, `#5132`, `#4061`, `#5186` fetched and grepped; none called `PulseEdges`.
- **Implementation:** Wired Lockdown Dose conscription in `CCP.Avalonia/Views/Windows/MainShellWindow.LockdownDose.cs` reusing Core `LockdownDoseRules` (`Catalog`, `DoseIsEmpty`, `KeysOn`, `DoseGraceFor`, `EngineGraceSeconds`, `PickConscripts`) and the shared `lockdown-dose.json` recovery journal format (`LockdownDoseRecovery`), plus `(PossessionDirectorOverride ?? App.Possession)?.PulseEdges(0.8)` wrapped in `try/catch` right after the picks loop (matching `origin/main` `ConditioningControlPanel/Services/Haptics/LockdownDoseKeeper.cs:217-543`, `:383-385`).
- **Tests:** `LockdownDoseEngineTests`: 19 passed, 0 failed, 0 skipped (both red failure before fix and green pass after fix confirmed by worker and independent verifier).
- **Ledger:** Updated only the `views-tab-lockdown` row in `docs/avalonia-parity.html` (line 429); status left `stub`.
- **Verifier note (non-blocking):** `MainShellWindow.Possession.cs:60` already exposes `Director`, which is equivalent to `PossessionDirectorOverride ?? App.Possession`.
- **Build lock lesson:** Using `flock -o /tmp/dotnet.lock ... --disable-build-servers` prevents background MSBuild/Roslyn build-server processes from inheriting and holding `/tmp/dotnet.lock` after `dotnet test` exits.
- **Related:** [setup.md](setup.md), [index.md](index.md).
