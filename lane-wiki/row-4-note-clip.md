# Row 4: s16-tube-note-clip

## Outcome (2026-12-02)
- Branch: `agy/s16-tube-note-clip` (fast-forward of `origin/avalonia-port/agy-s15-tube-companion-greeting`, commit `5345817407471848b8cd834205ae27b7c3470404`).
- Status: done (passed after one verifier cycle).
- Diff size: 260 changed lines (250 added, 10 deleted across 5 files; under 300-line cap).
- Tests: `AvatarTubeWindowingTests` passed 23/23 in Release (4 new tests; pre-fix safety red failure verified on `PlayNoteClip_PanicStopsInProgressAndQueuedNoteClip`).

## Key Implementation Notes
- Ported `PlayNoteClip(string clipPath)` and `NoteClipCaption = "\u2661"` in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` against `origin/main` (`AvatarTubeWindow.Speech.cs:69,2487-2524`).
- Wired `TryPlayNewYearNoteClip()` in `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs` before opening `EasterEggWindow` (`MainWindow.UiUpdates.cs:1951-1983`), latching `NewYearNoteReactionSeen = true` only when `PlayNoteClip` returns true.
- Safety path (panic): routed note clip audio through the trunk's single `_stopSpoken` seam and added synchronous `Interlocked.Increment(ref _noteClipGeneration)` in `PanicSilence()`, `OnClosed()`, and `PlayNoteClip()` so panic stops in-progress clips, drops queued off-thread starts, clears `_isPlayingUninterruptibleClip`, and ignores stale `onFinished` callbacks.
- Updated only the `avatar-tube-window` row in `docs/avalonia-parity.html`.

## Verifier Cycle Notes
- First review (`32d0f9779`) flagged corrupted global `~/.gitconfig` author metadata (fixed globally; see [git-author-config.md](git-author-config.md)) and requested an explicit test assertion that a stale `onFinished` callback after panic does not clear a newer clip's lock.
- Amended to `534581740` and verified PASS.
