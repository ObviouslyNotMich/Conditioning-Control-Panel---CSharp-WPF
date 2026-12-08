# Lane Setup (2026-12-08)

On 2026-12-08, lane `agy19-linux-platform` initialized on Ubuntu 24.04 (2 CPUs, 7.8 GiB RAM, .NET SDK `10.0.115`).

## Repository and Refs
- Main clone: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- `agy/base` checked out at `CC-Labs-it/Conditioning-Control-Panel@fc80458e67b2f28c710025826533ce9a6848c490` (`origin/lp/candidate-1207`).
- `origin/main` fetched for WPF `file:line` verification.
- `fork` remote added: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- On 2026-12-08, `git ls-remote fork` confirmed none of `agy/1208-room-warp-restore`, `agy/1208-x11-alttab`, or `agy/1208-awareness-portal-notice` existed on `fork`.

## Worktrees
Each row runs in its own git worktree branched from `origin/lp/candidate-1207` (`fc80458e67`):
- N14: `/home/antigravity/worktrees/n14-room-warp-restore` (`agy/1208-room-warp-restore`)
- N16: `/home/antigravity/worktrees/n16-x11-alttab` (`agy/1208-x11-alttab`)
- N40: `/home/antigravity/worktrees/n40-awareness-portal-notice` (`agy/1208-awareness-portal-notice`)

## Skills
- On 2026-12-08, `.agents/skills` was extracted from `CC-Labs-it/Conditioning-Control-Panel` branch `chore/agents-skills-port` into `/home/antigravity/.agents/skills/` and copied to `/home/antigravity/.gemini/skills/`.
- Skills stay outside all `agy/*` branches.
