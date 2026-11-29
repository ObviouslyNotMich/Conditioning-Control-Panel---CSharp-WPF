# EMI Alive Wave A Spec and Avalonia Seams (2026-11-29)

## WPF Spec (`CC-Labs-it/Conditioning-Control-Panel@3e548931`, `origin/main`)
All pure constants and scheduler types are already in `CCP.Core/Services/EmiDesk/EmiAlive.cs` and `EmiProps.cs` as of `ab1886865d`.
No user-facing localized strings exist in Alive wave A, Props, or Glass screen beat.

- `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Alive.cs`:
  - `:52-73` fields (`_gazeNudge*`, `_aliveLastCursor/Tick`, `_apInside`, `_apCoolUntil`, `_lingerFrom/Stage/Pets0`, `_fidgets`, `_fidgetDue`, `_stretchDue`, `_lastPokeAt`)
  - `:80-112` wordless chains: `PerkChain` (`perk`, `o_o` 900 ms), `LingerChain` (`linger`, `^_^` 1100 ms), `LingerAwayChain` (`lingerAway`, `\u00AC_\u00AC` 1100 ms), `TwitchChain` (`fidgetTwitch`, rest face 500 ms), `StretchChain` (`stretch`, `>_<` 920 ms then `^_^` 700 ms); all `BodyFrame: "idle"`
  - `:140-147` `AliveMotionOk => MotionFx.Level == MotionLevel.Full` (faces still play at Reduced/Off; lean, twitch, weight shift, stretch scale require Full)
  - `:155-225` `StartAlive` / `StopAlive` / `ResetGaze`
  - `:229-274` 100 ms tick computing cursor DIP/ms speed and running `StepGaze`, `StepApproach`, `StepLinger`, `StepFidgets`
  - `:280-293` `CanPerk()` checks `EmiLineEngine.Instance?.HoldActive == true` and `EmiAlive.CanPerk(Busy(), _player.IsLive, AskLive, hold, _dragging, _resizing)`
  - `:305-358` `StepGaze` + `NudgeGaze(dirX, dirY, ms)`
  - `:367-394` `StepApproach`: edge-triggered `WithinApproach`, stamps 30 s cooldown BEFORE `CanPerk()`, `speed > 1.2` -> `PlayChain("glance", bodyFrameOverride: "idle")`, else `PlayChain(PerkChain)`
  - `:404-449`, `:751-762` `StepLinger` + `NotePoke`: body contain check; 2 s -> stage 1 + `LingerChain`, 4 s -> stage 2 + `LingerAwayChain`; suppressed if `_lastPokeAt >= _lingerFrom || EmiState.Current.PetsTotal > _lingerPets0`; `NotePoke()` stamps `_lastPokeAt` and sets `_lingerStage = 2`
  - `:458-681` `StepFidgets`, `FidgetDelayMs` (`EmiDebug.FidgetMs ?? authored`), `RunFidget` (`Twitch`, `WeightShift`, `Glance`, `Prop`, `Screen`), `RunWeightShift` (`+-1 deg` on `WobbleRotate`, 320 ms in, 2000 ms hold, 320 ms out, resets to 0 if `!_wobbleLive`), `RunStretch` (`StretchChain` + `CrtScale` 1.04 over 400 ms CubicEaseOut then 1.0 over 520 ms CubicEaseInOut)
- `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Props.cs`:
  - `:43` `PropUp`, `:56-93` `LayoutProp`, `:118-163` `ShowProp`, `:184-222` `HideProp`, `:229-283` `RunPropRise`, `:299-332` `RunPropBeat`
- `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs`:
  - `:229-230` `GlassRestedFor(int ms)`, `:237-250` `TryFlipGlassNow()`, `:256-290` `GlassMayFlip()`

## Avalonia Seams (`CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, `sync/73-linux`)
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Alive.cs`: has 100 ms `_gazeTimer`, `StartGaze`/`StopGaze`/`PollGaze`, `AlivePointer`, Wayland `_surfacePointer` (`WireGazePointer`), `_gazeShift`.
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Move.cs:48-69`: `MoveOffset(bool horizontal, double distance, int halfMs, int repeats)` matches WPF `AnimateOffset(MoveShift, TwitchDip, 0, 0.22, 1)` via `MoveOffset(true, EmiAlive.TwitchDip, 220, 1)`.
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs`:
  - `:219,:302` `_propImage` bound; `:227-234,:312-316` `_crtScale`, `_wobbleRotate`, `_moveShift`, `_gazeShift`
  - `:987-1002` `PlayChain`; `:1043-1051` `Busy()`; `:1897` `Tween`; `:2014` `BeginWobble`; `:2198` `TearDownReactions`; `:2487` `CancelCrt`
  - `:2689` `StartAlive` / `:2692` `StopAlive`; `:2695-2733` `PetFromClick`; `:2755-2758` empty `LayoutProp`/`HideProp` stubs
- `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs`: `:32` `_glassActivity`, `:98-104` `NoteGlassActivity`, `:110-137` `PollGlass`.
- `CCP.Avalonia/CCP.Avalonia.csproj:197`: already links `Assets/web/**/*` to `Resources/web/` (including `props/{phone,clipboard,punchcard}.png`).
- `docs/avalonia-parity.html:235`: row `win-emi-desk` (status `stub`, never set `verified`).
- Test pattern: `Tests/CCP.Avalonia.Tests/EmiDeskAliveTests.cs` + `EmiTestScope` for `EmiState.Current` / `EmiLineEngine.Instance`.
