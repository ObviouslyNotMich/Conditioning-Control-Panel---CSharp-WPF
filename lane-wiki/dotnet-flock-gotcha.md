# `dotnet` + `flock` Build-Server FD Leak

- **Date:** 2026-12-01
- **Observed on:** `CC-Labs-it/Conditioning-Control-Panel@8b0c655157` (worker `2fe26985ed0854e1f354330ba44161b2`, branch `agy/s22-radio-service`).
- **Problem:** Running `flock /tmp/dotnet.lock dotnet test ...` without `--disable-build-servers` spawns a persistent `VBCSCompiler` daemon that inherits the open file descriptor for `/tmp/dotnet.lock`, holding the lock until idle shutdown (~10 minutes).
- **Mitigation:** Always pass `--disable-build-servers` to every `flock /tmp/dotnet.lock dotnet ...` invocation (and if locked, run `dotnet build-server shutdown`).
