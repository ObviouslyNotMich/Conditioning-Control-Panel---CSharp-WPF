# Lane Setup (2026-12-02)

- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9cd7b1cdb8ddf774a5878f8796db020` (branch `avalonia-port/agy-s22-winter-core`, PR #6165) as local branch `agy/base`.
- On 2026-12-02, verified `git ls-remote fork 'refs/heads/agy/s22-winter-sounds'` returned empty against `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`.
- On 2026-12-02, checked open PRs on `CC-Labs-it/Conditioning-Control-Panel` touching `CCP.Core/Services/Season/`, `LauncherWindow.Sound.cs`, or winter sounds. Only PR #6165 (the base) matches; no competing PR implements `s22-winter-sounds`.
- As of `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`:
  - `Assets/sounds/winter/` already contains the 12 rendered 7.4.3 WAV one-shots (`bauble_pop_1..3`, `gift_open`, `snow_puff_1..4`, `snow_slump_1..3`, `tink`) plus `CREDITS.txt`.
  - `CCP.Core/Services/Season/` already holds `SeasonCues.cs`, `WinterAudio.cs`, and `WinterSeason.cs` moved from WPF in PR #6165.
  - `CCP.Avalonia/Views/Windows/PanicSurfaces.cs` already registers the `"winter"` surface calling `WinterSeason.RaisePanic()`, and `MainShellWindow.BlinkStop.cs` and `RemoteStopPass.cs` already include `"winter"`.
  - `ConditioningControlPanel/Services/Season/WinterSoundsMixer.cs` references `NAudio.Wave`, while `CCP.Core/CCP.Core.csproj` has no NAudio dependency (and `.github/scripts/core-guards.sh` enforces Core purity).
  - `.NET SDK 10.0.115` is installed on this VM (2 CPUs, 8 GB RAM); all `dotnet` build/test calls must be serialised with `flock /tmp/dotnet.lock`, and Avalonia tests must always run filtered.
- Diff size rule for this lane: keep the row's diff against `origin/avalonia-port/agy-s22-winter-core` under 300 changed lines (tests included); if more is needed, land the first self-contained part, mark the row partial, and state what remains.
