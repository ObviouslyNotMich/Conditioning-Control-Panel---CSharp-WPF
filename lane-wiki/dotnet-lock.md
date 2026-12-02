# Dotnet Lock & Hung Test Mitigation

- On 2026-12-01, during Row 1 (`s14-deeper-force-close`) and Row 2 (`s14-deeper-preview-reset`), an earlier `dotnet test` run from `s14-deeper-preview-reset` (PID 12323) timed out at 10m and was orphaned while `CCP.Avalonia.Tests` hung and `VBCSCompiler` (PID 12507) inherited FD 3 (`/tmp/dotnet.lock`). That deadlocked both workers on `/tmp/dotnet.lock` until the coordinator killed the orphaned tree.
- Root causes:
  1. Plain `flock /tmp/dotnet.lock <cmd>` leaves FD 3 open in child daemons (`VBCSCompiler`), so the lock stays held even after `dotnet` finishes or times out.
  2. Running `dotnet test` without `--blame-hang-timeout` or `timeout` lets a hung headless test block the lock for 10+ minutes.
- Standard command for all workers and verifiers from 2026-12-01 onward (updated to 360s after cold Release compile in Row 2 verifier took >240s):
  ```bash
  flock -o /tmp/dotnet.lock timeout -k 10s 360s dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers -p:UseSharedCompilation=false --blame-hang-timeout 45s --filter "FullyQualifiedName~<YourTestClass>"
  ```
- For build-only checks:
  ```bash
  flock -o /tmp/dotnet.lock timeout -k 10s 360s dotnet build Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers -p:UseSharedCompilation=false
  ```
- Why `-o` (`--close`): `flock` holds the lock in the parent process and closes the FD before exec'ing `timeout`/`dotnet`, so no child daemon can ever inherit `/tmp/dotnet.lock`.
- Also note: if a test instantiates `DeeperEditorWindow`, always close/dispose it (`editor.ForceClose()`) in a `finally` block (including any created windows/timers) so the headless test host exits cleanly instead of hanging.
