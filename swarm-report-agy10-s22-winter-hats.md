# Swarm Report: agy10-s22-winter-hats

Base branch: `agy/base` at `a62a8e15f9cd7b1cdb8ddf774a5878f8796db020` (`avalonia-port/agy-s22-winter-core`).

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-winter-hats` | `agy/s22-winter-hats` | `b087c1f214d4060d2c286965258105ed3efb95b1` | done | `CCP.Avalonia/Views/Overlays/WinterHats.cs`, `CCP.Avalonia/Views/Controls/SparkleWallet.axaml`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/WinterHatsTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-main-sync-20261202.html` (295 changed lines) | `WinterHatsTests`: 4/0; `SparkleWalletTests|WinterSettingsCardTests`: 12/0; `EmiDeskEquipmentTests|LauncherWindowTests`: 53/0; verifier cross-check `WinterHatsTests|WinterSettingsCardTests|SparkleWallet`: 16/0 | Ported WPF `WinterHats` (croupier smoothed pixel hat, desk EMI aliased pixel hat yielding to prize hats, launcher unclipped adorner hat, runtime `WinterSeason.Look` toggling and fade, leak-free detach); `WinterDress.cs` omitted because WPF deleted it in `85975d8059` (Baubles moved to `s22-baubles-skin`); verifier PASS with 0 blockers and `core-guards.sh` green. |

## Skipped Rows
None.

## Tests Already Failing on agy/base
None observed across filtered baseline and regression runs (`WinterSettingsCardTests`, `SparkleWalletTests`, `EmiDeskEquipmentTests`, `LauncherWindowTests`). The full `CCP.Avalonia.Tests` suite was not run per lane resource rules.
