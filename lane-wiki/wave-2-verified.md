# Wave 2 Verified Summary (Rows 5–8)

- **Date:** 2026-11-29
- **Refs:** `agy/base` (`CC-Labs-it/Conditioning-Control-Panel@ab1886865d`) vs `origin/main` (`3e548931e`)
- **Verification log:** `/home/antigravity/scout-results/verify-wave-2.md` (status: **PASS with minor corrections**, 0 false positives, 0 missed open PRs, 0 owner skip-area violations).

| Row | FREE | TAKEN | SKIPPED | Notes |
|---|---:|---:|---:|---|
| `feat-fyp-host` | 7 | 5 | 0 | Gaze calibration exit-ghost, duration provider, main-window ownership (overlaps `chaos-webview-host` FREE #3), Windows ghost exit/heal & off-screen park, `--fyp` CLI, `CounterClosesBeforeHandOff` (overlaps `shell-main-window` FREE #2). |
| `game-prize-counter` | 17 (after 2 splits) | 6 | 1 | Retired 3D `index.html` vs 2D `sheet.html` (`host.carrier` fix), fitting-room, `AccountLookStore`/`LookWardrobe` (overlaps `feat-bubble-pop` #5/#6), `SparklesLedger.Write`, 2D Counter Sheet split into 4 parts (1a/1b/2/3), `ShopTag`, Sparkle star flights split into 3 parts (1a/1b/2), chess2 wear slots, Rain price/wear seam, `LookRow` (overlaps `feat-bubble-pop` #5), `GameDoors`/Back Room door, Launcher DEBUG preview wallet. Fixed `FogTwoToneBlock`, `LookRow.cs:23-114`, `SparkleFlightDirector.cs:15-480`. |
| `rt-linux-packaging` | 1 | 1 | 3 | Wire `rt-engine-check.sh` licence gate + sandbox probe (`--no-sandbox`) + panic/exit cancellation (stacks on `#5128`). 3 installer/signing/release-path items properly SKIPPED. |
| `shell-dashboard-billboard` | 5 | 2 | 0 | `BillboardActionKind.Launch`, clipboard fallback, Featured Chess Match (2 parts), `LiveProvider`. `#5268` (pixel board) & `#3553` (Back Room) TAKEN. |
