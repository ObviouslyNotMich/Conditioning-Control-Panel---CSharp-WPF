# Setup and Rules (2026-12-05)

## Repo and Refs
- Main clone: `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`
- Base (`sync/73-linux`, local `agy/base`): `be9ccf902a08f0beaad164fef369ffb3eee2e085` (as of 2026-12-05)
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481` (as of 2026-12-05). Always check WPF `file:line` against `origin/main` (e.g. `git show origin/main:ConditioningControlPanel/... | nl -ba`), not from memory and not assuming `sync/73-linux` line numbers match `origin/main`.
- Fork remote: `fork` (`https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`).

## Task Contract
- Scope: `docs/avalonia-parity.html` rows with status `missing` or `stub` whose notes list gaps that `sync/73-linux` (`be9ccf902a`) already ports.
- Docs-only changes; under 300 changed lines per branch (stacked: `agy/s21-ledger-stale-a`, then `-b`, `-c`, etc.).
- For every stale gap confirmed on `sync/73-linux`:
  1. Confirm the Avalonia/Core port code at exact `file:line` on `sync/73-linux` (`be9ccf902a`).
  2. Confirm the WPF reference at exact `file:line` on `origin/main` (`19cf63a29d`).
  3. Update that row's note with a dated sentence (`2026-12-05` or `Rescouted 2026-12-05 on sync/73-linux (be9ccf902a): ...`) naming both `file:line` citations, while retaining historical evidence (append or prepend clearly, do not erase historical evidence unless clearly marked superseded).
  4. Raise status ONLY from `missing` to `stub`, or from `stub` to `wired` when the surface really opens/hosts AND no genuine unported WPF gap or missing animation/motion effect remains (per `docs/avalonia-parity.html:28-32`). Never write `verified`.
  5. If a row ID has duplicate `<tr>` entries in `docs/avalonia-parity.html`: do NOT delete rows (deduping is separate); only update the primary or stale `stub` row consistently, or keep edits minimal and clear (note: if an ID has both a `stub` row and a `wired` row, such as `shell-patreon` or `shell-windows-win32-gaps`, check whether the `stub` row itself is stale and update it cleanly without deleting lines).
- Plain punctuation in all text you write (docs, comments, commit messages): no em or en dashes (U+2014, U+2013), no exclamation marks. Use ASCII hyphens or commas/semicolons/colons.
- Every `<tr>...</tr>` row in `docs/avalonia-parity.html` MUST stay on a single line (no embedded newlines inside a row). Escape HTML entities (`&amp;`, `&lt;`, `&gt;`, `&quot;`) inside cell text where appropriate.

## Exclusions (Do NOT Touch)
1. **CB areas** (confirmed in `docs/avalonia-parity.html:447,821,858` and `docs/avalonia-main-sync-20261124.html:62` as of `be9ccf902a`):
   - Brain Drain: `views-studio-brain-drain-feature`, `feat-brain-drain-keep-clear`
   - Super / V2: `super-preview-seed`, `super-corner`, `super-box`, `super-rows-b`, `super-stage`, `scrawl-a`, `froth-a`, `lights-down-a`
   - Any CB-owned 7.4 main-sync row (`s20-webcam-close`, `s20-import-progress`, `s20-quest-video-copy`, `s20-notification-history`, `s20-friends-fold`, `s20-invite-dates` if CB-owned, and any Super/Brain Drain row).
2. **Already rescouted on `sync/73-linux` (`ab1886865d` / PR #5995)**:
   - `shell-lab-tab`, `shell-audio-playback-devices`, `shell-webcam`, `views-tab-discord`, `views-tab-settings`, `chaos-effect-banner`
3. **Open rescout / docs PRs on GitHub** (checked 2026-12-05):
   - PR #5991 (`avalonia-port/agy-rescout-1129`, base `sync/73-linux`): `shell-awareness`, `shell-exclusives`, `shell-keyword-triggers`, `shell-lab`, `shell-app-startup`, `barks-wpf-b`
   - PR #5982 (`avalonia-port/agy-r3-5668-autonomy-docs`, base `port/7.2`): `shell-autonomy`
   - PR #5781 (`avalonia-port/s10-play-student-id`): `shell-play-tab`
   - Also check `/tmp/open_prs.json` before editing any row so we do not duplicate a rescout or claim an unmerged open PR's feature as already on `sync/73-linux`.

## Required Verification Checks (Docs-Only)
Run all repo python3 ledger checks from the worktree root:
```bash
python3 .github/scripts/test_avalonia_coverage.py
bash .github/scripts/test-plan-coverage.sh
python3 .github/scripts/avalonia_docs.py
python3 - <<'PY'
import glob, sys
sys.path.insert(0, ".github/scripts"); import avalonia_docs as A
bad = []
for p in glob.glob("docs/avalonia-*.html"):
    t = open(p, encoding="utf-8").read()
    bad += [f"{p}:{n}: table row spans lines" for n in A.bad_lines(t)]
print("\n".join(bad) or "port docs OK")
sys.exit(1 if bad else 0)
PY
python3 .github/scripts/port-dashboard.py . --out /tmp/dashboard-check.html
```
Also verify on the diff:
- Only `docs/avalonia-parity.html` changed.
- Under 300 changed lines against START.
- Zero em dashes (U+2014), en dashes (U+2013), or exclamation marks in added text.
- No status set to `verified`.
- No `.agents/` files committed.
