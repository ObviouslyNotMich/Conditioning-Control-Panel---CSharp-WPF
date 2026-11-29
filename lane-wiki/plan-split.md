# Plan and PR Overlap Decision (2026-11-29)

## PR Overlap Check
Checked on 2026-11-29 against `CC-Labs-it/Conditioning-Control-Panel` fetched refs:
- PR #5889 (`avalonia-port/cloud-r72-s12-shell-global-hotkeys-1`, head `d3d36c37`): Wayland portal summon hotkey only. No Alive/Props/Glass overlap.
- PR #3956 (`avalonia-port/cloud-r72-row3-win-tutorial-overlay`, head `20147534`): Tutorial EMI summon only. No overlap.
- PR #5168 (`avalonia-port/cloud-r72-row8-win-emi-desk--emi-desk-voice`, head `4a894cea`): Bubble voice (`Vox.cs`) only. No overlap.
- PR #5280 (`avalonia-port/cloud-r72-row8-win-emi-desk--emi-prop-plate`, head `2283aac1`, base `emi-alive-clock`): Adds `EmiDeskWindow.Props.cs` (`ShowProp`/`LayoutProp`/`HideProp`/`PropUp`) and `PropImage` transforms in `EmiDeskWindow.axaml`, but branched off stale `port/7.2` (reverts `StartTopmostWatch`, `ResetOnboarding`, `CancelAsk`), does not port `RunPropBeat()`, and does not port Alive wave A approach/linger/fidgets/stretch. Its base `emi-alive-clock` (gaze poll only) is already landed on `sync/73-linux@ab1886865d`.

None of the four PRs already does Alive wave A, so work proceeds.

## Row Split Decision
On 2026-11-29, we decided to split `s12-emi-alive-wave-a` into three stacked rows, each strictly under 300 changed lines (insertions + deletions, tests included) against its START ref:

1. **Row 1**: `agy/s12-emi-alive-wave-a` (START: `origin/sync/73-linux` @ `ab1886865d`)
   - Approach perk/glance (30 s cooldown, 1.2 DIP/ms fast glance vs slow perk)
   - Hover linger (2 s `^_^`) and lingerAway (4 s `¬_¬`), cancelled by pat/poke
   - `CanPerk()` guard (Busy, ChainLive, AskLive/RainAskLive, HoldActive, dragging, resizing) + `AliveUtcNow` clock seam
   - Headless tests + `docs/avalonia-parity.html` row `win-emi-desk` update

2. **Row 2**: `agy/s12-emi-alive-wave-a-fidgets` (START: Row 1 `agy/s12-emi-alive-wave-a`)
   - 25-50 s fidget wheel (`Twitch`, `WeightShift`, `Glance` + `NudgeGaze`, `Prop` via `RunPropBeat()` seam + `NudgeGaze`, `Screen` via `RunScreenBeat()`) with one-retry fallback on decline
   - Rare stretch (20-40 min, `StretchChain` + `_crtScale` 1.04 when `MotionLevel.Full`)
   - `EmiDeskWindow.Glass.cs`: `GlassMayFlip()`, `GlassRestedFor(int ms)`, `TryFlipGlassNow()`
   - Headless tests + `docs/avalonia-parity.html` row `win-emi-desk` update
   - Rationale: Keeps Row 2 conflict-free with open PR #5280 if the maintainer prefers to rebase #5280.

3. **Row 3**: `agy/s12-emi-alive-wave-a-props` (START: Row 2 `agy/s12-emi-alive-wave-a-fidgets`)
   - Clean `sync/73-linux` port of `EmiDeskWindow.Props.cs` (`PropUp`, `LayoutProp`, `ShowProp`, `HideProp`, `RunPropRise`, `RunPropBeat`) without #5280's stale-base regressions
   - `PropImage` `TransformGroup` (`RotateTransform` + `TranslateTransform`) in `EmiDeskWindow.axaml`
   - Wire `HideProp()` in `PlayChain` (when `PropUp && chain.Id != "prop"`), `HideProp(false)` in `StopAlive`, remove empty stubs in `EmiDeskWindow.axaml.cs`, connect `Alive.cs` prop beat directly to `RunPropBeat()`
   - Headless tests + `docs/avalonia-parity.html` row `win-emi-desk` update

Fork check on 2026-11-29: `git ls-remote fork 'refs/heads/agy/s12-emi-alive*'` returned empty.
