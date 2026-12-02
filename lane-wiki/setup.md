# Setup and Environment

## 2026-12-02

- Base repo checked out at `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` on branch `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`).
- Reference WPF tree checked out read-only at `/home/antigravity/wt-main` at `CC-Labs-it/Conditioning-Control-Panel@5c1cbd82fee8e33ac90e8d821a039a5bbd6c349a` (`origin/main`).
- Fork remote added as `fork` -> `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`. Checked `git ls-remote fork 'refs/heads/agy/s21-loc-controls*'` on 2026-12-02: empty (neither `-a` nor `-b` taken).
- Skills extracted from `origin/chore/agents-skills-port` into `~/.agents/skills/` and copied to `~/.gemini/skills/`.
- Machine resources: 2 CPUs, 7.8 GiB RAM, .NET 8.0.134 and .NET 10.0.115 SDKs installed. All `dotnet build` / `dotnet test` commands serialized with `flock /tmp/dotnet.lock`.
- Language files as of `ab1886865d`: 10 JSON files in `CCP.Core/Localization/Languages/` (`de.json`, `en.json`, `es.json`, `fr.json`, `it.json`, `ja.json`, `ko.json`, `pt-BR.json`, `ru.json`, `zh-CN.json`).
- Open PRs checked on 2026-12-02 touching `CCP.Avalonia/Views/Controls` or `CCP.Avalonia/Views/Features`:
  - `#6085` (`avalonia-port/agy-s14-spiral-loc-library` -> `sync/73-linux`): localizes library header controls in `CCP.Avalonia/Views/Features/SpiralFeatureControl.axaml` (must skip those exact strings to avoid duplicating/conflicting with `#6085`).
  - `#6061` (`avalonia-port/agy-s15-video-minigame-float-note` -> `sync/73-linux`): touches `VideoFeatureControl.axaml/.cs`.
  - `#6138` (`avalonia-port/agy-s22-font-letters`): touches `BouncingTextFeatureControl.axaml.cs` and `SubliminalFeatureControl.axaml.cs`.
  - `#5792`, `#5802`, `#5902`, `#5988`, `#6007`, `#6010`-`#6033`, `#6079`, `#6087`, `#6093`, `#6097`, `#6100`, `#6106`, `#6112`, `#6113`, `#6115`, `#6149`, `#6165`, `#6171`, `#6202`, `#6207`: non-loc feature/polish PRs touching various `Views/Controls/` files.

## 2026-12-02 (Updates)

- Superseded the plain `flock /tmp/dotnet.lock` note above: as discovered on `33899f8bd`, always use `flock -o /tmp/dotnet.lock dotnet test --disable-build-servers ...` so `VBCSCompiler` does not hold `/tmp/dotnet.lock` after exit (see [gotchas.md](gotchas.md)).
- Global `~/.gitconfig` author/committer metadata fixed from VM provisioning rate-limit JSON error to `Mich <39614847+ObviouslyNotMich@users.noreply.github.com>`.
- Pushed verified branches to `fork`:
  - `agy/s21-loc-controls-a` -> `b638851e84d5b920ee5d36bb5adcaa4cebb4eb23`
  - `agy/s21-loc-controls-b` -> `a58152fba12378f904c76602cb16ce6c1e53141e`
