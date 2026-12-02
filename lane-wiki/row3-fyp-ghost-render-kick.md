# Row 3: s14-fyp-ghost-render-kick

- On 2026-12-01, implemented and verified `agy/s14-fyp-ghost-render-kick` at `7ac123cebd752d0c19c00eb8fe9c5d82ac4cc096` based on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`sync/73-linux`).
- Diff: 5 files, 162 changed lines (155 insertions, 7 deletions).
- Scope implemented:
  - Renamed `ResyncJustDropRender` to `ResyncWebRender` (matching PR #5960 for clean merge) and added `_closing || !IsVisible || WindowState == WindowState.Minimized` guard in `GameWindow.JustDropOwner.cs`.
  - `ExitFypGhost`: un-minimizes (`WindowState.Minimized` -> `WindowState.Normal`) before restoring bounds (`FypHostService.cs:963-969`), then calls `ResyncWebRender()` on mirrored non-closing exits (`FypHostService.cs:978-979`).
  - `HealFypGhostSource`: calls `ResyncWebRender()` before `FypGhostMirrorRefresh(_fypMirror)` (`FypHostService.cs:1029-1038`).
  - Safety/panic: added `_closing` guards to `FypGhostWndProc`, queued hide-heal, queued minimize-heal (`GameWindow.cs:368`), `ExitFypGhost` render kick, and `ResyncWebRender`.
- Tests: 4 new test cases in `FypPanicLadderTests.cs` fail-proven before fix; 42/42 passed (`FypPanicLadderTests` + `JustDropOwnerTests`).
- Did not duplicate ghost-entry wake (`EnterFypGhost`, WPF `:543`/`:842`) covered by PR #5960.
