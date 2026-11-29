# Row 1: `agy/add-5892` (`views-deeper-editor-window`, PR #5892)

Recorded 2026-11-29.

- **Start ref**: `origin/avalonia-port/cloud-r72-s12-views-deeper-editor-window-1` (`fe1ab5148`)
- **Final commit**: `5fe7b1171b3c18dedb47cbcbb4fd5f6e8831fefa` (`port(deeper): add editor fullscreen, item menu, duplicate, library match, save feedback, and preview accelerators`)
- **Diff vs merge-base `8e67dba1da`**: `10 files changed, 517 insertions(+), 76 deletions(-)` (593 changed lines — fit under 600 cap by trimming bloat from fork's 850-line `2c5090fe2`)
- **Fork reference**: `fork/agy/views-deeper-editor-window` (`2c5090fe2`)

## Key Decisions
- **Pet-name speak tooltip overlap**: Kept PR #5892's implementation and `DeeperEditorParityTests.SpeakPraiseUsesActivePetName`. Replaced the 7th slot in `DeeperEditorPartBTests` with a dedicated panic fullscreen-exit test (`PanicExitsPreviewFullscreenAndRestoresBrowserPreview`) so all 7 tests are non-redundant.
- **Extras carried over (all 6)**:
  1. Preview fullscreen reparent via `WebHost.BeginReparenting()` + exit on Escape/F11/signal/`ccp_exit_fullscreen`/teardown/panic (`PauseAllForPanic`).
  2. Timeline item context menu (Duplicate / Copy / Cut / Delete / Jump to start; Copy/Cut disabled for rules; empty canvas restores `TimelineCtxMenu`).
  3. Clipboard-preserving duplicate (stashing/restoring `DeeperClipboard` in `finally`, plus rule + constrained region band duplication).
  4. Library media match probe + Yes/No/Cancel via `UnsavedChangesDialog.AskAsync` optional labels (`btn_yes`/`btn_no`).
  5. Measured duration (`Metadata.MediaDurationSeconds`) + 2 s `deeper_editor_saved_inline` strip notice.
  6. Preview keyboard accelerators via `WebKeySignal` (`FromGdk`, `FromVirtualKey`, `IsPreviewAcceleratorKey`, single `DeeperEditorWindow_KeyDown` seam).

## Verification
- **Pre-fix RED**: All 7 `DeeperEditorPartBTests` failed before implementation; isolated panic fail-proof run failed specifically on `Assert.False()` (`_isPreviewFullscreen` stayed `True` after `PanicSurfaces.StopAll("test")`).
- **Post-fix GREEN**: Worker ran 44/44 (`DeeperEditorPartBTests` 7 + `DeeperEditorParityTests` 11 + `DeeperEditorInteractionTests` 26); verifier independently confirmed 18/18 (`DeeperEditorPartBTests` + `DeeperEditorParityTests`) and PASS.
- **Discovery**: Identified and documented the `VBCSCompiler` `/tmp/dotnet.lock` deadlock ([dotnet-flock-deadlock.md](dotnet-flock-deadlock.md)).
