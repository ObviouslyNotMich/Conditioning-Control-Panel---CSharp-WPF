# Lane Wiki: agy-dares

Dated engineering record for lane `agy-dares`.
- On 2026-11-29, initialized `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83`.
- On 2026-11-29, verified `fork` (`ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`) had neither `agy/fix-5935` nor `agy/fix-5733`.

## Rows
- [fix-5935](fix-5935.md) (`skipped` — already fixed upstream): PR #5935 (`avalonia-port/s19-dares-drawer@06bdb0b15`) already contains `d7533f298` fixing P2 with real-owner non-modal + panic test; verifier returned `PASS-ALREADY-FIXED` (16/16 passing).
- [fix-5733](fix-5733.md) (`done` — pushed `agy/fix-5733` @ `9f5b56d91`): PR #5733 (`avalonia-port/cloud-r72-s19-dares-meter@ba1e95cef`) Part B wired (hooks, session tap, camera check, Avalonia host + panic/Lockdown-end safety stop, ledger row 218); 587 changed lines vs PR base; verifier returned `PASS` (56/56 Core, 16/16 Avalonia).

## Decisions & Lessons
- On 2026-11-29, decided not to push a 0-commit `agy/fix-5935` branch when upstream PR head (`06bdb0b15`) already landed the exact fix (`d7533f298`).
- On 2026-11-29, retro discovered `flock /tmp/dotnet.lock` without `-o` leaks the lock fd into detached `VBCSCompiler` daemons (10-min keepalive), explaining ~38 min of serialization stalls; future runs should use `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 flock -o -w 120 /tmp/dotnet.lock dotnet ... -p:UseSharedCompilation=false /nr:false`.

## Retrospectives
- [retro](retro.md): Retrospective on Worker `fix-5733` (`8e9ee7b2557fe486e137a922a7cef82a`), covering `flock`/`VBCSCompiler` fd leaks, silent xUnit hangs, warning spam, and missing automated checks/navigation pointers.
