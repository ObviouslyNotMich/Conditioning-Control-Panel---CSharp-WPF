# Setup and Environment (2026-12-05)

- On 2026-12-05, checked out `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (branch `sync/73-linux`) as local branch `agy/base`.
- On 2026-12-05, added remote `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-05, verified `git ls-remote fork` returned nothing for:
  - `refs/heads/agy/s19-chaos-payload-firers`
  - `refs/heads/agy/s19-chaos-narrator-voice`
  - `refs/heads/agy/s19-chaos-narrative-director`
  - `refs/heads/agy/report-agy17-chaos-narrative`
- On 2026-12-05, extracted `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.
- Resource constraint: 2 CPUs, 8 GB RAM. All `dotnet build` and `dotnet test` invocations are serialized with `flock /tmp/dotnet.lock` and always run filtered tests (`--filter "FullyQualifiedName~<TestClass>"`).
- PR overlap check (2026-12-05):
  - Row 1 (`s19-chaos-payload-firers`): PR #5257 (open, `port/7.2`) and PR #6282 (open, `sync/73-linux`) add `AudioPayload` only; PR #5296 (open, `port/7.2`) is rabbit trail feed; PR #6111 is merged (`sync/73-linux`, stop conditioning before a run). None implement `BambiFreezePayload` or `HtLinkPayload` firing or Chaos run takeover release.
  - Row 2 (`s19-chaos-narrator-voice`): PR #5981 (open, `sync/73-linux`) is brittle glass mines and popup hearts; PR #5994 is merged (`sync/73-linux`, bark whisper/idle/keyword). No open PR touches `ChaosNarrator`, `AnnounceNarrator`, `CutShort`, or `BarkEngine` narrator hold.
  - Row 3 (`s19-chaos-narrative-director`): No open PR touches `CCP.Core/Services/Chaos/ChaosNarrative*.cs`.
- WPF spec note (2026-12-05): `ConditioningControlPanel/Services/Chaos/EffectPayload.cs`, `ChaosModeService.cs`, `Chaos/ChaosAnnouncerOverlay.cs`, and `Services/Companion/BarkService.cs` differ between `origin/sync/73-linux` (`be9ccf902`) and `origin/main` (`19cf63a29`). Workers and verifiers must inspect WPF references via `git show origin/main:<path>`, not the worktree checkout.
- Baseline tests on `agy/base` (`be9ccf902`, 2026-12-05): `ChaosRunHostTests|ChaosAnnouncerOverlayTests` passed 121/121 (0 failed).
- Build lock lesson (2026-12-05, discovered during Row 2): `dotnet build/test` spawns `VBCSCompiler` build servers that can inherit an open `flock` fd and hold `/tmp/dotnet.lock` indefinitely, plus consume RAM on an 8 GB host. Always use `flock -o /tmp/dotnet.lock dotnet test ... --disable-build-servers -p:UseSharedCompilation=false`.



