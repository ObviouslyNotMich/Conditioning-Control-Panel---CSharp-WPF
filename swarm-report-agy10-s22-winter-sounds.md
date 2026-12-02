# Swarm Report: agy10-s22-winter-sounds

Base: `avalonia-port/agy-s22-winter-core` (`a62a8e15f9cd7b1cdb8ddf774a5878f8796db020`, PR #6165)

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s22-winter-sounds` | `agy/s22-winter-sounds` | `3d022dea4872d03c6ebd0a9f2e0a17680f0ad18e` | partial | 10 (`CCP.Core/Services/Season/WinterSoundsMixer.cs`, `ConditioningControlPanel/Services/Season/WinterSounds.cs`, `CCP.Avalonia/Views/Windows/LauncherWindow.Sound.cs`, `LauncherWindow.axaml.cs`, `LauncherWindow.Fx.cs`, `Tests/CCP.Core.Tests/WinterSoundsMixerTests.cs`, `Tests/CCP.Avalonia.Tests/WinterSoundsTests.cs`, `LauncherFxTests.cs`, `docs/avalonia-parity.html`, `docs/avalonia-main-sync-20261202.html`; 242 insertions, 25 deletions, 267 changed lines) | `WinterSoundsMixerTests` + `WinterSeasonTests`: 16 passed / 0 failed; `WinterSoundsTests` + `PanicSurfacesTests` + `BlinkStopTests` + `LauncherSoundParityTests` + `SpeakerButton_ByRealClick`: 21 passed / 0 failed; `core-guards.sh`: passed | Part 1 landed under the 300-line PR limit (pure `WinterSoundsMixer` in Core + WPF `MixProvider` bridge + Avalonia launcher speaker mute/winter-click hook + tests + ledger); Part 2 remains for `CCP.Avalonia/Platform/WinterSounds.cs` LibVLC playback, `App.axaml.cs` Start/Shutdown wiring, and runtime playback/idle/panic/exit/race tests. |

## What Remains for Part 2 (`s22-winter-sounds`)
- Port `CCP.Avalonia/Platform/WinterSounds.cs` on `LibVlcAudio` (`rawaud` f32l stereo 44100 Hz `MediaInput` fed by Core `WinterSoundsMixer`), covering cue routing (`SeasonCues`), click-only and silent snow knock (`2a5d99ad55`), bauble pop combo / `PlaysBaublePops`, gift open, unmute tink, 3 s idle release (`76782a8442`), and panic/blink/remote/exit stop winning over queued async starts.
- Wire `WinterSounds.Start()` and `WinterSounds.Shutdown()` in `CCP.Avalonia/App.axaml.cs`.
- Add runtime playback, idle close, panic/blink/remote/exit stop, and queued-start race tests to `Tests/CCP.Avalonia.Tests/WinterSoundsTests.cs` (with red-phase failure proof), then update the `s22-winter-sounds` ledger rows from `partial` / `needs-port` to `wired` / `ported`.

## TDD Red-Phase Evidence (Part 1)
- Core (`WinterSoundsMixerTests` before `git mv`): failed to compile with `CS0246` (`WinterClip` and `WinterSoundsMixer` not present in `CCP.Core`).
- Avalonia (`WinterSoundsTests.LauncherSpeakerFlipsWinterMuteAndSyncsExternalChanges` before wiring): failed at assertion checking speaker click flips `WinterAudio.Muted` (`Expected: True, Actual: False`).

## Skipped Rows
- None. `s22-winter-sounds` was the only assigned row in this lane and was not taken on `fork` or in any competing open PR.

## Tests That Already Failed on `agy/base`
- None observed in the filtered test runs (`WinterSeasonTests`, `PanicSurfacesTests`, `BlinkStopTests`, `LauncherSoundParityTests`, `LauncherFxTests.SpeakerButton_ByRealClick_MutesQuietly_UnmutesWithANote`). Note that `LauncherFxTests.Run` lacked `WinterSeason.Clock` pinning and `WinterAudio.SaveAction` stubbing before commit `3d022dea4`; it passed on 2026-12-02 but would have failed from Dec 15 through Jan 6 once `LauncherWindow.Fx.cs` gated `BtnSound` clicks on winter season state.
