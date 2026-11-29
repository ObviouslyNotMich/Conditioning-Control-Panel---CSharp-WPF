# Fork Branch Base (`769799a8d`)

Discovered on 2026-11-29 in `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` vs `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da` (`port/7.2`):

- All 6 fork source branches (`fork/agy/feat-companion-brain`, `fork/agy/feat-video-views`, `fork/agy/chaos-estim-overlay`, `fork/agy/chaos-hub-window`, `fork/agy/avatar-tube-window`, `fork/agy/host-wallpaper-service`) share parent commit `769799a8d` (`merge: avalonia-port/deep-main-20261128 into main-20261128-compat`).
- Diffing any fork branch against `origin/port/7.2` shows ~3,930 files of historical divergence; diffing `769799a8d..fork/agy/<branch>` isolates the exact 1–3 feature commits (5–25 files).
- Every worker should inspect `git log --oneline 769799a8d..fork/agy/<branch>` and `git diff 769799a8d..fork/agy/<branch>` instead of diffing against `origin/port/7.2`.

## Baseline PR Diff Sizes vs `origin/port/7.2` (`8e67dba1da`, measured 2026-11-29)
- `add-5942` (`origin/avalonia-port/cloud-r72-s12-feat-companion-brain-1` @ `2b38c4aaa`): +32 / -3 (35 changed lines)
- `add-5887` (`origin/avalonia-port/cloud-r72-s12-feat-video-1` @ `f6ab84ed3`): +444 / -12 (456 changed lines)
- `add-5449` (`origin/avalonia-port/cloud-r72-row8-chaos-estim-overlay--estim-electrified-rabbits-burst` @ `8703de882`): +145 / -6 (151 changed lines)
- `add-5950` (`origin/avalonia-port/cloud-r72-s12-chaos-hub-window-1` @ `5737c9b14`): +48 / -2 (50 changed lines)
- `add-5226` (`origin/avalonia-port/cloud-r72-row8-feat-bubble-pop--bubble-avatar-egg` @ `4e5b44147`): +659 / -25 (684 changed lines — already over 600 before additions)
- `add-5478` (`origin/avalonia-port/cloud-r72-s9-host-wallpaper-service-1` @ `436918410`): +458 / -14 (472 changed lines)
