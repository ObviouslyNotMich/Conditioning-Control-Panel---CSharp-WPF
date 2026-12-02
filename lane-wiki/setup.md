# Lane Setup (2026-12-02)

- On 2026-12-02, checked out `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`) as local branch `agy/base`.
- On 2026-12-02, verified `git ls-remote fork 'refs/heads/agy/s21-a11y-icons-a'` returned empty on `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF`.
- On 2026-12-02, unpacked `.agents/skills` from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/`.
- On 2026-12-02, verified `.NET SDK 10.0.115` is installed at `/usr/lib/dotnet/dotnet`.
- Build and test commands are serialized across all agents via `flock -o /tmp/dotnet.lock` and filtered with `--filter "FullyQualifiedName~<TestClass>"`.
- On 2026-12-02, worker `36ec65d1` discovered that plain `flock /tmp/dotnet.lock` can leak FD 3 into Roslyn's `VBCSCompiler` daemon when a run is canceled; using `flock -o` closes the lock FD before exec so the lock releases cleanly.
