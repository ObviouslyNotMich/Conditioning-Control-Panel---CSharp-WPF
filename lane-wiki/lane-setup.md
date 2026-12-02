# Lane Setup (2026-12-02)

## Repository and Base Refs
- On 2026-12-02, verified `CC-Labs-it/Conditioning-Control-Panel` at `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`.
- Created local branch `agy/base` at `61d197269321d31153ecb6a8687c34af303f666b` (`origin/avalonia-port/agy-r3-5724-flash-announce`).
- Configured remote `fork` pointing to `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Key remote tracking refs fetched on 2026-12-02:
  - `origin/main`: `5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a`
  - `origin/port/7.2`: `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
  - `origin/sync/73-linux`: `ab1886865dc0654fd70e156242bf79562fd8ac83`
  - `origin/avalonia-port/agy-r3-5724-flash-announce`: `61d197269321d31153ecb6a8687c34af303f666b` (PR #5997 -> `port/7.2`)
  - `origin/avalonia-port/agy-s12-flash-natasha-dodge`: `ad7690b5531913017879da38ba3a513c2677a9a7` (PR #6006 -> `avalonia-port/agy-s12-flash-natasha-roll`)
  - `origin/avalonia-port/agy-s12-flash-natasha-roll`: `61eac1d24bb2ea53037c8a406bfd0d6a8363a480` (PR #6005 -> `sync/73-linux`)
- All five target fork branches (`agy/s16-flash-remix-burst`, `agy/s16-flash-window-fade-ramp`, `agy/s16-coreflash-disabled-recheck`, `agy/s16-flash-emi-moments`, `agy/s16-flash-raiseall-shared`) were confirmed free via `git ls-remote fork` on 2026-12-02.

## Skills
- On 2026-12-02, `origin/chore/agents-skills-port` did not contain `.agents/skills`, while `/home/antigravity/.gemini/skills` already had all 46 skills installed. Symlinked `~/.agents/skills -> ~/.gemini/skills` so worker and verifier briefs can reference `~/.agents/skills/<name>/SKILL.md`.

## Open PR Scan (2026-12-02)
Open PRs touching `FlashOverlay.Remix.cs`, `FlashOverlayWindow.cs`, `CoreFlash.cs`, or `FlashOverlay.cs`:
- `#5997` (`avalonia-port/agy-r3-5724-flash-announce` -> `port/7.2`): `FlashOverlay.Remix.cs`, `FlashOverlay.cs`
- `#5724` (`avalonia-port/cloud-r72-s10-feat-flash-1` -> `port/7.2`): `FlashOverlay.Remix.cs`, `FlashOverlay.cs`
- `#6005` (`avalonia-port/agy-s12-flash-natasha-roll` -> `sync/73-linux`): `FlashOverlay.cs`, `FlashOverlayWindow.cs`
- `#6006` (`avalonia-port/agy-s12-flash-natasha-dodge` -> `avalonia-port/agy-s12-flash-natasha-roll`): `FlashOverlay.cs`, `FlashOverlayWindow.cs`
- `#5977` (`avalonia-port/agy-feat-flash` -> `sync/73-linux`): `FlashOverlay.cs`
- `#3999` (`avalonia-port/cloud-r72-row3-feat-flash` -> `avalonia-port/cloud-r72-pb-freeze-pickup-v2`): `FlashOverlay.cs`, `FlashOverlayWindow.cs`
- `#5327` (`avalonia-port/row8-feat-subliminal--subliminal-unified-stage-cards` -> `port/7.2`): `FlashOverlay.cs`
- `#6229` (`avalonia-port/agy-s18i-flash-oneshot-display-change` -> `sync/73-linux`): `FlashOverlay.cs`
- `#6194` (`avalonia-port/agy-s17-flash-decode-lru` -> `avalonia-port/agy-s12-flash-natasha-dodge`): `FlashOverlay.cs`
- `#5931` (`avalonia-port/s20-tc-media` -> `avalonia-port/s20-tc-host`): `FlashOverlay.cs`

## Resource Serialization
- Host has 2 CPUs and 8 GB RAM (`dotnet 10.0.115`).
- All `dotnet build` and `dotnet test` invocations are serialized via `flock /tmp/dotnet.lock`.
- Always use filtered test runs (`--filter "FullyQualifiedName~<Class>"`), never the full `CCP.Avalonia.Tests` suite.
