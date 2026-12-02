# Part 1: Core SnowLedge (`agy/s22-winter-snow-ledges-a`)

- Date: 2026-12-02
- Base: `4886f5ae20b0168d75e9cb11b4461ac152809873` (`avalonia-port/agy-s22-winter-snowfall`)
- Pushed commit: `2f3ab430e70ac26cfd9ff610f6f2c41da1b0deb7` on `fork/agy/s22-winter-snow-ledges-a`
- Diff vs base: 6 files changed, 275 insertions(+), 15 deletions(-) (290 changed lines, `SnowLedge.cs` R095 rename).

## Decisions
- Moved `ConditioningControlPanel/Services/Season/SnowLedge.cs` to `CCP.Core/Services/Season/SnowLedge.cs` via `git mv`.
- Changed `SnowLedge.Clip` from `System.Windows.Rect` to `SkiaSharp.SKRect` (`SKRect.Empty`), updating WPF `SnowScene.cs:88` (convert `Rect` to `SKRect`) and `SnowScene.cs:113` (`!l.Clip.IsEmpty &&` guard so empty clip stays unshown).
- Hosted `OnWords = 0.18f`, `WordScale` (`ConditionalWeakTable<float[], float[]>`), `HoldScale`, and `SetHoldScale` on `SnowLedge`; WPF `SnowSilhouette.cs` delegates to `SnowLedge`.
- Part 2 (`SnowEdges`, `SnowSilhouette`, `WinterLayer` hook + cap rendering + panic clear + Avalonia tests) proceeds on stacked branch `agy/s22-winter-snow-ledges-a-part2`.

## Verification
- Worker 1 (`bf2d59e2a34302f7b879e19216bc24fc`) TDD red/green: failed with `CS0103` before `git mv`, then passed 9/9 (`SnowLedgeTests` 7/7 + `SnowFallTests` 2/2).
- Verifier 1 (`9c320038adea2faac09271bbd88f75fc`) caught corrupted `~/.gitconfig` author header (fixed and amended to `2f3ab430e7`), verified WPF cross-target build (0 errors), `core-guards.sh` PASS, `avalonia_docs.py --check` PASS, SkiaSharp 2.88.8/3.119.4 ABI PASS.
