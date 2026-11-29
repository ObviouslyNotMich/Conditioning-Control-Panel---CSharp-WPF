# Row `add-5226` (PR #5226 — `bubble-avatar-egg`)

- Date: 2026-11-29
- Status: **blocked** (stopped per Rule 5: cannot fit under the ~600 changed lines cap against merge-base; not pushed)
- START ref: `origin/avalonia-port/cloud-r72-row8-feat-bubble-pop--bubble-avatar-egg` (`4e5b44147`)
- Merge-base (`origin/port/7.2`): `8e67dba1da0ccda94eab9aab9eaaca014b928a35`
- Baseline PR diff vs merge-base (before any edits): `25 files changed, 659 insertions(+), 25 deletions(-)` (**684 changed lines**)

## Why Stopped (2026-11-29)
- Per Rule 5 ("Keep the PR's total under about 600 changed lines against its merge-base; if a row cannot fit, stop it and say so in the report") and the fast-forward rule ("never rebase, never squash commits that are already on the PR"):
  - PR #5226 (`4e5b44147`) already starts at **684 changed lines** against `origin/port/7.2@8e67dba1da`: ~578 lines across its 4 Bubble Egg commits (`ff7c1de40`, `c4ea8ed48`, `41c643612`, `cde68c62e`) plus ~106 lines from two CI-stabilization commits (`8b989b9d6`, `b0cf71951`) on the PR branch.
  - Carrying over the remaining genuine extras from `769799a8d..fork/agy/avatar-tube-window` (`a8ceee729`) plus required headless tests would add ~85–110 lines, pushing PR #5226 to **~770–795 changed lines** against merge-base.
- Exact gaps identified on PR #5226 (for a small follow-up PR once #5226 merges):
  1. `CCP.Avalonia/Platform/GazeFocus.cs:413` — missing `!b.AvatarClaimed` guard so gaze ignores avatar-claimed bubbles.
  2. `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.PossessionGlide.cs:18-22` — missing `!_hiddenForChaos` gate and active-egg guard before `_eggHome` is assigned; `AvatarTubeWindow.Panic.cs:37` missing `StopPossessionMove()`.
  3. `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.PossessionGlide.cs:76,105,128` & `AvatarTubeWindow.SpeechWindow.cs:148` — lift `Topmost = true; ApplyBubbleStacking()` during possession glide and set `w.Topmost = Topmost` so the speech bubble stays lifted with the gliding avatar.
  4. Headless tests covering all three paths (reference: `769799a8d..fork/agy/avatar-tube-window:Tests/CCP.Avalonia.Tests/AvatarBubbleEggTests.cs`).
