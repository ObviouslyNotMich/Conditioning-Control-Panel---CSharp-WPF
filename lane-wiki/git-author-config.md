# Git Author Configuration

## Incident (2026-12-02)
- Row 4 verifier caught corrupted author metadata on commit `32d0f97798b3eeda61d59f4c9d2404e6262622d1`: `user.name` was `{` and `user.email` was a GitHub API rate-limit JSON snippet written into `~/.gitconfig` during environment setup.
- Fixed `~/.gitconfig` on 2026-12-02 to match existing `agy-s15` commits (`CC-Labs-it/Conditioning-Control-Panel@de1e18fa0`):
  - `user.name = Mich`
  - `user.email = 39614847+ObviouslyNotMich@users.noreply.github.com`
- Verifiers check `git log -n 1 --format="%H | %an | %ae"` on every row before PASS.
