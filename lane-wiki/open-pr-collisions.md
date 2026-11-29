# Open PR Collisions (`agy3-scout1`)

Dated log of open PRs on `CC-Labs-it/Conditioning-Control-Panel` (snapshot taken 2026-11-29, 558 open PRs) that already implement gaps found during scouting, verified by diff inspection against `agy/base` (`ab1886865d`).

## Recurring Lesson: Run `check_prs.py by-file` on Every Target File
- **2026-11-29**: Batch 1 verifier (`ea5ec3be`) caught that 2 of 3 `chaos-skia-fx` FREE candidates (`The Spanker` click smack / Player Ripple `FlingFrom` and `StepRabbitTrails` 32 ms telegraph sync + ring/glow) were already TAKEN by open PR `#5296` (`port(chaos): feed rabbit trails`, `avalonia-port/cloud-r72-row8-chaos-field-fx--rabbit-trail-feed -> port/7.2`). The worker searched by row id/symbol (`chaos-skia-fx`, `Spanker`), missing `#5296` because its branch belonged to sibling row `chaos-field-fx` while editing `BubbleOverlay.cs` and `AmbientBubbles.cs`.
- **Result after brief update (2026-11-29)**: Requiring every scout worker to run `check_prs.py by-file` on every target Avalonia/Core file listed in its FREE candidates dropped open-PR collisions to **0 across all 75 FREE candidates** verified in Batches 2, 3, and 4 (`2f3fe25e`, `70618bd2`, `1fdb9aad`).

## Verified TAKEN PR Clusters by Row (2026-11-29)
- **`avatar-tube-window`** (14 PRs): `#3529`, `#3832`, `#3901`, `#5136`, `#5226`, `#5382`, `#5483` (`GiggleFromCategory` — reuse in C3/C4), `#5686`, `#5855`, `#5886`, `#5890`, `#5910`, `#5974`, `#5997`/`#5724`.
- **`chaos-flash-overlay`** (3 PRs): `#5857` (Breakout loopback URL in `BackRoomFlashBridge`), `#3553` (Back Room host), `#5964` (`BubblePayloadHost` wash regression).
- **`chaos-skia-fx`** (5 PRs / 9 items): `#5976`, `#3983`, `#5449`, `#5989`, `#5296`.
- **`ctrl-section-tab-strip`** (3 PRs / 4 items): `#5674`, `#5367`, `#5870`.
- **`feat-flash`** (4 PRs): `#5997`/`#5724`, `#5977`, `#5276`, `#5794`.
- **`feat-video`** (5 PRs): `#5336`, `#5342`, `#5887`, `#5794`, `#5801` (note merge coordination with `#5971` on `MandatoryVideoOverlay.Browser.cs` `case "meta":`).
- **`rt-engine-fetch`** (1 PR): `#5128` (`ProbeEngineAsync` primitive only; `TryLaunch` wiring remains FREE); `#4578` & `#3886` already superseded on `agy/base`.
- **`shell-clickthrough-overlays`** (8 groups): `#5285` (`OverlayZOrder` below-video reconciler — coordinate with C5 `DeeperOverlayBandActive`), `#4000`/`#5327`/`#5856`, `#4423`, `#3983`, `#5749`, `#5887`/`#4245`/`#4568`/`#5144`.
- **`shell-just-drop`** (5 PRs + `#5868` docs): `#5676` (haptic bridge), `#5736` (`ccp-justdrop://` — predates `#5676` Nov 29 update), `#4048` (WebKitGTK carrier extension), `#5749`, `#5960` (`ResyncWebRender` rename — coordinate with C3).
- **`shell-play-tab`** (8 groups): `#5646` (`HoldCameraOff`), Arcademy stack (`#5770..#5782`, `#5914`, `#5156`), Goon core/media (`#5489`, `#5743`, `#5947`, `#5316`), `#3553`, `#5857`, `#4066`, `#5749`, `#5993` (FYP open).
- **`shell-she-listening`** (3 active PRs): `#5181` (Sherpa KWS wake spotter), `#5221` (calibration), `#5992` (idle warm-up, `keyword_on` OCR resume, `_windowClosed` PTT guard); `#5704` wake model status.
- **`shell-video-playback`** (15 primary PRs): `#5903`, `#5257`, `#5652`, `#5877`, `#5658`, `#5166`, `#5790`, `#5336`, `#5342`, `#5887`, `#4769`, `#4280`/`#4028`, `#5382`/`#5978` (coordinate `#5994` on `BarkHead.WireSources`, `#5971` on `Browser.cs:107`).
- **`theme-inputs`** (2 PRs): `#5891` (Deeper hero effect menu), `#5698` (awareness action notes alignment).
- **`views-settings-emidesk`** (12 PRs): `#5978`, `#5979`, `#5895`, `#5880`, `#5727`, `#5276`, `#5241`, `#5889`, `#5168`, `#4645` (corrected stale ledger attribution: does NOT touch `EmiDeskWindow.Bubble.cs`), `#5432`, `#5993`.
- **`views-tab-friends`** (6 groups / 11 PRs): `#5122`/`#5395`/`#4046`/`#3514`, `#5324`, `#5988`, `#5967`, `#5935`/`#5858`/`#5739`, `#5945`.
- **`views-tab-studio`** (2 PRs): `#5980` (`LanguageChanged`/`ModChanged` repaint), `#5961` (tests/docs only).
- **`win-tutorial-overlay`** (3 PRs): `#4797`, `#5727`, `#4373`.

Related: [index.md](index.md), [lane-setup.md](lane-setup.md), [row-findings.md](row-findings.md), [retro.md](retro.md).
