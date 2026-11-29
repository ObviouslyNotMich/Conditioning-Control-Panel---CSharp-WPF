# Parity Scout Swarm Report — Lane `agy3-scout1`

- **Lane**: `agy3-scout1` (read-only parity scout; zero product code edits, zero tests run, zero ledger edits, zero row branches pushed)
- **Date**: 2026-11-29
- **`agy/base` HEAD**: `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux` — `Merge pull request #5926 from CC-Labs-it/feat/linux-presets-door`)
- **WPF Reference (`origin/main`)**: `3e548931e9b4a8315efaa509e1ff16026adb3c36` (`release/7.4.2`)
- **Open PR Snapshot Audited**: 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel` (metadata + GraphQL changed-file lists + cached `gh pr diff` inspection)
- **Swarm Summary**: **17 / 17 rows scouted and citation-verified** (4 verification batches) | **88 unique FREE candidates** (after 3 cross-row prerequisite/overlap consolidations; all `<= 280` est. lines incl. TDD tests; 0 open-PR collisions; 0 owner-area leaks)
- **Lane Wiki**: Included alongside this report in `lane-wiki/` (`index.md`, `lane-setup.md`, `open-pr-collisions.md`, `row-findings.md`, `retro.md`).

## Row Status Summary

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| `avatar-tube-window` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 8 FREE, 14 TAKEN, 1 owner-skip — B1 verified (NEEDS_FIXES -> fixed: C2 safety=Yes, #5483 reuse note) |
| `chaos-flash-overlay` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 4 FREE, 3 TAKEN, 0 owner-skip — B1 PASS; C4 Win32 mixed-DPI bounds consolidated into shell-clickthrough-overlays C3 |
| `chaos-skia-fx` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 1 FREE, 9 TAKEN, 0 owner-skip — B1 verified (NEEDS_FIXES -> fixed: #5296 caught taking C2 & C3; retro target) |
| `ctrl-section-tab-strip` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 2 FREE, 4 TAKEN, 0 owner-skip — B1 PASS (CanOpenNavTab Games door pill, NavStripTable.PageLabelKey lab->playeyes) |
| `feat-flash` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 13 FREE, 4 TAKEN, 1 owner-skip — B2 verified (NEEDS_FIXES -> fixed: StudioSectionsOpen; holds shared OptionSection/EffectPreview prereqs) |
| `feat-video` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 8 FREE, 5 TAKEN, 1 owner-skip — B2 verified (NEEDS_FIXES -> fixed: C5 safety=Yes, StudioSectionsOpen; C7/C9 deduped into feat-flash) |
| `rt-engine-fetch` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 1 TAKEN, 1 owner-skip — B2 PASS (installer/signing/release skipped; #5128 takes probe primitive only) |
| `shell-clickthrough-overlays` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 7 FREE, 8 TAKEN, 3 owner-skip — B2 verified (NEEDS_FIXES -> fixed: C3 consolidates chaos-flash-overlay C4; X11 RestackXid Above bug) |
| `shell-just-drop` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 5 TAKEN, 1 owner-skip — B3 PASS (HostOwnedFullscreen, Linux PersistentUserDataFolder, JustDropOwner repair) |
| `shell-play-tab` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 4 FREE, 8 TAKEN, 1 owner-skip — B3 PASS (4 Breakout host gaps; Arcademy/Goon/Back Room TAKEN) |
| `shell-she-listening` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 3 TAKEN, 2 owner-skip — B3 PASS (3 focused fixes <= 45 lines; Sherpa KWS/cal/warmup TAKEN) |
| `shell-video-playback` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 12 FREE, 15 TAKEN, 3 owner-skip — B3 verified (NEEDS_FIXES -> fixed: player.js/AttentionTargets lines & attentionMove; Lockdown Esc bypass) |
| `theme-inputs` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 7 FREE, 2 TAKEN, 0 owner-skip — B4 PASS (7 theme/menu/flyout/combo/programs gaps; App.xaml.cs:1518-1532 Win32 Slide caveat) |
| `views-settings-emidesk` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 4 FREE, 12 TAKEN, 0 owner-skip — B4 PASS (EmiOffers, Ask lifecycle, RainOffer _bubbleCanvas wipe bug, settings/exit wiring) |
| `views-tab-friends` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 6 TAKEN, 0 owner-skip — B4 PASS (7.4 feed & leash folds, drawer input/confirm contrast) |
| `views-tab-studio` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 2 TAKEN, 4 owner-skip — B4 PASS (DoorLabel, FxGlowColor chrome accent, Haptics 1 Hz timer stop on leaving Studio) |
| `win-tutorial-overlay` | none (read-only scout) | `-` | done | 0 (read-only scout) | N/A (read-only scout) | 3 FREE, 3 TAKEN, 1 owner-skip — B4 PASS (waiting-for-window card + OnWindowLoadedEvent guard, TutorialCompleted bark, Deeper save achievements) |

### Skipped Rows, Owner-Area Exclusions & Pre-Existing Test Failures

- **Skipped rows**: None — all 17 assigned rows were scouted and citation-verified.
- **Tests that already failed on `agy/base`**: N/A — read-only scout lane (zero `dotnet build`/`dotnet test` executions per brief).
- **Owner-area exclusions honored across all 17 rows**: Super (`Lights Down`, `Flicker Deck`, `Whirlpool`, `SuperBox`, V2 pill rows), Brain Drain / Undertow (`OnBrainDrainTriggered`, `RainSink.BrainDrain`, `BrainDrain` compositor slots), installer / signing / release path (Electron version bumps, FFmpeg codec legal sign-off `#4657`, Flatpak/AUR/tarball packaging, signing), presets door (`MainWindow.Takeaway.cs` `#5645`, `RefreshPresetsList`), pink comfort, plus explicit Linux off-list items (Wallpaper, `fluent-icons`).
- **Cross-row consolidations (3 duplicates merged so no candidate is double-dispatched)**:
  1. `OptionSection` foldable Studio section control: kept once under `feat-flash` (Part 1/2); `feat-video` Part 2/2 stacks on it.
  2. `EffectPreview` live side-card preview host control: kept once under `feat-flash` (Part 1/2, atop `#5794`); `feat-video` Part 2/2 stacks on it + `#5801`.
  3. Win32 mixed-DPI physical bounds + 4-try capped `ScalingChanged`: consolidated into `shell-clickthrough-overlays` C3 (`Win32Overlay.SetBounds`, combining `DisplayChangeCoordinator.SpawnsSuppressed` deferral and `GetWindowRect` convergence / 4-try cap); `chaos-flash-overlay` C4 marked consolidated.

---

## Per-Row Scout Sections (17 Rows, Assigned Order)

### 1. `avatar-tube-window`


- **Row ID**: `avatar-tube-window`
- **Ledger Status**: `stub`
- **Avalonia Head Audited**: `agy/base` @ `ab1886865d` (`CCP.Avalonia/Views/AvatarTube/*`, 28 files, 6,614 LOC)
- **WPF Reference Audited**: `origin/main` @ `3e548931e9` (`ConditioningControlPanel/AvatarTube/*`, 17 files, 14,650 LOC)
- **WPF 7.3 (`agy/base`) vs 7.4.2 (`origin/main`) Drift**: Only two WPF `AvatarTube/` files differ:
  - `AvatarTubeWindow.Speech.cs`: 7.4.2 adds Batch 2 / Sissy / BambiCloud playlist entries to `KnownVideoLinks` (already present in Core `HypnotubeDefaultLinks.cs:94-157`), adds `UserEmptiedVideoLinks` guard (`Speech.cs:1338`; Avalonia `SpeechLinks.cs:30-40` already folds built-in links for linking), inlines `GetPhraseForCategory` (Avalonia uses Core `AwarenessReactionPhrases`), and strips trailing dots inside wrapper chars in `StripTrailingDots` (already present in Core `ThinkingPhrases.cs:42-54`).
  - `TubePlacement.cs`: moved to `CCP.Core` on `agy/base`.
- **Open PR Cache Checked**: 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel` (22 touching `AvatarTube`/`Tube*` files; all relevant diffs inspected).
- **Gap Counts**: **8 FREE** | **14 TAKEN** | **1 Owner-Skipped**

---

#### Already Ported on `agy/base` (Verified)

Briefly confirmed present and wired on `ab1886865d` (not listed as gaps):
- **Windowing & Docking**: `AvatarTubeWindow.Windowing.cs`, `FollowDrag.cs`, `InputShape.cs`, `TubeInputShape.cs`, `MakeRoom.cs`, `Floating.cs`, `PossessionGlide.cs` (attached dock via Core `TubeDockPlacement`, make-room + restore, XFixes input shape, detached drag/clamp/persist, Ctrl+scroll & Up/Down 50–150% scale, Chaos handoff, floating bob + GPU/CPU motion gate, Possession glide & return).
- **Speech Core & Window**: `AvatarTubeWindow.SpeechWindow.cs`, `SpeechQueue.cs`, `SpeechLinks.cs`, `Triggers.cs`, `Chat.cs`, `Panic.cs` (detached speech window + `ClearOfInput`, FIFO preset queue + earned post-line delay, hover hold cap via `SpeechLatchRule`, markdown + exact/fuzzy title + bare URL linking, trigger mode timer + 0.6s lead-in + slow typewriter, listening dots, idle timer + own voice lines, thinking animation, double bounce, ask cards, panic silence `tube-speech`).
- **Quick Menu & Content Gates**: `AvatarTubeWindow.QuickMenu.cs`, `ContentGates.cs`, `EmoteFeedback.cs` (all menu actions incl. Pause browser, remote emote presets swap, personality submenu + `ExplicitContentAcknowledgementDialog`, `ContentPolicyWarningDialog`, moderation cooldown & `POLICY` badge).
- **Avatar Chrome & Modes**: `AvatarTubeWindow.AvatarSets.cs`, `Portrait.cs`, `RainPlayback.cs`, `RainClipPlayer.cs`, `DescentFuse.cs`, `TakeoverBar.cs`, `CompanionLevels.cs` (set picker + arrows + 200ms fade + per-mod look memory, emotive portrait skins + crossfade + mist + breathing/wobble, Rain/V1 idle & click emotes, midnight glass + `TubeMotes`, Descent Fuse candle flicker, Takeover countdown bar, Possession glitch/note, 10th-level & MAX companion milestones, achievement unlock & video-about-to-start reactions, awareness v1/v2 reactions, flash click reaction, lock-card AI reaction, click glow pulse & double-click chat/MUTED indicator).

---

#### Skipped (Owner Areas)

| WPF Reference (`origin/main`) | Behaviour | Owner Area |
|---|---|---|
| `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:616-626` (`OnBrainDrainTriggered`), wired at `AvatarTubeWindow.xaml.cs:332-335` | 1-in-6 companion phrase reaction (`"BrainDrain"`) when Brain Drain audio triggers | Brain Drain / Undertow |

---

#### TAKEN Gaps (Implemented by Open PRs)

Every gap below was verified directly against cached open PR diffs in `/home/antigravity/scout-cache/pr-diffs/`:

| # | Gap | WPF (`origin/main`) | Open PR | Diff Evidence |
|---|---|---|---|---|
| 1 | Measured mod-art insets & mirrored right-dock tube art | `AvatarTubeWindow.Windowing.cs:1044-1160` (`ApplyTubeArtFlip`, `TubeFlipAxis`, `TryMeasureArtInsetsPx`) | **#3529** | Adds `AvatarTubeWindow.ArtBounds.cs` (`ApplyTubeArtFlip`, `TubeFlipAxis`, `TryMeasureArtInsetsPx`), `TubeArtBoundsTests.cs` |
| 2 | Rain's wardrobe quick-menu entry (`MenuItemRainWardrobe`) | `AvatarTubeWindow.xaml:481`, `ChatInput.cs:1433-1434`, `CirceEmotes.cs:315-349` | **#3832** | Adds `MenuItemRainWardrobe` in `AvatarTubeWindow.axaml`, wires `RainWardrobeHost.Open` & `RegisteredRainMod()` in `AvatarTubeWindow.QuickMenu.cs` |
| 3 | Rain/V1 emote talk & reaction clips following spoken lines | `AvatarTubeWindow.CirceEmotes.cs:627-946` (`CircePlayEmote`, `StartTalkSequence`, `PlanTalk`, `ResolveReaction`) | **#3901** | Adds `AvatarTubeWindow.RainSpeech.cs` (`StartRainSpeech`, `RainReaction`, `LoadRainTiming`, `CancelRainSpeech`), `RainSpeechTests.cs` |
| 4 | Static pose swap 150ms fade-out before swapping | `AvatarTubeWindow.Avatar.cs:1472-1491` (`PoseTimer_Tick`) | **#5136** | Adds `CancelPoseFade`, `FadeToCurrentPose` in `AvatarTubeWindow.axaml.cs`, `AvatarPoseFadeTests.cs` |
| 5 | Bubble avatar egg glide & return | `AvatarTubeWindow.Windowing.cs:1712-1761` (`GlideToBubbleAsync`, `ReturnFromBubbleAsync`) | **#5226** | Adds `AvatarTubeWindow.BubbleEgg.cs` (`GlideToBubbleAsync`, `ReturnFromBubbleAsync`), `BubbleAvatarEggTests.cs` |
| 6 | Video-ended AI reaction | `AvatarTubeWindow.Reactions.cs:362-383` (`OnVideoEnded`) | **#5382** | Adds `AttachVideoReaction`, `OnVideoFinished`, `ReactToVideoAsync` in `AvatarTubeWindow.Reactions.cs`, `VideoReactionTests.cs` |
| 7 | Startup greeting (absence, lapse, streak milestone), `GiggleFromCategory`, & floating `AvatarRandomBubble` | `AvatarTubeWindow.Speech.cs:1779-1902, 2346-2395, 2688-2928`, `AvatarRandomBubble.cs` | **#5483** | Adds `AvatarTubeWindow.Greeting.cs` (`ShowGreeting`, `TakeLapseGreeting`, `GiggleFromCategory`, `CategoryAudio`, streak milestone), `AvatarTubeWindow.RandomBubble.cs`, `Core/AbsenceGreeting.cs`, `TubeGreetingBubbleTests.cs` |
| 8 | Priority/AI speech fast typewriter + reading floor | `AvatarTubeWindow.Speech.cs:515, 558-599, 3088-3166` (`StartTypewriter(slow: false)`) | **#5686** | Updates `TypeBubble` / adds `PriorityDisplaySeconds` in `AvatarTubeWindow.Triggers.cs` & `axaml.cs`, `TubePriorityTypewriterTests.cs` |
| 9 | Avatar click elastic squash/bounce | `AvatarTubeWindow.ChatInput.cs:145, 154-178` (`PlayClickBounce`) | **#5855** | Adds `ClickBounceHost` in `AvatarTubeWindow.axaml`, `PlayClickBounce` / `StepClickBounce` / `StopClickBounce` in `AvatarTubeWindow.AvatarClick.cs`, `TubeAvatarClickTests.cs` |
| 10 | Bubble-count game completed & failed reactions | `AvatarTubeWindow.Reactions.cs:385-389, 499-503` (`OnGameCompleted`, `OnGameFailed`) | **#5886** | Adds `OnTubeGameCompleted`, `OnTubeGameFailed`, `CancelQueuedGameReaction` in `AvatarTubeWindow.ServiceReactions.cs` & `SpeechQueue.cs`, `TubeServiceReactionTests.cs` |
| 11 | `UpdateAvatarForLevel` & `GetAvatarSetForLevel` | `AvatarTubeWindow.Avatar.cs:197-200, 243-268` | **#5890** | Adds `GetAvatarSetForLevel`, `UpdateAvatarForLevel`, `SwitchToAvatarSet` in `AvatarTubeWindow.AvatarSets.cs` |
| 12 | Exclusive fullscreen detection (hide attached / keep detached topmost) | `AvatarTubeWindow.Windowing.cs:211-489` (`StartFullscreenDetection`, `FullscreenCheckTimer_Tick`, `IsOtherAppFullscreen`) | **#5910** | Adds `StartFullscreenDetection`, `StopFullscreenDetection`, `FullscreenCheckTick` in `AvatarTubeWindow.Windowing.cs` + `Win32AwarenessForegroundProbe.ReadTubeFullscreen` & `X11ActiveWindow.ReadOtherAppFullscreen` |
| 13 | Queued Awareness v2 speech invalidated on panic/stop | `AvatarTubeWindow.Reactions.cs:287-311` | **#5974** | Adds `InvalidateQueuedAwarenessSpeech` in `AvatarTubeWindow.Reactions.cs` & `Panic.cs`, `AwarenessQueuedSpeechTests.cs` |
| 14 | Flash pre-display burst announcement (1-in-4 when flash audio off) | `AvatarTubeWindow.Reactions.cs:422-435` (`OnFlashAboutToDisplay`) | **#5997** (re-cut of **#5724**) | Adds `OnFlashAboutToDisplay`, `StopFlashPre`, `CancelSpeech` in `AvatarTubeWindow.Reactions.cs`, `ServiceReactions.cs`, `SpeechQueue.cs` |

---

#### FREE Candidates

##### 1. Avatar click rapid-click collapse trigger (50-in-60s) & 1-in-25 pop sound
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:59-69, 81-85` and `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:2611-2665`. Every left click records a timestamp in a rolling 60s window; at 50 clicks within 60s it clears the window and calls `TriggerBambiCumAndCollapse()`, playing a random `come and coll*.mp3` from `CompanionPhraseService.VoiceLineFolder` at `CompanionVoiceGain.Current(FullTrim)` and speaking `GigglePriority("BAMBI CUM AND COLLAPSE", aiGenerated: false)`. Independently, each click has a 1-in-25 chance to call `PlayAvatarPopSound()` (`bubbles/Pop.mp3`, `Pop2.mp3`, `Pop3.mp3` at `master^1.5`).
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:16-27` (`HandleAvatarClick`) only pulses the shadow glow, tracks the achievement click count, and checks double-click for chat/MUTED. No rolling 60s rapid-click counter, no 50-click collapse audio/speech, and no 1-in-25 pop sound.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs` (rolling 60s click timestamps on `SpeechNow`, collapse trigger + stoppable audio + `PanicAftermath.TriggersSilenced()` gate, 1-in-25 pop cue via `CoreModArt.AudioOverridePath` + `CoreAudio.PlayOneShot` with injected test roll/audio seam)
  - `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` (focused TDD tests: 50 clicks inside 60s fires collapse once and resets; clicks older than 60s expire; panic/post-panic quiet suppresses collapse; 1-in-25 pop roll triggers pop audio)
- **Estimate (incl. test)**: ~110 lines
- **Safety-adjacent**: **Yes** (panic — collapse audio must route through `_stopSpoken` / `CoreAudio.PlayStoppable` so `PanicSilence()` cuts it, and collapse must not fire while `PanicAftermath.TriggersSilenced()` is active).

##### 2. Avatar double-click activity comment & random thought fallback
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:91-114, 189-357` (`TriggerActivityCommentAsync`, `TrySpeakAwarenessV2CommentAsync`). When the user double-clicks the avatar while unmuted and AI chat is disabled or unavailable (not already giggling/waiting, throttled to 1.5s via `_lastInteractionTime`), WPF speaks a random custom trigger if Trigger Mode is on; otherwise 3 out of 4 times speaks `GetRandomBambiPhrase()` and every 4th time speaks an awareness/AI comment — routing recognized activities through `AwarenessV2Routing.Arbiter.SubmitAsync(lastFrame)` when v2 is active (falling back to `GetPhraseForCategory`), else legacy `GetAwarenessReactionAsync` / `GetPhraseForCategory`, or an idle random thought via `GetBambiReplyExAsync` (silently dropping refusals) with `PlayDoubleBounce()` on AI responses.
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:20-26` only opens chat when `AiChatEnabled && CoreAi.IsAvailable` or shows MUTED when muted; double-clicking when AI chat is off or signed out does nothing at all.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs` (1.5s throttle, `TriggerActivityCommentAsync` reusing Core `AwarenessReactionPhrases`, `AwarenessV2Routing`, `CoreSettings.Current.CustomTriggers`, and `LockReactionGeneration`-style cancellation on panic/close)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs` (increment click-comment generation so in-flight async comment is dropped on panic)
  - `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` (TDD tests: Trigger Mode speaks custom trigger; 3:1 preset vs awareness comment; 1.5s throttle; v2 active uses arbiter without sending raw page title; panic cancels in-flight comment)
- **Estimate (incl. test)**: ~160 lines
- **Safety-adjacent**: **Yes** (panic — cancels in-flight async comment in `AvatarTubeWindow.Panic.cs`; also enforces Awareness v2 privacy routing so raw page titles never leave when `UseAwarenessV2` is on and drops moderation refusals silently).

##### 3. Companion switch debounced greeting & regular player/companion level-up reactions
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:531-596` and `AvatarTubeWindow.xaml.cs:304-314`.
  - `OnLevelUp` (`App.Progression.LevelUp`) speaks `GiggleFromCategory("LevelUp")` (queued, non-interrupting).
  - `OnCompanionLevelUp` (`App.Companion.CompanionLevelUp`) refreshes display, speaks priority lines at MAX and every 10th level, and speaks `GiggleFromCategory("LevelUp")` for all other levels.
  - `OnCompanionSwitched` (`App.Companion.CompanionSwitched`) refreshes display, clears queued speech + stops speech/delay timers, debounces 600ms so rapid cycling doesn't stack greetings, then calls `Giggle($"Hi! {companionName} is here now~")` (mod-aware).
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs:14-51` only subscribes to `CompanionCore.LevelUp` and returns early at `:35` (`if (level != CompanionProgress.MaxLevel && level % 10 != 0) return;`), dropping regular companion level-ups; never subscribes to `ProgressionBank.LevelUp` or `CompanionCore.Switched` at all. *(Note: open PR `#5483` already implements `GiggleFromCategory`; rebase onto `#5483` or use a minimal local helper so `GiggleFromCategory` is not duplicated.)*
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs` (wire `ProgressionBank.LevelUp` and `CompanionCore.Switched`, handle non-10th companion level-ups via `"LevelUp"` phrase + audio reusing `#5483`'s `GiggleFromCategory` when present, add 600ms debounced switch greeting using `SpeechDelayScheduler` seam, detach all hooks on close)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs` (cancel pending switch-greeting debounce on `PanicSilence()`)
  - `Tests/CCP.Avalonia.Tests/TubeCompanionLevelTests.cs` (TDD tests: player level-up & non-10th companion level-up speak `"LevelUp"`; rapid companion switches debounce to only the final greeting; panic cancels pending greeting and suppresses post-panic quiet)
- **Estimate (incl. test)**: ~135 lines
- **Safety-adjacent**: **Yes** (panic — pending 600ms switch-greeting timer must be cancelled by `PanicSilence()` and gated by `PanicAftermath.TriggersSilenced()`).

##### 4. Ambient service reactions (`SubliminalDisplayed`, `BubblePopped`, `BubbleMissed`, `MindWipeTriggered`, `EngineStopped`)
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:472-497, 505-513, 601-611, 631-635` and `AvatarTubeWindow.xaml.cs:284-295, 326-341` (calling `GiggleFromCategory`, which is already implemented in open PR `#5483` — rebase onto `#5483` or call a minimal helper without duplicating `PhraseAudioOverrides` resolution).
  - Every 10th `SubliminalDisplayed` -> `GiggleFromCategory("SubliminalAck")`
  - Every 5th `OnBubblePopped` -> `GiggleFromCategory("BubblePop")`
  - 1-in-3 `OnBubbleMissed` -> `GiggleFromCategory("BubbleMissed")`
  - 1-in-6 `MindWipeTriggered` -> `GiggleFromCategory("MindWipe")`
  - `MainWindow.EngineStopped` -> `GiggleFromCategory("EngineStop")`
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs:19-35` only wires `AchievementEngine.Unlocked` and `MandatoryVideoScheduler` (`VideoAboutToStart`/`VideoForceStopped`). `SubliminalOverlay.Displayed` (`SubliminalOverlay.cs:45`), `BubbleOverlay.Popped` (`BubbleOverlay.cs:235`), and `MainShellWindow.EngineStopped` (`MainShellWindow.StartStop.cs:45`) already exist but are unwired; `BubbleOverlay.StepChaosField` (`BubbleOverlay.cs:1141`) ignores the `missed` count returned by `Field.Step()`, and `MindWipePlayer.PlayOnce` (`MindWipePlayer.cs:261`) raises no `Triggered` event.
- **Files to change**:
  - `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs` (add `internal static event Action? Missed`, invoke for non-chaos `missed` returned by `Field.Step()`)
  - `CCP.Avalonia/Platform/MindWipePlayer.cs` (add `internal static event Action? Triggered`, raise after `started` in `PlayOnce`)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs` (subscribe/detach all 5 events cleanly, counter/roll cadence reusing `#5483`'s `GiggleFromCategory` or minimal helper, `!PanicAftermath.TriggersSilenced()` gate on all 5)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` (pass shell `EngineStopped` hook into `AttachServiceReactions`)
  - `Tests/CCP.Avalonia.Tests/TubeAmbientReactionsTests.cs` (new file to avoid colliding with `#5886`'s `TubeServiceReactionTests.cs`; tests cadence for all 5 reactions, panic quiet suppressing `EngineStopped`, and clean detach on close)
- **Estimate (incl. test)**: ~180 lines
- **Safety-adjacent**: **Yes** (panic — `MainShellWindow.EngineStopped` fires during panic teardown at `MainShellWindow.StartStop.cs:216`; `OnEngineStopped` and all 5 handlers MUST check `!PanicAftermath.TriggersSilenced()` so panic never emits an `"EngineStop"` line).

##### 5. Speech audio policy, muted-VO fallback cue, & enabled-phrase chat fallback
- **What WPF does**:
  - `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:315-316` & `AvatarTubeWindow.Speech.cs:2584`: `PlayGiggleSound` checks `ModAudioPolicy.SuppressesGiggleSfx(App.Mods?.ActiveModId)` (suppresses canned giggles on BOTH Bambi Sleep and CCP Default).
  - `AvatarTubeWindow.Speech.cs:533-539`: when `barkVoice && CompanionVoiceLinesMuted`, plays `PlayFallbackBubbleSound()` (`giggle1-4.MP3` at `0.5x`), NOT `PlayGiggleSound()` (`giggle5-8.mp3` at `0.7x`).
  - `AvatarTubeWindow.Speech.cs:2322-2340` & `AvatarTubeWindow.ChatInput.cs:859`: `GetRandomBambiPhrase()` filters `"Generic"` + `"RandomFloating"` through enabled/custom phrases (falling back to raw mod pools only if all disabled), and no-AI chat sends queue via `Giggle(...)` rather than interrupting via `GigglePriority(...)`.
- **What Avalonia does**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1661`: `PlayGiggleSound` checks `CoreMods.ActiveModId.Contains("bambi", ...)` instead of `ModAudioPolicy.SuppressesGiggleSfx(CoreMods.ActiveModId)`, leaking canned giggles on CCP Default.
  - `AvatarTubeWindow.axaml.cs:1618-1622`: calls `PlayGiggleSound(curved, soundCaller)` instead of `PlayFallbackBubbleSound(curved)` when `CompanionVoiceLinesMuted` is on.
  - `AvatarTubeWindow.axaml.cs:1894, 1907-1912`: no-AI chat calls `GigglePriority` instead of `Giggle`, and `RandomBambiPhrase()` reads raw `CoreMods.GetPhrases` ignoring disabled/custom phrases.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/TubeSpeechAudioPolicyTests.cs` (TDD tests covering CCP Default giggle suppression, muted-VO fallback cue selection, disabled/custom phrase filtering, and no-AI chat queuing)
- **Estimate (incl. test)**: ~90 lines
- **Safety-adjacent**: **No**

##### 6. V1 | V2 avatar generation pill (`BtnAvatarGeneration`) & `RefreshRainLook()`
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.GenerationPill.cs:29-128`, `AvatarTubeWindow.RainLook.cs:13-17`, `AvatarTubeWindow.xaml:832-853`, `AvatarTubeWindow.Avatar.cs:880`, `AvatarTubeWindow.CirceEmotes.cs:401`, and `AvatarTubeWindow.xaml.cs:774, 805`. Renders a two-segment `V1 | V2` pill (`BtnAvatarGeneration` with `PillSegV1`/`PillSegV2`) in `TitleBox` column 3, gated by `AvatarGenerationRule.PillVisible(RainV2Gate.On, hasRow, _portraitMode, glitchUp)` (keeping its layout slot via `Opacity = 0` / non-hit-testable during Possession glitch so the plate doesn't jump, and fading with `GentleVisuals.RiseMs`/`FadeMs`). Clicking marks the press handled (never starts drag), toggles `AppSettings.AvatarGeneration`, saves, refreshes Rain/V1 playback and quick menu, and plays the greeting clip when in emote mode. `RefreshRainLook()` refreshes emote playback after a Rain wardrobe look change.
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml:630-688` has only 3 columns in `TitleBox` (no `BtnAvatarGeneration`). `AvatarTubeWindow.RainPlayback.cs:36-64` already exposes `RainGateOn` and uses Core `AvatarGenerationRule`, but has no pill UI, click toggle, or `RefreshRainLook()`.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml` (add column 3 `BtnAvatarGeneration` with `PillSegV1`/`PillSegV2`)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.GenerationPill.cs` (new partial: `UpdateGenerationPill`, `PaintGenerationPill`, click toggle, `RefreshRainLook`)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` (invoke `UpdateGenerationPill()` on open, mod switch, portrait change, and `GlitchPortrait`/`ClearGlitchPortrait`)
  - `Tests/CCP.Avalonia.Tests/TubeGenerationPillTests.cs` (TDD tests: hidden when `RainGateOn` false; visible for v2-registered mod when gate on; hides without collapsing slot during Possession glitch; click toggles `AvatarGeneration`, saves, refreshes playback, and does not start drag)
- **Estimate (incl. test)**: ~180 lines
- **Safety-adjacent**: **No** (honors `GentleVisuals.RiseMs`/`FadeMs` and `RainV2Gate.On` release switch).

##### 7. Legacy mod animated GIF avatar (`animated{set}_1.gif` load, loop, visibility pause/resume, 4-click refresh)
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Avatar.cs:274-386, 444-455, 673-684` (`HasAnimatedAvatar`, `LoadAnimatedAvatar`, `RefreshAvatarAnimation`, `PauseAvatarGif`, `ResumeAvatarGif`) and `AvatarTubeWindow.ChatInput.cs:51-57` (refresh animation every 4 avatar clicks). When a custom mod overrides `animated{set}_1.gif` (and neither emote pack nor portrait takes precedence), WPF hides `ImgAvatar`, stops `_poseTimer`, loops the GIF on `ImgAvatarAnimated`, pauses/resumes on visibility change, and reloads every 4 clicks.
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1043-1061` (`ApplyAvatarSet`) only loads static pose PNGs and checks Rain/V1 emote folders; `animated{set}_1.gif` mod overrides are never checked or played even though `ImgAvatarAnimated` (`AvatarTubeWindow.axaml:424`) and `RainClipPlayer.cs` (SkiaSharp animated GIF/WebP decoder with Pause/Resume/Stop) already exist.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.LegacyGif.cs` (new partial: check `CoreModArt.OverridePath($"animated{set}_1.gif")`, loop via `RainClipPlayer` on `ImgAvatarAnimated`, pause/resume on `IsVisible`, 4-click refresh, dispose on set switch/close)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` (hook into `ApplyAvatarSet` and `OnClosed`)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs` (call 4-click `RefreshLegacyGifAnimation()`)
  - `Tests/CCP.Avalonia.Tests/TubeLegacyGifTests.cs` (TDD tests using a synthetic 2-frame GIF override in a temp mod dir: loads onto `ImgAvatarAnimated` & stops `_poseTimer`, loops, pauses on hide / resumes on show, reloads on 4th click, falls back to static poses when absent)
- **Estimate (incl. test)**: ~150 lines
- **Safety-adjacent**: **No**

##### 8. Uninterruptible recorded note clip playback (`PlayNoteClip`)
- **What WPF does**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:69, 2487-2524` (`PlayNoteClip(string clipPath)`), called from `MainWindow/MainWindow.UiUpdates.cs:1976`. Returns `false` gracefully if the file is missing; otherwise sets `_isPlayingUninterruptibleClip = true`, shows a silent priority bubble with `NoteClipCaption` (`"♡"`) bypassing the clip lock, plays the file at `CompanionVoiceGain.Current(NoteTrim)` (0 when `MasterVolume <= 0`), and guarantees `_isPlayingUninterruptibleClip = false` in `onFinished` even when playback is refused (#778).
- **What Avalonia does**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:116, 617, 1227, 1327, 1470` already declares `_isPlayingUninterruptibleClip` and guards `GigglePriority`, `GiggleCore`, `ShowListeningBubble`, `HasBubbleUp`, and `ServiceReactions.cs:53,76` on it, but `PlayNoteClip` itself is missing (noted at `SettingsTabView.axaml.cs:363`).
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` (add `public bool PlayNoteClip(string clipPath)`, wire `bypassClipLock` into `ShowSpeech`, play via `CoreAudio.PlayStoppable` at `CompanionVoiceGain.Current(NoteTrim)` with guaranteed latch reset in `onFinished` and `catch`)
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs` (clear `_isPlayingUninterruptibleClip = false` in `PanicSilence()` so panic always cuts and unlatches)
  - `Tests/CCP.Avalonia.Tests/TubeNoteClipTests.cs` (TDD tests: missing file returns `false` without latching; existing file sets latch, blocks `GigglePriority`/`Giggle`/`ShowListeningBubble`, releases latch on finish; `PanicSilence` cuts clip and clears latch)
- **Estimate (incl. test)**: ~95 lines
- **Safety-adjacent**: **Yes** (panic — `PlayNoteClip` holds `_isPlayingUninterruptibleClip` and plays spoken audio; `PanicSilence()` must stop the audio and clear the latch so panic is never blocked or wedged).

---

#### FREE Candidates Table (Ready to Copy)

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| avatar-tube-window | Avatar click 50-in-60s collapse trigger & 1-in-25 pop sound | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:59-69,81-85`; `AvatarTubeWindow.Speech.cs:2611-2665` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:16-27` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` | ~110 | Yes (panic: stoppable collapse audio + post-panic quiet gate) |
| avatar-tube-window | Avatar double-click activity comment & random thought fallback | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:91-114,189-357` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:20-26` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` | ~160 | Yes (panic: cancels in-flight async comment in `Panic.cs`; honors Awareness v2 privacy & drops refusals) |
| avatar-tube-window | Companion switch debounced greeting & regular level-up reactions | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:531-596`; `AvatarTubeWindow.xaml.cs:304-314` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs:14-51` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeCompanionLevelTests.cs` | ~135 | Yes (panic: cancel 600ms debounce timer + post-panic quiet gate) |
| avatar-tube-window | Ambient service reactions (Subliminal, Bubble pop/miss, MindWipe, EngineStop) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:472-497,505-513,601-611,631-635`; `AvatarTubeWindow.xaml.cs:284-295,326-341` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs:19-35`; `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:235,1141`; `CCP.Avalonia/Platform/MindWipePlayer.cs:261` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`, `CCP.Avalonia/Platform/MindWipePlayer.cs`, `Tests/CCP.Avalonia.Tests/TubeAmbientReactionsTests.cs` | ~180 | Yes (panic: `EngineStopped` fires on panic teardown; must gate on `!PanicAftermath.TriggersSilenced()`) |
| avatar-tube-window | Speech audio policy (CCP Default giggle mute, muted-VO fallback, enabled phrases) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:315-316`; `AvatarTubeWindow.Speech.cs:533-539,2322-2340,2584`; `ChatInput.cs:859` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1618-1622,1661,1894,1907-1912` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/TubeSpeechAudioPolicyTests.cs` | ~90 | No |
| avatar-tube-window | V1/V2 avatar generation pill (`BtnAvatarGeneration`) & `RefreshRainLook` | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.GenerationPill.cs:29-128`; `AvatarTubeWindow.RainLook.cs:13-17`; `AvatarTubeWindow.xaml:832-853` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml:630-688`; `AvatarTubeWindow.RainPlayback.cs:36-64` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.GenerationPill.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/TubeGenerationPillTests.cs` | ~180 | No |
| avatar-tube-window | Legacy mod animated GIF avatar (`animated{set}_1.gif` loop, pause, 4-click refresh) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Avatar.cs:274-386,444-455,673-684`; `ChatInput.cs:51-57` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1043-1061`; `AvatarTubeWindow.AvatarClick.cs:16-27` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.LegacyGif.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `Tests/CCP.Avalonia.Tests/TubeLegacyGifTests.cs` | ~150 | No |
| avatar-tube-window | Uninterruptible recorded note clip playback (`PlayNoteClip`) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:69,2487-2524`; `MainWindow.UiUpdates.cs:1976` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:116,1227,1327,1470`; `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs:363` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeNoteClipTests.cs` | ~95 | Yes (panic: stop note audio + clear `_isPlayingUninterruptibleClip` latch in `PanicSilence`) |

---

### 2. `chaos-flash-overlay`

> **Cross-row consolidation note (Batch 2 verifier)**: Candidate 4 (`PlacePhysical` + capped `ScalingChanged`) is consolidated into `shell-clickthrough-overlays` Candidate 3 (`Win32Overlay.SetBounds`) and omitted from the final consolidated FREE table below to prevent duplicate dispatch.


- **Row ID**: `chaos-flash-overlay`
- **Ledger status**: `stub`
- **WPF reference (`origin/main` @ `3e548931e9`)**: `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs` (+ `Chaos/WashTiles.cs`, `Chaos/ChaosWindowZ.cs`, `Services/Media/AnimatedWebp.cs`, `Services/Chaos/EffectPayload.cs`, `Services/Chaos/ChaosModeService.cs`, `Services/BackRoom/BackRoomFxServices.cs`)
- **WPF 7.3 vs 7.4.2 drift**: `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs` is byte-identical between `agy/base` (`ab1886865d`) and `origin/main` (`3e548931e9`).
- **Avalonia head (`agy/base` @ `ab1886865d`)**: `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `CCP.Core/Chaos/ChaosFlashWash.cs` (+ `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs`, `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `CCP.Avalonia/Platform/X11Overlay.cs`, `CCP.Avalonia/Platform/Win32Overlay.cs`)

---

#### Summary of Parity State

Already implemented on `agy/base`:
- Core wash envelope (`ChaosFlashWash.cs:12-64`: 500 ms fade-in, `max(600, duration)` hold, 700 ms fade-out, peak clamped `0.02..1.0`, defaults 10 s / 0.10, `MaxDecodeDim = 1280`, `MaxFrames = 40`).
- Click-through override-redirect / Win32 layered window, platform refusal, reusable window with 8 s hide grace, generation guards, panic/teardown closing both wash and hero surfaces and orphaning in-flight picks/decodes (`ChaosFlashOverlay.cs:59-60, 134, 186-326`, `PanicSurfaces.cs:84`, `ChaosRunHost.cs:1635, 1841`, `App.axaml.cs:1796`).
- Free Desktop pin/unpin (`ChaosPinOnTop`) decided after the off-thread pick and repinning outside a descent (`ChaosFlashOverlay.cs:125-130, 198, 227-231`).
- Run chrome & mandatory-video restacking (`ChaosRunHost.cs:1109, 1142` calling `ChaosFlashOverlay.RaiseActive(RaiseOverlayWindow)`).
- Independent local-only Back Room hero surface (`ShowHero`/`StopHero`, `still` first-frame decode, `shown` callback before decode).
- Remote poster pool pick + consent + HTTP(S) file-decoder guard (`ChaosFlashOverlay.cs:83-93, 150-152, 260`).
- Live callers: Chaos run detonations (`App.axaml.cs:642`), ambient bubble / dashboard glitch trigger (`BubblePayloadHost.cs:121-125`, `AmbientBubblePayloads.cs:35`), and Breakout FX sink (`GameWindow.BackRoomRain.cs:33-37, 74, 83`).

---

#### Skipped (Owner Areas)

- **None.** Note: `OverlayPayload("braindrain")` is the Chaos flash-image wash (`ChaosFlashOverlay.cs`), explicitly separate from the Brain Drain blur/melt subsystem (`BrainDrainMeltPayload` / `BrainDrainLayer`), so nothing in this row was excluded for owner areas.

---

#### Taken Gaps (Open PRs Checked Against All 558 Open PRs)

1. **Breakout loopback URL resolution in `BackRoomFlashBridge.LocalFile`** — **TAKEN (#5857, `port(chaos): resolve breakout flash media`)**
   - Diff evidence: `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs` adds `_port` + `_resolve` allowing `http://127.0.0.1:<port>/ccp.assets/...` and `/backroom/...` via `WebAssetServer.ResolveFile`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs` passes `_server?.Port ?? 0` and `path => _server?.ResolveFile(path)`; test `BackRoomFlashBridgeTests.LoopbackDealsUseOnlyTheRoomServerAndAllowedPaths`.
2. **Back Room host window & `BackRoomBridge` opening** — **TAKEN (#3553, `port(sparkle-wallet): open Back Room through Core bridge (part B)`)**
   - Diff evidence: Adds `CCP.Avalonia/Views/Games/GameWindow.BackRoom.cs` (`OpenBackRoom`, `HandleBackRoom`, `TryBackRoomPanic`). Note: `#3553` does not yet pass `Fx = RoomEffects` into `BackRoomBridge.Deps`; wiring `Deps.Fx` waits on `#3553` landing.
3. **Caller regression test for `BubblePayloadHost.Fire(OverlayPayload("braindrain", ...))`** — **TAKEN (#5964, `test(chaos): pin braindrain wash and video re-stack bolt callers`)**
   - Diff evidence: Adds `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` `BraindrainPayloadOpensTheWashAndPanicClosesIt(double? opacity)` (test-only PR, zero production code changes).

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| chaos-flash-overlay | Multi-monitor per-screen wash tiling (`WashTiles` + `LayoutTiles`) | `ConditioningControlPanel/Chaos/WashTiles.cs:15-41`; `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:217,304-358` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:137-143,191,206,261,274,304` | `CCP.Core/Chaos/WashTiles.cs`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Core.Tests/WashTilesTests.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~145 | No |
| chaos-flash-overlay | Back Room `gif-full` clip stand-in (`IsDrawablePicture` + `StandInFor`) | `ConditioningControlPanel/Services/BackRoom/BackRoomFxServices.cs:183-260,328-331` | `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs:40-61`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:34-35` | `CCP.Core/Services/BackRoom/BackRoomPictureStandIn.cs`; `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`; `Tests/CCP.Avalonia.Tests/BackRoomFlashBridgeTests.cs`; `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs` | ~135 | No |
| chaos-flash-overlay | `ChaosFlashOverlay.Decode` AnimatedWebp caps, average delay, still fallback & decode gate | `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:231-248`; `ConditioningControlPanel/Services/Media/AnimatedWebp.cs:62-85,89,137-245,357-371` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:146-172` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~75 | No |
| chaos-flash-overlay | Win32 mixed-DPI physical bounds stamping (`PlacePhysical` + capped `ScalingChanged` restamp) | `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:179,418-468` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:208-231`; `CCP.Avalonia/Platform/Win32Overlay.cs:235-241` | `CCP.Avalonia/Platform/Win32Overlay.cs`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~95 | No |
| chaos-flash-overlay | Honor `OverlayPayload.BraindrainOpacity`/duration in `App.FireChaosPayload` and `ScrolllerCreditRules.IsScrolllerMedia` in `ChaosFlashOverlay` | `ConditioningControlPanel/Services/Chaos/EffectPayload.cs:148-154`; `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:227` | `CCP.Avalonia/App.axaml.cs:633-645`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:260` | `CCP.Avalonia/App.axaml.cs`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~55 | No |

---

#### Detailed FREE Candidates

##### Candidate 1: Multi-monitor per-screen wash tiling (`WashTiles` + `LayoutTiles`)
- **What WPF does**:
  - `ConditioningControlPanel/Chaos/WashTiles.cs:15-41`: `WashTiles.For(Rect stagePx, IEnumerable<Rect> screensPx, double dpiScale)` maps physical screen rectangles into stage-relative window DIP tiles (intersected with the stage, deduplicated for mirrored monitors, ordered by `X` then `Y`, never empty, bad scale falls back to 1).
  - `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:217, 304-358`: `LayoutTiles()` runs between washes when `!_spanAll` (not the Back Room hero). When `DualMonitorEnabled` produces >1 tile, replaces `Content` with a `Canvas` holding one `Stretch.UniformToFill` `ClipToBounds = true` `Image` per screen tile (all sharing `_img.Source`), so a 2- or 3-monitor wash fills each monitor cleanly instead of stretching one image across the entire desktop width and cropping most of its height. Single screen keeps bare `_img`.
- **What Avalonia does**:
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:137-143, 191, 206, 261, 274, 304`: Always collapses `targets` into `StageBounds(targets)` and paints one `SpiralOverlayWindow.Spiral` `Image` across the full virtual desktop. No `WashTiles` exists in `CCP.Core` and no per-screen tile layout exists in `ChaosFlashOverlay`.
- **Avalonia/Core files to change**:
  - `CCP.Core/Chaos/WashTiles.cs` (new pure math helper matching WPF `WashTiles.For`)
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs` (pass `targets` into `Surface.ShowAsync`; when `this != Hero` and >1 tile, lay out a `Canvas` with `w.Spiral` as tile 0 and extra `Image`s for tiles 1..N, updating all tiles in decode/`NextFrame`/`ClearImage`, reverting to bare `w.Spiral` on 1 screen)
  - `Tests/CCP.Core.Tests/WashTilesTests.cs` (port WPF `Tests/ConditioningControlPanel.Tests/WashTilesTests.cs`)
  - `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` (multi-monitor wash lays out per-screen tiles and animates/clears all of them; single-monitor and hero stay untiled)
- **Estimate**: ~145 lines incl. TDD tests (~35 Core + ~45 Avalonia + ~65 tests).
- **Safety-adjacent**: No.

##### Candidate 2: Back Room `gif-full` clip stand-in (`IsDrawablePicture` + `StandInFor`)
- **What WPF does**:
  - `ConditioningControlPanel/Services/BackRoom/BackRoomFxServices.cs:183-260, 328-331`: `LocalFile(BackRoomGif?)` checks `IsDrawablePicture(gif.Url)` (`.gif`, `.webp`, `.png`, `.jpg`, `.jpeg`, `.jfif`, `.bmp`, `.tif`, `.tiff`). For any non-drawable video clip (`.mp4`/`.webm`, which every online Scrolller deal carries), it calls `StandInFor(gif.Key, App.Flash?.SnapshotLocalImagePaths(), WebRoot)`: deterministically seeds `Random(unchecked(n * 31 + 7))` from digits in `gif.Key`, probes up to 8 sorted distinct local `.gif`/`.webp` files for animation (`BackRoomMedia.ProbeAnimated`), and falls back to `Path.Combine(webRoot, "backroom", "stations", "slot", "fallback", $"gif{n % 4}.webp")`. Prevents handing `.mp4`/`.webm` files to `ChaosFlashOverlay.ShowHero` (which fires `shown` before decode fails).
- **What Avalonia does**:
  - `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs:40-61`: `LocalFile(string url)` neither checks `IsDrawablePicture` nor substitutes `StandInFor` when a dealt item is a video clip (`.mp4`/`.webm`). Open PR `#5857` resolves Breakout loopback URLs (`http://127.0.0.1:<port>/...`) but explicitly leaves clip stand-in unimplemented.
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:34-35`: constructs `BackRoomFlashBridge` without passing local library paths for stand-in lookup.
  - Note for implementer: strip query/fragment via `Uri.AbsolutePath` in `IsDrawablePicture` so Avalonia loopback URLs with `?ccp_t=...` and `#hint` fragments resolve cleanly; update existing `.tmp` fixture extensions in `BackRoomFlashBridgeTests.cs:14` and `GameWindowTests.BackRoomRain.cs:137` to `.gif`.
- **Avalonia/Core files to change**:
  - `CCP.Core/Services/BackRoom/BackRoomPictureStandIn.cs` (new small helper: `IsDrawablePicture` + `StandInFor`, reusing `ScrolllerDiskCache.IsAnimatedWebp` + GIF header check)
  - `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs` (route non-drawable URLs to `StandInFor(gif.Key, _library(), _webRoot)`)
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs` (pass enabled local image pool provider)
  - `Tests/CCP.Avalonia.Tests/BackRoomFlashBridgeTests.cs` + `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs` (port `IsDrawablePicture` + `StandInFor` cases from WPF `BackRoomFxServicesTests.cs:32-82` and cover `.mp4`/`.webm` substitution in `BackRoomFlashBridge`)
- **Estimate**: ~135 lines incl. TDD tests (~55 Core + ~20 Avalonia + ~60 tests).
- **Safety-adjacent**: No.

##### Candidate 3: `ChaosFlashOverlay.Decode` AnimatedWebp caps, average delay, still fallback & decode gate
- **What WPF does**:
  - `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:231-248` routes GIF and animated WebP washes through `Services.AnimatedWebp.AttachAnimation(_img, path, maxDim: 1280, maxFrames: 40)`.
  - `ConditioningControlPanel/Services/Media/AnimatedWebp.cs:62-85, 89, 137-245, 357-371` enforces: 24 MiB resident frame budget, 600-frame visited decode ceiling, 4096×4096 source canvas rejection, average kept frame duration × stride (`Math.Clamp(avgMs * step, 20, 2000)`), global 2-permit decode semaphore (`RunGatedDecode`), and fallback to a capped still image when animation decode returns empty.
- **What Avalonia does**:
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:146-172`: calls `SpiralOverlay.Decode(path, ChaosFlashWash.MaxDecodeDim, ChaosFlashWash.MaxFrames)` without `maxMemoryBytes: 24 * 1024 * 1024`, `maxDecodedFrames: 600`, `maxSourcePixels: 4096L * 4096L`, or `averageFrameDelay: true`, does not fall back to the still branch if `SpiralOverlay.Decode` returns 0 frames, and runs the still `SKCodec`/`SKBitmap` decode outside `SpiralOverlay.RunGatedDecode` (unlike `ChaosGifCascadeOverlay.cs:381-401`, which already passes all of these exact arguments to `SpiralOverlay.Decode` and gates its still fallback).
- **Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs` (pass WPF `AnimatedWebp` caps + `averageFrameDelay: true` to `SpiralOverlay.Decode`, fall through to still branch on empty result, wrap still `SKCodec` decode in `SpiralOverlay.RunGatedDecode`)
  - `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` (focused tests for average frame delay, oversized/empty animation fallback to still, and 24 MiB / 600-frame cap behavior)
- **Estimate**: ~75 lines incl. TDD tests (~25 production + ~50 tests).
- **Safety-adjacent**: No.

##### Candidate 4: Win32 mixed-DPI physical bounds stamping (`PlacePhysical` + capped `ScalingChanged` restamp)
- **What WPF does**:
  - `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:179, 418-468`: On `SourceInitialized`, `PlacePhysical()` checks `GetWindowRect` and stamps the HWND via `SetWindowPos(hwnd, IntPtr.Zero, b.X, b.Y, b.Width, b.Height, SWP_NOZORDER | SWP_NOACTIVATE)` to exact physical pixel bounds (fixing `#456` where primary-monitor DIP sizing falls short on a mixed-DPI secondary monitor), resetting `_dpiRestamps = 0` on convergence. `OnDpiChanged` schedules `PlacePhysical` at `Background` priority up to 4 times (`_dpiRestamps < 4`) so pathological mixed-DPI geometry cannot oscillate endlessly.
- **What Avalonia does**:
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:208-231` and `CCP.Avalonia/Platform/X11Overlay.cs:346-357`: `SetOverrideRedirect` sizes the window once using a single monitor's `scale` (`bounds.Width / scale`, `bounds.Height / scale`); `Win32Overlay.SetOverrideRedirect` (`CCP.Avalonia/Platform/Win32Overlay.cs:235-241`) only sets styles and z-order (`SWP_NOMOVE | SWP_NOSIZE`), never stamping physical pixel bounds or re-stamping on `ScalingChanged` with a 4-try convergence guard.
- **Avalonia/Core files to change**:
  - `CCP.Avalonia/Platform/Win32Overlay.cs` (add `PlacePhysical(IntPtr hwnd, PixelRect bounds, ...)` reusing existing `GetWindowRect` + `PositionWindow` seam, returning converged vs stamped)
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs` (stamp physical bounds on Win32 after show and subscribe `ScalingChanged` with a 4-attempt restamp counter reset on convergence)
  - `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` (seam tests for convergence no-op, physical `SetWindowPos` args, and 4-attempt cap reset on convergence)
- **Estimate**: ~95 lines incl. TDD tests (~45 production + ~50 tests).
- **Safety-adjacent**: No.

##### Candidate 5: Honor `OverlayPayload.BraindrainOpacity`/duration in `App.FireChaosPayload` and `ScrolllerCreditRules.IsScrolllerMedia` in `ChaosFlashOverlay`
- **What WPF does**:
  - `ConditioningControlPanel/Services/Chaos/EffectPayload.cs:148-154`: `if (_braindrainOpacity is double o) ChaosFlashOverlay.Show(duration, o); else ChaosFlashOverlay.Show();` — a single dispatch rule honors `BraindrainOpacity` and computed `duration` whenever `OverlayPayload("braindrain", ...)` fires.
  - `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:227`: `if (Services.Video.ScrolllerCredit.IsScrolllerMedia(path)) Controls.ScrolllerCreditChip.Hold(this);` — credits any Scrolller-marked media path (including cached `ccp_temp_remote_*` files), not only a boolean `remote` flag.
- **What Avalonia does**:
  - `CCP.Avalonia/App.axaml.cs:633-645`: `case "braindrain": Views.Overlays.ChaosFlashOverlay.Show(host); break;` discards `overlay.BraindrainOpacity` and `duration` (unlike `BubblePayloadHost.cs:121-125`).
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:260`: `if (selected.Remote && !ScrolllerCreditChip.Hold(this, bounds))` omits `ScrolllerCreditRules.IsScrolllerMedia(path)` (unlike `ChaosGifCascadeOverlay.cs:343` which checks `remote || ScrolllerCreditRules.IsScrolllerMedia(path)`).
- **Avalonia/Core files to change**:
  - `CCP.Avalonia/App.axaml.cs` (`:642` pass `duration, opacity` when `overlay.BraindrainOpacity is { } o`)
  - `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs` (`:260` check `(selected.Remote || ScrolllerCreditRules.IsScrolllerMedia(path))`)
  - `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` (verify `App.FireChaosPayload` forwards `BraindrainOpacity`+`duration`, and `ShowPath` with a `ccp_temp_remote_*` filename holds and releases `ScrolllerCreditChip`)
- **Estimate**: ~55 lines incl. TDD tests (~10 production + ~45 tests).
- **Safety-adjacent**: No.

---

### 3. `chaos-skia-fx`


- **Row ID**: `chaos-skia-fx`
- **Ledger status**: `stub` (from `docs/avalonia-parity.html` on `agy/base` @ `ab1886865d`)
- **WPF spec audited**: `origin/main` @ `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel/`)
- **Avalonia head audited**: `agy/base` @ `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel/`)
- **Summary counts**: **1 FREE** candidate | **9 TAKEN** (across 5 open PRs: `#5976`, `#3983`, `#5449`, `#5989`, `#5296`) | **0 Owner-skipped** (within `chaos-skia-fx` scope; Super/Brain Drain compositor slots noted briefly)

---

#### 1. Already Ported on `agy/base` (Verified Against WPF `origin/main`)

The ledger's older absence notes are largely superseded by landed code on `agy/base`:

- **Core world-space simulation & painter**: `CCP.Core/Services/Compositor/ChaosFxLayer.cs:24-520` mirrors WPF `ConditioningControlPanel/Services/Compositor/ChaosFxLayer.cs:22-502` (particle pool cap 2400, pop bursts, directional pink/amber trails, jittering E-Stim bolts with forks, linear-front normal & strong chromatic ripples, breathing cursor halo + drifting sparks).
- **Per-monitor overlay host lifecycle**: `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs:37-363` covers per-monitor click-through hosts, negative origins, mixed scales (`ReconcileScreens` `:166-198`, `RenderMonitor` `:332-342`), `Screens.Changed` reconciliation (`:145-160`), active-only frame stepping, 3-idle-frame park + 8 s `HideGrace` (`:55, :284-310`), compositor/click-through refusal cleared on `CloseActive()` (`:85-99, :125-142`), run-start prewarm (`CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:278`), run end / cleanup / force-shutdown teardown (`ChaosRunHost.cs:1534, :1649, :1851`), and panic registration (`CCP.Avalonia/Views/Windows/PanicSurfaces.cs:94`).
- **Emitters already wired**:
  - Ordinary chaos pop burst & live snap burst in `PopChaos` and DVD sweep `PopChaosInRect` (`CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:958-960, :983, :990-995`; WPF `BubbleService.cs:4903-4904`).
  - Tease risk-red burst (`BubbleOverlay.cs:619-620`; WPF `BubbleService.cs:5013-5014`).
  - Rabbit & GG sweeper directional `TrailDot` + Tail-Plug 46 px trail pops, paused during freeze (`BubbleOverlay.cs:1166-1200`, `CCP.Core/Services/Chaos/ChaosRabbitTrails.cs:15-37`; WPF `BubbleService.cs:1858-1874, :4133-4153`).
  - Chaperone escort shimmer `TrailDot` (`BubbleOverlay.cs:1145-1154`; WPF `BubbleService.cs:4189-4196`).
  - E-Stim charged chain bolts (`BubbleOverlay.cs:894-895`; WPF `BubbleService.cs:440`), Body Buzz shockwave ripple + bolts (`CCP.Avalonia/Views/Chaos/ChaosRunHost.BodyBuzz.cs:24, :48-49`; WPF `BubbleService.cs:478, :494`), Aftermath residue bolts (`BubbleOverlay.cs:506`; WPF `BubbleService.cs:1850`).
  - Size Queen ripple (`BubbleOverlay.cs:446`; WPF `BubbleService.cs:1773`) and Player right-click strong ripple (`BubbleOverlay.cs:561`; WPF `BubbleService.cs:1760`).
  - Rabbit-Caller cursor glow arm/disarm/move (`CCP.Avalonia/Views/Chaos/ChaosRunHost.Toys.cs:49, :60, :70`; WPF `ChaosModeService.cs:2863, :2880, :2893`).
  - Mandatory-video re-stacking (`ChaosRunHost.cs:1134, :1154`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:709`; WPF `ChaosModeService.cs:753`).
  - Plain chaos bubble glass highlight (`BubbleOverlayWindow.ChaosShine` / `HasChaosShine`, `BubbleOverlay.cs:1242-1253`; WPF `BubbleService.cs:3287, :3710`), and `ChaosSkiaFxEnabled` UI/visual gates in `ChaosHubWindow.axaml.cs:1909, :2024`, `ChaosHudWindow.axaml.cs:295`, `ChaosBackdropWindow.cs:175, :213`, and `ChaosHubLogoFx.cs:174`.
  - User entry path (`GameWindow.Dtrh.cs` + `PlayTabView` / `ExclusivesTabView` -> hub / scripted run; earlier unreachable-launcher ledger note is obsolete).
- **Non-code / external items**: live mixed-DPI real-desktop visual validation remains a manual test-plan check; `ChaosModeService.cs:859, :875` `ChaosSkiaFxEnabled` diagnostic log lines are telemetry-only.

---

#### 2. Skipped (Owner Areas)

- None directly inside `chaos-skia-fx`. (Adjacent `BubbleService.cs:512-513` Super Inner Bloom/Froth and `CompositorLayers.cs:12, :20, :39` Super Creep / Brain Drain / Whirlpool belong to owner areas and are out of scope.)

---

#### 3. Gaps TAKEN by Open PRs (Diff-Verified)

| Gap | Open PR | Diff Evidence |
| --- | --- | --- |
| Rabbit Caller classic halo pre-create at `BeginRun` when `!ChaosSkiaFxOverlay.Enabled` (WPF `ChaosModeService.cs:452`) | **#5976** (`avalonia-port/agy-chaos-skia-fx` -> `sync/73-linux`; also **#3768**) | Adds `ChaosCursorGlowOverlay.EnsureCreated()` (`ChaosCursorGlowOverlay.cs`) and calls `if (ChaosMeta.IsBoonActive("rabbit_caller") && !ChaosSkiaFxOverlay.Enabled) ChaosCursorGlowOverlay.EnsureCreated();` in `ChaosRunHost.cs`, tested in `ChaosSkiaFxOverlayTests.RabbitCallerPrecreatesClassicHaloOnlyWhenEquippedAndSkiaDisabled`. |
| Dual Rabbit Caller cursor-glow disarm across mid-run `ChaosSkiaFxEnabled` flip (WPF `ChaosSkiaFxOverlay.cs:92-111`) | **#5976** | `ChaosRunHost.Toys.cs` `DisarmRabbitCall()` calls both `ChaosSkiaFxOverlay.DisarmCursorGlow()` and `ChaosCursorGlowOverlay.Disarm()`. |
| Instant-snap cyan `SnapBurst` (scale 1.3) on Aftermath residue, Player Ripple, E-Stim hop, Freeze Trigger capstone (`DefuseAllLive`), and Collar Unleashed (WPF `BubbleService.cs:294-303, :436, :1832, :1852, :4903-4904`) | **#5976** | Adds `BubbleOverlay.SnapLive` & `BubbleOverlay.DefuseAllLive()`, routes `TickChaosResidues`, `StepPlayerRipples`, `EStimClick`, `PopChaos`, `PopChaosInRect`, `ChaosRunHost.Toys.cs` (Freeze Trigger capstone), and `ChaosRunHost.cs` (Collar Unleashed) through them; tested in `InstantSnapsFromResiduePlayerRippleAndDefuseAllLiveEmitSnapBurst`. |
| Aftermath residue Skia bolt `GentleVisuals.AllowFlicker` consistency gate (matching `EStimClick` and `BodyBuzz`) | **#5976** (also **#5449**) | `#5976` gates `BubbleOverlay.cs` `TickChaosResidues` `ChaosSkiaFxOverlay.Strike` on `GentleVisuals.AllowFlicker` with test `AftermathResidueSkiaBoltRespectsGentleVisualsAllowFlicker`; `#5449` routes all three through `BubbleOverlay.StrikeEStimBolts`. |
| Respect `ChaosPinOnTop` on `ChaosSkiaFxOverlay` (`Topmost`, `SetOverrideRedirect(..., topmost:)`, managed click-through when unpinned, pinned/video-gated raise instead of unconditional raise in `OnFx`) (WPF `ChaosSkiaFxOverlay.cs:119, :251, :533`, `ChaosWindowZ.cs:35-66`) | **#3983** (`avalonia-port/cloud-r72-row3-chaos-skia-fx`) | Sets `Topmost = CoreSettings.Current.ChaosPinOnTop`, passes `topmost: w.Topmost` to `SetOverrideRedirect`, adds `X11Overlay.SetManagedClickThrough`, and gates raises on `Topmost && (X11NeedsRaise \|\| VideoPlaying())`. *(Note: `#3983` targets an older stacked branch from before multi-monitor `_hosts` landed in `#4247`, so rebasing will be needed on merge.)* |
| Spanked-rabbit body sweep (`StepSpankSweeps` / `SpankReachBounds`) & Electrified Rabbits free E-Stim burst (`ElectrifiedVictim` / `EStimBurstAt` -> `ChaosSkiaFxOverlay.Strike`) (WPF `BubbleService.cs:452-485, :1995-2010, :4126`) | **#5449** (`avalonia-port/cloud-r72-row8-chaos-estim-overlay--estim-electrified-rabbits-burst`) | Extracts `EStimBurstAt` + `ElectrifiedVictim` in `ChaosRunHost.BodyBuzz.cs`, adds `IsSpanked` / `SpankGrowth` / `IsRabbitSweeper` / `SpankReachBounds` in `AmbientBubbles.cs`, and wires `StepSpankSweeps()` in `BubbleOverlay.cs`. |
| Darter quick-catch bonus, GG sweeper spawning (3 amber sweepers), `AmbientBubble.Spank` redirect on sweeper click, amber sweeper glow, and `ClearChaos` clearing `RabbitTrails`/`RabbitTrailSteps` (WPF `ChaosModeService.cs:1879-1889`, `BubbleService.cs:4074, :4881, :4942-4955`) | **#5989** (`avalonia-port/agy-chaos-field-fx` -> `sync/73-linux`) | Adds `WasQuickCatch`, `DarterActiveMs`, `TelegraphRemainingMs`, `Spank(Random)` in `AmbientBubbles.cs`, GG sweeper burst in `ChaosRunHost.cs`, sweeper click + glow + `ClearChaos` trail cleanup in `BubbleOverlay.cs`. |
| `The Spanker` click-to-smack on normal darters (swell, `"SPANKED"`, hot-pink glow, `rabbit_caller` lesson) and Player Ripple `FlingFrom` directed throw (`"FLUNG"`) (WPF `BubbleService.cs:1828-1832, :4881, :4942-4998`) | **#5296** (`avalonia-port/cloud-r72-row8-chaos-field-fx--rabbit-trail-feed` -> `port/7.2`) | Adds `AmbientBubble.Spank(random, growth, flingDx, flingDy)` (`Spanked`, `SpankGrowth`, 250 ms cooldown, `RIPPLE_FLING_SPEED_MULT`, `1.18x`/`2.2x` cap), `BubbleOverlay.StepPlayerRipples` fling + `"chaos_label_flung"` (`#7AE0FF`), `BubbleOverlay.Press` `SpankerActive` intercept + `ChaosLessons.Tick("rabbit_caller")` + `"chaos_label_spanked"` (`#FF4DC4`), and hot-pink glow (`0xFFFF1493u`, blur `34 * k`). |
| Sync `BubbleOverlay.StepRabbitTrails()` to `AmbientBubble`'s 32 ms telegraph clock and render darter telegraph ring & soft glow (WPF `BubbleService.cs:4057-4068, :4137, :5322-5337`) | **#5296** (also `#5989` for `TelegraphRemainingMs`) | Adds `AmbientBubble.DarterTelegraphing` & `TelegraphFraction`, replaces `RabbitTrailSteps` in `BubbleOverlay.Trails.cs` (`TickChaosTrails`), draws contracting telegraph ring (`r = size / 2 * (1 + 0.30 * frac)`, opacity `0.85 * frac`), and adds darter soft glow (`darter.Tint`, blur `26 * k`, opacity `0.9`). |

---

#### 4. FREE Candidates

##### Candidate 1: Host `ChaosSkiaFxOverlay` on `SharedOverlayHost` (`CompositorLayers.Fx`) when `UnifiedOverlayHost` is enabled, plus `EnsureCreated()` hide-if-visible
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Chaos/ChaosSkiaFxOverlay.cs:45-51, :156-165`: When `App.CompositorEnabled` (`AppSettings.UnifiedOverlayHost`, default `true`), `ChaosSkiaFxOverlay` does not create dedicated fullscreen layered windows; it registers `ChaosFxLayer` onto the shared per-monitor compositor hosts at `ZIndex = CompositorLayers.Fx` (`120`, `ConditioningControlPanel/Services/Compositor/CompositorLayers.cs:40`).
  - `ConditioningControlPanel/Chaos/ChaosSkiaFxOverlay.cs:55-59`: `EnsureCreated()` realizes the window/layer and hides any already-visible standalone window (`if (w.IsVisible) w.Hide();`).
  - `ConditioningControlPanel/Chaos/ChaosSkiaFxOverlay.cs:92-111, :121-141`: `DisarmCursorGlow()` disarms both paths so a mid-run `UnifiedOverlayHost` flip never strands a cursor halo; `CloseActive()` clears the shared layer and closes any standalone window.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs:107-198, :233-252`: Ignores `CoreSettings.Current.UnifiedOverlayHost` (`CCP.Core/Models/AppSettings.cs:4428`, default `true`) and unconditionally creates one dedicated `ChaosSkiaFxOverlay` window per monitor in `_hosts`, even though `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:14-97` already hosts `BubbleOverlay` (`CompositorLayers.Bubbles = 45`), `FlashOverlay`, `SubliminalOverlay`, `SpiralOverlay`, and `AfterglowLineOverlay` per monitor and `CompositorLayers.Fx = 120` is already in `CCP.Core/Services/Compositor/CompositorLayers.cs:40`.
  - `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs:75`: `EnsureCreated()` calls `OnFx(_ => { })`, which neither hides already-visible hosts nor avoids `OnFx`'s raise loop (`:117-118`).
  - `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1134`: `RaiseGameLayerAboveVideo` only iterates `skiaFx.Hosts`; a `ChaosSkiaFxOverlay.RaiseActive(Action<Window>)` seam can lift either leased `SharedOverlayHost` stage windows or standalone hosts.
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs`
  - `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`
  - `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs`
- **Estimate**: ~200 lines (incl. TDD headless tests covering `UnifiedOverlayHost = true` shared-stage mounting at `ZIndex = CompositorLayers.Fx`, fallback to standalone hosts on `SharedOverlayHost.Acquire` refusal, stage-close/panic/teardown lease release with zero lingering frame subs, mid-run `UnifiedOverlayHost` toggle disarm, and `EnsureCreated` hide-if-visible).
- **Safety-adjacent**: **Yes (panic / close / video re-stack)** — `PanicSurfaces` `"chaos-skia-fx"` -> `CloseActive()` and unexpected `SharedOverlayHost` stage close must detach every mounted `FxSurface`, dispose every lease, and stop the frame subscription cleanly.

---

#### 5. Ready-to-Copy FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| chaos-skia-fx | Host `ChaosSkiaFxOverlay` on `SharedOverlayHost` (`CompositorLayers.Fx`) when `UnifiedOverlayHost` is on, plus `EnsureCreated()` hide-if-visible | `ConditioningControlPanel/Chaos/ChaosSkiaFxOverlay.cs:45-59,92-141,156-165`; `ConditioningControlPanel/Services/Compositor/CompositorLayers.cs:40` | `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs:75,107-198,233-252`; `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1134`; `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:14-97` | `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs`, `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs` | ~200 | Yes (panic / close / video re-stack) |

---

### 4. `ctrl-section-tab-strip`


- **Row ID:** `ctrl-section-tab-strip`
- **Ledger status (`agy/base` @ `ab1886865d`):** `stub`
- **WPF reference (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml`
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs`
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.Help.cs`
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.Fx.cs`
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.Depth.cs`
  - `ConditioningControlPanel/Controls/NavRail/SectionEdgeRules.cs`
  - `ConditioningControlPanel/Controls/NavRail/EdgeParticles.cs`
  - `ConditioningControlPanel/Controls/NavRail/NavGlow.cs`
  - `ConditioningControlPanel/MainWindow/MainWindow.SectionChrome.cs`
  - `ConditioningControlPanel/MainWindow/MainWindow.SectionEdge.cs`
- **Avalonia / Core target (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Controls/SectionTabStrip.cs`
  - `CCP.Avalonia/Views/Controls/SectionTabStrip.Help.cs`
  - `CCP.Avalonia/Views/Controls/SectionTabStrip.Fx.cs`
  - `CCP.Avalonia/Views/Controls/NavStripRules.cs`
  - `CCP.Avalonia/Views/Controls/SectionEdgeLift.cs`
  - `CCP.Avalonia/Controls/EdgeParticles.cs`
  - `CCP.Avalonia/Controls/NavGlow.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs`
  - `CCP.Core/Services/UI/NavStripTable.cs`, `NavStripPaint.cs`, `NavStripMotion.cs`, `NavSections.cs`, `PanelDoorLink.cs`
- **Summary counts:** **2 FREE**, **4 TAKEN**, **0 Skipped (Owner Areas)**

---

#### Already Ported on `agy/base` (Verified Against `origin/main`)

The ledger row is still marked `stub` from earlier waves, but exhaustive comparison shows almost all strip/chrome/edge parity work is already on `agy/base`:

- **Declutter wave 1:** single right-end `HelpButton` (`SectionTabStrip.Help.cs:46-133`), `ShowsFace(active, hovered, pressed)` rest-bare pills (`SectionTabStrip.cs:602-608`, `SectionTabStrip.Fx.cs:134-137`), room-title crumb sizing (`17`/`12.5`, `SectionTabStrip.cs:65-67`), and count-badge seam (`BadgeProvider`, `BadgesChanged`, `OnBadgesChanged` UIThread hop, `RefreshBadges`, `CountPlate`, `SectionTabStrip.cs:209-211, 450-462, 610-638`).
- **Pill layout, paint, glyphs & keyboard:** section hues + per-tab tints + WCAG contrast lift + bevelled outline + gloss active ring + sliding `ActiveFill` with glow (`NavStripRules.cs`, `SectionTabStrip.cs:307-350, 656-685`), Fluent glyphs via `IconMap.ForTab` (`SectionTabStrip.cs:436-446`), ExtraBold reserved width + centered labels (`:429-432`), `FixCrumbWidth` (`:378-391`), 500 ms tooltips + UIA Name/HelpText/AutomationId/ItemStatus (`:517-521, 589`), single Tab stop (`:588`), Left/Right/Home/End/Enter/Space (`:689-706`), right-click `PillCreated` + `PinIdForPill` (`MainShellWindow.SectionChrome.cs:350-353, 404-410`), last-tab memory (`:121-149`), Library launchers (`:389-400`), Settings section crumb sync (`:359-365`).
- **Depth & FX (waves 7 & 10):** sunken tray well (`TrayFloor`, `TrayWellTop` 9 px, `TrayWellLeft` 6 px, `TrayWellFoot`), hue-tinted drop band, pressed-in active fill (`ActivePressLayer`, `ActiveSinkPx`), `DepthSettle` press/release spring, `PressSquish`, hover lift/grow + glyph wiggle (lit pill keeps still), choose `NavGlow.Once` + 18 sparks burst, 9 s idle sheen gated on Full/ambient/visible/attached/active-not-minimized (`SectionTabStrip.Fx.cs:29-341`).
- **Moved note & window ask card:** `ShowMovedNote` (150/75/0 ms fade-in, 3.2 s hold, 300 ms fade-out, Off instant, `SectionTabStrip.cs:234-282`), `together` -> Social Lobby redirect + landing glow (`MainShellWindow.SectionChrome.cs:48-76`), ask-first card with Escape/light-dismiss/panic cleanup (`SectionTabStrip.Help.cs:142-259`, `PanicSurfaces.cs:53`).
- **Section wash, ink, edge & depth fan-out:** `PaintSectionWash`, `PaintSectionInk`, `PaintSectionEdge` (3 px line, 28/16 px glow band thinning under fog, `EdgeParticles` 4×56 px fog + 30 px embers, `SectionEdgeLift` 4×3 px clockwise 12 s lap / Reduced fixed / Off hidden, `InitializeMotionChrome`/`OnMotionChrome`), depth fan-out to `PaintDepthRail`, `PaintDepthHud`, `PaintBannerDepth`, `SettingsTab.PaintDepthHome`, `QuestsTab.PaintDepthQuests`, plus `OnSyncHealthChanged` + `UpdateNavTitle` (`MainShellWindow.SectionChrome.cs:164-337, 486-515`).

*(Out-of-row notes left in the ledger text: `AccountSeed` after-load sync push failure belongs to cloud sync; `BillboardCardHost` `DepthDropDisc` belongs to `ctrl-billboard-card-host` — WPF's `SettingsTabView.Depth.cs` itself only consumes `HomeDepthDropBand` on `AccountStripDrop`, which Avalonia already matches at `SettingsTabView.axaml:1392`.)*

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| ctrl-section-tab-strip | Allow Play's Games (`play`) launcher-door window pill in `CanOpenNavTab` | `ConditioningControlPanel/Services/UI/NavSections.cs:96`; `Controls/NavRail/SectionTabStrip.xaml.cs:102-106,820-824` | `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs:370-374` | `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs`, `Tests/CCP.Avalonia.Tests/PanelDoorLinkShellTests.cs` | ~45 | No |
| ctrl-section-tab-strip | Map `"lab"` to `"playeyes"` in `NavStripTable.PageLabelKey` | `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs:130-138` | `CCP.Core/Services/UI/NavStripTable.cs:98-105` | `CCP.Core/Services/UI/NavStripTable.cs`, `Tests/CCP.Core.Tests/PanelDoorLinkTests.cs` | ~12 | No |

---

#### FREE Candidates (Detailed)

##### 1. Allow Play's Games (`play`) launcher-door window pill in `CanOpenNavTab`

- **Title:** Allow Play's Games (`play`) launcher-door window pill in `CanOpenNavTab`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/UI/NavSections.cs:88-96` (ccp-bugs `#1633`, commit `8e0f2498b0`) defines `W("play", "nav_tab_games")` as a visible `NavTabKind.Window` pill at the end of Play's strip (`["playeyes", "playsessions", "deeper", "play"]`).
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs:102-106, 820-824` renders every non-hidden pill in `NavStripRules.Pills(section)` without filtering out launcher-door window pills.
  - Clicking the pill asks first (`SectionTabStrip.xaml.cs:1136`), then calls `ShowTab("play")` (`MainWindow/MainWindow.SectionChrome.cs:288`), which routes to `PanelDoorLink.Open("games")` (`MainWindow/MainWindow.TabNavigation.cs:268-276`) while leaving the active Play page on screen.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/UI/NavSections.cs:96` already contains `W("play", "nav_tab_games")`, `NavStripTable.Pills(NavSections.Play)` already returns all 4 pills, `IconMap.ForTab("play")` (`CCP.Avalonia/Controls/Icons/IconMap.cs:212`), `nav_help_play` (all 10 language JSONs), `SettingsPaletteIndex` `"tab.play"` (`CCP.Core/Services/SettingsPaletteIndex.cs:514`), and `ShowTab("play")` -> `PanelDoorLink.Open("games")` (`CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:152-158`) are all already in place.
  - However, `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs:370-374` (`CanOpenNavTab`) gates `NavTabKind.Window` exclusively to `"justdrop"`:
    ```csharp
    : tab.Kind == NavTabKind.Window
        ? tab.Key == "justdrop" && Services.JustDrop.JustDropService.DoorAvailable
    ```
    Because `docs/avalonia-main-sync-20261124.html:77` marked `#1633` as `ported-by-merge`, no PR updated `CanOpenNavTab`. In the live `MainShellWindow`, Play's strip silently drops `"play"` (and `Tests/CCP.Avalonia.Tests/PanelDoorLinkShellTests.cs:112-122` still asserts the pre-#1633 3-pill strip `["playeyes", "playsessions", "deeper"]`). Even open PR `#5674` explicitly avoided touching `CanOpenNavTab` (testing the Games pill only on a standalone `SectionTabStrip`).
- **Exact Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs` (add `|| NavSections.LauncherDoorFor(tab.Key) != null` to the `NavTabKind.Window` branch of `CanOpenNavTab`)
  - `Tests/CCP.Avalonia.Tests/PanelDoorLinkShellTests.cs` (update `LabLandsOnPlayEyesAndThePlayStripHasNoGamesPill` to expect `["playeyes", "playsessions", "deeper", "play"]` and add a headless shell test asserting clicking `"play"` opens the ask-first confirmation, "Not now" opens nothing, and "Open it" calls `PanelDoorLink.OpenLauncherDoor("games")` while keeping `"playeyes"` active)
- **Estimate (changed lines incl. test):** ~45 lines (1-line production change + ~40-line headless shell test update/addition; red-green TDD against `MainShellWindow.ShowTab("playeyes")` -> `PageStrip.PillKeys` and click confirm flow).
- **Safety-adjacent:** No (Lockdown enforcement in `PanelDoorLink.Open` is already in place; the Lockdown refusal UX for clicking `"play"` under Lockdown is separately taken by open PR `#5674`).

##### 2. Map `"lab"` to `"playeyes"` in `NavStripTable.PageLabelKey`

- **Title:** Map `"lab"` to `"playeyes"` in `NavStripTable.PageLabelKey`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs:130-138` maps `"lab"` -> `"playeyes"` so `PageLabelKey("lab")` returns `"nav_tab_eyes"` (`"Eyes"`), matching declutter wave 2 where `"lab"` lands on Play > Eyes rather than Games (pinned by `Tests/ConditioningControlPanel.Tests/PanelDoorLinkTests.cs:190`).
- **What Avalonia/Core does (`agy/base`):**
  - `CCP.Core/Services/UI/NavStripTable.cs:98-105` (line 101) still maps `"lab"` -> `"play"`, returning `"nav_tab_games"` (`"Games"`):
    ```csharp
    var key = tab.ToLowerInvariant() == "lab" ? "play" : tab.ToLowerInvariant();
    ```
  - This is a leftover from before Avalonia landed declutter wave 2. On `agy/base`, `NavStripTable.ActivePill("lab")` (`NavStripTable.cs:88`) and `MainShellWindow.TabNavigation.cs:161` already map `"lab"` -> `"playeyes"`. Calling `NavStripTable.PageLabelKey("lab")`, `SectionTabStrip.Show("play", "lab")`, or `UpdateNavTitle("play", "lab", null)` therefore shows `"Games"` in the breadcrumb/title while lighting the `"Eyes"` pill.
- **Exact Avalonia/Core files to change:**
  - `CCP.Core/Services/UI/NavStripTable.cs` (line 101: `"play"` -> `"playeyes"`)
  - `Tests/CCP.Core.Tests/PanelDoorLinkTests.cs` (add failing-first assertion `Assert.Equal("nav_tab_eyes", NavStripTable.PageLabelKey("lab"))` and `"LAB"`)
- **Estimate (changed lines incl. test):** ~12 lines (1-line Core fix + ~10-line unit test).
- **Safety-adjacent:** No.

---

#### TAKEN Gaps (Open PRs Checked Across All 558 PRs)

1. **TAKEN (#5674) — Lockdown refusal UX for Games pill & launcher doors (`ccp-bugs #1701`, safety-adjacent: Lockdown)**
   - **WPF (`origin/main`):** `SectionTabStrip.xaml.cs:1136` skips `AskBeforeOpening` when `PanelDoorLink.RefusedNow(tab.Key)` is true; `MainWindow.TabNavigation.cs:137-141, 273-274` posts unbudgeted `ShowDoorLockedNote()` with `Loc.Get(PanelDoorLink.LockdownLineKey)`.
   - **Avalonia (`agy/base`):** `SectionTabStrip.cs:567` omits `!PanelDoorLink.RefusedNow(tab.Key)`; `MainShellWindow.TabNavigation.cs:155-156` posts budgeted `ShowGamesMovedNote` only for `Games`.
   - **PR evidence:** `#5674` (`avalonia-port/cloud-r72-s19-games-pill-lockdown` -> `sync/73-linux`): diff adds `&& !PanelDoorLink.RefusedNow(tab.Key)` to `SectionTabStrip.cs:567`, replaces `ShowGamesMovedNote` in `MainShellWindow.TabNavigation.cs:155` with `PageStrip?.ShowMovedNote(Loc.Get(PanelDoorLink.LockdownLineKey))`, adds `StopNoteForPanic()` wired in `PanicSurfaces.cs:53`, and adds tests in `PanelDoorLinkShellTests.cs` and `WindowConfirmationParityTests.cs`.

2. **TAKEN (#5674) — Open-page language switch relabeling (`SectionTabStrip.Relabel` + `MainShellWindow.RelabelSectionChrome`)**
   - **WPF (`origin/main`):** `SectionTabStrip.xaml.cs:664-669` (`Relabel()` clears `_section` and `_crumbKey` so no crumb crossfade runs), `MainWindow.SectionChrome.cs:144-160, 246-247` (`RelabelSectionChrome` on `LanguageChanged` refreshes strip and window title including Settings section label).
   - **Avalonia (`agy/base`):** `SectionTabStrip.cs:285-290` (`Rebuild()` leaves `_crumbKey` intact so language switches crossfade); `MainShellWindow.axaml.cs:100-105` only calls `OnSyncHealthChanged` on `LanguageChanged` when `_syncIssueTitle` is true (leaving `Title` in the old language normally, and passing stale `_navTitleParts.Page` for Settings).
   - **PR evidence:** `#5674`: diff adds `SectionTabStrip.Relabel()`, calls it from `Rebuild()`, guards `OnLanguageChanged` with `IsAttachedToVisualTree(this)`, adds `MainShellWindow.RelabelSectionChrome()` subscribed to `LanguageChanged` in `WireSectionStrip()` (unsubscribed on `Closed`), and adds `Tests/CCP.Avalonia.Tests/OpenPageRelabelTests.cs`.

3. **TAKEN (#5367) — `PanelDoorLink.OpenLauncherDoor` hook in `MainShellWindow.SectionChrome.cs`**
   - **WPF (`origin/main`):** `MainWindow.xaml.cs:257` wires `PanelDoorLink.OpenLauncherDoor`.
   - **Avalonia (`agy/base`):** `MainShellWindow.SectionChrome.cs:106-112` wires only `IsLockedDown` and `Fallback`.
   - **PR evidence:** `#5367` (`avalonia-port/s73-launcher-doors` -> `sync/73-linux`): diff wires `PanelDoorLink.OpenLauncherDoor` to `LauncherWindow.ShowDoor` in `MainShellWindow.SectionChrome.cs:106`.

4. **TAKEN (#5870) — Rebound camera chord priority over `Ctrl+K` palette shortcut**
   - **WPF (`origin/main`):** `MainWindow.TabNavigation.cs:1115`.
   - **Avalonia (`agy/base`):** `MainShellWindow.SectionChrome.cs:421-426` intercepts every `Ctrl+K`.
   - **PR evidence:** `#5870` (`avalonia-port/cloud-r72-s12-shell-tab-navigation-1` -> `port/7.2`): diff adds `if (CameraChord() == (ChordMods.Ctrl, "K")) return;` in `InitializePaletteShortcut()`.

---

#### Skipped (Owner Areas)

None in `ctrl-section-tab-strip`.

---

### 5. `feat-flash`


- **Row ID**: `feat-flash`
- **Ledger status**: `stub`
- **WPF spec audited**: `origin/main` @ `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel/`) — verified against `agy/base` copy (`FlashFeatureControl.xaml` and `FlashFeatureControl.Deck.cs` identical; `FlashFeatureControl.xaml.cs:189` differs only by inlining `shatterOn && ownsMotion` vs `FlashShatter.DecidesClick`).
- **Avalonia head audited**: `agy/base` @ `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel/`)
- **Open PRs checked**: All 558 open PRs via `/home/antigravity/scout-cache/check_prs.py` (`by-file`, `search`, `files`, `diff`).

---

#### Summary Counts

| Category | Count |
|---|---:|
| **FREE gaps (standalone candidates <= 300 lines)** | **13** (11 distinct gaps; 2 shared-UI gaps split into 2 parts each) |
| **TAKEN by open PRs** | **4** (3 fully covered + 1 foundation PR) |
| **Skipped (Owner Areas)** | **1** (`Super` / Flicker Deck & Whirlpool) |

---

#### Already Ported on `agy/base` (Verified Present)

To avoid false positives, the following WPF `feat-flash` behaviours were verified present on `agy/base`:
- Settings round-trip, cloud settings rebind (`CurrentReplaced`), live enable/disable via `CoreEngine.ApplyLive`, `RefreshSchedule`, `SimultaneousImagesRandom`/`SimultaneousImagesMin`, `HydraLimit`, `FlashClickable`, `FlashStayUntilPopped`, `FlashExitStyle` (and `#1386` Shatter-owns-click note), `CorruptionMode`, `HydraLinkedTiming`, `FlashGlowEnabled`, `FlashSolidMode`, `FlashAvoidCenter`/`FlashCenterExclusionPercent`, `FlashMotionStyle` (`Still`/`DriftBounce`/`Pendulum`/`Mix`), `FlashDriftSpeed`, `FlashRoundedCorners`, `FlashDraggable`, `FlashShatterEnabled`, `JackpotRemixEnabled`, `RowGetFlashesV2`, `GrantsChanged` rebuild, mod-aware plates (`ModArt.BindFeaturePlates`).
- Ambient scheduling (`CoreFlash.cs`), DND guard (`DndGuard.ShouldSuppressFlashes`), Discord activity (`SetFlashActivity`/`SetIdleActivity`), display-change suppression (`DisplayChangeCoordinator.SpawnsSuppressed`).
- Local `ShuffleBag` (`DiskBag`), content-pack pool (`PackMediaPool`), remote Scrolller pool + 8-slot `FlashClipPlayer` (with eviction, retry, shatter/glitch frame copy), `ScrolllerCreditBadge` (hidden before exit), animated GIF/WebP frame clock + `FlashGifSpeedMultiplier` + `GentleVisuals`.
- Normal-burst flash audio (`VoicePool`, `PlayFlashVoice`, ref-counted `CoreAudio.Duck`/`Unduck`, `MarkWhisperAudio`, `AvatarTubeWindow.Live?.ShowFlashVoice`), sound-length lifetime (`BurstLifetime`).
- Click/tap/drag/fling, Hydra spawning + linked/independent timing + XP scaling, Lucky Flash 10x roll/chime/toast/pulsing gold glow + `PerkEffectsRules.ShowsVisuals`, Sparkle Boost glow, `FlashShatter`, `FlashExit` (Pop/TvOff/Spiral/Melt/Glitch/None/Gentle), `ApplyLuminance` + `FlashDecayVibeAsync` + `FlashClickVibeAsync`, `GazeFocus` dwell pop & linger boost, solid-mode click-through & `SharedOverlayHost` passive hosting, `AvatarTubeWindow.Reactions.cs` `FlashClicked` phrase reaction, `ProfileBubble`/`MemorySignalWriter`/`SessionLog`/`MediaHistory`/`Achievements`/`Quests`/`BarkHead`/`RemoteScreenFeed` hooks, and panic/close teardown (`PanicSurfaces.cs:159`, `App.axaml.cs:1789-1796`).

---

#### Skipped (Owner Areas)

1. **Super (`FlickerDeck` & `Whirlpool`)** — Owner area: `Super`.
   - WPF: `ConditioningControlPanel/Features/FlashFeatureControl.xaml:472-518` (`SuperBox`, `DeckRows`, `LookRow`), `Features/FlashFeatureControl.Deck.cs`, `Services/Flash/FlashService.cs:2716-3055` (`AttachDeck`, `HookStage`, `OnStageBlast`, `OnStageSwept`, `PoolAte`, `DeckPress`, prefetch/swap).
   - Avalonia already carries `SuperBoxMain.Body = SuperPageRows.Deck()`, `FlashOverlay.Deck.cs`, `FlashOverlayWindow.Deck.cs`, and `FlashOverlay.Stage.cs`; skipped per owner-area rules. *(Note: `FlashOverlay.Deck.cs:60` currently passes `isNatasha: false` into `FlickerDeck.Applies`; Candidate 1 below avoids modifying Super files directly unless coordinated with the Super owner.)*

---

#### TAKEN by Open PRs (Verified via Diff Evidence)

1. **Avatar pre-announcement (`FlashAboutToDisplay` -> `FlashPre` phrase before 1 s lead)** — **TAKEN by #5997** (re-cut of **#5724**).
   - *WPF*: `ConditioningControlPanel/Services/Flash/FlashService.cs:315, 998, 1089`; `AvatarTube/AvatarTubeWindow.Reactions.cs:422-435`.
   - *Diff evidence (`#5997`)*: Adds `FlashOverlay.AboutToDisplay`, `FlashOverlay.Stopped`, and `FlashOverlay.Announce(generation)` in `CCP.Avalonia/Views/Overlays/FlashOverlay.cs` and `FlashOverlay.Remix.cs`; wires `OnFlashAboutToDisplay` (`_flashCounter++`, skips when `FlashAudioEnabled`, speaks `FlashPre` on `_flashCounter % 4 == 1`, cancels `SpeechSource.FlashPre` on `FlashOverlay.Stopped` / panic) in `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Reactions.cs` and `AvatarTubeWindow.Panic.cs`, with headless tests (`FlashPreAnnouncesAndPanicCancels`, `FlashStopCutsAnActivePrePhrase`, etc.).
2. **Decode cap by performance tier & `ImageScale` (`ComputeDecodeMaxDim`), 4096×4096 source guard, and 2-permit off-thread decode gate** — **TAKEN by #5977**.
   - *WPF*: `ConditioningControlPanel/Services/Flash/FlashService.cs:1489-1495` (`ComputeDecodeMaxDim`); `Services/Media/AnimatedWebp.cs:71` (2-permit gate & 4096×4096 guard).
   - *Diff evidence (`#5977`)*: Adds `FlashOverlay.ComputeDecodeMaxDim(AppSettings)` delegating to `FlashFrames.ComputeDecodeMaxDim(CurrentTier, s.ImageScale)`, `LoadPicturesOffThreadAsync` with 2-permit decode gate and source guard in `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `FlashOverlay.Deck.cs`, `SpiralOverlay.cs`, and `CCP.Core/Services/Media/FlashFrames.cs`, with tests in `FlashDecodeBudgetTests.cs` and `FlashFramesTests.cs`.
3. **EMI Desk empty-library announcement (`noMediaYet` / `EmiOffers.AnnounceEmptyLibrary()`) on empty flash pool** — **TAKEN by #5276**.
   - *WPF*: `ConditioningControlPanel/Services/Flash/FlashService.cs:983`.
   - *Diff evidence (`#5276`)*: Adds `Windows.EmiDesk.EmiOffers.AnnounceEmptyLibrary();` in `CCP.Avalonia/Views/Overlays/FlashOverlay.cs` right after `Platform.RemoteMediaOffer.Offer("flashes");`, plus tests in `EmiDeskSummonBeatsTests.cs`.
4. **Live preview foundation (`IPreviewScene`, `PreviewDesktop`, `PreviewDriver`, `PreviewPictures`)** — **Foundation TAKEN by #5794** (`s20-preview-host`).
   - *Diff evidence (`#5794`)*: Adds `CCP.Avalonia/Controls/Preview/{IPreviewScene,PreviewDesktop,PreviewDriver,PreviewPictures}.cs` and `PreviewFoundationTests.cs`. Note that `#5800` is docs-only (`docs/avalonia-main-sync-20261125.html`); the `EffectPreview` host control and `FlashPreviewScene` + `FlashFeatureControl.axaml` side-card wiring remain **FREE** (see Candidates 11a & 11b below).

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---:|---|
| feat-flash | Natasha's favourite on flashes: red roll, blinking halo, 4 s dodge ring, fling dodge, and Chaster booking | `ConditioningControlPanel/Services/Flash/FlashService.cs:725-744,1878-1936,1989,2042-2047,2171,3158-3234` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:369-410`; `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:187-201,509-546` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs` | ~220 | Yes (Chaster: +5:00 lock add on ring expiry; idle/clickable/Stop/panic gates) |
| feat-flash | Jackpot Remix burst parity: flash voice/ducking/sound-length lifetime, decay haptic, solid-mode click gate, perk-visuals gate, remote feed | `ConditioningControlPanel/Services/Flash/FlashService.cs:1089-1111,1537-1568,1782,1903-1905,2150-2151` | `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs:67,91-107` | `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs`, `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs` | ~95 | Yes (audio duck: plays flash voice & ref-counted duck/unduck; solid-mode click-through) |
| feat-flash | Live Opacity/Fade ramp & clean fade-out on `FlashOverlayWindow` (fix mid-fade-in `Expire()` race & live slider/GentleVisuals updates) | `ConditioningControlPanel/Services/Flash/FlashService.cs:3496-3502,3555-3647` | `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:142-147,659-685` | `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashFadeRampTests.cs` | ~130 | Yes (GentleVisuals photosensitive fade floor & smooth ramp reversal) |
| feat-flash | Bubble-delivered & specific-image flash (`TriggerOnceWithImage`, `FlashDelivery` fly-out, and `#1716` motion) | `ConditioningControlPanel/Services/Flash/FlashService.cs:787-882,1731,1879,2079-2080,2157,3614-3618`; `Services/Flash/FlashDelivery.cs:8-27`; `Services/Chaos/EffectPayload.cs:104-108` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157`; `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:113-116` | `CCP.Core/Services/Flash/FlashDelivery.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs`, `Tests/CCP.Core.Tests/FlashDeliveryTests.cs`, `Tests/CCP.Avalonia.Tests/FlashBubbleDeliveryTests.cs` | ~260 | No |
| feat-flash | Authored Back Room `FlashBurst` (`FlashBurstLook`: opacity override, custom stagger, peripheral placement, PreviewV2 drift, distinct source draw) | `ConditioningControlPanel/Services/Flash/FlashService.cs:37,1014-1025,1611-1631,1737,1781-1782,1797,2073-2076,3885-3893`; `Services/BackRoom/BackRoomFxServices.cs:125-134` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157,364-410,969-1008`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:73` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/BackRoomFlashBurstTests.cs` | ~190 | No |
| feat-flash | `CoreFlash` `#1377` disabled-recheck (`FlashScheduleRule`) and `ReloadAssets` voice-queue/bag reset | `ConditioningControlPanel/Services/Flash/FlashScheduleRule.cs:13-34`; `Services/Flash/FlashService.cs:525-531,884-896,915-946` | `CCP.Core/CoreFlash.cs:98-103`; `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:784` | `CCP.Core/CoreFlash.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Core.Tests/CoreFlashScheduleTests.cs`, `Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs` | ~85 | No |
| feat-flash | EMI Desk flash lifecycle moments (`flashesStarted`, `flashesStopped` with `minutes`, `firstFlashEver`) | `ConditioningControlPanel/Services/Flash/FlashService.cs:509-521,533,553,588-589,2218-2223` | `CCP.Core/CoreFlash.cs:59-90`; `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:499-510,792-818` | `CCP.Core/CoreFlash.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Avalonia.Tests/FlashEmiMomentsTests.cs` | ~95 | No |
| feat-flash | Decoded image LRU cache (50 entries / 200 MB) and warn-once per-path decode failure logging in `FlashOverlay` | `ConditioningControlPanel/Services/Flash/FlashService.cs:287-297,582,894,1204-1219,1316-1376,5244-5252` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:771-784,969-1037`; `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:609-651` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Avalonia.Tests/FlashDecodeCacheTests.cs` | ~210 | No |
| feat-flash | `FlashFeatureControl` Readable Rows (`RowLabel`, `RowValue`, `RowHue.TintSliders`) and `badge_extra` pill rename | `ConditioningControlPanel/Features/FlashFeatureControl.xaml:10,15,79-284,302,319-412,429-465`; `Features/FeatureCard.xaml.cs:187` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:24,78-263,278,289-410`; `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs:234` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs` | ~180 | No |
| feat-flash | Studio `OptionSection` foldable-group control (Part 1/2, shared Studio prerequisite) | `ConditioningControlPanel/Features/OptionSection.cs:1-563` | Absent under `CCP.Avalonia/Views/Features/` (setting persisted on `AppSettings.cs:10884` only) | `CCP.Avalonia/Views/Features/OptionSection.cs`, `Tests/CCP.Avalonia.Tests/OptionSectionTests.cs` | ~260 | No |
| feat-flash | Wrap `FlashFeatureControl` option groups in `OptionSection` (`flash.basics`, `flash.clicking`, `flash.extras`, `flash.gaze`) (Part 2/2) | `ConditioningControlPanel/Features/FlashFeatureControl.xaml:78,157,227,428` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:76-264,370-411` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs` | ~80 | No |
| feat-flash | Live preview `EffectPreview` side-card host control (Part 1/2, atop open PR #5794) | `ConditioningControlPanel/Controls/Preview/EffectPreview.cs:1-538` | Absent under `CCP.Avalonia/Controls/Preview/` (foundation only in open PR #5794) | `CCP.Avalonia/Controls/Preview/EffectPreview.cs`, `Tests/CCP.Avalonia.Tests/EffectPreviewTests.cs` | ~260 | No |
| feat-flash | `FlashPreviewScene` and `FlashFeatureControl` live side preview card wiring (Part 2/2, atop Part 1/2 & #5794) | `ConditioningControlPanel/Controls/Preview/Scenes/FlashPreviewScene.cs:1-391`; `Features/FlashFeatureControl.xaml:521-532` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:419-432` (static `SideArt` image) | `CCP.Avalonia/Controls/Preview/Scenes/FlashPreviewScene.cs`, `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashPreviewSceneTests.cs` | ~280 | No |

---

#### Detailed FREE Candidate Specs

##### 1. Natasha's favourite on flashes: red roll, blinking halo, 4 s dodge ring, fling dodge, and Chaster booking
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:1878-1890`: Rolls `natasha` when `hydraGeneration == 0 && !imageData.RemixMirror && !imageData.PreviewV2 && imageData.BubbleOriginPx == null && NatashasFavourite.FlashMayRoll(settings.ChasterFlashDodge, window.IsClickable, ActivityTracker.GetIdleSeconds()) && App.Chaster?.CanBook(NatashasFavourite.EventId) == true && NatashasFavourite.Roll(_random)`. Sets `window.IsNatasha`, `window.NatashaDodgeUntilMs = Environment.TickCount64 + NatashasFavourite.DodgeMs`, and `window.BoostLifetime(NatashasFavourite.DodgeMinLifetimeMs)` so short flashes cannot expire early under the ring.
  - `FlashService.cs:725-744, 1890, 1903-1936, 1989`: Draws Natasha's thin red halo (independent of `PerkEffects` Off and `FlashGlowEnabled`, gated only by `PerformanceProfile.AllowGlow`) and runs the two-pulse red blink (`NatashaBlink` / `NatashasFavourite.WashAlphaAt`, unless lucky gold wins).
  - `FlashService.cs:2042-2047, 3205-3234` (`Services/Compositor/FlashLayer.cs:745-798`): Shows a 34 DIP draining red dodge ring in the top-right corner over `NatashasFavourite.DodgeMs` (4000 ms).
  - `FlashService.cs:3158-3167`: On `FlashDragOutcome.Fling` while `window.IsNatasha && !window.NatashaDodged && !window.IsFadingOut`, marks `NatashaDodged = true`, hides the ring, expands bounds 3× (`BoundsX -= BoundsW`, `BoundsY -= BoundsH`, `BoundsW *= 3`, `BoundsH *= 3`) so it flies off screen, and expires it in 700 ms without booking.
  - `FlashService.cs:2171, 3176-3200`: `StartNatashaDodge` fires at `NatashaDodgeUntilMs`, hides the ring, checks `NatashasFavourite.DodgeBooks(up, window.NatashaDodged)`, and books `App.Chaster?.NoteAt("natasha", centerPx, unprompted: true)`.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:374` hardcodes `natasha: false` into `FlashFxRules.ResolveGlow`; `FlashOverlay.Remix.cs:92` also hardcodes `natasha: false`.
  - `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:187-201` only handles `FlashDragOutcome.Tap`; there is no `IsNatasha`, `NatashaDodged`, red halo blink, dodge ring, fling dodge, or Chaster dodge timer.
  - All Core rules and platform seams already exist: `CCP.Core/Services/Chaster/NatashasFavourite.cs`, `CCP.Core/Services/Flash/FlashFxRules.cs:48`, `CCP.Avalonia/Platform/DesktopIdle.cs:19-43` (`DesktopIdle.LastSeconds()`), `CCP.Avalonia/Platform/ChasterHead.cs:26` (`ChasterHead.Service`).
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`
  - `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs`
- **Estimate**: ~220 lines (implementation ~120 lines + headless TDD suite ~100 lines: roll gates, min-lifetime boost, red halo + blink under PerkEffects Off, click/gaze/Stop/panic cancel booking, fling dodge opens bounds and skips booking, unclicked expiry books `NoteAt("natasha", centerPx, unprompted: true)`).
- **Safety-adjacent**: **Yes** (Chaster — books +5:00 on lock; must strictly obey idle-away guard, clickable gate, and Stop/panic cancellation).

##### 2. Jackpot Remix burst parity: flash voice/ducking/sound-length lifetime, decay haptic, solid-mode click gate, perk-visuals gate, remote feed
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:1089-1111`: `TryShowRemixAsync` runs the 1 s pre-display delay, draws `GetNextSound()`, and routes all monitor copies through `ShowImages(...)` -> `SpawnFlashWindow(...)`, giving remixes flash voice + audio ducking + sound-length lifetime (`:1537-1568`), `FlashDecayVibeAsync()` when `!suppressHaptic` (`:2085-2086, 2112-2113, 2150-2151`), `MouseClickable(settings.FlashClickable, useHost)` (`:1782`), `App.PerkEffectsShown` glow gating (`:1903-1905`), and `RemoteScreenFeed` display notification.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs:67`: Only calls `await Task.Delay(1000)` — skips `VoiceAfterLead`, `BurstLifetime`, flash voice playback, audio ducking, and `AvatarTubeWindow.Live?.ShowFlashVoice`.
  - `FlashOverlay.Remix.cs:91-92`: Passes lucky & sparkle flags to `FlashFxRules.ResolveGlow` without gating by `PerkEffectsRules.ShowsVisuals(s.PerkEffects)` (unlike `FlashOverlay.cs:372-374`).
  - `FlashOverlay.Remix.cs:98`: Passes raw `s.FlashClickable` instead of `MouseClickable(s, s.FlashClickable)`, bypassing solid-mode click-through.
  - `FlashOverlay.Remix.cs:99`: Calls `ApplyLuminance(...)` only, omitting `_ = CoreHaptics.Service?.FlashDecayVibeAsync()`.
  - `FlashOverlay.Remix.cs:104-107`: Omits `RemoteScreenFeed.Flash(false)`.
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs`
  - `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs`
- **Estimate**: ~95 lines (reuses existing `VoiceAfterLead`, `BurstLifetime`, `MouseClickable`, `PerkEffectsRules.ShowsVisuals`, `CoreHaptics.Service?.FlashDecayVibeAsync()` — ~25 impl lines + ~70 test lines). *(Coordinate merge with open PR #5997 around line 67.)*
- **Safety-adjacent**: **Yes** (audio duck — plays flash voice with ref-counted `CoreAudio.Duck`/`Unduck` and honours solid-mode click-through).

##### 3. Live Opacity/Fade ramp & clean fade-out on `FlashOverlayWindow`
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:3496-3502, 3555-3647`: `Heartbeat_Tick` advances each flash's alpha on real delta time toward `showThisWindow ? maxAlpha : 0`, reading `FlashOpacity`, `FadeDuration`, and `GentleVisuals.On` live every frame, quantising writes by `1/32` (`ShouldWriteAlpha`), and smoothly reversing from the current alpha when expiry hits (even mid-fade-in).
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:467-485` (`ShowHosted`) already uses a continuous live-reading delta-time tick.
  - `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:142-147, 659-685` (`Run` / `Expire` / `Fade`) instead schedules up to 32 uncancelled `DispatcherTimer.RunOnce` closures with `_alpha`/`_fade` frozen at spawn: live `FlashOpacity`/`FadeDuration`/`GentleVisuals` edits have no effect, and `Expire()` during fade-in starts from `_alpha` instead of `DisplayedAlpha` while remaining fade-in timers keep firing and jumping opacity upward.
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`
  - `Tests/CCP.Avalonia.Tests/FlashFadeRampTests.cs`
- **Estimate**: ~130 lines (replace `Fade` fan-out with one cancellable 16 ms `DispatcherTimer` on `FlashOverlay.Clock` with `1/32` quantised compositor writes ~55 lines + headless tests ~75 lines).
- **Safety-adjacent**: **Yes** (GentleVisuals photosensitive fade floor — eliminates mid-fade opacity jumps and honours live GentleVisuals toggle).

##### 4. Bubble-delivered & specific-image flash (`TriggerOnceWithImage`, `FlashDelivery` fly-out, and `#1716` motion)
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:787-882`: `TriggerFlashOnceWithImage` displays a pinned image (falling back to random when null/missing unless `bubbleOrigin != null`), centers it on `bubbleOrigin` clamped to the containing monitor, tags `BubbleOriginPx`/`BubbleDiameterPx`, and loads `amount - 1` additional burst pictures.
  - `ConditioningControlPanel/Services/Flash/FlashDelivery.cs:8-27`, `Services/Compositor/FlashLayer.cs:416-427, 488, 553`, `FlashService.cs:1731, 1879, 2079-2080, 2157, 3614-3618`: Animates the delivered picture flying out from the popped bubble (`0.32 s` cubic ease-out, `0.18 s` fade on Reduced motion, instant on Off), skips overlap re-roll and Natasha roll, rolls normal flash motion (substituting `DriftBounce` for `Pendulum` so landing never jumps — `#1716`), and starts motion after delivery completes.
  - `ConditioningControlPanel/Services/Chaos/EffectPayload.cs:104-108`: `FlashPayload.Fire()` routes pictured bubble pops through `TriggerFlashOnceWithImage`. *(Tracked in `docs/avalonia-main-sync-20261125.html:86` as `s20-flash-bubble-motion`, 0 open PRs.)*
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157` has no `TriggerOnceWithImage` or bubble-delivery fly-out; `CCP.Core` has no `FlashDelivery`.
  - `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:113-116` always calls `FlashOverlay.TriggerOnce(...)` ignoring `ImagePath`/`OriginPx`.
- **Exact Avalonia/Core files to change**:
  - `CCP.Core/Services/Flash/FlashDelivery.cs`
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`
  - `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs`
  - `Tests/CCP.Core.Tests/FlashDeliveryTests.cs`
  - `Tests/CCP.Avalonia.Tests/FlashBubbleDeliveryTests.cs`
- **Estimate**: ~260 lines (pure Core helper + tests ~80 lines; Avalonia overlay/window/host + headless tests ~180 lines).
- **Safety-adjacent**: No.

##### 5. Authored Back Room `FlashBurst` (`FlashBurstLook`: opacity override, custom stagger, peripheral placement, PreviewV2 drift, distinct source draw)
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:37, 1014-1025, 1611-1631, 1737, 1781-1782, 1797, 2073-2076, 3885-3893` & `Services/BackRoom/BackRoomFxServices.cs:125-134`: `FlashBurstLook(Opacity, StaggerMs, Peripheral, PreviewV2)` draws a distinct-source fixed candidate pool (no repeated picture in one burst), overrides alpha & stagger, places peripheral bursts in perimeter bands (`PickPeripheralPoint`, portrait/landscape 21%/79% or 23%/77%), forces `PreviewV2` clickable with `DriftBounce` motion (while excluding Natasha), and runs at `BackRoomFxPlan.FlashSize` with `suppressHaptic: true`.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:73` is an empty no-op stub: `public void FlashBurst(int amount, double opacity, int gapMs) { }`.
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157` has no `FlashBurstLook` parameter or peripheral placement.
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`
  - `Tests/CCP.Avalonia.Tests/BackRoomFlashBurstTests.cs`
- **Estimate**: ~190 lines (implementation ~100 lines + headless tests ~90 lines). *(Orthogonal to open PR #5857 which only modifies breakout URL resolution in `BackRoomFlashBridge.cs`.)*
- **Safety-adjacent**: No.

##### 6. `CoreFlash` `#1377` disabled-recheck (`FlashScheduleRule`) and `ReloadAssets` voice-queue/bag reset
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashScheduleRule.cs:13-34` & `Services/Flash/FlashService.cs:525-531, 915-946`: Keeps a 5 s `DisabledRecheck` timer armed while `_isRunning && !FlashEnabled`, so enabling `FlashEnabled` mid-run via presets, sessions, or remote settings resumes flashes without requiring another `Start()`.
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:884-896`: `LoadAssets()` resets `_soundQueue` (and image lists/caches) so newly added voice clips enter rotation immediately after Assets Refresh or a folder/mod switch.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Core/CoreFlash.cs:98-103`: `ArmLocked()` returns early without arming `_timer` when `!CoreSettings.Current.FlashEnabled`, leaving the schedule dead if `FlashEnabled` flips on without calling `CoreFlash.Start()`.
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:784`: `ReloadAssets()` only calls `PackImages.CleanupTemps()`, leaving `VoiceQueue` and `DiskBag` stale until drained.
- **Exact Avalonia/Core files to change**:
  - `CCP.Core/CoreFlash.cs`
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`
  - `Tests/CCP.Core.Tests/CoreFlashScheduleTests.cs`
  - `Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs`
- **Estimate**: ~85 lines (implementation ~20 lines + tests ~65 lines).
- **Safety-adjacent**: No.

##### 7. EMI Desk flash lifecycle moments (`flashesStarted`, `flashesStopped` with `minutes`, `firstFlashEver`)
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:509-521, 533, 553, 588-589`: Records `_runStartedUtc` on `Start()`, fires `App.EmiDesk?.Fire("flashesStarted", null)`, and on `Stop()` fires `App.EmiDesk?.Fire("flashesStopped", new { minutes = RunMinutes })`.
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:2218-2223`: Fires `App.EmiDesk?.Fire("firstFlashEver", null)` right after `App.Achievements?.TrackFlashImage()` when `TotalFlashImages == 1`.
  - *(Note: `noMediaYet` at `FlashService.cs:983` is TAKEN by open PR #5276 and excluded here.)*
- **What Avalonia does (`agy/base`)**:
  - `CCP.Core/CoreFlash.cs:59-90` and `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:499-510, 792-818` fire none of these three EMI moments, even though `EmiDeskService.Instance.Fire(...)` is wired for video (`firstVideoEver` in `MandatoryVideoOverlay.cs:222`) and subliminals (`SubliminalWhisperShow.cs:111`).
- **Exact Avalonia/Core files to change**:
  - `CCP.Core/CoreFlash.cs`
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`
  - `Tests/CCP.Avalonia.Tests/FlashEmiMomentsTests.cs`
- **Estimate**: ~95 lines (implementation ~30 lines + headless tests ~65 lines).
- **Safety-adjacent**: No.

##### 8. Decoded image LRU cache (50 entries / 200 MB) and warn-once per-path decode failure logging in `FlashOverlay`
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/Flash/FlashService.cs:287-297, 582, 894, 1204-1219, 1316-1376, 5244-5252`: Caches decoded images in an LRU cache (max 50 entries, 200 MB) keyed by path/URL with `decodeMax` reuse (serves smaller or uncapped requests, re-decodes when a larger cap is requested), clears it on `Stop()` and `LoadAssets()`, and warns once per broken path via `_warnedDecodePaths` (subsequent failures at Debug).
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:771-784, 969-1037` re-opens and re-decodes every static and animated file from disk on every burst, and logs all decode failures only at Debug (`:1005`). *(Open PR #5977 adds tier/scale cap, 4096×4096 guard, and 2-permit gate, but no decode cache.)*
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Overlays/FlashOverlay.cs` (small ref-counted LRU cache reusing `FlashOverlayWindow(..., ownsPicture: false)` and releasing evicted entries once unreferenced; cleared on `CloseAll` and `ReloadAssets`; `_warnedDecodePaths` warn-once logging)
  - `Tests/CCP.Avalonia.Tests/FlashDecodeCacheTests.cs`
- **Estimate**: ~210 lines (implementation ~120 lines + headless tests ~90 lines).
- **Safety-adjacent**: No.

##### 9. `FlashFeatureControl` Readable Rows (`RowLabel`, `RowValue`, `RowHue.TintSliders`) and `badge_extra` pill rename
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Features/FlashFeatureControl.xaml:10, 15, 79-284, 319-412, 429-465`: Sets `rows:RowHue.TintSliders="True"` and `Grid.IsSharedSizeScope="True"`, replaces raw `TextBlock`s with `rows:RowLabel` (with `Emblem`, `Subject`, `Value`, `IsOn`) and `rows:RowValue` (with localized `Unit` strings `row_unit_an_hour`, `row_unit_each_time`, `row_unit_at_least`, `row_unit_at_once`).
  - `FlashFeatureControl.xaml:302` & `Features/FeatureCard.xaml.cs:187`: Labels the champagne extra-flashes pill with `{loc:Str badge_extra}` ("extra") instead of `badge_v2` ("v2").
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Controls/Rows/{RowLabel,RowValue,OptionEmblem,RowHue}.cs` and `CCP.Core/Localization/Languages/en.json:7615` (`badge_extra`) already exist on `agy/base`.
  - `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:78-263, 278, 289-410` and `FlashFeatureControl.axaml.cs:234` still use bare `TextBlock`s without emblems/units and still render `badge_v2`.
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`
  - `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs`
- **Estimate**: ~180 lines (AXAML + 1-line `badge_extra` swap ~120 lines + headless render/binding tests ~60 lines).
- **Safety-adjacent**: No.

##### 10a & 10b. Studio `OptionSection` foldable groups (Split into 2 standalone parts <= 300 lines)
- **Part 1/2 — Shared `OptionSection` control**:
  - *WPF*: `ConditioningControlPanel/Features/OptionSection.cs:1-563` (foldable option group keyed by `Key`, `Title`, `Theme`, `DefaultOpen`, persisted via `AppSettings.StudioSectionsOpen` at `CCP.Core/Models/AppSettings.cs:10879`, with `RowHue` tinting and changed-from-default badge).
  - *Avalonia*: Absent under `CCP.Avalonia/Views/Features/`.
  - *Files*: `CCP.Avalonia/Views/Features/OptionSection.cs`, `Tests/CCP.Avalonia.Tests/OptionSectionTests.cs`.
  - *Estimate*: ~260 lines (minimal Avalonia `HeaderedContentControl`/custom control reusing `RowHue` + `AppSettings.StudioSectionOpen` persistence + headless tests).
  - *Safety-adjacent*: No.
- **Part 2/2 — Adopt `OptionSection` on `FlashFeatureControl.axaml`**:
  - *WPF*: `ConditioningControlPanel/Features/FlashFeatureControl.xaml:78, 157, 227, 428` (`flash.basics`, `flash.clicking`, `flash.extras` DefaultOpen=False, `flash.gaze` DefaultOpen=False).
  - *Avalonia*: `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:76-264, 370-411` renders all rows flat without foldable sections.
  - *Files*: `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs`.
  - *Estimate*: ~80 lines (AXAML wrapping ~40 lines + headless section-toggle/persistence test ~40 lines).
  - *Safety-adjacent*: No.

##### 11a & 11b. Live Side Preview `EffectPreview` + `FlashPreviewScene` (Split into 2 standalone parts <= 300 lines; depends on open PR #5794)
- **Part 1/2 — `EffectPreview` side-card host control (atop #5794)**:
  - *WPF*: `ConditioningControlPanel/Controls/Preview/EffectPreview.cs:1-538` (hosts an `IPreviewScene` inside the side card, drives `PreviewDriver` frames, renders `PreviewDesktop`, clips short cards above the taskbar).
  - *Avalonia*: Absent; open PR `#5794` (`s20-preview-host`) only adds `IPreviewScene`, `PreviewDesktop`, `PreviewDriver`, and `PreviewPictures`.
  - *Files*: `CCP.Avalonia/Controls/Preview/EffectPreview.cs`, `Tests/CCP.Avalonia.Tests/EffectPreviewTests.cs`.
  - *Estimate*: ~260 lines (host control + scene registry + headless tick/visibility tests).
  - *Safety-adjacent*: No.
- **Part 2/2 — `FlashPreviewScene` and `FlashFeatureControl` side-card wiring (atop Part 1/2 & #5794)**:
  - *WPF*: `ConditioningControlPanel/Controls/Preview/Scenes/FlashPreviewScene.cs:1-391` & `Features/FlashFeatureControl.xaml:521-532` (`<pv:EffectPreview Scene="flash"/>`, parking `SideArtBrush` in `Tag`).
  - *Avalonia*: `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:419-432` shows a static `SideArt` image.
  - *Files*: `CCP.Avalonia/Controls/Preview/Scenes/FlashPreviewScene.cs`, `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashPreviewSceneTests.cs`.
  - *Estimate*: ~280 lines (Skia/Avalonia preview scene reflecting live flash settings ~210 lines + AXAML swap + headless frame tests ~70 lines).
  - *Safety-adjacent*: No.

---

### 6. `feat-video`

> **Cross-row consolidation note (Batch 2 verifier)**: Shared prerequisite Candidates 7 (`EffectPreview`) and 9 (`OptionSection`) are consolidated under `feat-flash` and omitted from `feat-video`'s rows in the final consolidated FREE table below (`feat-video` Part 2/2 candidates stack on `feat-flash`'s Part 1/2).


- **Row ID:** `feat-video`
- **Ledger status:** `stub`
- **WPF spec (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml`
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs`
  - `ConditioningControlPanel/Features/VideoFeatureControl.LightsDown.cs` *(Super — owner-skipped)*
  - `ConditioningControlPanel/Services/Video/MandatoryVideoPresentation.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs`
  - `ConditioningControlPanel/Services/Video/Floating/FloatingSpawn.cs`
  - `ConditioningControlPanel/Services/Video/Floating/FloatingVideoFrame.cs`
  - `ConditioningControlPanel/Resources/web/player/player.js`
  - `ConditioningControlPanel/Features/OptionSection.cs`
  - `ConditioningControlPanel/Controls/Preview/EffectPreview.cs`
  - *(Note: WPF `agy/base` vs `origin/main` diff on `VideoFeatureControl`: only `VideoFeatureControl.xaml:101-114` changed duration slot columns from `Width="56"` to `Width="Auto" MinWidth="80"` for `ccp-bugs #1761`, and `VideoFeatureControl.xaml.cs:251` changed `FormatDuration` from `private` to `internal`.)*
- **Avalonia/Core head (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Controls.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Gentle.cs`
  - `CCP.Avalonia/Views/Overlays/FloatingVideoFrame.cs`
  - `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs`
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Core/Services/Video/MandatoryVideoPresentation.cs`
  - `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`
  - `CCP.Core/Services/Video/VideoMetadataCache.cs`

---

#### Summary Counts

- **FREE gaps (actionable candidates, all `<= 300` est. lines incl. tests):** **10** (6 `feat-video` direct gaps + 2 cross-cutting 7.4 prerequisites split into 2-part candidates so every part is `<= 300` lines)
  - *Immediate zero-dependency, zero-collision wins:* Candidates **#1**, **#2**, **#4**, **#6**
  - *Stacked on open PRs / shared Studio controls:* Candidates **#3** (stacks cleanly with `#5887`), **#5** (uses `#5336` Core rules), **#7–#8** (uses `#5794`/`#5801` preview foundation/scene), **#9–#10** (7.4.1 `OptionSection` + Readable Rows)
- **TAKEN by open PRs:** **4** (+ 4 adjacent `shell-video-playback` PRs noted for collision awareness)
- **Skipped (Owner Areas):** **1** (Super / Lights Down options)

---

#### Already Wired on `agy/base` (Verified — Not Gaps)

Confirmed present on `agy/base` (`ab1886865d`), superseding stale historical notes in the ledger:
- **Gaze dwell click (`VideoGazeClickEnabled`):** `CCP.Avalonia/Platform/GazeFocus.cs:116,125,309-311,367,415` queries `MandatoryVideoOverlay.Instance.GazeTargets` (`MandatoryVideoOverlay.cs:212`, `Target.GazeBounds :1230`) and triggers `v?.Hit()`.
- **Floating card rows (size, drift speed, max count, pop up together, keep sound, no-checks note) & live motion speed retune:** `VideoFeatureControl.axaml:147-187`, `VideoFeatureControl.axaml.cs:61-94,249-257,310-318`; `FloatingVideoFrame.cs:58,162` retunes live on `MandatoryVideoFloatingSpeedPercent` changes; `AppSettings` setters clamp all three values (`CCP.Core/Models/AppSettings.cs:2761-2797`).
- **Floating multi-window host, join scheduling, audio focus, blurred fill on joined windows, Scrolller credit on joined windows, per-screen grace card:** `MandatoryVideoOverlay.FloatingInstances.cs:1-427`, `MandatoryVideoScheduler.cs:394-434,462-474,668-670`.
- **Random start (`VideoCutRandomStart`) & replay-after-failed-check (`MandatoryVideoReplayAfterFailedCheck`):** `VideoFeatureControl.axaml:113-120,303-313`, `.axaml.cs:99-111,231-233`, `MandatoryVideoOverlay.cs:116`, `MandatoryVideoOverlay.FloatingInstances.cs:219`, `MandatoryVideoScheduler.cs:754-763`.
- **Mod-aware hero/side art, Mercy row + `MoreFold`, Display monitor picker, Strict Lock double warning + `LockdownStrictHold`, Test error dialog + panic cleanup, remote-media coaching offer, FunScript playhead sync:** all present on `agy/base`.

---

#### Skipped (Owner Areas)

1. **Super — `SuperBox` / Lights Down options (`VideoFeatureControl.xaml:423-477`, `VideoFeatureControl.LightsDown.cs:1-97`):**
   - `SliderLightsDarkness`, `SliderLightsDimSpeed`, `SliderLightsReturnSpeed`, and `ChkLightsFollow` (`8b4626ab3d`, tracked in `docs/avalonia-main-sync-20261124.html:252` as CB-owned Super). Avalonia already mounts `<super:SuperBox x:Name="SuperBoxMain" Kind="LightsDown"/>` with `SuperPageRows.LightsDown()` (`VideoFeatureControl.axaml:355`, `.axaml.cs:48`). Skipped under the **Super** owner-area exclusion.

---

#### TAKEN by Open PRs (Diff-Verified)

1. **Minimum duration short-clip rules & queue filter (`VideoMinLoop`, `VideoMinFill`) — TAKEN by `#5336`** (`port(video): share minimum duration rules`, `avalonia-port/cloud-r72-s73-video-min-core -> sync/73-linux`):
   - Diff adds `CCP.Core/Services/Video/VideoMinLoop.cs`, `CCP.Core/Services/Video/VideoMinFill.cs`, updates `CCP.Core/Services/Video/MandatoryVideoScheduler.cs` (`PickNext` short-clip filter), and adds Core tests `VideoMinLoopTests.cs` and `VideoMinFillTests.cs`.
2. **Card toggles (`ChkVideoLoopShort`, `ChkVideoFillShort`) + LibVLC loop playback — TAKEN by `#5342`** (`port(video): stop mandatory video directly on panic`, `avalonia-port/cloud-r72-s73-video-min-loop -> avalonia-port/cloud-r72-s73-video-min-core`):
   - Diff adds `ChkVideoLoopShort` and `ChkVideoFillShort` (both `sessionLock:SessionLock.Owned="True"`) to `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml` and `.axaml.cs`, wires LibVLC `input-repeat` / `LoopPasses` and safety-deadline scaling in `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, and adds `MandatoryVideoMinLoopTests.cs` & `MandatoryVideoMinLoopPlaybackTests.cs`.
   - *(Note: `#5342` does NOT implement browser-engine loop or multi-clip fill — tracked below as FREE Candidate #5.)*
3. **Test button interaction-conflict prompt, web-video takeover teardown, and floating Test trigger — TAKEN by `#5887`** (`port(video): animate floating reveals`, `avalonia-port/cloud-r72-s12-feat-video-1 -> port/7.2`):
   - Diff updates `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs` (`TestVideoAsync`, `ConfirmForTestAsync`, `ForceResetVideoAndInteractions` calling `EndWebVideoTakeover()`, `BrowserMediaSession.Shared.ForceEnd(...)`, `LockCardWindow.ForceResetInteractionQueue()`), adds `TryFloatingTestTrigger()` in `MandatoryVideoScheduler.cs`, adds `ActiveInteractionName` / `ForceResetInteractionQueue()` in `LockCardWindow.axaml.cs`, localizes `title_please_wait` & `msg_another_interaction_in_progress_0` across all 10 language JSONs, and closes pending Test confirm dialogs on panic.
4. **Floating window opening reveal animation (`FloatingSpawnLook.RevealMs`/`RevealScale`) — TAKEN by `#5887`** (`port(video): animate floating reveals`):
   - Diff updates `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs` (`RevealAt`, clip + native input region via `CCP.Avalonia/Platform/X11Overlay.cs`) and `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs` (controls wait for reveal completion; panic cancels reveal).
   - *(Note: `#5887` explicitly leaves natural-end closing shrink unported as Part B — tracked below as FREE Candidate #3.)*
5. **Live Preview foundation & `MandatoryVideoPreviewScene` — PARTIALLY TAKEN by `#5794` & `#5801`**:
   - `#5794` adds `CCP.Avalonia/Controls/Preview/{IPreviewScene,PreviewDesktop,PreviewDriver,PreviewPictures}.cs`.
   - `#5801` adds `CCP.Avalonia/Controls/Preview/Scenes/MandatoryVideoPreviewScene.cs`.
   - Neither PR adds the `EffectPreview` Avalonia host control or wires `<pv:EffectPreview Scene="mandatoryvideo"/>` into `VideoFeatureControl.axaml` (tracked below as FREE Candidates #7 & #8).

*Adjacent open PRs touching `MandatoryVideoOverlay` / `MandatoryVideoScheduler` (for merge-collision awareness): `#5790` (bounded attention spawn times / `AttentionSchedule.cs`), `#5652` (off-UI-thread LibVLC volume pump), `#5877` (keep Scrolller credit visible by routing credited clips to LibVLC), `#5903` (audio duck watchdog).*

---

#### FREE Candidates Table (Ready to Copy)

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| feat-video | Grey out Mini Game card and show floating note while Floating appearance is picked | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:300-319`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:70-78`, `ConditioningControlPanel/Services/Video/MandatoryVideoPresentation.cs:109-112` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:235-315`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:234,310-318`, `CCP.Core/Services/Video/MandatoryVideoPresentation.cs:126-129` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingTests.cs` | ~70 | No |
| feat-video | Fix duration filter value column clipping (`Width="Auto" MinWidth="80"`, ccp-bugs #1761) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:102-114`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:251` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:88-96`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:270` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/VideoCutSettingsTests.cs` | ~55 | No |
| feat-video | Floating video natural-end closing shrink animation (`FloatingSpawnLook.Vanish`) with immediate panic/stop abort | `ConditioningControlPanel/Services/Video/Floating/FloatingSpawn.cs:56-84`, `ConditioningControlPanel/Services/Video/Floating/FloatingVideoFrame.cs:59,283-290`, `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:696,711,773,814-820,833,843-847` | `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs:36-41`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:180,224,374-425` | `CCP.Core/Services/Video/Floating/FloatingSpawnLook.cs`, `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Core.Tests/FloatingSpawnLookTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~200 | Yes (panic / close: panic and `CloseAll` must immediately abort in-flight 180 ms vanish animations and close all windows) |
| feat-video | Browser-engine `meta` duration backfill to `VideoMetadataCache` | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:520-530,595-608` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:107-109`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:173-182`, `CCP.Core/Services/Video/VideoMetadataCache.cs:135-149` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~55 | No |
| feat-video | Browser-engine minimum-duration loop and multi-clip fill (`LoopUntilMs` + `FillUrls`, stacks on `#5336`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:135-153,503-504,555-591`, `ConditioningControlPanel/Resources/web/player/player.js:406-411,607-635` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:36-63` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~220 | Yes (panic/close: intercepts `ended` & extends guillotine `SafetyDeadline`) |
| feat-video | Browser-engine blurred background fill (`VideoBlurredBackgroundEnabled`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:166`, `ConditioningControlPanel/Resources/web/player/index.html:15`, `ConditioningControlPanel/Resources/web/player/player.js:387` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:52-60` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~110 | No |
| feat-video | Port `EffectPreview` live preview host control (Part 1/2, prereq for video side card, stacks on `#5794`) | `ConditioningControlPanel/Controls/Preview/EffectPreview.cs:36-538` | `CCP.Avalonia/Controls/Preview/` *(missing on `agy/base`; foundation in `#5794`)* | `CCP.Avalonia/Controls/Preview/EffectPreview.cs`, `Tests/CCP.Avalonia.Tests/EffectPreviewTests.cs` | ~280 | No |
| feat-video | Wire `<pv:EffectPreview Scene="mandatoryvideo"/>` into `VideoFeatureControl` side card (Part 2/2, stacks on Part 1/2 + `#5801`) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:480-490`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:594-608` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:358-371`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:156-183` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs` | ~60 | No |
| feat-video | Port `OptionSection` foldable Studio section control (Part 1/2, prereq for 7.4.1 Studio cards) | `ConditioningControlPanel/Features/OptionSection.cs:23-563` | `CCP.Avalonia/Views/Features/` *(missing `OptionSection.cs`; `AppSettings.StudioSectionsOpen (`CCP.Core/Models/AppSettings.cs:10884`)` already in Core)* | `CCP.Avalonia/Views/Features/OptionSection.cs`, `Tests/CCP.Avalonia.Tests/OptionSectionTests.cs` | ~260 | No |
| feat-video | Upgrade `VideoFeatureControl` to Readable Rows (`RowLabel`/`RowValue`/`RowHue`) and `OptionSection` groups (Part 2/2) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:10,15,76-400` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:24-348`, `CCP.Avalonia/Controls/Rows/{RowHue,RowLabel,RowValue,OptionEmblem}.cs` *(controls already in Avalonia)* | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs` | ~180 | No |

---

#### Detailed FREE Candidate Specs

##### Candidate 1: Grey out Mini Game card and show floating note while Floating appearance is picked
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml:300-319` names the mini-game header row `RowMiniGame`, places `TxtMiniGameFloatNote` (`{loc:Str video_minigame_floating_note}`, collapsed by default) directly beneath it, and groups the mini-game option rows inside `SectionMiniGame`.
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:70-78` computes `ChkMiniGame.IsChecked = VideoShow.MiniGameShownOn(s.AttentionChecksEnabled, s.MandatoryVideoFloating)` (displaying off while Floating is selected without touching the persisted setting) and `bool miniGameEditable = VideoShow.MiniGameEditable(s.MandatoryVideoFloating)`. It disables and dims (`Opacity = 0.5`) the parent containers `RowMiniGame` and `SectionMiniGame` (preserving `SessionLock.Owned` control over `ChkMiniGame.IsEnabled`), and toggles `TxtMiniGameFloatNote.Visibility`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/MandatoryVideoPresentation.cs:126-129` already provides `MiniGameShownOn` and `MiniGameEditable`, and `CCP.Core/Localization/Languages/*.json` (all 10 locales, e.g. `en.json:2576`) already contain `video_minigame_floating_note`.
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:235-315` leaves the header `Grid` unnamed, omits `TxtMiniGameFloatNote`, and does not wrap the mini-game option rows in a parent panel.
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:234` unconditionally sets `ChkMiniGame.IsChecked = s.AttentionChecksEnabled;` and `:310-318` (`CmbAppearance_Changed`) never refreshes the mini-game card state.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingTests.cs`
- **Test plan (TDD):** Failing headless test first: enable `AttentionChecksEnabled`, switch `CmbAppearance` to Floating, assert `ChkMiniGame.IsChecked == false`, `CoreSettings.Current.AttentionChecksEnabled == true` (unmutated), `RowMiniGame.IsEnabled == false`, `PanelMiniGameOptions.IsEnabled == false`, `Opacity == 0.5`, `TxtMiniGameFloatNote.IsVisible == true`, and switching back to Full screen restores `IsChecked == true`, `IsEnabled == true`, `Opacity == 1.0`, `TxtMiniGameFloatNote.IsVisible == false`.
- **Est. lines (incl. test):** ~70 lines.
- **Safety-adjacent:** No.

##### Candidate 2: Fix duration filter value column clipping (`ccp-bugs #1761`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml:102-114` sets the duration filter row columns to `Width="Auto" MinWidth="120"` (label) and `Width="Auto" MinWidth="80"` for both `TxtVideoMinDur` and `TxtVideoMaxDur`, preventing two-digit durations like `"29m 59s"` / `"9m 59s"` from clipping or shifting the slider track while dragging (`Tests/ConditioningControlPanel.Tests/VideoLengthSlotTests.cs:14-85`). `VideoFeatureControl.xaml.cs:251` marks `FormatDuration` as `internal static`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:88-96` still uses fixed `<ColumnDefinition Width="130"/>`, `<ColumnDefinition Width="56"/>`, and `<ColumnDefinition Width="56"/>`.
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:270` has `FormatDuration` as `private static`.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/VideoCutSettingsTests.cs`
- **Test plan (TDD):** Failing headless layout test measuring `VideoFeatureControl` at 900 DIP width with `"9m 59s"` and `"29m 59s"` verifying both value columns are `>= 80` DIP (`Auto` + `MinWidth="80"`), text is not clipped, and slider widths stay invariant when switching from `"off"` to `"29m 59s"`.
- **Est. lines (incl. test):** ~55 lines.
- **Safety-adjacent:** No.

##### Candidate 3: Floating video natural-end closing shrink animation (`FloatingSpawnLook.Vanish`) with panic/stop abort
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/Floating/FloatingSpawn.cs:56-84` defines `FloatingSpawnLook` (`VanishMs = 180`, `EaseIn`, `VanishScale`, `Animates(MotionLevel)`, `Visible(w, h, scale)`).
  - `ConditioningControlPanel/Services/Video/Floating/FloatingVideoFrame.cs:59,283-290` shrinks the window's visible region to 0 over 180 ms in `Vanish(bool animate, Action done)` and ensures `Detach()` runs `done`.
  - `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:696,711,773,814-820,833,843-847` animates close only on natural clip end (`"clip ended"`) and max-duration cut (`"longest-video limit reached"`) while muting and releasing audio focus immediately, tracking pending animations in `_vanishing` so panic / `CloseFloatingInstances` tears them down immediately without waiting 180 ms.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/Floating/` lacks `FloatingSpawnLook`.
  - `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs:36-41` closes immediately without shrinking; `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:180,224,374-425` closes `x.Window` synchronously on natural end and max-duration cut with no `_vanishing` tracking. (Open PR `#5887` ports opening reveal only and explicitly leaves natural-end shrink as Part B.)
- **Exact files to change:**
  - `CCP.Core/Services/Video/Floating/FloatingSpawnLook.cs`
  - `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`
  - `Tests/CCP.Core.Tests/FloatingSpawnLookTests.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs`
- **Test plan (TDD):** Core tests for `FloatingSpawnLook.VanishScale` / `Visible` / `Animates` (Full vs Reduced/Off); Avalonia headless tests proving natural end and max-length cut enter vanish at Full motion, mute and transfer audio focus immediately, skip animation under Reduced/Off motion, and `CloseAll()` / panic immediately closes all vanishing windows without waiting.
- **Est. lines (incl. test):** ~200 lines. *(Coordinate/stack cleanly with open PR `#5887`.)*
- **Safety-adjacent:** **Yes** (panic / close — panic and `CloseAll`/`ForceCleanup` must immediately cancel any in-flight 180 ms vanish animation and close all floating windows so no video surface lingers after panic).

##### Candidate 4: Browser-engine `meta` duration backfill to `VideoMetadataCache`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:520-530,595-608` calls `MetadataCache?.StoreDuration(_browserPath!, _duration)` when `meta` reports a positive duration for a non-temp path (`!IsMediaTempPath`), warming the length-filter cache for free without LibVLC preparsing.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/VideoMetadataCache.cs:135-149` already implements `StoreDuration(string path, double seconds)`.
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:107-109` only assigns `_browser!.LengthMs = (long)len;` on `meta` and never calls `StoreDuration`.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** Failing headless test sending a browser `meta` message with `durationMs: 42000` for a local clip and asserting `StoreDuration` records 42 s; second case verifying `durationMs: 0` and pack-temp paths (`ccp_temp_`) are ignored.
- **Est. lines (incl. test):** ~55 lines.
- **Safety-adjacent:** No.

##### Candidate 5: Browser-engine minimum-duration loop and multi-clip fill (`LoopUntilMs` + `FillUrls`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:135-153,503-504,555-591` sets `_browserLoopUntilMs = VideoMinLoop.PageLoopUntilMs(...)`, plans up to `FillCandidateProbe = 48` follow-up local clips via `PlanFillClips` -> `VideoMinFill.Plan`, passes `LoopUntilMs` and `FillUrls` to the page, and scales the safety timer (`_fillSeconds` / `_loopPasses`).
  - `ConditioningControlPanel/Resources/web/player/player.js:406-411,607-635` intercepts `ended` when `loopUntilMs > 0 && !credit`, advancing `fg.src = fillUrls[next]` (or looping `fg.currentTime = 0` when `fillUrls` is empty) until `loopPlayedMs + pass >= loopUntilMs` or the fill list ends, then emits one `ended`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190` and `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:36-63` have no `loopUntilMs`, `fillUrls`, or `PlanFillClips`; `v.onended` immediately posts `{type:'ended'}`. Open PRs `#5336`/`#5342` port Core `VideoMinLoop`/`VideoMinFill` and LibVLC `input-repeat`, but leave browser loop/fill unported.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** JS unit test in `BrowserVideoScript.test.mjs` proving short clips loop when `fillUrls` is empty and chain through `fillUrls` when provided, posting a single `ended` once `loopUntilMs` is reached; C# headless test proving `PlanFillClips` skips uncached/credited/enhanced clips and extends `SafetyDeadline`. *(Stacks on `#5336` for Core `VideoMinLoop`/`VideoMinFill`.)*
- **Est. lines (incl. test):** ~220 lines.
- **Safety-adjacent:** No (teardown via `BrowserPlayback.Dispose()` already aborts any active loop/fill immediately on panic/stop).

##### Candidate 6: Browser-engine blurred background fill (`VideoBlurredBackgroundEnabled`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:166` passes `BlurBackground = App.Settings?.Current?.VideoBlurredBackgroundEnabled == true` to the player page.
  - `ConditioningControlPanel/Resources/web/player/index.html:15` and `player.js:387` render a blurred cover backdrop behind letterboxed clips when enabled.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs:148-190` and `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:52-60` hardcode a solid black background and ignore `VideoBlurredBackgroundEnabled`.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** JS test verifying `blurBackground: true` creates/updates the blurred cover backdrop only when aspect mismatch > 3% and `blurBackground: false` keeps plain black; C# test verifying `CoreSettings.Current.VideoBlurredBackgroundEnabled` is forwarded to `BrowserVideoSurface.Start`.
- **Est. lines (incl. test):** ~110 lines.
- **Safety-adjacent:** No.

##### Candidate 7 (Part 1/2): Port `EffectPreview` live preview host control (cross-cutting prereq)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Controls/Preview/EffectPreview.cs:36-538` renders the cached static desktop slice (`PreviewDesktop`) plus the active `IPreviewScene` over it, wakes on watched `AppSettings` changes / clicks / attach via `PreviewDriver`, stops its 30 fps clock when idle, hidden, engine-running, or under reduced motion, and cleans up on detach.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Controls/Preview/` does not exist on `agy/base`. Open PR `#5794` ports `IPreviewScene`, `PreviewDesktop`, `PreviewDriver`, and `PreviewPictures`, and `#5801` ports `MandatoryVideoPreviewScene`, but neither PR implements the `EffectPreview` Avalonia control itself.
- **Exact files to change:**
  - `CCP.Avalonia/Controls/Preview/EffectPreview.cs`
  - `Tests/CCP.Avalonia.Tests/EffectPreviewTests.cs`
- **Test plan (TDD):** Headless tests for scene resolution by id (`"mandatoryvideo"`), wake on watched setting change, pause when engine runs or motion is Off, and clock/subscription cleanup on visual-tree detach. *(Stacks on `#5794`.)*
- **Est. lines (incl. test):** ~280 lines.
- **Safety-adjacent:** No.

##### Candidate 8 (Part 2/2): Wire `<pv:EffectPreview Scene="mandatoryvideo"/>` into `VideoFeatureControl` side card
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml:480-490` places `<pv:EffectPreview Scene="mandatoryvideo"/>` inside the Grid column 1 border (parking `SideArtBrush` in `Tag`), replacing the static side art.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:358-371` and `.axaml.cs:156-183` still render and paint the static mod-art `VideoSideArt` plate.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs`
- **Test plan (TDD):** Headless test verifying `VideoFeatureControl` hosts an `EffectPreview` with `Scene == "mandatoryvideo"` in column 1, keeps `VideoHeroArt` mod-art painting, and leaves `AdaptiveSideArt.CollapseBelow="700"` intact. *(Stacks on Candidate 7 + `#5801`.)*
- **Est. lines (incl. test):** ~60 lines.
- **Safety-adjacent:** No.

##### Candidate 9 (Part 1/2): Port `OptionSection` foldable Studio section control (cross-cutting prereq)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Features/OptionSection.cs:23-563` provides a code-only collapsible row group (preserving host `x:Name` scope) with `SectionTheme` hue, chevron, closed summary, `OptionSection.Setting` attached property, and persistence via `AppSettings.StudioSectionsOpen (`CCP.Core/Models/AppSettings.cs:10884`)`.
- **What Avalonia does (`agy/base`):**
  - `AppSettings.StudioSectionsOpen (`CCP.Core/Models/AppSettings.cs:10884`)` is already in `CCP.Core/Models/AppSettings.cs:10879`, and `CCP.Avalonia/Controls/Rows/{RowHue,RowLabel,RowValue,OptionEmblem}.cs` already exist, but `OptionSection.cs` is absent on `agy/base` and not implemented in any open PR (`#5897` is docs-only).
- **Exact files to change:**
  - `CCP.Avalonia/Views/Features/OptionSection.cs`
  - `Tests/CCP.Avalonia.Tests/OptionSectionTests.cs`
- **Test plan (TDD):** Headless tests verifying `DefaultOpen`, header toggle persists to `AppSettings.StudioSectionsOpen (`CCP.Core/Models/AppSettings.cs:10884`)[Key]`, closed summary reflects enabled controls, and child controls remain findable by `x:Name` in the host `UserControl`.
- **Est. lines (incl. test):** ~260 lines.
- **Safety-adjacent:** No.

##### Candidate 10 (Part 2/2): Upgrade `VideoFeatureControl` to Readable Rows (`RowLabel`/`RowValue`/`RowHue`) and `OptionSection` groups
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Features/VideoFeatureControl.xaml:10,15,76-400` enables `rows:RowHue.TintSliders="True"`, uses `rows:RowLabel` (with `Emblem`, `IsOn`, `Value`) and `rows:RowValue` (with `Unit`), and groups rows into four `OptionSection` blocks (`video.basics`, `video.showing`, `video.minigame` `DefaultOpen="False"`, `video.gaze` `DefaultOpen="False"`).
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:24-348` still uses plain `TextBlock` labels/values and flat divider `Border`s without `OptionSection` or `RowLabel`/`RowValue`/`RowHue`.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`
  - `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs`
- **Test plan (TDD):** Headless test verifying all four `OptionSection` keys (`video.basics`, `video.showing`, `video.minigame`, `video.gaze`) and defaults exist, every existing `x:Name` resolves, and every `SessionLock.Owned="True"` marker matches WPF. *(Stacks on Candidate 9.)*
- **Est. lines (incl. test):** ~180 lines.
- **Safety-adjacent:** No (must preserve every `sessionLock:SessionLock.Owned="True"` marker).

---

### 7. `rt-engine-fetch`


- **Lane**: `agy3-scout1` (read-only scout)
- **Ledger row**: `rt-engine-fetch` (status on `agy/base`: `stub`)
- **Avalonia head (`agy/base`)**: `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`)
- **WPF spec (`origin/main`)**: `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel`)
- **Open PR pool checked**: 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel`

---

#### 1. Spec & Baseline Comparison (`origin/main` vs `agy/base`)

##### WPF / Design Spec References
- **WPF equivalent on `origin/main` (`3e548931e9`)**:
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:18-28` (Glassroad host contract, Prime-only gate, protocol v2)
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-143` (`Launch(string? joinRoomId = null)`: `DemandPrime()` at `:88`, single-window idempotency + room handoff at `:90-95`, host creation at `:101-136`)
  - `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:145-160` (`Close()` single exit funnel)
  - Identical on `agy/base` (`git diff` empty).
- **B2 RT Linux spec (lives on `agy/base` only — absent from `origin/main`)**:
  - Verified zero `RaceEngine*`, `rt-engine*`, `avalonia-linux-install*`, or `B2*RT*` files exist on `origin/main` (`3e548931e9`).
  - `B2-RT-LINUX-DECISIONS.md` itself is an external/historical handoff doc not committed on either branch.
  - The authoritative in-repo spec on `agy/base` is `docs/avalonia-linux-install.html:25-65` (`#rt-linux-packaging` / `#rt-a6`) together with the `rt-engine-fetch`, `rt-linux-host`, `rt-linux-packaging`, and `game-race` rows in `docs/avalonia-parity.html`.

##### Ledger Drift Warning (Already Landed on `agy/base`)
The `rt-engine-fetch` row notes in `docs/avalonia-parity.html` are **stale** relative to `agy/base` (`ab1886865d`):
- The row claims: *"CCP.Avalonia/App.axaml.cs:706 seeds only on Linux with the shipped shell. Missing: owned shell and host, B2 steps 2 through 6 and desktop validation; Download remains disabled."*
- **Actual state on `agy/base`**:
  - **B2 Step 1 (engine fetch core + adapter + licence gate)**: **LANDED**
    - `CCP.Core/Services/Race/RaceEngineManifest.cs:7-25` — Electron `45.1.0` pinned URLs + SHA256 for `linux-x64` and `linux-arm64`; rejects unsupported CPUs.
    - `CCP.Core/Services/Race/RaceEngineFetcher.cs:15-168` — Verified fetch into `CorePaths.UserData/engines/electron-45.1.0/`, SHA256 check before unpack (`:74-79`), progress (`:69`), cancellation + staging cleanup (`:54,65,86,113,125-128`), archive traversal/symlink refusal (`:89-93`), `NoLinks` stopping at `userDataRoot` (`:159-167`), exec modes without setuid (`:99-111`), licence retention gate for `LICENSE` + `LICENSES.chromium.html` via Linux `statx` before promotion and in `IsInstalled` (`:30,108,132-151`, landed via restack b109 `#4579` / `bb5190e99`), `.verified-sha256` receipt (`:28,30,112`), atomic move + old `electron-*` prune (`:114-122`), cache reuse (`:52-53`).
    - `CCP.Avalonia/Platform/RaceEngineDownload.cs:12-76` — Single-flight `RunAsync`, `RaceEngineFetchAdapter`, `Cancel()` wired in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:55` and `CCP.Avalonia/Platform/PanicWatchdog.cs:134` (landed via restack b109 `#4577` / `4f8272dd4`).
    - `CCP.Avalonia/App.axaml.cs:960-962` (moved from `:706`) — Seeds `GameWindow.RaceEngineFetch = RaceEngineFetchAdapter.Seed(OperatingSystem.IsLinux(), File.Exists(.../Resources/web/glassroad-shell/main.js))`.
    - Focused tests: `Tests/CCP.Core.Tests/RaceEngineFetcherTests.cs` (306 lines) and `Tests/CCP.Avalonia.Tests/RaceEngineDownloadTests.cs` (119 lines).
  - **B2 Step 2 (first-race card + 10-language copy + launch-after-install)**: **LANDED**
    - `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:27-117` (including launch-after-install at `:86-99`, landed via `fe22651e5` + `b277eb400`), `CCP.Core/Localization/Languages/*.json` (`rt_engine_*`), `Tests/CCP.Avalonia.Tests/GameWindowTests.FirstRace.cs`, `Tests/CCP.Core.Tests/FirstRaceCopyTests.cs`.
  - **B2 Step 3 (owned Electron host)**: **LANDED** (except launch-time verification and sandbox-probe wiring documented below)
    - `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:16-185`, `CCP.Core/Services/Race/RaceShellProtocol.cs:1-26`, `CCP.Avalonia/Views/Games/GameWindow.cs:170-175`, `CCP.Avalonia/App.axaml.cs:2099`, `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRace.cs`, `Tests/CCP.Avalonia.Tests/LinuxRaceHostTests.cs`.
  - **B2 Step 4 (Electron race shell)**: **LANDED**
    - `Assets/web/glassroad-shell/main.js:1-156`, `preload.js:1-18` (landed via restack r2-b027 `#5095` / `37c6e6b2a` + `#5631` / `279d5ef50`), copied to `Resources/web/glassroad-shell/` by `CCP.Avalonia/CCP.Avalonia.csproj:197` and verified in CI (`.github/workflows/build.yml:173,323`, `.github/scripts/glassroad-shell-packaging.test.cjs`). Therefore `Download` is **no longer disabled** on Linux builds.
  - **B2 Step 5 (Linux race pictures = My files or off)**: **LANDED**
    - `CCP.Avalonia/Views/Games/GlassroadHostRules.cs:34`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs:56-71`.
  - **B2 Step 6 (notices, About, helper script, spike kit)**: **LANDED in repo** (runtime host invocation still missing)
    - `packaging/linux/rt-engine-check.sh:1-24`, `packaging/linux/RT-ENGINE-NOTICES.txt:1-9`, `packaging/linux/test-rt-engine.py:1-97`, `CCP.Avalonia/Views/Features/AppInfoFeatureControl.axaml:35` (`Electron (MIT) / Chromium (BSD)`), `packaging/linux/build-tarball.sh:22,78`, `packaging/flatpak/io.github.CodeBambi.ConditioningControlPanel.yml:16,65,69`, `packaging/aur/PKGBUILD:33`, `packaging/linux/rt-spike/`.

---

#### 2. Owner-Skipped vs Non-Owner Runtime Scope

| Area | Classification | Reason / Evidence |
|---|---|---|
| Electron version pin bumps & A6 release checklist (`docs/avalonia-linux-install.html:54-65`) | **OWNER-SKIPPED (`release path`)** | Release-time version bump, live download verification, `.flatpak` pre-release publishing. |
| FFmpeg H.264/MP3 codec legal sign-off & `RT-ENGINE-NOTICES.txt` release block (`packaging/linux/RT-ENGINE-NOTICES.txt:7-8`; PR `#4657`) | **OWNER-SKIPPED (`release path`)** | Owner/legal codec decision (D1); release notice file. |
| Linux packaging & installer scripts (`packaging/linux/build-tarball.sh`, `smoke-tarball.sh`, `install.sh`, `packaging/flatpak/*.yml`, `packaging/aur/PKGBUILD`) | **OWNER-SKIPPED (`installer` / `release path`)** | Installer and distro packaging manifests (and already landed on `agy/base` for B2 step 6). |
| Tarball/Flatpak/binary signing | **OWNER-SKIPPED (`signing`)** | Electron zip verification itself is SHA256-pinned runtime code (already landed); artifact signing is owner-only. |
| Live desktop & GPU desk validation (`docs/avalonia-linux-install.html:58-64`, `packaging/linux/rt-spike/`) | **OWNER-SKIPPED (`release path` / hardware validation)** | Requires Mich's RTX 4080 + Radeon iGPU and live X11/Wayland desktop run. |
| Runtime engine fetch, cache verification, exit/staging cleanup, error mapping, and `LinuxRaceHost` launch verification / sandbox-probe integration (`CCP.Core/Services/Race/*`, `CCP.Avalonia/Platform/RaceEngineDownload.cs`, `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `GameWindow.FirstRace.cs`, `App.axaml.cs`) | **IN SCOPE (non-owner runtime)** | Pure C# runtime behavior and tests. |

---

#### 3. Open PR Collision Audit (558 PRs Checked)

Queried via `check_prs.py search` and `check_prs.py by-file` across all 558 open PRs (`RaceEngine*`, `rt-engine*`, `RT-ENGINE*`, `LinuxRaceHost`, `FirstRace`, `glassroad-shell`, `PanicWatchdog`, `PanicSurfaces`, `AppInfoFeatureControl`). **Zero** open PRs touch `RaceEngineFetcher.cs`, `RaceEngineManifest.cs`, `IRaceEngineFetch.cs`, `RaceEngineDownload.cs`, `rt-engine-check.sh`, or `test-rt-engine.py`.

| Open PR | Head -> Base | Files & Diff Evidence | Status |
|---|---|---|---|
| **#4578** | `avalonia-port/cloud-r72-row7-rt-engine-fetch--rt-engine-fetch-launch-after-install` -> `avalonia-port/cloud-r72-a5-rt-linux-host` | `GameWindow.FirstRace.cs`, `GameWindowTests.FirstRace.cs`: launches `StartRaceShell` on `RaceEngineFetchResult.Installed`, closes card, hands off queued rooms. | **ALREADY ON `agy/base` (superseded)** — landed via commits `fe22651e5` + `b277eb400` (`GameWindow.FirstRace.cs:86-99`, `GameWindowTests.FirstRace.cs:85-147`). |
| **#5128** | `avalonia-port/cloud-r72-row8-rt-linux-packaging--rt-host-sandbox-probe` -> `port/7.2` | `LinuxRaceHost.cs:37-67`, `Tests/CCP.Avalonia.Tests/LinuxRaceHostSandboxProbeTests.cs`: adds `LinuxRaceHost.ProbeEngineAsync(script, engineDirectory, cancellationToken)` with 4s timeout, tree kill on cancel/timeout, stdout validation (`""` or `"--no-sandbox"`), stderr log, exit code check. | **TAKEN (probe primitive only)** — PR explicitly notes in its ledger diff: *"The base launch still skips the helper and licence gate (`packaging/linux/rt-engine-check.sh:4-11`); cancellation and panic coverage remain to be wired."* |
| **#3886** | `avalonia-port/cloud-r72-a5-rt-race-shell` -> `port/7.2` | `Assets/web/glassroad-shell/*`, `.github/scripts/glassroad-shell-packaging.test.cjs`. | **ALREADY ON `agy/base` (superseded)** by commit `37c6e6b2a` (`#5095`). |
| **#5866** | `avalonia-port/cloud-r72-s12-rt-linux-host-1` -> `port/7.2` | `Assets/web/glassroad-shell/main.js`, `tests/shell.test.cjs`: fixed `ccp-race://game` origin for persistent storage across restarts. | **TAKEN (sibling row `rt-linux-host`)** — out of `rt-engine-fetch` scope. |
| **#4657** | `avalonia-port/linux-vlc-bundle-load` -> `avalonia-port/linux-vlc-runtime` | Updates `packaging/linux/RT-ENGINE-NOTICES.txt` codec line to cite owner decision D1 + `build-tarball.sh`. | **OWNER-SKIPPED** (packaging/release path). |
| **#5789** | `avalonia-port/cloud-r72-s20-race-own-media` -> `sync/73-linux` | `GameWindow.FirstRace.cs:127-133`: stores `_server` in `StartRaceShell` for own-media serving. | **No conflict** with `rt-engine-fetch` gaps. |

---

#### 4. Verified Runtime Gaps & Candidates (FREE)

##### Candidate 1: Gate `LinuxRaceHost.TryLaunch` on `RaceEngineFetcher.IsInstalled` before spawning cached Electron
- **Gap**: `RaceEngineFetcher.IsInstalled` (`CCP.Core/Services/Race/RaceEngineFetcher.cs:22-31`, strengthened in `#4579`) verifies symlink confinement (`NoLinks`), executable presence, `.verified-sha256` receipt equality, and both non-empty regular licence files (`LICENSE`, `LICENSES.chromium.html`). `GameWindow.FirstRace.cs:64` checks `RaceEngineFetch?.IsInstalled`, yet `LinuxRaceHost.TryLaunch(GameWindow, Uri)` (`CCP.Avalonia/Views/Games/LinuxRaceHost.cs:37-41`) only checks `File.Exists(enginePath)`. Consequently, a cached `electron` binary with a missing/mismatched `.verified-sha256` receipt, deleted/empty/symlinked licence files, or a symlink planted inside `engines/` is executed directly instead of failing closed or routing back to the first-race download card to re-fetch and verify.
- **WPF / Spec file:line**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-86` (`origin/main`); `docs/avalonia-linux-install.html:27-31,50-52` (`agy/base` only); `CCP.Core/Services/Race/IRaceEngineFetch.cs:7` (`Installed means verified, not launched`).
- **Avalonia file:line (`agy/base`)**: `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:34-41`, `CCP.Core/Services/Race/RaceEngineFetcher.cs:22-31`.
- **Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Games/LinuxRaceHost.cs` (gate the default 2-arg `TryLaunch(window, url)` through `RaceEngineFetcher.IsInstalled` via a testable `internal static Func<string?>` or `IsEngineInstalled` seam so `!IsInstalled` returns `null` to open the download card, while `NoLinks` `IOException` propagates so `StartRaceShell` refuses launch with `rt_engine_start_failed`; keep the 4-arg `TryLaunch(window, url, enginePath, shellPath)` unchanged for existing tests).
  - `Tests/CCP.Avalonia.Tests/LinuxRaceHostTests.cs` (TDD fail-first tests: missing/mismatched receipt returns `null`; missing/symlinked licence returns `null`; symlink inside `engines/` throws `IOException` and never spawns; verified install proceeds).
- **Est lines incl. test**: ~70 lines.
- **Safety-adjacent**: **Yes** — trust boundary / security (prevents executing an unverified or symlink-redirected binary from user-writable `engines/` cache and enforces B2 SHA256 receipt + upstream licence retention before process spawn).

##### Candidate 2: Cancel engine fetch on app exit, sweep orphaned `.fetch-*` staging dirs, and map permission/CPU errors
- **Gap**:
  1. `CCP.Avalonia/App.axaml.cs:2099` (`OnDesktopExit`) disposes `LinuxRaceHost.Current` but never calls `Platform.RaceEngineDownload.Cancel()` (unlike `PanicSurfaces.cs:55` and `PanicWatchdog.cs:134`).
  2. `CCP.Core/Services/Race/RaceEngineFetcher.cs:54-55,117-128`: if `Directory.CreateDirectory(staging)` throws (e.g., disk full/read-only), `finally` (`:127`) unconditionally calls `Directory.Delete(staging, true)` on a non-existent directory, throwing `DirectoryNotFoundException` and masking the real failure. Furthermore, a prior crash/SIGKILL mid-download leaves ~124 MB `.fetch-*` directories permanently in `CorePaths.UserData/engines/` because `:117-122` only prunes `electron-*` and never sweeps stale `.fetch-*` dirs inside the single-flight `Gate`.
  3. `CCP.Avalonia/Platform/RaceEngineDownload.cs:64-68` maps `IOException` to `RaceEngineFetchResult.Storage` but not `UnauthorizedAccessException` (read-only user data dir falls through to `rt_engine_failed` "Unknown error" instead of `rt_engine_storage` "Check storage").
  4. `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:64-65` catches `PlatformNotSupportedException` thrown by `RaceEngineFetch.IsInstalled` (`RaceEngineDownload.cs:53`) on unsupported CPUs with a bare `catch` and displays `rt_engine_unavailable` instead of `rt_engine_unsupported`.
- **WPF / Spec file:line**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:145-150` (`origin/main`, single exit funnel); `docs/avalonia-linux-install.html:27-31` (`agy/base` only); `CCP.Core/Services/Race/IRaceEngineFetch.cs:8-9`.
- **Avalonia file:line (`agy/base`)**: `CCP.Core/Services/Race/RaceEngineFetcher.cs:54-55,117-128`; `CCP.Avalonia/Platform/RaceEngineDownload.cs:51-53,64-68`; `CCP.Avalonia/App.axaml.cs:2097-2100`; `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:64-65`.
- **Avalonia/Core files to change**:
  - `CCP.Core/Services/Race/RaceEngineFetcher.cs` (guard `Directory.Exists(staging)` in `finally`; sweep stale `.fetch-*` dirs inside `Gate` with `NoLinks` check before delete, leaving `unrelated` untouched).
  - `CCP.Avalonia/Platform/RaceEngineDownload.cs` (map `UnauthorizedAccessException` -> `RaceEngineFetchResult.Storage`).
  - `CCP.Avalonia/App.axaml.cs` (call `Platform.RaceEngineDownload.Cancel();` in `OnDesktopExit`).
  - `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs` (catch `PlatformNotSupportedException` at `:65` -> `rt_engine_unsupported`).
  - `Tests/CCP.Core.Tests/RaceEngineFetcherTests.cs`, `Tests/CCP.Avalonia.Tests/RaceEngineDownloadTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.FirstRace.cs` (TDD fail-first unit tests for each seam).
- **Est lines incl. test**: ~85 lines.
- **Safety-adjacent**: **Yes** — cache symlink confinement (`NoLinks`) on stale `.fetch-*` cleanup and deterministic cancellation of background transfer on shutdown.

##### Candidate 3 (Cross-row B2 Step 6 runtime integration — sequence after TAKEN PR `#5128`): Wire `rt-engine-check.sh` sandbox probe into `LinuxRaceHost.TryLaunch` with panic/close cancellation
- **Gap**: `docs/avalonia-linux-install.html:38-45` requires the first-race host to invoke `packaging/linux/rt-engine-check.sh <verified-engine-directory>` before launching Electron, log its stderr decision, pass `--no-sandbox` iff stdout returns `--no-sandbox` (needed in Flatpak and distros without unprivileged user namespaces), refuse launch on failure without silent retry, and register the probe with the host's cancellation/panic lifetime. Open PR `#5128` (`rt-linux-packaging`) only adds the unwired `LinuxRaceHost.ProbeEngineAsync` primitive; `LinuxRaceHost.TryLaunch` (`CCP.Avalonia/Views/Games/LinuxRaceHost.cs:39-52`) never invokes it and `PanicSurfaces.cs:55` / `PanicWatchdog.cs:135` cannot cancel an in-flight probe.
- **Note on scope & PR sequencing**: Primarily tracked under sibling rows `rt-linux-packaging` / `rt-linux-host` (cross-referenced by `rt-engine-fetch`'s "B2 steps 2 through 6 remain open"). To avoid merge conflict with open PR `#5128`, sequence after `#5128` lands (reusing its `ProbeEngineAsync` method) or target its seam directly; do **not** re-implement `ProbeEngineAsync` independently if `#5128` is merging.
- **WPF / Spec file:line**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-120` (`origin/main`); `docs/avalonia-linux-install.html:38-49` (`agy/base` only); `packaging/linux/rt-engine-check.sh:1-24` (`agy/base` only).
- **Avalonia file:line (`agy/base`)**: `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:36-53`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:55`, `CCP.Avalonia/Platform/PanicWatchdog.cs:134-135`.
- **Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Games/LinuxRaceHost.cs` (add `HelperPath` resolving `packaging/linux/rt-engine-check.sh`, invoke `ProbeEngineAsync` with a tracked `CancellationTokenSource` before spawning Electron, pass optional `--no-sandbox` argument when returned, refuse launch on failure, add `CancelPendingLaunch()`).
  - `CCP.Avalonia/Views/Windows/PanicSurfaces.cs` & `CCP.Avalonia/Platform/PanicWatchdog.cs` (call `LinuxRaceHost.CancelPendingLaunch()` alongside `RaceEngineDownload.Cancel()` and `LinuxRaceHost.Current?.Kill()`).
  - `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRace.cs` (TDD fail-first tests: probe returning `--no-sandbox` passes flag to Electron; probe returning empty passes no flag; probe failure refuses launch and shows `rt_engine_start_failed`; panic/watchdog cancels an in-flight probe and kills helper tree).
- **Est lines incl. test**: ~120 lines (assuming `#5128`'s `ProbeEngineAsync` is in place; ~155 lines standalone).
- **Safety-adjacent**: **Yes** — sandbox boundary (`--no-sandbox` restricted solely to verified race shell per `rt-engine-check.sh` decision), licence gate, and panic/watchdog teardown of probe child processes.

---

#### 5. Ready-to-Copy FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| rt-engine-fetch | Gate `LinuxRaceHost.TryLaunch` on `RaceEngineFetcher.IsInstalled` (receipt, licences, symlinks) | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-86` (`origin/main`); `docs/avalonia-linux-install.html:27-31,50-52` (`agy/base` only) | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:34-41`; `CCP.Core/Services/Race/RaceEngineFetcher.cs:22-31` | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `Tests/CCP.Avalonia.Tests/LinuxRaceHostTests.cs` | 70 | Yes (trust boundary: refuses unverified/symlinked/licence-missing engine binary) |
| rt-engine-fetch | Cancel engine fetch on app exit, sweep orphaned `.fetch-*` dirs, and map `UnauthorizedAccessException`/`PlatformNotSupportedException` | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:145-150` (`origin/main`); `docs/avalonia-linux-install.html:27-31` (`agy/base` only) | `CCP.Core/Services/Race/RaceEngineFetcher.cs:54-55,117-128`; `CCP.Avalonia/Platform/RaceEngineDownload.cs:51-53,64-68`; `CCP.Avalonia/App.axaml.cs:2097-2100`; `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:64-65` | `CCP.Core/Services/Race/RaceEngineFetcher.cs`, `CCP.Avalonia/Platform/RaceEngineDownload.cs`, `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs`, `Tests/CCP.Core.Tests/RaceEngineFetcherTests.cs`, `Tests/CCP.Avalonia.Tests/RaceEngineDownloadTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.FirstRace.cs` | 85 | Yes (cache symlink confinement on `.fetch-*` sweep + deterministic exit cancellation) |
| rt-engine-fetch | Wire `rt-engine-check.sh` sandbox probe into `LinuxRaceHost.TryLaunch` with panic/watchdog cancellation (sequence after TAKEN `#5128`; cross-row `rt-linux-packaging`/`rt-linux-host`) | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-120` (`origin/main`); `docs/avalonia-linux-install.html:38-49` (`agy/base` only) | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:36-53`; `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:55`; `CCP.Avalonia/Platform/PanicWatchdog.cs:134-135` | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `CCP.Avalonia/Platform/PanicWatchdog.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRace.cs` | 120 | Yes (sandbox policy gate + panic/watchdog kill of probe process tree) |

---

### 8. `shell-clickthrough-overlays`

> **Cross-row consolidation note (Batch 2 verifier)**: Candidate 3 (`Win32Overlay` physical-pixel bounds & `ScalingChanged` restore) consolidates `chaos-flash-overlay` Candidate 4 (`PlacePhysical` + 4-try `ScalingChanged` cap) into a single `Win32Overlay.SetBounds` fix covering all overlay surfaces including `ChaosFlashOverlay`.


- **Row ID:** `shell-clickthrough-overlays`
- **Ledger status (`agy/base` @ `ab1886865d`):** `stub`
- **WPF reference audited (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs` (4,154 lines)
  - `ConditioningControlPanel/Services/Compositor/LayeredCompositorHost.cs` (419 lines), `CompositorHostWindow.cs` (200 lines), `CompositorEngine.cs` (618 lines), `OverlayCaptureAffinity.cs` (61 lines), `DESIGN.md`
  - `ConditioningControlPanel/Overlays/SpeakCueOverlay.cs` (202 lines), `TakeoverAnnouncerOverlay.cs` (518 lines)
  - Runtime hooks & callers: `ConditioningControlPanel/App.xaml.cs`, `Chaos/ChaosOverlayWindow.xaml.cs`, `Chaos/ChaosTunnelService.cs`, `Services/Deeper/IActionDispatcher.cs`
- **Avalonia / Core audited (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Platform/X11Overlay.cs` (1,078 lines), `Win32Overlay.cs` (424 lines), `X11ScreenSettle.cs`
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs` (413 lines), `TintOverlayWindow.cs` (101 lines), `SharedOverlayHost.cs` (99 lines), `OverlayPulse.cs`, `SpeakCueOverlay.cs` (222 lines), `TakeoverAnnouncerOverlay.cs` (360 lines), `SpiralOverlay.cs`
  - `CCP.Avalonia/Views/Chaos/ChaosOverlayWindow.axaml.cs`, `Views/Windows/PinkRushHost.cs`, `Views/Windows/MainShellWindow.WindowChrome.cs`, `Platform/Deeper/BrowserEnhancementRuntime.cs`, `Views/Deeper/EnhancementPlayerWindow.Fullscreen.cs`, `Views/Windows/PanicSurfaces.cs`, `App.axaml.cs`
  - `CCP.Avalonia/X11OverlayProbe.cs`, `CCP.Avalonia/OverlayCheck.cs`
  - `CCP.Core/Services/Compositor/*`, `CCP.Core/Services/UI/DisplayChangeCoordinator.cs`, `CCP.Core/Services/AmbientBubblePayloads.cs`
- **WPF 7.3 (`agy/base`) vs 7.4.2 (`origin/main`) drift:**
  - `OverlayService.cs`: 97 lines changed — `PinkTintLayer` constructor simplified to take `App.Compositor!`; `SpiralPool`/`SpiralFrames` helpers inlined back into `OverlayService.cs` (`PickRandomSpiral`, `SpiralPaint`, `DecodeGifFrames`); no changes to click-through styles, z-order reconciler, bounds restore, or Deeper overlay bands.
  - `LayeredCompositorHost.cs`, `CompositorHostWindow.cs`, `CompositorEngine.cs`, `Overlays/SpeakCueOverlay.cs`, `Overlays/TakeoverAnnouncerOverlay.cs`: zero functional diff vs `agy/base`.
- **Open PR cache checked:** all 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel` (`by-file` + `search` + cached diffs inspected).
- **Summary counts:** **7 FREE**, **8 TAKEN** (for this row; plus adjacent-row PRs noted), **3 Owner-Area Exclusions** (Super, Brain Drain / Undertow, Pink Comfort).

---

#### Already Ported on `agy/base` (Verified Against `origin/main`)

- **X11 & Win32 click-through / override-redirect primitives (`X11Overlay.cs`, `Win32Overlay.cs`):**
  - Pre-`Show()` override-redirect + `WM_CLASS=ccp-overlay` + KWin `_NET_WM_WINDOW_TYPE_TOOLTIP` (`ccp-bugs#1609`, `X11Overlay.cs:346-403`), XFixes empty/rect/chunked input regions (`:214-317`), compositor-side `_NET_WM_WINDOW_OPACITY` with floor `1` (`:719-739`), `SetTransientFor`/`SetOwner` (`:409-438`), `SetNoFrameShadow` (`:480-495`), `WmCannotKeepAbove`/`Remap` (`:581-631`), `Raise`/`RaiseManaged`/`ActivateClickThrough`/`RestackAbove`/`SlotAboveVideo`/`StackBelow` (`:646-973`).
  - Windows `Win32Overlay.cs` dispatch via `HandleDescriptor == "HWND"`: `WS_EX_LAYERED|TOOLWINDOW` + `WS_EX_TRANSPARENT|NOACTIVATE` kept across Avalonia style rebuilds via `Win32Properties.AddWindowStylesCallback` (`:222-268, 409-422`), `LWA_ALPHA` opacity (`:263-268`), `SetPassive`/`AllowFocus` (`:244-261`), cursor-polled `SetInputRects` (`:295-302`), `SetWindowInputRegion` (`:309-329`), `RestackAbove` band-boundary logic (`:116-139`), `SetOwner`/`KeepShowsAboveOwner`/`HookTunnelRaises` (`:342-407`).
  - Diagnostic probes: `--overlay-check` (X11 + Win32, `OverlayCheck.cs`), `--x11-probe` / `--x11-managed-raise-check` (`X11OverlayProbe.cs`), `--wave-timer-check` (`OverlayCheck.cs:137-223`), `X11ScreenSettle.WaitForRealMonitors`.
- **Pink filter & pulse (`PinkFilterOverlay.cs`, `TintOverlayWindow.cs`, `OverlayPulse.cs`):**
  - Per-monitor screen resolution (`ResolveScreenIndices` matching `App.ResolveScreens`), monitor-geometry/DPI tracking on `Screens.Changed` (`#5123`), in-place tint repaint on opacity/color changes, `PinkFilterUnderEffects` (`SyncOrder`, `#1546`), Gentle fade-in/fade-out, `ShowTimed` (`TimedOverlayHold`), `SetSustained` / `SetVoiceHold` / `ApplySessionOpacity`, `PulseHold`, `AiHold`, `OverlayPulse.PulseOverlays` (normal + Gentle envelope), `OverlayQuestMinutes`, panic/owner-close teardown.
- **Chaos overlay click-through (`ChaosOverlayWindow.axaml.cs:1313-1351`):**
  - Runtime click-through toggle via `X11Overlay.SetClickThrough(this, _clickThrough)` and `BringToFront` respecting `ChaosWindowZ.BornTopmost`.
- **Desktop announcer overlays (`SpeakCueOverlay.cs`, `TakeoverAnnouncerOverlay.cs`):**
  - Persistent kept-alive singleton windows, fade/queue/bloom/spark/shake/0.2s topmost re-assert parity, `PanicSurfaces` + shell-close teardown (`SpeakCueOverlay.CloseActive` at `PanicSurfaces.cs:175` & `App.axaml.cs:1706`; `TakeoverAnnouncerOverlay.CloseActive` at `MainShellWindow.Autonomy.cs:117, 395`).
- **Deeper fullscreen effect re-assertion (`EnhancementPlayerWindow.Fullscreen.cs:174-184`):**
  - Re-asserts overlay windows on entry, activation, periodic tick, and exit while Deeper player is fullscreen.

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| shell-clickthrough-overlays | Fix `X11Overlay.RestackXid` ignoring `detail` (`Below` sent as `Above`) | `ConditioningControlPanel/Chaos/ChaosTunnelService.cs:435-444,513-535`; `Services/Notifications/OverlayService.cs:3553-3559` | `CCP.Avalonia/Platform/X11Overlay.cs:802,825,858,863-895` | `CCP.Avalonia/Platform/X11Overlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayBackendDispatchTests.cs` | ~35 | No |
| shell-clickthrough-overlays | Use pre-`Show()` `SetClickThrough` + `SetOverrideRedirect` for `PinkFilterOverlay` (`TintOverlayWindow`) and `PinkRushHost` | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:1588-1652` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:226-245,365-384`; `Views/Overlays/TintOverlayWindow.cs:64-86`; `Views/Windows/PinkRushHost.cs:127-134` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `CCP.Avalonia/Views/Overlays/TintOverlayWindow.cs`, `CCP.Avalonia/Views/Windows/PinkRushHost.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~75 | Yes |
| shell-clickthrough-overlays | Enforce physical-pixel bounds and `ScalingChanged` restore on Windows mixed-DPI overlays (`Win32Overlay`) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:3113-3136,3169-3210`; `Services/Compositor/CompositorHostWindow.cs:113-150`; `LayeredCompositorHost.cs:111,138` | `CCP.Avalonia/Platform/Win32Overlay.cs:74-77,235-241`; `Platform/X11Overlay.cs:346-357` | `CCP.Avalonia/Platform/Win32Overlay.cs`, `CCP.Avalonia/Platform/X11Overlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~90 | No |
| shell-clickthrough-overlays | Refuse `SpeakCueOverlay` and `TakeoverAnnouncerOverlay` when X11 has no compositor (`!X11Overlay.IsCompositing`) | `ConditioningControlPanel/Overlays/SpeakCueOverlay.cs:79-81`; `Overlays/TakeoverAnnouncerOverlay.cs:140-142` | `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs:43-45`; `Views/Overlays/TakeoverAnnouncerOverlay.cs:93-105` | `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs`, `CCP.Avalonia/Views/Overlays/TakeoverAnnouncerOverlay.cs`, `Tests/CCP.Avalonia.Tests/SpeakCueOverlayTests.cs`, `Tests/CCP.Avalonia.Tests/TakeoverTests.cs` | ~45 | Yes |
| shell-clickthrough-overlays | Pin Deeper enhancement overlay bands above playing mandatory video (`DeeperOverlayBandActive`) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:64-95,3282,3459-3467`; `Services/Deeper/IActionDispatcher.cs:402,420` | `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:35-47`; `Views/Overlays/PinkFilterOverlay.cs:247,267-277`; `Platform/Deeper/BrowserEnhancementRuntime.cs:24-36,141-170` | `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs`, `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs`, `Tests/CCP.Avalonia.Tests/DeeperOverlayBandZOrderTests.cs` | ~110 | No |
| shell-clickthrough-overlays | Notify `DisplayChangeCoordinator` on `Screens.Changed` (`"display-settings"`) | `ConditioningControlPanel/App.xaml.cs:945-951,1862,5917` | `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs:33-46` | `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs`, `Tests/CCP.Avalonia.Tests/WindowChromeLifecycleTests.cs` | ~40 | No |
| shell-clickthrough-overlays | Refresh live `PinkFilterOverlay` on `SettingsService.CurrentReplaced` (cloud restore / settings reset) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:181,194-207` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:396-410`; `Views/Controls/AppSettings/AccountSettingsSection.axaml.cs:588-589` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~55 | No |

---

#### FREE Candidates (Detailed)

##### 1. Fix `X11Overlay.RestackXid` ignoring `detail` (`Below` sent as `Above`)

- **Title:** Fix `X11Overlay.RestackXid` ignoring `detail` (`Below` sent as `Above`)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Chaos/ChaosTunnelService.cs:435-444, 513-535` (`SinkToBottom` sinks to `HWND_BOTTOM`, `EnforceBelowTunnel` inserts `MainWindow` below the tunnel).
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:3553-3559` (`PinBelowVideo` inserts overlays below a playing video anchor).
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Platform/X11Overlay.cs:863-895`: `RestackXid(IntPtr xid, IntPtr siblingXid, int detail = Above)` is called with `Below` (`1`) from `Sink` (`:802`), `RestackBelow` (`:825`), and `StackUnder` (`:858`), but line `:885` hardcodes `Above` (`0`):
    ```csharp
    Marshal.WriteIntPtr(e, 72, new IntPtr(Above)); // data.l[2] detail
    ```
    Every `_NET_RESTACK_WINDOW` sink/below request on X11 therefore sends `Above` instead of `Below`, inverting `Sink`, `RestackBelow` (used by `ChaosTunnelWindow` and PR `#5285`'s `OverlayZOrder`), and `StackUnder`.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Platform/X11Overlay.cs`: write `new IntPtr(detail)` at `:885`; extract a small pure `WriteRestackEvent(IntPtr buffer, IntPtr display, IntPtr xid, IntPtr atom, IntPtr siblingXid, int detail)` helper so the marshalled `data.l[0..2]` fields are directly testable without an X server.
  - `Tests/CCP.Avalonia.Tests/OverlayBackendDispatchTests.cs`: red-green unit test verifying `WriteRestackEvent` encodes `Above` (`0`) and `Below` (`1`) at offset `72` (`data.l[2]`) alongside `SourcePager` (`56`) and `siblingXid` (`64`).
- **Est lines (incl. test):** ~35 lines (~10 prod + ~25 test).
- **Safety-adjacent:** No (z-order restacking only; does not affect click-through, Lockdown, or panic).

---

##### 2. Use pre-`Show()` `SetClickThrough` + `SetOverrideRedirect` for `PinkFilterOverlay` (`TintOverlayWindow`) and `PinkRushHost`

- **Title:** Use pre-`Show()` `SetClickThrough` + `SetOverrideRedirect` for `PinkFilterOverlay` (`TintOverlayWindow`) and `PinkRushHost`
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:1588-1652` (`CreatePinkFilterForScreen`): applies `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_LAYERED` and exact physical screen placement in `SourceInitialized` before presentation.
- **Avalonia (`agy/base`):**
  - Every other desktop overlay (`SpiralOverlay.cs:341`, `SubliminalOverlay.cs:186`, `BouncingTextOverlay.cs:119`, `CornerGifOverlay.cs:354`, `SharedOverlayHost.cs:19`, `FlashOverlay.cs:593`, `SpeakCueOverlay.cs:44-45`, `TakeoverAnnouncerOverlay.cs:100`, `OverlayCheck.cs:90-91`) configures `X11Overlay.SetClickThrough(w, true)` and `X11Overlay.SetOverrideRedirect(w, screen.Bounds)` **before** `Show()`.
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:226-245, 365-384` (and `Views/Windows/PinkRushHost.cs:127-134`) still call `w.PlaceOn(screens[i])` -> `w.Show()` -> `X11Overlay.SetClickThrough(w, true)` and **never** call `X11Overlay.SetOverrideRedirect`:
    1. On X11/KWin, `TintOverlayWindow` is WM-managed (`_NET_WM_WINDOW_TYPE_NORMAL`, missing `WM_CLASS=ccp-overlay` and KWin `_NET_WM_WINDOW_TYPE_TOOLTIP` from `ccp-bugs#1609`), so Better Blur DX blurs the entire desktop behind the tint, KDE-Rounded-Corners outlines it, and focused fullscreen apps sit above it.
    2. Setting `Position`/`Width`/`Height` (`TintOverlayWindow.cs:64-65, 77-86`) on a non-override-redirect window before `Show()` risks KWin replaying stale 640×400 geometry on non-primary monitors (`X11Overlay.cs:331-339`).
    3. Calling `SetClickThrough` after `Show()` leaves a post-map window briefly accepting mouse events; on Windows, `Win32Overlay.SetOverrideRedirect` (`HWND_TOPMOST` + pre-Show layered/tool styles) is never invoked.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Overlays/TintOverlayWindow.cs`: split metric capture (`RecordScreen(Screen)` setting `_px`/`_scale` for `SteamCanvas`) from geometry writes so `SetOverrideRedirect(w, screen.Bounds)` owns placement before `Show()` (keep `PlaceOn` for headless/non-platform fallback).
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`: add a thin `ConfigureWindow` seam defaulting to `X11Overlay.IsCompositing && X11Overlay.SetClickThrough(w, true) && X11Overlay.SetOverrideRedirect(w, b)`; run before `Show()`, keep post-`Show()` `ActualTransparencyLevel != None` refusal, and remove the stale `"no XID before Show"` comment.
  - `CCP.Avalonia/Views/Windows/PinkRushHost.cs`: apply `SetClickThrough(w, true)` + `SetOverrideRedirect(w, screen.Bounds)` before `w.Show()`.
  - `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs`: red-green tests asserting `ConfigureWindow` runs before `w.IsVisible` becomes true, refusal closes the window without leaving it visible, and `RecordScreen` preserves Steam metrics + monitor bounds.
- **Est lines (incl. test):** ~75 lines (~30 prod + ~45 test).
- **Safety-adjacent:** Yes — click-through and refusal ordering prevents a fullscreen topmost tint from swallowing desktop clicks and blocking access to UI or panic controls.

---

##### 3. Enforce physical-pixel bounds and `ScalingChanged` restore on Windows mixed-DPI overlays (`Win32Overlay`)

- **Title:** Enforce physical-pixel bounds and `ScalingChanged` restore on Windows mixed-DPI overlays (`Win32Overlay`)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:3113-3136, 3169-3210` (`PositionWindowOnScreen`, `HookBoundsRestore`, `ReassertBoundsFor`): stamps exact physical pixel bounds via `SetWindowPos(hwnd, HWND_TOPMOST, Left, Top, Width, Height, SWP_NOACTIVATE | SWP_SHOWWINDOW)` and re-stamps them after `DpiChanged` (deferred when `DisplayChangeCoordinator.SpawnsSuppressed`).
  - `ConditioningControlPanel/Services/Compositor/CompositorHostWindow.cs:113-150` (`OnDpiChanged` -> `ApplyNativeState`) and `LayeredCompositorHost.cs:111, 138`: same physical-pixel `SetWindowPos` enforcement.
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Platform/X11Overlay.cs:346-357`: sets DIP `Width = bounds.Width / scale`, `Height = bounds.Height / scale` using target `screen.Scaling` (`#5123`), then calls `Win32Overlay.SetOverrideRedirect(window, hwnd, passive, topmost)`.
  - `CCP.Avalonia/Platform/Win32Overlay.cs:74-77, 235-241`: `SetStacking` calls `PositionWindow(hwnd, band, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate)`. It never stamps physical pixel `bounds` via `SetWindowPos` and never hooks `ScalingChanged` (`WM_DPICHANGED`), so on mixed-DPI Windows (`PerMonitorV2`), Avalonia's initial primary-DPI DIP conversion and `WM_DPICHANGED` rescale can under- or over-size overlays on secondary screens.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Platform/Win32Overlay.cs`: add `SetBounds(TopLevel window, IntPtr hwnd, PixelRect bounds, bool topmost)` (stamping `bounds.X, bounds.Y, bounds.Width, bounds.Height` via `PositionWindow` with `SwpNoActivate`, plus a one-per-window `ScalingChanged` hook — removed on `Closed` — that re-stamps the tracked `PixelRect` whenever `!DisplayChangeCoordinator.SpawnsSuppressed`).
  - `CCP.Avalonia/Platform/X11Overlay.cs`: pass `bounds` into `Win32Overlay.SetBounds` from `SetOverrideRedirect(Window, PixelRect, bool, bool)` when `BackendOf` is `Win32` (after `window.Position`/`Width`/`Height` so Win32 owns the exact physical rect).
  - `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs`: red-green tests (Linux-runnable via `Win32Overlay.PositionWindow` seam) verifying exact physical `X, Y, Width, Height` and `SwpNoActivate` on placement, re-stamp on `ScalingChanged`, deferral while `DisplayChangeCoordinator.SpawnsSuppressed` is true, and detach on `Closed`.
- **Est lines (incl. test):** ~90 lines (~40 prod + ~50 test).
- **Safety-adjacent:** No (window geometry / DPI cover only; preserves `SWP_NOACTIVATE` and click-through bits).

---

##### 4. Refuse `SpeakCueOverlay` and `TakeoverAnnouncerOverlay` when X11 has no compositor (`!X11Overlay.IsCompositing`)

- **Title:** Refuse `SpeakCueOverlay` and `TakeoverAnnouncerOverlay` when X11 has no compositor (`!X11Overlay.IsCompositing`)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Overlays/SpeakCueOverlay.cs:79-81` (`AllowsTransparency = true`) and `ConditioningControlPanel/Overlays/TakeoverAnnouncerOverlay.cs:140-142` (`AllowsTransparency = true`; Windows DWM is always composited).
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs:43-45` (`Prepare`) checks `X11Overlay.IsAvailable` but omits `X11Overlay.IsCompositing`.
  - `CCP.Avalonia/Views/Overlays/TakeoverAnnouncerOverlay.cs:93-105` (`EnsureWindow`) checks `X11Overlay.IsAvailable` but omits `X11Overlay.IsCompositing`.
  - Every other fullscreen transparent overlay on Avalonia (`PinkFilterOverlay.cs:138`, `SpiralOverlay.cs:263`, `SharedOverlayHost.cs:19`, `CornerGifOverlay.cs:301`, `ChaosEffectBannerOverlay.cs:103`, etc.) refuses when `!X11Overlay.IsCompositing` because without an X11 compositing manager, a fullscreen ARGB window paints an opaque black block over the entire screen.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs`: include `X11Overlay.IsCompositing` in `Prepare` (plus a tiny `internal static Func<bool> IsCompositing = () => X11Overlay.IsCompositing;` or test `Prepare` refusal).
  - `CCP.Avalonia/Views/Overlays/TakeoverAnnouncerOverlay.cs`: include `X11Overlay.IsCompositing` in `EnsureWindow` (with a small `CanUsePlatform` seam for headless tests).
  - `Tests/CCP.Avalonia.Tests/SpeakCueOverlayTests.cs` & `Tests/CCP.Avalonia.Tests/TakeoverTests.cs`: red-green tests asserting both overlays refuse (create no visible window, clear queue / warn once) when `IsCompositing` is false.
- **Est lines (incl. test):** ~45 lines (~8 prod + ~37 test).
- **Safety-adjacent:** Yes — on an uncomposited X11 desktop, an opaque fullscreen override-redirect topmost window obscures the entire screen, hiding controls and other windows.

---

##### 5. Pin Deeper enhancement overlay bands above playing mandatory video (`DeeperOverlayBandActive`)

- **Title:** Pin Deeper enhancement overlay bands above playing mandatory video (`DeeperOverlayBandActive`)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:64-95, 3282, 3459-3467`: reference-counted `BeginDeeperOverlayBand()` / `EndDeeperOverlayBand()` / `ResetDeeperOverlayBands()` sets `DeeperOverlayBandActive`, flipping `ResolveZOrderAction(..., aboveVideo: true)` to `ZOrderAction.PinTopmost` so a Deeper enhancement's pink/spiral region band sits **above** the playing mandatory video instead of being pinned below it (`#497`).
  - `ConditioningControlPanel/Services/Deeper/IActionDispatcher.cs:402, 420`: calls `BeginDeeperOverlayBand()` on `EffectPhase.Start` and `EndDeeperOverlayBand()` on `EffectPhase.Stop` (plus reset on engine stop).
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:35-47` (`Seat`) unconditionally stacks `stage` and an `"over"` `PinkFilterOverlay` BELOW `LiveVideos()` whenever `videos.Count > 0`.
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:247, 267-277` has no awareness of active Deeper overlay bands vs playing mandatory videos.
  - `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs:24-36, 141-170` never increments/decrements Deeper overlay band depth or raises/re-seats overlays on band start/stop/reset. When `MandatoryVideoEnhancement` binds a `.ccpenh` file to a playing mandatory video, spiral/pink bands are buried behind the video.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs`: add `BeginDeeperOverlayBand()` / `EndDeeperOverlayBand()` / `ResetDeeperOverlayBands()` / `DeeperOverlayBandActive` (thread-safe depth counter floored at 0); in `Seat`, when `DeeperOverlayBandActive` is true, raise `stage` (and `"over"` pink tints) instead of calling `StackBelow(stage, videos)`, and re-seat all live stages + tints on band open/close/reset edges.
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`: expose a small `ReseatForVideo(IReadOnlyList<Window> videos, bool aboveVideo)` helper (or call from `Refresh` when `LiveVideos().Count > 0`) so standalone `TintOverlayWindow` respects `DeeperOverlayBandActive` too.
  - `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs`: call `BeginDeeperOverlayBand()` on `EffectPhase.Start`, `EndDeeperOverlayBand()` on `EffectPhase.Stop`, and `ResetDeeperOverlayBands()` in `ResetOverlayBands()`.
  - `Tests/CCP.Avalonia.Tests/DeeperOverlayBandZOrderTests.cs`: red-green tests verifying: (1) ambient `SharedOverlayHost.Acquire`/raise pins below `LiveVideos()`, (2) `BeginDeeperOverlayBand` raises stage & tint above `LiveVideos()`, (3) `EndDeeperOverlayBand` returns to pinning below `LiveVideos()`, (4) nested bands require matching exits and `ResetOverlayBands` zeroes leaked depth.
- **Est lines (incl. test):** ~110 lines (~45 prod + ~65 test).
- **Safety-adjacent:** No (z-order of click-through overlays during Deeper bands; `ResetOverlayBands` on panic/stop guarantees depth returns to 0).

---

##### 6. Notify `DisplayChangeCoordinator` on `Screens.Changed` (`"display-settings"`)

- **Title:** Notify `DisplayChangeCoordinator` on `Screens.Changed` (`"display-settings"`)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/App.xaml.cs:945-951, 1862, 5917`: subscribes `SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged` -> `DisplayChangeCoordinator.NotifyDisplayChange("display-settings")` (and unsubscribes on exit), quiescing overlay spawns and z-order/bounds sweeps across monitor hotplug or resolution changes.
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs:33-46`: subscribes `ScalingChanged` -> `DisplayChangeCoordinator.NotifyDisplayChange("dpi-changed")` ONLY. Nothing subscribes `Screens.Changed` to call `DisplayChangeCoordinator.NotifyDisplayChange("display-settings")`, so adding/removing a monitor or changing resolution never suppresses `CoreFlash`, `BubbleOverlay`, `CornerGifOverlay`, `BouncingTextOverlay`, or z-order sweeps during the settle window.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs`: subscribe `Screens.Changed += OnScreensDisplayChanged` (`NotifyDisplayChange("display-settings")`) in `HookWindowChromeState()` and unsubscribe in `Closed`.
  - `Tests/CCP.Avalonia.Tests/WindowChromeLifecycleTests.cs`: red-green test (alongside `ScalingChangeQuiescesSharedOverlaySpawns`) triggering `Screens.Changed` and asserting `DisplayChangeCoordinator.SpawnsSuppressed` & `RenderQuiesced` flip true, and verifying unsubscribe on shell close.
- **Est lines (incl. test):** ~40 lines (~10 prod + ~30 test).
- **Safety-adjacent:** No (display-change spawn/render quiescence).

---

##### 7. Refresh live `PinkFilterOverlay` on `SettingsService.CurrentReplaced` (cloud restore / settings reset)

- **Title:** Refresh live `PinkFilterOverlay` on `SettingsService.CurrentReplaced` (cloud restore / settings reset)
- **WPF (`origin/main`):**
  - `ConditioningControlPanel/Services/Notifications/OverlayService.cs:181, 194-207`: subscribes `App.Settings.CurrentReplaced += OnSettingsCurrentReplaced`, re-binds, and marshals `RefreshOverlays()` to the UI thread so a cloud settings restore (`SettingsService.RestoreFrom`) or factory reset immediately updates any live overlays.
- **Avalonia (`agy/base`):**
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:396-410` (`HookOwner`) hooks `owner.Closed` and `owner.Screens.Changed`, and `CCP.Avalonia/Views/Controls/AppSettings/AccountSettingsSection.axaml.cs:588-589` only calls `service.RestoreFrom(restored)` + `RefreshSections()`. Neither `PinkFilterOverlay` nor `MainShellWindow` refreshes live tint windows (or `PinkFilterUnderEffects` stacking) when `CurrentReplaced` fires.
- **Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`: subscribe `CoreSettings.Service.CurrentReplaced` in `HookOwner` (track hooked `SettingsService` instance, detach in `CloseWindows` / `HookOwner`), posting `Refresh(owner)` + `SyncOrder()` on `Dispatcher.UIThread`.
  - `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs`: red-green headless test verifying `settings.RestoreFrom(replacement)` updates live tint opacity/color/visibility immediately and unsubscribes cleanly after `CloseAll()`.
- **Est lines (incl. test):** ~55 lines (~15 prod + ~40 test).
- **Safety-adjacent:** No (`PinkComfortLimit` clipping remains enforced in `PinkFilterOverlay.Paint`; `CloudSettingsBackup.HoldSafetyFloor` already runs before `RestoreFrom`).

---

#### TAKEN Gaps (Verified Across All 558 Open PRs)

| # | Gap | WPF (`origin/main`) | Open PR | Diff Evidence |
|---|---|---|---|---|
| 1 | Periodic overlay z-order reconciler: pin effects below playing mandatory video (`#497`, `#1016`) & BubbleCount `HoldsEffects` (`#1418`), re-raise once anchors close (`NotifyTopWindowClosed`), quiesce on `DisplayChangeCoordinator.RenderQuiesced`, sink BrainDrain keep-clear last, plus reparented X11 `RaiseX11` | `OverlayService.cs:3221-3388, 3445-3508, 3580-3595` | **#5285** (`avalonia-port/cloud-r72-row8-shell-clickthrough-overlays--overlay-zorder-below-video`) | Adds `CCP.Avalonia/Platform/OverlayZOrder.cs`, `CCP.Core/Services/UI/OverlayZOrderPolicy.cs`, `X11Overlay.RaiseX11`, `MainShellWindow.StartStop.cs` `OverlayZOrder.Start()/Stop()`, `OverlayZOrderTests.cs`, `X11OverlayRaiseNativeTests.cs` |
| 2 | Share `PinkFilterOverlay` onto `SharedOverlayHost` per-screen stage (`CompositorLayers.PinkTint`) with window fallback & transparency check | `OverlayService.cs:248-257, 1553-1561`; `Compositor/PinkTintLayer.cs` | **#4000** (`avalonia-port/cloud-r72-row3-feat-subliminal`) | Updates `PinkFilterOverlay.cs` (`ShowHosted` on `SharedOverlayHost.Acquire`) and `SharedOverlayHost.cs` (`IsTransparent` check, owner counting) |
| 3 | Ordinary subliminal cards on `SharedOverlayHost` unified stage + `syncTint` seating guard | `Compositor/SubliminalLayer.cs`; `OverlayService.cs:262` | **#5327** (`avalonia-port/row8-feat-subliminal--subliminal-unified-stage-cards`) | Adds `syncTint` parameter to `SharedOverlayHost.Acquire`/`Raise`/`Seat` and routes ordinary subliminal cards through `SharedOverlayHost` |
| 4 | Raise live `SharedOverlayHost` stages above legacy bubbles during Chaos (`RaiseLive`) | `OverlayService.cs:3374-3376` (`ChaosBubbleHostOverlay`) | **#5856** (`avalonia-port/cloud-r72-s12-chaos-bubble-host-1`) | Adds `SharedOverlayHost.RaiseLive()` called from `ChaosRunHost.cs` |
| 5 | Settings-tab / popout fullscreen browser periodic effect re-assertion (`SetFullscreenBrowserActive` `#1041/#1045/#1051/#1052`) | `OverlayService.cs:97-163, 3288, 3342-3381`; `Services/Browser/BrowserService.cs:575, 1417, 1506` | **#4423** (`avalonia-port/cloud-r72-row6-shell-multi-monitor--shell-browser-fullscreen`) | Adds `MainShellWindow.BrowserFullscreen.cs` (`_browserEffectTimer`, `TickBrowserFullscreenEffects` -> `EnhancementPlayerWindow.ReassertFullscreenEffects`) |
| 6 | Unpinned X11 managed click-through (`SetOverrideRedirect(..., topmost: false)` + `SetManagedClickThrough` ancestor input shape emptying) | `Chaos/ChaosWindowZ.cs:37-56` | **#3983** (`avalonia-port/cloud-r72-row3-chaos-skia-fx`) | Updates `X11Overlay.SetOverrideRedirect` (`topmost ? 1 : 0`) and adds `X11Overlay.SetManagedClickThrough` + `Win32Overlay.SetOverrideRedirect(..., topmost)` |
| 7 | `X11Overlay.RestackAboveIfBelow` + ICCCM `ConfigureAboveXid` fallback for WMs without `_NET_RESTACK_WINDOW` (e.g. `xfwm4`) | `GameWindow` / JustDrop stacking | **#5749** (`avalonia-port/cloud-r72-s11-chaos-webview-host-1`) | Adds `RestackAboveIfBelow`, `UsesNetRestack`, `SupportedAtoms`, `ConfigureAboveXid` in `X11Overlay.cs` |
| 8 | `X11Overlay.SetWindowInputRegion(..., synchronize: true)` pre-map `XSync` + `RaiseWithoutActivation` + `DisableDesktopBlur` + `ScheduleFadeClose` test seam | Various overlay callers | **#5887**, **#4245**, **#4568**, **#5144** | `#5887` adds `synchronize` to `SetWindowInputRegion`; `#4245` adds `RaiseWithoutActivation`; `#4568` adds `DisableDesktopBlur`; `#5144` adds `PinkFilterOverlay.ScheduleFadeClose` |

*(Adjacent-row note: `#5910` takes `AvatarTubeWindow` periodic fullscreen/restack under `avatar-tube-window`; `#5951` takes local audio/video overlay band dispatch in `EnhancementPlayerWindow.Speak.cs` under `feat-spiral`; `#4019` and `#4509` touch older pre-reconcile `PinkFilterOverlay` branches whose features — `AiHold`, `TimedOverlayHold` — are already on `agy/base`.)*

---

#### Architectural / Environment Notes (Not Standalone Code Candidates)

- **WPF `LayeredCompositorHost` (`ConditioningControlPanel/Services/Compositor/LayeredCompositorHost.cs`, `#550` off-UI-thread `UpdateLayeredWindow` renderer):** Win32-only workaround for WPF's single-threaded `AllowsTransparency` software-raster render thread starving `WH_MOUSE_LL`. Avalonia renders on its own render/compositor thread (DirectComposition on Windows, Skia/GLX + compositor `_NET_WM_WINDOW_OPACITY` on Linux), and consolidates passive overlays via `SharedOverlayHost` (expanded by open PRs `#4000`, `#5327`, `#5856`). No raw GDI `UpdateLayeredWindow` port is warranted; frame-pacing parity vs WPF `#550` remains a native benchmark/measurement item.
- **Periodic 5-second unconditional topmost kick & 3-second topmost-loss recreate backoff (`OverlayService.cs:361-375, 969-1010, 3600-3623`):** Depends on the 500ms `OverlayZOrder` reconciler being added by open PR `#5285`; defer as a follow-up after `#5285` merges to avoid colliding with its new `CCP.Avalonia/Platform/OverlayZOrder.cs`.
- **Native Windows desktop `--overlay-check` validation:** `OverlayCheck.RunWin32` is compiled and wired into CI (`build.yml:275` advisory step), but headless CI runners print `SKIP (0 screens)`; live Windows desktop verification is an environment/QA task, not a code gap.
- **Tutorial spotlight `SetWindowRgn` drop-shadow clip & `AvatarTubeWindow` periodic restack:** Owned by `win-tutorial-overlay` (now hosted in `OverlayLayer`, no OS window) and `avatar-tube-window` (covered by `#5910`), respectively.

---

#### Skipped (Owner Areas)

| WPF Reference (`origin/main`) | Behaviour | Owner Area |
|---|---|---|
| `OverlayService.cs:184, 279-328, 600, 617, 665, 949-954`; `Compositor/VortexLayer.cs`, `SteamLayer.cs`, `CreepLayer.cs`, `WhirlpoolLayer.cs`, `AfterglowLayer.cs`, `AfterglowLineLayer.cs` | Super overlay layers (`Vortex`, `Steam`, `Creep`, `Whirlpool`, `Afterglow`), `SuperStageHost`, `PushStepAside` | Super |
| `OverlayService.cs:33-34, 210, 329-352, 588-593, 616, 662, 726-739, 906-910, 966-967, 2380-3027, 3384-3434, 3912-4072`; `Compositor/BrainDrainLayer.cs`, `BrainDrainCapturePump.cs`, `OverlayCaptureAffinity.cs`; `Notifications/BrainDrainKeepClear.cs`, `BrainDrainVisualPolicy.cs` | Brain Drain blur/melt overlay, capture pump, capture affinity (`WDA_EXCLUDEFROMCAPTURE`), keep-clear sinking, Undertow | Brain Drain / Undertow |
| `OverlayService.cs:1445-1446`; `Compositor/PinkTintLayer.cs` | Accessibility `PinkComfortLimit` clipping on pink tint alpha | Pink Comfort |

---

### 9. `shell-just-drop`


- **Row ID:** `shell-just-drop`
- **Ledger status (`agy/base` @ `ab1886865d`):** `stub`
- **WPF reference (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.JustDrop.cs`
  - `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs`
  - `ConditioningControlPanel/Services/JustDrop/JustDropService.cs`
  - `ConditioningControlPanel/Services/JustDrop/JustDropOrdersService.cs`
  - `ConditioningControlPanel/Services/JustDrop/CreditedOrders.cs`
  - `ConditioningControlPanel/Services/JustDrop/JustDropBridge.cs`
  - `ConditioningControlPanel/Services/JustDrop/JustDropAssetHost.cs`
  - `ConditioningControlPanel/Services/Haptics/JustDropHapticDirector.cs`
  - `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs` (`HostOwnedFullscreen`, `OwnedByMainWindow`, `KickRenderVisibility`, `EscapeBridgeScript`)
  - Callers & hooks: `MainWindow/MainWindow.xaml.cs:4036`, `MainWindow/MainWindow.TabNavigation.cs:283,305-324,347`, `MainWindow/MainWindow.SectionChrome.cs:317`, `MainWindow/MainWindow.Possession.cs:686`, `Services/Safety/GameSurfaces.cs:57`, `Services/EmiDesk/EmiTargets.cs:207,377-378`, `Services/Launcher/LauncherCatalogue.cs:376-379`, `Services/SettingsPaletteIndex.cs:439-448`, `Models/ExclusiveFeature.cs:155-162`, `Services/UI/NavSections.cs:73`
  - *(WPF diff check `agy/base` vs `origin/main`: only refactor in `JustDropHostService.cs` where `agy/base` delegates constants/URL building to Core `JustDropHandoff`; runtime behavior on `origin/main` is identical.)*
- **Avalonia / Core target (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.JustDrop.cs`
  - `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`
  - `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs`
  - `CCP.Avalonia/Views/Games/GameWindow.cs`
  - `CCP.Avalonia/Views/Controls/WebHost.axaml.cs`
  - `CCP.Avalonia/Platform/NativeWindowOwner.cs`, `CCP.Avalonia/Platform/WebViewCarrier.cs`
  - `CCP.Core/Services/JustDrop/JustDropService.cs`, `JustDropHandoff.cs`, `JustDropOrdersService.cs`, `CreditedOrders.cs`
- **Summary counts:** **3 FREE**, **5 TAKEN** (+ 1 docs-only PR `#5868`), **1 Skipped (Owner Areas)**

---

#### Already Ported on `agy/base` (Verified Against `origin/main`)

The ledger row still carries older notes, but exhaustive inspection shows the following are already wired and tested on `agy/base`:

- **Door gate & startup stagger:** 9 s delayed `/config/justdrop` GET, fail-closed non-persisted `JustDropService.DoorAvailable`, `AvailabilityChanged` subscription with `Closed` unsubscribe, `RefreshTakeawayShelf()` + `PageStrip?.Rebuild()` (`MainShellWindow.JustDrop.cs:20-66`, `MainShellWindow.axaml.cs:159`, `App.axaml.cs:1303,1673-1674`; WPF `MainWindow.JustDrop.cs:30-123`, `MainWindow.xaml.cs:4036`).
- **Core settlement, dedup ledger, receipt drawer, & handoff:** `JustDropService` XP table (`S` 300 / `M` 650 / `L` 1000 / `XXL` 1400), host UTC clock, 120 s / 0.8 trust quick-taste floor (40 XP), 4th-drop local-day 0.25x diminish, `SessionXp.Multiplier`, persisted `justdrop_credited.json` (`CreditedOrders`), completion/replay localized toasts, `TasteUrl`, 90 s cached `/v2/justdrop/orders` with `X-Auth-Token` + `MergedAccountRecovery` + account-switch & sandbox guards (`JustDropOrdersService`), and `JustDropHandoff` (`BuildStartUrl`, `ReplayPath`, `AuthHeaderFor`, `IsRefusedHandoff`, `IsSite`).
- **Shop & replay launch, refocus, duck/restore, & callers:**
  - Single-window shop & replay, refocus via `FocusJustDropPage()` (`Activate()` + `Web.FocusPage()`), EMI `NoteUsage("justdrop")` on shop open/refocus, no pill in Studio strip (`NavSections.cs:73`), Tools launcher door (`LauncherWindow.Doors.cs:71-73`, `LauncherWindow.axaml.cs:53`), Ctrl+K palette (`SettingsPaletteIndex.cs:458-464`), Exclusives card (`ExclusiveFeature.cs:176-183`), EMI ring (`EmiTargets.cs:72`), `ShowTab("justdrop")` refusal & launch (`MainShellWindow.TabNavigation.cs:164,173`), Possession suppression (`MainShellWindow.Possession.cs:201` via `GameWindow.IsAnyOpen()`), startup-ladder pause (`GameWindow.cs:657`), panic close (`PanicSurfaces` `"games"` -> `GameWindow.CloseAllForPanic`), browser process failure closes window (`GameWindow.cs:279`), and close invalidates `JustDropOrdersService` + refreshes Takeaway shelf (`GameWindow.cs:386-390`).
  - `X-CCP-Auth-Token` stamped once on `/api/auth/desktop-session` via `WebHost.RequestHeader` (`GameWindow.JustDrop.cs:116-120,143`) and signed-out fallback on refused handoff (`FallBackOnRefusedHandoff`, `GameWindow.JustDrop.cs:126-132`, `#1499`).
  - Windows WebView2 autoplay + no-throttle flags (`JustDropBrowserArguments`, `GameWindow.JustDrop.cs:96-97,140`) and isolated Windows profile `browser_data_avalonia_justdrop` (`:141`), preserving `ConfigureHostedPageMotion` (`GameWindow.cs:243-256,292`).
  - Host-owned fullscreen chrome bar + `JustDropFullscreen` toggle + Tunnel `Key.Escape` + Windows WebView2 document-start Escape (`Web.WindowsDocumentStartScript`) + `NavigationCompleted` fallback + ignoring `NativeFullscreenEntered`/`Exited` on `JustDropId` (`GameWindow.JustDrop.cs:146-205`, `GameWindow.cs:282,457-473`).
  - Multi-monitor frame capture/restore/clamp (`CenterJustDrop`, `CaptureJustDropFrame`, `SetJustDropFullscreen`, `GameWindow.JustDrop.cs:40-93,250-286`) and replay duck/restore + activate panel as `Normal` or `Maximized` (`:218-247`).
  - Win32 native owner link + `WS_EX_APPWINDOW` + `ITaskbarList.AddTab` + `WM_SHOWWINDOW/SW_PARENTCLOSING` cascade veto + deferred `RepairVisibility` + COM `ICoreWebView2Controller.put_IsVisible(1)` resync (`GameWindow.JustDropOwner.cs:14-77`, `NativeWindowOwner.cs:28-118`).
  - Document-start `CarrierShim` on WebKitGTK (`WebHost.axaml.cs:942-947`, `WebViewCarrier.cs`).

*(Platform notes that are not C# port gaps: WebKitGTK has no Chromium `--disable-background-timer-throttling` / `--disable-backgrounding-occluded-windows` flag equivalent; `Avalonia.Controls.WebView` 12.1 `WebResourceRequested` header stamping on live WebKitGTK and live `app.cclabs.app` checks require real-desktop verification outside a sandbox; Win32 `NativeWindowOwner.Set` sibling slotting above an attached `AvatarTubeWindow` (`ChaosWebViewHost.cs:1041-1046`) depends on `AvatarTubeWindow` exposing `SinkToMainZOrder`/`AttachedHandleOrZero`, which belongs to `avatar-tube-window`.)*

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| shell-just-drop | Rent `Topmost`, toggle `CanResize`, call `Activate()`, and ellipsis-trim title in Just Drop `HostOwnedFullscreen` | `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:131`; `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:622,656,707-713,732,744,753,762,765,778` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:164-205,250-286` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`, `Tests/CCP.Avalonia.Tests/JustDropWindowTests.cs` | ~65 | No |
| shell-just-drop | Isolate Just Drop persistent browser profile on Linux (WebKitGTK/WPE) via `WebHost.PersistentUserDataFolder` | `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:125`; `ConditioningControlPanel/Services/JustDrop/JustDropService.cs:29-31` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:141`; `CCP.Avalonia/Views/Controls/WebHost.axaml.cs:93-122` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`, `Tests/CCP.Avalonia.Tests/JustDropBrowserOptionsTests.cs` | ~40 | No |
| shell-just-drop | Guard `JustDropOwner` on `BuildingHiddenForBoot`, run immediate repair when owner is down, and add element visibility bounce to `ResyncRenderVisibility` | `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:980-985,1159-1202` | `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs:33-57`; `CCP.Avalonia/Platform/NativeWindowOwner.cs:90-103` | `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs`, `CCP.Avalonia/Platform/NativeWindowOwner.cs`, `Tests/CCP.Avalonia.Tests/JustDropOwnerTests.cs` | ~95 | No |

---

#### FREE Candidates (Detailed)

##### 1. Rent `Topmost`, toggle `CanResize`, call `Activate()`, and ellipsis-trim title in Just Drop `HostOwnedFullscreen`

- **Title:** Rent `Topmost`, toggle `CanResize`, call `Activate()`, and ellipsis-trim title in Just Drop `HostOwnedFullscreen`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:131` sets `HostOwnedFullscreen = true`.
  - `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:707-713` (`HookHostFullscreenInput`) rents `Topmost` rather than holding it unconditionally (`#905`): `Deactivated` drops `_window.Topmost = false` so modals/other windows are never trapped behind the fullscreen page, and `Activated` restores `_window.Topmost = true` while `_isFullscreen` is true so the active fullscreen page clears the taskbar.
  - `ChaosWebViewHost.cs:732,744,753` (`EnterHostFullscreen`) sets `ResizeMode = NoResize`, refreshes native owner, and sets `_window.Topmost = true`; `LeaveHostFullscreen` (`:762,765,778`) clears `_window.Topmost = false`, restores `ResizeMode = CanResize`, and refreshes native owner; `SetFullscreen` (`:622`) calls `_window.Activate()`.
  - `ChaosWebViewHost.cs:656` sets `TextTrimming = TextTrimming.CharacterEllipsis` on the strip title `TextBlock`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:250-286` (`SetJustDropFullscreen`) only toggles `WindowState` (`FullScreen` / `Normal` / `Maximized`) and restores bounds. It never sets `Topmost = true` on enter (even though `CCP.Avalonia/Platform/NativeWindowOwner.cs:51` already preserves `HWND_TOPMOST` when `window.Topmost` is true!), never clears `Topmost = false` on exit, never toggles `CanResize`, never hooks `Activated`/`Deactivated` to rent `Topmost` (compare the existing Avalonia pattern in `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserFullscreen.cs:144-182,222-224`), and never calls `Activate()` on toggle.
  - `GameWindow.JustDrop.cs:182-187` constructs the `"Just Drop"` strip `TextBlock` without `TextTrimming = TextTrimming.CharacterEllipsis`.
  - Verified against all 558 open PRs (`#4048`, `#5676`, `#5736`, `#5749`, `#5868`, `#5960`): none touch `Topmost`, `Activated`/`Deactivated`, or `CanResize` on `GameWindow.JustDrop.cs`.
- **Exact Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs` (hook `Activated`/`Deactivated` in `BuildJustDropChrome` to rent `Topmost` while `WindowState == WindowState.FullScreen`; set `CanResize = false`, `Topmost = true` on fullscreen enter and `Topmost = false`, `CanResize = true` on exit, plus `Activate()` when visible and `TextTrimming = TextTrimming.CharacterEllipsis` on the strip title)
  - `Tests/CCP.Avalonia.Tests/JustDropWindowTests.cs` (red-green TDD: assert enter sets `Topmost == true` & `CanResize == false`, exit clears `Topmost == false` & restores `CanResize == true`, `Deactivated` during fullscreen drops `Topmost`, `Activated` during fullscreen restores `Topmost`, `Activated` while windowed keeps `Topmost == false`, and strip title uses `CharacterEllipsis`)
- **Estimate (changed lines incl. test):** ~65 lines (~20 production lines + ~45 test lines).
- **Safety-adjacent:** No (prevents z-order/modal trapping, but panic teardown already closes the window unconditionally via `PanicSurfaces` `"games"`).

##### 2. Isolate Just Drop persistent browser profile on Linux (WebKitGTK/WPE) via `WebHost.PersistentUserDataFolder`

- **Title:** Isolate Just Drop persistent browser profile on Linux (WebKitGTK/WPE) via `WebHost.PersistentUserDataFolder`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:125` assigns dedicated `UserDataFolderName = "browser_data_justdrop"`, and `ConditioningControlPanel/Services/JustDrop/JustDropService.cs:29-31` specifies that the shop has its own persistent profile so site login cookies survive restarts and remain isolated from other hosts.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:141` only sets `Web.WindowsUserDataFolder = Path.Combine(CorePaths.UserData, "browser_data_avalonia_justdrop")`.
  - `CCP.Avalonia/Views/Controls/WebHost.axaml.cs:117-122` (`ApplyWindowsOptions`) ignores non-Windows `WebViewEnvironmentRequestedEventArgs`, whereas `WebHost.ApplyPersistentProfile` (`WebHost.axaml.cs:93-114`, already used by `RaceCloudWindow.cs:34-36` and covered by `WebHostPersistentProfileTests.cs`) configures `UserDataFolder` on Windows WebView2, `BaseDataDirectory` / `BaseCacheDirectory` / `EphemeralDataManager = false` on Linux WebKitGTK, and `DataDirectory` / `CacheDirectory` on Linux WPE.
  - Because `Web.PersistentUserDataFolder` is left null on Just Drop, Linux WebKitGTK/WPE never isolates or forces non-ephemeral persistence into `browser_data_avalonia_justdrop`.
  - Verified against all 558 open PRs: 0 open PRs touch `PersistentUserDataFolder` for Just Drop.
- **Exact Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs` (set `Web.PersistentUserDataFolder = folder` alongside `Web.WindowsUserDataFolder = folder` — keeping `WindowsUserDataFolder` so existing assertions in `JustDropWindowTests.cs:329` keep passing — and `Directory.CreateDirectory(folder)` inside a guarded try/catch like `WebViewProfile.cs:30`)
  - `Tests/CCP.Avalonia.Tests/JustDropBrowserOptionsTests.cs` (red-green TDD: assert a Just Drop `GameWindow`'s `Web` sets `PersistentUserDataFolder` to `browser_data_avalonia_justdrop` and that `ApplyPersistentProfile` configures `WindowsWebView2EnvironmentRequestedEventArgs`, `GtkWebViewEnvironmentRequestedEventArgs` with `EphemeralDataManager == false`, and `LinuxWpeWebViewEnvironmentRequestedEventArgs`)
- **Estimate (changed lines incl. test):** ~40 lines (~5 production lines + ~35 test lines).
- **Safety-adjacent:** No.

##### 3. Guard `JustDropOwner` on `BuildingHiddenForBoot`, run immediate repair when owner is down, and add element visibility bounce to `ResyncRenderVisibility`

- **Title:** Guard `JustDropOwner` on `BuildingHiddenForBoot`, run immediate repair when owner is down, and add element visibility bounce to `ResyncRenderVisibility`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:980-985` (`RefreshNativeOwner`) treats `(_glueOwner as MainWindow)?.BuildingHiddenForBoot == true` as `ownerDown` (unlinked so an invisible boot-hidden panel never strips the player's taskbar button), and invokes `EnsureNativeVisible()` immediately when `ownerDown` in addition to the deferred `DispatcherPriority.Background` pass (`:955-957`).
  - `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:1159-1202` (`KickRenderVisibility`, tracked in the ledger row Part B as `Chaos/ChaosWebViewHost.cs:1111-1118,1178-1179`) performs two levers when re-driving WebView2 render visibility after a vetoed or healed hide: (1) sets `CoreWebView2Controller.IsVisible = true` (`:1185`), and (2) synchronously bounces the web element visibility `Hidden -> Visible` (`:1190-1192`) so the wrapper re-pushes visibility even if controller reflection/COM misses, then logs an `Information` diagnostic line (`:1197-1199`).
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs:45,52` checks only `shell.IsVisible && shell.WindowState != WindowState.Minimized`, ignoring `(shell as Windows.MainShellWindow)?.BuildingHiddenForBoot == true` (which already exists at `MainShellWindow.Companion.cs:44` and is toggled in `MainShellWindow.LauncherBoot.cs:15,37`).
  - `GameWindow.JustDropOwner.cs:50-56` only queues deferred `RepairVisibility`, omitting the immediate check when `!ownerUp`.
  - `CCP.Avalonia/Platform/NativeWindowOwner.cs:91-103` (`ResyncRenderVisibility`) only invokes COM `ICoreWebView2Controller.put_IsVisible(1)` and never performs a synchronous element visibility bounce (`IsVisible = false; IsVisible = true;` on the web element while keeping it attached to the visual tree) or logs the diagnostic line.
  - Verified against all 558 open PRs: 0 open PRs touch `NativeWindowOwner.cs` or `BuildingHiddenForBoot`; PR `#5749` only adds an early `OverlayBackend.X11` branch before `Refresh()`; PR `#5960` only renames `ResyncJustDropRender()` -> `ResyncWebRender()` without adding the element bounce or `BuildingHiddenForBoot` check.
- **Exact Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs` (add `BuildingHiddenForBoot` check to `ownerUp` and deferred guard; run immediate `RepairVisibility` + resync when `!ownerUp` alongside the deferred check; pass `Web.NativeView` or `Web` to `NativeWindowOwner.ResyncRenderVisibility`)
  - `CCP.Avalonia/Platform/NativeWindowOwner.cs` (in `ResyncRenderVisibility`, after the COM `put_IsVisible(1)` attempt, synchronously bounce the visible web control's `IsVisible` `false -> true` when the window is visible and non-minimized — with an optional test seam or observable `PropertyChanged` — and emit `Log.Information`)
  - `Tests/CCP.Avalonia.Tests/JustDropOwnerTests.cs` (red-green TDD: assert `BuildingHiddenForBoot = true` leaves `JustDropOwnerLinked == false`; assert immediate + deferred repair path when owner goes down; assert `ResyncRenderVisibility` bounces web element `IsVisible` `false -> true` when visible and skips when minimized/hidden)
- **Estimate (changed lines incl. test):** ~95 lines (~25 production lines + ~70 test lines).
- **Safety-adjacent:** No.

---

#### TAKEN Gaps (Open PRs Checked Across All 558 PRs)

| # | Gap | WPF (`origin/main`) | Open PR | Diff Evidence |
|---|---|---|---|---|
| 1 | Just Drop host bridge (`JustDropBridge`, `JustDropHapticDirector`, `caps-request`, `haptic`, `haptics-changed`, haptic stop on `session-exit`/`session-complete`/process-failed/close/panic) *(safety-adjacent: haptics stop on panic/close/crash)* | `Services/JustDrop/JustDropHostService.cs:66-67,157,276-377,433-435`; `Services/JustDrop/JustDropBridge.cs:11-108`; `Services/Haptics/JustDropHapticDirector.cs:21-78` | **#5676** (`avalonia-port/cloud-r72-s19-justdrop-host-a` -> `sync/73-linux`) | Adds `CCP.Core/Services/JustDrop/JustDropBridge.cs`, `CCP.Core/Services/Haptics/JustDropHapticDirector.cs`, wires `WatchJustDropToys`, `StopJustDropHaptics`, `HandleJustDropHostAsk` (`caps-request`, `haptic`, empty `assets-request` stub), early `caps-request` hold, and `JustDropHapticDirector.Stop()` on `session-exit`/`session-complete`/`BrowserProcessFailed`/`Closed`/`CloseAllForPanic`, with `JustDropBridgePortTests.cs` & `JustDropHostBridgeTests.cs`. |
| 2 | Local asset serving (`JustDropAssetHost` / `JustDropAssetMap`, `https://justdrop-assets.ccp/` + WebKitGTK `ccp-justdrop://` scheme twin, `assets-request` handling) | `Services/JustDrop/JustDropHostService.cs:65,118,150,326-338,439-440`; `Services/JustDrop/JustDropAssetHost.cs:24-253` | **#5736** (`avalonia-port/cloud-r72-s19-justdrop-host-b` -> `avalonia-port/cloud-r72-s19-justdrop-host-a`) | Adds `CCP.Core/Services/JustDrop/JustDropAssetHost.cs` (`JustDropAssetMap`), `CCP.Avalonia/Platform/JustDropAssetTransport.cs` (WebView2 `WebResourceRequested` + WebKitGTK `ccp-justdrop://` custom URI scheme with range/CORS/pipe streaming), wires `JustDropAssets` & `AnswerJustDropAssets` in `GameWindow.JustDrop.cs`, with `JustDropAssetHostPortTests.cs` & `JustDropWindowTests.cs`. *(Post-merge reviewer note: `#5736` predates `#5676`'s 2026-11-29 update, so `#5676`'s `caps-request` still hardcodes `images: 0, videos: 0` instead of `Task.Run(JustDropAssetMap.Count)`, and `#5736`'s `Web.ConfigureNative = ...` overwrites `SpiralWebView2Policy.Attach` from `GameWindow.cs:275` instead of chaining it.)* |
| 3 | Cross-platform document-start Escape (`CarrierExtension`) & WebKitGTK page-fullscreen confinement (`ConfinePageFullscreen`) | `Chaos/ChaosWebViewHost.cs:1240-1244,1580-1592,1658-1673` | **#4048** (`avalonia-port/cloud-r72-row4-shell-webview2-hosts` -> `avalonia-port/cloud-r72-row3-shell-webview2-hosts`) | Adds `WebHost.CarrierExtension` and `WebHost.ConfinePageFullscreen`, connects GTK `enter-fullscreen`/`leave-fullscreen` in `WebViewCarrier.cs`, installs `CarrierShim + JustDropEscapeScript` at document start on WebKitGTK, and adds `JustDropFullscreenTests.cs` & `JustDropNativeTests.cs`. |
| 4 | X11 keep-above-panel restacking (`RestackAboveIfBelow`) for Just Drop (and Dtrh/Pbp) | `Services/JustDrop/JustDropHostService.cs:134`; `Chaos/ChaosWebViewHost.cs:900-968` | **#5749** (`avalonia-port/cloud-r72-s11-chaos-webview-host-1` -> `port/7.2`) | Adds `X11Overlay.RestackAboveIfBelow` and wires `OverlayBackend.X11` periodic/event restacking in `GameWindow.JustDropOwner.cs` + `JustDropOwnerTests.cs`. |
| 5 | Generalize `ResyncJustDropRender()` -> `ResyncWebRender()` for FYP ghost wake | `Chaos/ChaosWebViewHost.cs:1159` | **#5960** (`avalonia-port/s21-fyp-ghost-wake` -> `avalonia-port/s21-fyp-standdown`) | Renames `ResyncJustDropRender()` to `ResyncWebRender()` in `GameWindow.JustDropOwner.cs` so `GameWindow.FypGhost.cs` can call it. |

*(Docs-only PR **#5868** `avalonia-port/cloud-r72-s12-shell-just-drop-1 -> port/7.2` edits only `docs/avalonia-parity.html` to record `#5676`/`#5736` prerequisites and adds zero code.)*

---

#### Skipped (Owner Areas)

- **Presets door / Takeaway shelf UI styling & layout (`ConditioningControlPanel/MainWindow/MainWindow.Takeaway.cs`):** lives inside the Presets door (owner-area exclusion; also covered by open PR `#5645` under `shell-takeaway`). The `shell-just-drop` integration hooks (`RefreshTakeawayShelf()` on availability change and `JustDropOrdersService.Invalidate()` + `RefreshTakeawayShelf()` on Just Drop window close, plus `LaunchJustDropReplay`) are already wired on `agy/base`.

---

### 10. `shell-play-tab`


- **Row ID:** `shell-play-tab`
- **Ledger status (`agy/base` @ `ab1886865d`):** `stub`
- **WPF reference (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/MainWindow/MainWindow.PlayTab.cs` (identical on `agy/base` and `origin/main`)
  - `ConditioningControlPanel/Views/Tabs/PlayTabView.xaml`, `PlayTabView.xaml.cs`, `PlayTabView.Cards.cs` (identical on `agy/base` and `origin/main`)
  - `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:570-614`, `MainWindow.Patreon.cs:441-456`, `MainWindow.Exclusives.cs:230-270`, `MainWindow.LabTab.cs:822-1026`, `MainWindow.xaml.cs:299,515-519,3025-3062`
  - `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs`, `BackRoomBridge.cs`, `BackRoomVoice.cs`, `BackRoomFxServices.cs`, `BreakoutAccess.cs`, `BreakoutHostService.cs`
  - `ConditioningControlPanel/Services/Launcher/LauncherCatalogue.cs:249-350`
  - `ConditioningControlPanel/Services/Arcademy/ArcademyHostService.cs`, `Services/GoonGame/GoonHostService.cs`
- **Avalonia / Core target (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Tabs/PlayTabView.axaml`, `PlayTabView.axaml.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.PlayTab.cs`, `MainShellWindow.TabNavigation.cs:141-281,394-410`, `MainShellWindow.LabTab.cs`, `MainShellWindow.Patreon.cs:55`, `MainShellWindow.Exclusives.cs:74-104`, `MainShellWindow.HelpButtons.cs:37-38`
  - `CCP.Avalonia/Views/Games/GameWindow.cs`, `GameWindow.Breakout.cs`, `GameWindow.BreakoutPanic.cs`, `GameWindow.BackRoomRain.cs`, `GameWindow.Escape.cs`, `GameWindow.Arcademy.cs`, `GameWindow.ArcademyAssets.cs`, `GameWindow.Goon.cs`, `GameWindow.GoonShare.cs`
  - `CCP.Core/Services/BackRoom/BackRoomWire.cs`, `BackRoomBridge.cs`, `BackRoomContracts.cs`
- **Summary counts:** **4 FREE**, **8 TAKEN** (plus Goon online-duel/Discord/ducking bridges blocked on `#5489`), **1 Skipped (Owner Area)**

---

#### Already Ported on `agy/base` (Verified Against `origin/main`)

##### Play Wall & Shell Wiring (Complete except `#5646` `CameraHeldOff` and `#5993` `OpenFypFeed`)
- **Card wall & Declutter wave 2 (`PlayTabView.axaml:227-935`, `PlayTabView.axaml.cs:43-52`):** Collapsed `ZoneGames` / `GamesGrid` in exact 3-column WPF order (Breakout Demo, Breakout, Goon, Piece by Piece, Back Room, DtRH, Arcademy, Racing Thoughts, Racing Thoughts Classic, Web App), `TOGETHER` (Remote Control, 168 px tall plate), `EYES` (read-only `WebcamStatusChipPlay` + Gaze Minigame, Focus Gaze, Blink Trainer), `SESSIONS` (Graded Intake, For You, Lockdown Mode), and `MORE` (Loom strip). Living-metal rims (`TierFxBorder`), tier badges, lockbands, and scrims all match WPF.
- **Painter & live refreshes (`PlayTabView.axaml.cs:56-103,230-277`, `MainShellWindow.Patreon.cs:55`):** All 10 tier lockbands (`PlayLockBreakout`..`PlayLockDtrh`), `FREE TODAY` re-stamps (`PlayBadgeRemote`, `PlayBadgeFyp`, `PlayBadgeDtrh` suppressed for owners), Graded Intake 4-state pass copy (`Premium` / `Available` + Home pass button / `Spent` singular & plural / `NeedsLogin`), repainted on attach, tab visibility, `IntakePass.PassStateChanged`, `LanguageChanged`, and `RefreshEntitlementVeils` (ShowTab, sign-in/out, TierChanged, TodayChanged).
- **Hero art & mod framing (`PlayTabView.axaml.cs:114-183`):** All 16 hero plates + `BreakoutCardArt.Demo`/`Full`, decode widths matching WPF `MainWindow.xaml.cs:3025-3051`, `ModArtFramingRegistry` surfaces (`SurfacePlayCard`, `SurfacePlayCardTall`, `SurfaceLoomStrip`), repainted on `CoreMods.ModChanged`.
- **Zone scrolling, help buttons, & navigation shims (`PlayTabView.axaml.cs:185-225,286-461`, `MainShellWindow.PlayTab.cs:18-84`, `MainShellWindow.TabNavigation.cs:271-281,394-410`, `MainShellWindow.Exclusives.cs:74-103`, `MainShellWindow.HelpButtons.cs:37-38`):** `ScrollToTop`, `ScrollToZone` + `NavGlow.Once`, `OpenPlayWebApp` + `RetireWebBannerBeat`, `StartMantraSession` (focus existing or start + open), `OpenFocusGazeSwitch`, `OpenGazeMinigame` (Lab-gated), Focus Gaze toggle (`SyncFocusGazeToggle`, `RefreshFocusGazeStatus`, tier/consent/webcam/calibration gates, `InitializeFocusGaze` + `RestartFocusGazeCameraAtBootAsync` + `Closed -> Detach`), `HelpBtnPlayGazeMinigame` / `HelpBtnPlayFocusGaze`, `BtnPlayRacingThoughtsClassic_Click` (`RacingAccess.CanLaunch` is true with `PurchaseDoorArmed = false`).

##### Breakout Standalone Host Already on `agy/base`
- Launch doors (`breakoutdemo` free, `breakout` Lab-gated, switch confirmation dialog), presence (`PresenceActivity.Breakout`), kept-Escape pause (`GameWindow.Escape.cs:27`), 2-press panic ladder + camera/Blink Trainer stop (`GameWindow.BreakoutPanic.cs:12-35`, `MainShellWindow.PanicKey.cs:150-151`), minimise suspend (`GameWindow.BackRoomRain.cs:18-24`), `init` & live `settings` (motion, intensity, intensityChoice, gates, media, invertLook, audio, plans, `br_` lexicon), consent-gated online clip pool + local/bundled fallback (`GameWindow.Breakout.cs:40-184`), `breakout-wall` Sparkles claims (`GameWindow.cs:513-516`), `haptic` routing + teardown stops (`GameWindow.Breakout.cs:187-194`), `funnel` checkout gating (`GameWindow.cs:508-512`), audio `room-option` keys (`subVolume`/`sfxVolume`/`musicVolume`), and `fx` rain/glitch-wash/gif-full/subliminal bridges (`GameWindow.BackRoomRain.cs`).

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| shell-play-tab | Persist Breakout non-audio `room-option` settings & niche list via `BackRoomWire.ApplyRoomOption` | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:64-91,123-150,440-445`; `Services/BackRoom/BackRoomBridge.cs:240-244,262-321` | `CCP.Core/Services/BackRoom/BackRoomWire.cs:7-30`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:278-298` | `CCP.Core/Services/BackRoom/BackRoomWire.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `Tests/CCP.Core.Tests/BackRoomWireTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutAudio.cs` | ~115 | No |
| shell-play-tab | Handle Breakout spoken subliminal words (`word.speak` / `word.stop` -> `word-ack`, recorded clips only) | `ConditioningControlPanel/Services/BackRoom/BackRoomVoice.cs:41-192,256-267,352-369`; `Services/BackRoom/BackRoomBridge.cs:218-224,521-547`; `Services/BackRoom/BackRoomHostService.cs:189-190,231,431` | `CCP.Avalonia/Views/Games/GameWindow.cs:315,500-578`; `CCP.Avalonia/Views/Games/GameWindow.BreakoutPanic.cs:24-26`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:22` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.BreakoutVoice.cs`, `CCP.Avalonia/Views/Games/GameWindow.BreakoutPanic.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutVoice.cs` | ~190 | Yes |
| shell-play-tab | Send `bubbleSkin` in Breakout `init`/`settings` frames and push live on `WornLooks.Changed` | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:691,697-698,712` | `CCP.Avalonia/Views/Games/GameWindow.cs:611-631`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:256-267,312-355` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs` | ~65 | No |
| shell-play-tab | Push live `sp` & `UnifiedId` access updates, note `station-open` in `FeatureDayLog`, and award Breakout picture FX Flash XP | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:435,793,799-800`; `Services/BackRoom/BackRoomBridge.cs:186-192`; `Services/BackRoom/BackRoomFxServices.cs:33,39-43` | `CCP.Avalonia/Views/Games/GameWindow.cs:500-578`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:232-254`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:33-37` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs` | ~105 | No |

---

#### FREE Candidates (Detailed)

##### 1. Persist Breakout non-audio `room-option` settings & niche list via `BackRoomWire.ApplyRoomOption`

- **Title:** Persist Breakout non-audio `room-option` settings & niche list via `BackRoomWire.ApplyRoomOption`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/BackRoom/BackRoomBridge.cs:240-244,262-321` parses and validates 12 `room-option` keys: `tunnel`, `melt`, `invertLook`, `welcomeSeen` (bool), `intensity` (`calm`|`normal`|`full`), `mediaSource` (`auto`|`local`|`online`|`mixed`|`bundled`), `subVolume`/`sfxVolume`/`musicVolume` (0..100), and `mediaSubAdd`/`mediaSubRemove`/`mediaSubToggle` (whitelisted subreddit regex).
  - `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:64-91,123-150,440-445` applies ALL 12 options in `ApplyRoomOption(s, option, breakout: _breakoutPage)` (writing `Breakout*Volume` when `breakout == true`, and all other room/niche options on both Breakout and Back Room, enforcing case-insensitive dedupe, `BackRoomMediaSubCap`, removing disabled flag on niche delete, and refusing toggle of an unlisted niche), then saves `App.Settings`. `PropertyChanged` then pushes the updated `settings` frame and resets the remote clip pool when media source/niches change.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/BackRoom/BackRoomBridge.cs:262-321` ALREADY parses all 12 keys in `ReadRoomOption`.
  - `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:240-254` (`OnBreakoutSettingChanged`) ALREADY listens for `BackRoomTunnel`, `BackRoomMelt`, `BackRoomInvertLook`, `BackRoomFxIntensity`, `BackRoomMediaSource`, `BackRoomMediaSubs`, and `BackRoomMediaSubsOff`, disposing media and pushing `PushBreakoutSettings()`.
  - However, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:278-298` (`HandleBreakoutOption`) short-circuits on `if (option?.Level is not int level) return;` and ONLY handles the 3 audio volume keys, silently dropping the other 9 validated options (explicitly noted in the ledger row).
- **Exact Avalonia/Core files to change (ponytail sizing):**
  - `CCP.Core/Services/BackRoom/BackRoomWire.cs`: add `ApplyRoomOption(AppSettings s, BackRoomBridge.RoomOption option, bool breakout = false)` with `AddNiche`/`RemoveNiche`/`ToggleNiche` (returns `bool` changed, reusable by Back Room when `#3553` lands).
  - `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`: replace the inline 3-key switch in `HandleBreakoutOption` with `BackRoomWire.ApplyRoomOption(CoreSettings.Current, option, breakout: true)` + `CoreSettings.Service?.Save()` when changed.
  - `Tests/CCP.Core.Tests/BackRoomWireTests.cs`: failing-first unit tests for all 12 option keys, case-insensitive niche dedupe/cap/remove-clears-off/toggle-ignores-unlisted, and `breakout: true` vs `false` volume isolation.
  - `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutAudio.cs`: update line 51-53 (which previously asserted `tunnel` was dropped when only audio keys existed) to assert an unknown key is dropped, and add headless test verifying non-audio `room-option` frames persist, repaint `settings`, and stay dropped after `exit`.
- **Open PR verification (`by-file` across all 558 PRs):** `BackRoomWire.cs` (0 PRs), `BackRoomWireTests.cs` (0 PRs), `GameWindowTests.BreakoutAudio.cs` (0 PRs), `GameWindow.Breakout.cs` (`#4066` only — superseded `UpdateBreakoutSuspension` hunk, unrelated to `HandleBreakoutOption`). `#3553` only adds `GameWindow.BackRoom.cs` and does not wire `ApplyRoomOption` into `BackRoomWire` or `GameWindow.Breakout.cs`.
- **Estimate (changed lines incl. test):** ~115 lines (~45 Core, ~10 Avalonia, ~60 tests).
- **Safety-adjacent:** No (does not touch Panic/Lockdown/safeword/close/webcam/audio duck/Chaster; `MotionLevel` clamp in `BackRoomWire.IntensityWire` stays intact).

##### 2. Handle Breakout spoken subliminal words (`word.speak` / `word.stop` -> `word-ack`, recorded clips only)

- **Title:** Handle Breakout spoken subliminal words (`word.speak` / `word.stop` -> `word-ack`, recorded clips only)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/BackRoom/BackRoomBridge.cs:218-224,521-547` handles `word.speak` (off UI thread, bounded to `MaxWordLength = 200`, replies with exactly one `{ type = "word-ack", token, source, durationMs }`, returning `source = "none", durationMs = 0` immediately if quiet/empty/oversize) and `word.stop` (immediately cuts active playback). `Suspend(true)` (panic/minimise), `CancelFx` (`exit`), and close also stop voice (`Law VI`).
  - `ConditioningControlPanel/Services/BackRoom/BackRoomVoice.cs:41-192,256-267,352-369` resolves ONLY recorded audio (no synthetic speech): enabled `KeywordTrigger` `PlayAudioAction` / `AudioFilePath` -> `FindLinkedAudio` (active mod `flashes_audio`, shared `sub_audio` per `SpokenClipRule`) -> bundled `Resources/Audio/backroom/words/words.json` preset -> `"none"`. Plays via `AudioService.PlayOneShot` at `(BreakoutSubVolume / 100)^1.5` (tag `"br-word"`), cutting any previous word handle.
  - `Assets/web/backroom/stations/breakout/station.js:32,702` and `Assets/web/backroom/shared/hypno/voice.js:46-67` send `word.speak` and `word.stop` from standalone Breakout and wait up to `ACK_MS = 1200` ms for `word-ack`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Games/GameWindow.cs:500-578` has no `word.speak` or `word.stop` cases — both hit `default: unhandled page message`, so every Breakout spoken word stalls `voice.js` for 1200 ms and stays silent.
  - Meanwhile, `CCP.Core/Services/SubliminalWhisper.cs:51-61,88-152` ALREADY provides `Normalize`, `FindLinkedAudio`, `FindNeutralClip`, `FindPresetClip`, `WordsRoot`, `Manifest`, and `CCP.Avalonia/Platform/LibVlcAudio.cs:217,230-275` ALREADY provides stoppable `CoreAudio.PlayStoppable(path, volume, tag, onStarted, onFinished)`!
- **Exact Avalonia/Core files to change (ponytail sizing):**
  - `CCP.Avalonia/Views/Games/GameWindow.BreakoutVoice.cs` (new partial): `HandleBreakoutWordSpeak(JObject)` + `StopBreakoutVoice()` reusing `SubliminalWhisper.Normalize`/`FindLinkedAudio`/`FindPresetClip`, enabled `KeywordTriggers` lookup (`BackRoomVoice.FindPlayerClip` rule), `(BreakoutSubVolume / 100f)^1.5` volume (optionally scaled if `message["volume"]` is present, or matching WPF's `SubVolume(s, true)`), `CoreAudio.PlayStoppable` handle tracking so a new word cuts the prior one, immediate `word-ack` (`source = "none", durationMs = 0`) when quiet/empty/oversize/missing, and testable clip/play seams. Add `shortcut:` comment for reversed-sample WAV rendering (Avalonia does not ship NAudio on Linux; WPF itself falls back to playing forwards at `BackRoomVoice.cs:129-131` when reversal is unavailable).
  - `CCP.Avalonia/Views/Games/GameWindow.cs`: dispatch `case "word.speak" when IsBreakout:` and `case "word.stop" when IsBreakout:`, and call `StopBreakoutVoice()` on `station-close` (`"breakout"`), `exit`, and `Closing`.
  - `CCP.Avalonia/Views/Games/GameWindow.BreakoutPanic.cs`: call `w.StopBreakoutVoice()` on panic press 1 (`HandleBreakoutPanic:24`).
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`: call `StopBreakoutVoice()` on minimise (`RoomMinimizedChanged:22`).
  - `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutVoice.cs` (new): failing-first headless tests covering resolution order (trigger clip -> linked -> preset -> none), oversize/empty/quiet immediate `none` ack, replacement cutting prior clip, and `word.stop` / minimise / panic / exit / close cutting playback.
- **Open PR verification (`by-file` + `search` across all 558 PRs):** `check_prs.py search "BackRoomVoice|word\.speak"` = 0 matches; `GameWindow.BreakoutPanic.cs` = 0 PRs; `GameWindow.BackRoomRain.cs` (`#5857` only, touches `BackRoomFlashBridge` ctor on line 34, not `RoomMinimizedChanged`).
- **Estimate (changed lines incl. test):** ~190 lines (~110 production + ~80 tests).
- **Safety-adjacent:** **Yes** — touches `GameWindow.BreakoutPanic.cs` panic press-1 stop and `GameWindow.cs` close/exit cleanup to guarantee audio stops immediately on panic and close (Law VI).

##### 3. Send `bubbleSkin` in Breakout `init`/`settings` frames and push live on `WornLooks.Changed`

- **Title:** Send `bubbleSkin` in Breakout `init`/`settings` frames and push live on `WornLooks.Changed`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:691,697-698,712` computes `BubbleSkinWire()` via `BubbleCore.BubbleSkinChoice.Current()` (default `"soap"`) and sends `bubbleSkin` in both `init` and `settings`.
  - `Assets/web/backroom/stations/breakout/play.html:63`, `station.js:689-690`, and `bubble-wear.js:7` read `init.bubbleSkin` and `settings.bubbleSkin` so Breakout's picture bubbles draw the player's worn bubble skin.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Bubbles/BubbleSkins.cs:23-62` (`BubbleSkinChoice`) and `CCP.Core/Services/Prizes/WornLooks.cs:57-79` (`WornLooks.BubbleSkin()`, `WornLooks.Changed`) are already in `CCP.Core`.
  - `CCP.Avalonia/Views/Games/GameWindow.cs:611-631` (`InitMessage`) and `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:256-267` (`PushBreakoutSettings`) omit `bubbleSkin` completely, and `StartBreakoutAccessWatch`/`StopBreakoutAccessWatch` never listen to `WornLooks.Changed`.
- **Exact Avalonia/Core files to change (ponytail sizing):**
  - `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`: add `BreakoutBubbleSkin()` (`BubbleSkinChoice.Resolve(BubbleSkinChoice.Worn?.Invoke() ?? WornLooks.BubbleSkin())`, avoiding touching `App.axaml.cs`), include `bubbleSkin = BreakoutBubbleSkin()` in `PushBreakoutSettings()`, and subscribe/unsubscribe `WornLooks.Changed` (filtering `slot == WornLooks.Bubble` -> `Dispatcher.UIThread.Post(PushBreakoutSettings)`) in `StartBreakoutAccessWatch` / `StopBreakoutAccessWatch` (zero leak on close).
  - `CCP.Avalonia/Views/Games/GameWindow.cs`: add `frame["bubbleSkin"] = BreakoutBubbleSkin();` in `InitMessage()`.
  - `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs`: failing-first headless tests asserting `init.bubbleSkin` defaults to `"soap"`, reflects a worn drawn skin (`fx.bubble.heart` -> `"heart"`), falls back to `"soap"` for unknown/undrawn ids, pushes a live `settings.bubbleSkin` frame on `WornLooks.Raise(WornLooks.Bubble)`, and unsubscribes on close.
- **Open PR verification (`by-file` + `search` across all 558 PRs):** `check_prs.py search "bubbleSkin|BubbleSkin|WornLooks"` = 0 matches; `#5986` (`CCP_SHOP_PREVIEW=1`) wires `ShopPreviewBackend` into `WornLooks` in `App.axaml.cs` and `GameWindow.PrizeCounter.cs` only, never touching `GameWindow.cs` or `GameWindow.Breakout.cs`.
- **Estimate (changed lines incl. test):** ~65 lines (~15 production + ~50 tests).
- **Safety-adjacent:** No.

##### 4. Push live `sp` & `UnifiedId` access updates, note `station-open` in `FeatureDayLog`, and award Breakout picture FX Flash XP

- **Title:** Push live `sp` & `UnifiedId` access updates, note `station-open` in `FeatureDayLog`, and award Breakout picture FX Flash XP
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:793,799-800`:
    - `OnSettingsReplaced`: pushes `{ type = "sp", sp = s.SkillPoints, reason = "sync" }` alongside `settings`.
    - `OnSettingChanged`: `UnifiedId` change re-evaluates `PushBreakoutAccess()` immediately; `SkillPoints` change pushes `{ type = "sp", sp = s.SkillPoints, reason = "earn" }`.
  - `ConditioningControlPanel/Services/BackRoom/BackRoomBridge.cs:186-192` + `BackRoomHostService.cs:435`: `station-open` validates station id and calls `App.FeatureDayLog?.Note("e_backroom_" + open)` (`play.html:144` sends `{ type: 'station-open', station: 'breakout' }` on every launch).
  - `ConditioningControlPanel/Services/BackRoom/BackRoomFxServices.cs:33,39-43`: constructs `BackRoomFx` with `xp: PayPictureXp` (`baseXp * RollLuckyFlash()`, `XPSource.Flash`), so shown Breakout picture FX award Flash XP.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:232-254`: `OnBreakoutSettingsReplaced` does not push `sp`; `OnBreakoutSettingChanged` ignores both `UnifiedId` and `SkillPoints`.
  - `CCP.Avalonia/Views/Games/GameWindow.cs:500-578`: `station-open` falls through to `default: unhandled page message 'station-open'` and never notes `e_backroom_breakout` in `App.FeatureDayLog`.
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:33-37`: `new BackRoomFx(...)` omits `xp:` completely, even though `FlashFxRules.RollLucky` (`CCP.Core/Services/Flash/FlashFxRules.cs:30`), `SkillTreeRules.HasSkill`, and `CoreProgression.AddXP(..., "Flash")` already exist.
- **Exact Avalonia/Core files to change (ponytail sizing):**
  - `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`: in `OnBreakoutSettingsReplaced`, post `{ type = "sp", sp = CoreSettings.Current.SkillPoints, reason = "sync" }`; in `OnBreakoutSettingChanged`, dispatch `PushBreakoutAccess()` on `UnifiedId` and post `{ type = "sp", sp = s.SkillPoints, reason = "earn" }` on `SkillPoints`.
  - `CCP.Avalonia/Views/Games/GameWindow.cs`: handle `case "station-open" when IsBreakout:` validating `BackRoomBridge.Station(o)` and calling `App.FeatureDayLog?.Note("e_backroom_" + open)`.
  - `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`: pass `xp: PayBreakoutPictureXp` (defaulting to `CoreProgression.AddXP(baseXp * FlashFxRules.RollLucky(SkillTreeRules.HasSkill(CoreSettings.Current, FlashFxRules.LuckySkillId), 0, false, Random.Shared), "Flash")`, testable via internal seam) into `new BackRoomFx(...)`.
  - `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs` and `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs`: failing-first headless tests for `sp` earn/sync frames, `UnifiedId` access re-check, `station-open` day-log note (and invalid station drop), and `GifFull` shown callback awarding Flash XP.
- **Open PR verification (`by-file` across all 558 PRs):** Zero PRs touch `OnBreakoutSettingChanged`/`OnBreakoutSettingsReplaced`, `station-open`, or `BackRoomFx` `xp:` (`#5857` only adds `port`/`resolve` args to `new BackRoomFlashBridge(...)` on line 34 of `GameWindow.BackRoomRain.cs`).
- **Estimate (changed lines incl. test):** ~105 lines (~25 production + ~80 tests).
- **Safety-adjacent:** No.

---

#### TAKEN Gaps (Open PRs Checked Across All 558 PRs)

1. **TAKEN (`#5646`) — Focus Gaze manual camera stop hold-off (`CameraHeldOff` / `HoldCameraOff(false)`)** *(Safety-adjacent: webcam)*
   - **WPF (`origin/main`):** `MainWindow/MainWindow.LabTab.cs:883,945` (`RestartFocusGazeCameraAtBoot` skips start when `CameraHeldOff == true`; `ChkFocusGaze_Changed` clears `HoldCameraOff(false)` on manual ON).
   - **Avalonia (`agy/base`):** `MainShellWindow.LabTab.cs:33` and `PlayTabView.axaml.cs:392` omit `CameraHeldOff` / `HoldCameraOff(false)`.
   - **PR evidence:** `#5646` (`avalonia-port/cloud-r72-s19-camera-held-off -> sync/73-linux`): diff adds `Platform.WebcamTracker.HoldCameraOff(false)` in `PlayTabView.axaml.cs:392` and `if (webcam.IsRunning || CoreSettings.Current.CameraHeldOff) return;` in `MainShellWindow.LabTab.cs:33`.

2. **TAKEN (`#5770`, `#5771`, `#5772`, `#5773`, `#5781`, `#5782`, `#5914`, `#5156`) — Arcademy host, Play door, init, panic ladder, settings, remote/local assets, class results & Sparkles claim, student ID, annex-stats, presence** *(Safety-adjacent: Panic/Escape)*
   - **WPF (`origin/main`):** `Services/Arcademy/ArcademyHostService.cs`
   - **Avalonia (`agy/base`):** `GameWindow.cs:75` (`RegisterArcademy` unimplemented), `PlayTabView.axaml:370` (`BtnPlayArcademy` disabled), `GameWindow.Arcademy.cs` (heartbeat/basic settings only), `GameWindow.ArcademyAssets.cs` (empty stub).
   - **PR evidence:** Full 6-PR stack `#5770 -> #5771 -> #5772 -> #5773 -> #5781 -> #5782` plus `#5914` (`ArcademyPresenceService`) and `#5156` (Sparkles claim readers) covers registration, Play door activation (`#5772`), kept-Escape + 2-press panic ladder + audio-only toast (`#5770`), browser-video suspension + remote assets + live settings (`#5771`), class results/rewards/Sparkles claim (`#5772`), local samples/sub probes/share card (`#5773`), student ID + annex-stats (`#5781`), `settings.localAssets` (`#5782`), and presence (`#5914`).

3. **TAKEN (`#5489`, `#5743`, `#5947`, `#5316`, `#5156`; online duel/Discord/panel-ducking blocked on `#5489`) — Goon Game registration, Play door, init, fullscreen, toy cues, match-result Sparkles claim, open-prime, online media & share cards** *(Safety-adjacent: Panic/Escape)*
   - **WPF (`origin/main`):** `Services/GoonGame/GoonHostService.cs`, `GoonShareCardHandler.cs`
   - **Avalonia (`agy/base`):** `GameWindow.cs:73` (`RegisterGoon` unimplemented), `PlayTabView.axaml:288` (`BtnPlayGoon` disabled), `GameWindow.Goon.cs` (watchdog + cache bridge only).
   - **PR evidence:** `#5489` (`avalonia-port/cloud-r72-s9-views-tab-play-2`) implements `RegisterGoon`, Play door, `fullscreen-set`, `toy-pattern`/`toy-stop` (`GoonToyCues`), `match-result` Sparkles claim, `open-prime`, `net-post` offline stub, recovery windowed mode, and presence; `#5947` (`#5316` recut) and `#5743` implement `GameWindow.GoonMedia.cs` online media & share cards. Remaining Goon bridges (`net-post` real online duel relay, stakes, room-code, last-opponent-clear, rp-state, Discord preferences/DM/peer card, panel ducking, transfer pool/cache URL mapping) remain blocked on `#5489` landing first so Goon is reachable through a real user path.

4. **TAKEN (`#3553`) — Back Room casino host (`RegisterBackRoom`, `GameWindow.BackRoom.cs`, SP relay, Escape-pause, panic ladder, room options, panel ownership)** *(Safety-adjacent: Panic/Escape)*
   - **WPF (`origin/main`):** `Services/BackRoom/BackRoomHostService.cs`
   - **Avalonia (`agy/base`):** `GameWindow.cs:74` (`RegisterBackRoom` unimplemented), `PlayTabView.axaml:326` (`BtnPlayBackRoom` disabled).
   - **PR evidence:** `#3553` (`avalonia-port/cloud-r72-pb-ctrl-sparkle-wallet`) registers `BackRoomId`, adds `GameWindow.BackRoom.cs` (SP relay, `BackRoomBridge`, room options, Escape-pause, panic ladder), and updates `BackRoomWindowTests.cs`.

5. **TAKEN (`#5857`) — Breakout flash media loopback URL resolution in `BackRoomFlashBridge` / `GameWindow.BackRoomRain.cs`**
   - **WPF (`origin/main`):** `Services/BackRoom/BackRoomFxServices.cs:102-123`
   - **Avalonia (`agy/base`):** `Views/BackRoom/BackRoomFlashBridge.cs:13-25`, `Views/Games/GameWindow.BackRoomRain.cs:33-36`
   - **PR evidence:** `#5857` (`avalonia-port/cloud-r72-s12-chaos-flash-overlay-1`) passes `_server?.Port` and loopback URL resolver to `BackRoomFlashBridge` with `BackRoomFlashBridgeTests.cs`.

6. **TAKEN (`#4066`) — Breakout `play.html` / `station.js` late-init re-mount fix**
   - **Web/Avalonia:** `Assets/web/backroom/stations/breakout/play.html:123`, `station.js:708-718`
   - **PR evidence:** `#4066` (`avalonia-port/cloud-r72-row4-shell-play-tab`) carries the late-init re-mount fix and `late-init.browser.test.mjs` (its other hunks were already restacked onto `agy/base` in b203).

7. **TAKEN (`#5749`) — Keep game windows owned above the panel (`AttachEligibleGameOwner`)**
   - **WPF (`origin/main`):** `Services/BackRoom/BackRoomHostService.cs:372` (`OwnedByMainWindow = true`)
   - **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Games/GameWindow.cs:180-182` (only attaches `JustDropId`)
   - **PR evidence:** `#5749` (`avalonia-port/cloud-r72-s11-chaos-webview-host-1`) replaces `JustDropId`-only attach with `window.AttachEligibleGameOwner(shell)`.

8. **TAKEN (`#5993`) — `ShowTab("fyp")` routes through `GameWindow.OpenFypFeed()`**
   - **WPF (`origin/main`):** `MainWindow/MainWindow.TabNavigation.cs:248`, `PlayTabView.Cards.cs:114-115`
   - **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:171` calls `GameWindow.Launch(FypId)`.
   - **PR evidence:** `#5993` (`avalonia-port/gap-app-startup`) switches line 171 to `Games.GameWindow.OpenFypFeed()`.

---

#### Skipped (Owner Areas) & Out-of-Scope Notes

- **Skipped (Owner Area — Brain Drain / Undertow):** `RainSink.BrainDrain` / `ReleaseBrainDrain` (`CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:82,88`; WPF `BackRoomFxServices.cs:278,284-326,351-361`) skipped because Brain Drain / Undertow is an owner-excluded area.
- **Note on desktop Hypno v3 overlays (`Wash`, `GifFrom`, `SpiralLoom`, `Tunnel` + `fx-tunnel`) & `FlashBurst`:**
  - In standalone Breakout (`Assets/web/backroom/stations/breakout/page-fx.js:22`), `fx.wash`, `fx.gif_from`, `fx.loom_spiral`, `fx.sub_pair`, and `fx.sub_single` render in-page; desktop overlay equivalents (`BackRoomWashOverlay`, `BackRoomGifFromOverlay`, `BackRoomLoomSpiralOverlay`, `BackRoomTunnelOverlay`) are primarily needed by the full Back Room casino host (currently TAKEN by `#3553`).
  - `FxPrim.FlashBurst` (`GameWindow.BackRoomRain.cs:73`; WPF `BackRoomFxServices.cs:125-134`) requires `FlashBurstLook` (authored opacity, 3 Hz reduced-motion `gapMs` cap, peripheral placement) in `FlashOverlay.cs` (`feat-flash` domain, currently touched by 10 open PRs including `#3999`, `#5977`, `#5997`), so it is deferred rather than colliding on `FlashOverlay.cs` or bypassing the 3 Hz `gapMs` safety cap.

---

### 11. `shell-she-listening`


- **Row**: `shell-she-listening` (`stub`)
- **WPF spec (`origin/main` @ `3e548931e9`)**: `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs` (plus `Views/Tabs/SheListeningTabView.xaml(.cs)`, `Services/AutonomyService.Voice.cs`, `Services/AutonomyService.VoiceCommands.cs`, `Services/AutonomyService.cs`, `Services/Speech/SherpaWakeService.cs`, `Services/Speech/SileroVadGate.cs`, `MainWindow/MainWindow.LabTab.cs`, `MainWindow/MainWindow.Patreon.cs`, `App.xaml.cs`)
- **Avalonia head (`agy/base` @ `ab1886865d`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`, `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml(.cs)`, `CCP.Avalonia/Views/Windows/MainShellWindow.VoiceCommands.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Patreon.cs`, `CCP.Core/Services/Speech/{VoiceInputRules,VoiceCommands,VoiceAudioState,SpeechEngine,SherpaWakeService,SpokenMantra,MicFrontEnd}.cs`
- **WPF drift (`agy/base` vs `origin/main`)**: `Views/Tabs/SheListeningTabView.xaml` and `.xaml.cs` are byte-identical between `agy/base` and `origin/main`. `MainWindow.SheListening.cs` differs only in `agy/base` delegating `MicIsArmed`, `SensToThreshold`, and `ThresholdToSens` to Core `VoiceInputRules`. `Services/AutonomyService.VoiceCommands.cs` on `origin/main` was split into Core `VoiceCommands` + `Services/AutonomyService.VoiceCommandHost.cs` on `agy/base`.

---

#### 1. Already Wired on `agy/base` (`ab1886865d`)

- **Tab lifecycle & controls** (`MainShellWindow.SheListening.cs`, `SheListeningTabView.axaml(.cs)`):
  - `MicIsArmed()` (`:42`), `SL_Mantras_Changed()` with `MicConsentDialog` + revert (`:53`), `RefreshSheListeningTab()` (`:81`), `RefreshSheListeningDeviceChips()` with `SectionDevices.SyncFromSettings()` (`:126`), `RefreshSheListeningStatus()` with hero copy, Fluent Play/Stop icon, `SetSheListeningStatusPulse`, `BtnSL_OpenModels` (`:160`).
  - `ToggleVoiceMic()` with `TierGate.DemandPremium(..., "voice")`, speech availability check, consent dialog, default wake word (`:213`).
  - `DisarmVoiceMic()` clearing wake/PTT, calling `StopVoiceInput()` and `LockCardWindow.DisableVoiceForAll()` (`:241`).
  - `SL_RevokeMicConsent_Click()` / `RevokeMicConsent()` (`:254`, `:268`).
  - Title-bar `MicActivePill` visibility, `SpeechEngine.ListeningChanged` subscription, click + Enter/Space disarm (`:284-311`, `MainShellWindow.LabTab.cs:44`, `MainShellWindow.UiUpdates.cs:244`).
  - Localized unavailable sherpa wake status/tooltip/calibration notice (restack b13 `#4647`).
  - Mod-aware feature art (`features/audio_whispers.png`) with `CoreMods.ModChanged` hook (`SheListeningTabView.axaml.cs:101-134`), `AdaptiveSideArt.CollapseBelow="1000"`, `ShowOnlyVoiceCommands` cheat-sheet filtering (`:46-69`).
- **Voice commands & mic runtime** (`MainShellWindow.VoiceCommands.cs`, `CCP.Core/Services/Speech/VoiceCommands.cs`):
  - All 37 Core `VoiceCommands.Intents` wired (`panic` via `RunFor` + Core `VoicePanicReach`, `bubbles_on/off`, `video_on/off/pause/resume`, `deeper`, `shake_once`, `pause`, `resume`, `flash_once`, `subliminals_on/off`, `bouncing_on/off`, `spiral_on/off`, `pink_on/off`, `wipe_once`, `quiz_once`, `count_once`, `keyword_on/off`, `mantra`, `lock_once`, `freeze_once`, `takeover_on/off`, `mute/unmute`, `louder/quieter`, `stop_listening`, plus built-ins `replay` and `help`).
  - `VoiceStopLocked()`, `CancelVoicePrompt()`, `RefreshVoiceInputModes()`, `StopVoiceInput()`, `OnPushToTalkKey()` (via `X11PanicKey` & `Win32PanicKey`), `OnWakeWordHeard()`, `RequestVoiceCommandAsync()`, `TestSpokenMantra()`, `MantraHost()`, Vosk `WakeLoopAsync()` with inline chaining and echo guard.
  - Mic borrowing wired for `LockCardWindow.axaml.cs:875`, `IntakeHostWindow.Bridge.cs:227`, and `SpeakPromptRuntime.cs:98`.
  - Entitlement lapse stops voice flags and calls `RefreshSheListeningTab()` (`MainShellWindow.Patreon.cs:71,110`, `CCP.Core/Services/EntitlementLapse.cs:27`).
  - Core `SherpaWakeService.FindModel` and `SelectCalibrationThreshold` (`CCP.Core/Services/Speech/SherpaWakeService.cs:12,39`).

---

#### 2. TAKEN Gaps (Open PR Collisions Verified via `check_prs.py` + `gh pr diff`)

| Gap | Status | Open PR | Diff Evidence |
|---|---|---|---|
| Sherpa-ONNX KWS wake spotter, Silero VAD gate, model init caching, wake loop integration, and `MicActivePill` wake subscription | **TAKEN** | `#5181` (`avalonia-port/cloud-r72-row8-shell-she-listening--sherpa-kws-wake-spotter -> port/7.2`) | Adds `org.k2fsa.sherpa.onnx` + `.runtime.win-x64` + `.runtime.linux-x64` in `CCP.Avalonia.csproj`; adds `CCP.Avalonia/Platform/SherpaWakeSpotter.cs` (`SileroVadGate`, `HighPassFilter`, `NoiseGate`, `PreRollBuffer`, `IsAvailable`, `ResetInitState`, `WaitForWakeAsync`, `ListeningChanged`); wires `PulseMicSource.Wake`, `MainShellWindow.VoiceCommands.cs` KWS wake branch + `CancelVoicePrompt`/`RequestVoiceCommandAsync` waits, and `MainShellWindow.SheListening.cs` `UpdateMicPill`, `InitializeMicActivePill`, `RefreshWakeEngineStatus`. |
| Sherpa-ONNX KWS calibration (`CalibrateAsync` / `SL_Calibrate_Click`), green/grey wake status colours, and localized calibration copy | **TAKEN** | `#5221` (`avalonia-port/row8-shell-she-listening--sherpa-kws-status-calibration -> #5181`) | Stacked on `#5181`; implements 5-utterance `CalibrateAsync`, threshold sweep via Core `SelectCalibrationThreshold`, persists `SpeechWakeThreshold`, re-arms via `RefreshVoiceInputModes`, paints green (`#90EE90`) / grey status line and 12 `she_wake_cal_*` keys across 10 languages. (Also `#5704` reports installed wake model on `MainShellWindow.SheListening.cs`.) |
| Deferred `ApplicationIdle` off-UI speech model warm-up (`WPF App.xaml.cs:3396-3417`), `keyword_on` OCR resume (`SyncOcr`), and `_windowClosed` PTT guard | **TAKEN** | `#5992` (`avalonia-port/gap-keyword -> sync/73-linux`) | `MainShellWindow.Autonomy.cs` defers `CoreSpeech.IsAvailable` to `Task.Run` at `DispatcherPriority.ApplicationIdle` before posting `RefreshVoiceInputModes`; `MainShellWindow.VoiceCommands.cs` adds `Platform.KeywordTriggerHead.SyncOcr()` in `keyword_on` and `if (_windowClosed) return;` before installing `X11PanicKey.PushToTalk`. |
| Historical superseded PRs | **SUPERSEDED** | `#3934`, `#4063` | `#3934` superseded by trunk `X11PanicKey.KeywordPress` / `X11KeywordInput`; `#4063` keyword voice commits already cherry-picked in restack b188. |

---

#### 3. Separate-Row / Prerequisite-Blocked Items (Not `shell-she-listening` FREE Candidates)

- **Live Preview side card (`<pv:EffectPreview Scene="voice"/>` / `VoicePreviewScene.cs`)**: WPF `Views/Tabs/SheListeningTabView.xaml:412-429` and `Controls/Preview/Scenes/VoicePreviewScene.cs` replace the static side art. Owned by dedicated Main Sync #20 row **`s20-preview-tabs`** (`docs/avalonia-parity.html:875`), currently blocked on `s20-preview-host` Part B (open PRs `#5794`, `#5800`).
- **Row kit styling (`RowHue`, `RowLabel`, `RowValue`, `OptionRow`, `SharedSizeGroup="RowLabel"`)**: WPF `Views/Tabs/SheListeningTabView.xaml:11,240-273`. Owned by dedicated Main Sync #20 row **`s20-rows-tabs`** (`docs/avalonia-parity.html:868`), blocked on `s20-rows-parts-a`.

---

#### 4. Owner-Area Skips

- **Brain Drain (`deeper` voice intent)**: Target runtime is already wired via `CoreEngine.StartBrainDrain` (`MainShellWindow.VoiceCommands.cs:132`); Brain Drain internals are owner-area excluded.
- **Super, installer, signing, release path, presets door, pink comfort**: No items in `MainWindow.SheListening.cs` (packaging/tarball updates for sherpa native libs belong to release path and are already in TAKEN `#5181`).

---

#### 5. FREE Candidates

##### Candidate 1: Guard `SldSL_MicSensitivity` seeding during `RefreshSheListeningTab` and paint 0% initial readout
- **Title**: `Guard SldSL_MicSensitivity seeding during RefreshSheListeningTab and paint 0% readout`
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:308-324,417-426`; `ConditioningControlPanel/Views/Tabs/SheListeningTabView.xaml.cs:111-114`
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:90-100`; `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs:86-96`
- **Divergence**: On WPF, `RefreshSheListeningTab` sets `_isLoading = true` and `SL_MicSensitivity_Changed` checks that same `_isLoading` guard, so refreshing the tab never writes `SpeechLoudnessThreshold` or saves settings. On Avalonia, `MainShellWindow.RefreshSheListeningTab()` sets `_slLoading = true` and writes `tab.SldSL_MicSensitivity.Value = sens`, but `SheListeningTabView.SldSL_MicSensitivity.ValueChanged` only checks `SheListeningTabView`'s own private `_isLoading` (always `false` after construction). Whenever `sens` differs from the slider's current value (e.g. after settings restore/reload or an out-of-range stored threshold), a read-only tab refresh mutates `CoreSettings.Current.SpeechLoudnessThreshold` and triggers `CoreSettings.Save()`. In addition, when `ThresholdToSens(...) == 0` (matching the Slider default `0`), the constructor assignment does not raise `ValueChanged` and leaves `TxtSL_MicSensitivity.Text` at `"—"`.
- **Files to change**:
  - `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`
  - `Tests/CCP.Avalonia.Tests/SheListeningTests.cs`
- **Ponytail plan**: Add `internal void SetMicSensitivityDisplay(double sens)` on `SheListeningTabView` (guards `_isLoading = true` in `try/finally`, sets `SldSL_MicSensitivity.Value` and `TxtSL_MicSensitivity.Text = $"{(int)Math.Round(sens)}%"`), call it from both the constructor and `MainShellWindow.RefreshSheListeningTab()`.
- **TDD scope**: Failing tests first on `MainShellWindow` + `SheListeningTabView`: (1) refresh with a changed/out-of-range `SpeechLoudnessThreshold` updates slider + text without mutating the setting; (2) subsequent user `Value` change writes `SensToThreshold` and saves; (3) constructing `SheListeningTabView` with `SpeechLoudnessThreshold = 0.045` (0%) shows `"0%"` rather than `"—"`.
- **Open PR verification**: `by-file` on `SheListeningTabView.axaml.cs` = 0 PRs; `by-file` on `SheListeningTests.cs` = 0 PRs; `#5181`/`#5704` on `MainShellWindow.SheListening.cs` do not touch `SldSL_MicSensitivity` or lines 90–100.
- **Est lines (incl. test)**: ~45
- **Safety-adjacent**: No (mic sensitivity UI seeding/save guard only; does not touch Panic, Lockdown, safeword, close, webcam, audio duck, or Chaster).

##### Candidate 2: Sync `BambiTakeoverTab.ChkAutonomyVoice` on `RevokeMicConsent` and refresh `SheListeningGate` in `RefreshSheListeningTab`
- **Title**: `Sync BambiTakeoverTab voice checkbox on RevokeMicConsent and refresh SheListeningGate in RefreshSheListeningTab`
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:288-295,334`
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:81-109,268-279`
- **Divergence**:
  1. WPF `SL_RevokeMicConsent_Click` (`:290`) immediately unchecks `BambiTakeoverTab.ChkAutonomyVoice` alongside the Settings > Devices toggles. Avalonia `RevokeMicConsent()` (`:268-279`) calls `RefreshSheListeningTab()`, which syncs `SectionDevices` (`:130`) and `BambiTakeoverTab.RefreshAutonomyVoiceHint()` (`:85`), but never unchecks `BambiTakeoverTab.ChkAutonomyVoice` until Takeover's `IsVisible` toggles.
  2. WPF `RefreshSheListeningTab()` (`:334`) calls `RefreshPremiumGate(SheListeningTab.SheListeningGate, "voice")`. Avalonia `RefreshSheListeningTab()` omits it, so direct refreshes outside `ShowTab` (e.g. `ToggleVoiceMic`, `DisarmVoiceMic`, `RevokeMicConsent`, `DevicesSettingsSection.ApplyVoiceLive`) leave `SheListeningGate.IsVisible` stale if entitlement changed.
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`
  - `Tests/CCP.Avalonia.Tests/SheListeningTests.cs`
- **Ponytail plan**: Call `Named<Tabs.BambiTakeoverTabView>("BambiTakeoverTab")?.SyncFromSettings();` in `RevokeMicConsent()` (reusing the exact helper used at `MainShellWindow.Patreon.cs:107`), and call `RefreshPremiumGate(tab, "SheListeningGate", "voice");` in `RefreshSheListeningTab()` (reusing `MainShellWindow.Patreon.cs:130`).
- **TDD scope**: Failing tests first on `MainShellWindow`: (1) with `MicConsentGiven` + `AutonomyCanTriggerVoiceCommand` on and `BambiTakeoverTab` realized (`ChkAutonomyVoice.IsChecked == true`), calling `RevokeMicConsent()` clears `ChkAutonomyVoice.IsChecked` immediately without switching tabs; (2) changing `CoreEntitlement.HasPremiumProvider` / `IsFreeTodayProvider("voice")` and calling `RefreshSheListeningTab()` flips `SheListeningGate.IsVisible` immediately.
- **Open PR verification**: `by-file` on `SheListeningTests.cs` and `BambiTakeoverTabView.axaml.cs` = 0 PRs; `#5181`/`#5221`/`#5704` on `MainShellWindow.SheListening.cs` do not touch `RevokeMicConsent()` or `RefreshPremiumGate`.
- **Est lines (incl. test)**: ~45
- **Safety-adjacent**: No (UI checkbox sync on consent revoke and premium gate visibility repaint; does not touch Panic, Lockdown, safeword, close, webcam, audio duck, or Chaster).

##### Candidate 3: Reconcile voice input modes when Takeover starts (`Autonomy.EnabledChanged`)
- **Title**: `Reconcile voice input modes when Takeover starts`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/AutonomyService.cs:512` (with `:548-550` keeping Stop decoupled)
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs:93-99`
- **Divergence**: In WPF `AutonomyService.Start()`, line 512 calls `RefreshVoiceInputModes()` so configured wake-word / push-to-talk modes re-arm when Takeover starts (for instance after a user previously spoke `"stop listening"`, which runs `StopVoiceInput()` without clearing settings, or after late entitlement resolution). Avalonia's `Autonomy.EnabledChanged` handler in `MainShellWindow.Autonomy.cs:93-99` only tears down pulses and updates Takeover UI; it never calls `RefreshVoiceInputModes()` when `on == true`. (`Stop()` intentionally leaves mic modes running in both heads.)
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs`
  - `Tests/CCP.Avalonia.Tests/VoiceCommandsTests.cs`
- **Ponytail plan**: In `MainShellWindow.Autonomy.cs:93-99`, add `if (on) RefreshVoiceInputModes();` inside the `Autonomy.EnabledChanged` UI-thread callback (preserving the decoupled `Stop()` behavior when `!on`).
- **TDD scope**: Failing test first on `MainShellWindow`: with consent + `SpeechPushToTalkEnabled` (or `SpeechWakeWordEnabled`) + entitlement + speech available, call `StopVoiceInput()` (simulating spoken `"stop listening"` so `PushToTalkArmed == false`), then start `Autonomy.Start()` and pump dispatcher -> assert `PushToTalkArmed == true`; then `Autonomy.Stop()` -> assert `PushToTalkArmed` stays `true`.
- **Open PR verification**: Checked all 7 open PRs touching `MainShellWindow.Autonomy.cs` (`#3905`, `#4028`, `#4031`, `#4047`, `#4051`, `#4609`, `#5992`); none touch `Autonomy.EnabledChanged` to add `RefreshVoiceInputModes()` (`#5992` only changes line 119 `Opened += ...`). Checked both PRs touching `VoiceCommandsTests.cs` (`#5228`, `#5287`, unrelated game PRs).
- **Est lines (incl. test)**: ~40
- **Safety-adjacent**: No (re-arms configured voice input modes on Takeover start; does not touch Panic, Lockdown, safeword, close, webcam, audio duck, or Chaster).

---

#### 6. Ready-to-Copy FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| shell-she-listening | Guard SldSL_MicSensitivity seeding during RefreshSheListeningTab and paint 0% readout | `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:308-324,417-426`; `ConditioningControlPanel/Views/Tabs/SheListeningTabView.xaml.cs:111-114` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:90-100`; `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs:86-96` | `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`, `Tests/CCP.Avalonia.Tests/SheListeningTests.cs` | 45 | No |
| shell-she-listening | Sync BambiTakeoverTab voice checkbox on RevokeMicConsent and refresh SheListeningGate in RefreshSheListeningTab | `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:288-295,334` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:81-109,268-279` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`, `Tests/CCP.Avalonia.Tests/SheListeningTests.cs` | 45 | No |
| shell-she-listening | Reconcile voice input modes when Takeover starts | `ConditioningControlPanel/Services/AutonomyService.cs:512` | `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs:93-99` | `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs`, `Tests/CCP.Avalonia.Tests/VoiceCommandsTests.cs` | 40 | No |

---

### 12. `shell-video-playback`


- **Row ID:** `shell-video-playback`
- **Ledger status:** `stub`
- **WPF spec (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.Controls.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.Floating.cs`
  - `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs`
  - `ConditioningControlPanel/Services/Video/DualMonitorVideoService.cs` *(unused legacy — 0 `Play`/`PlayFile` callers on `origin/main`)*
  - `ConditioningControlPanel/Services/Deeper/VideoServiceTimeSource.cs`
  - `ConditioningControlPanel/Services/Companion/BarkService.cs`
  - `ConditioningControlPanel/Services/Chaos/DtrhHostService.cs`
  - `ConditioningControlPanel/Controls/InlineLoopVideo.cs`
  - `ConditioningControlPanel/Windows/MiniPlayerWindow.xaml.cs`
  - `ConditioningControlPanel/Windows/HelpVideoWindow.xaml.cs`
  - `ConditioningControlPanel/Windows/BubbleCountWindow.xaml.cs`
  - `ConditioningControlPanel/Views/Deeper/EnhancementPlayerWindow.xaml.cs`
  - `ConditioningControlPanel/App.xaml.cs`
  - *(WPF `agy/base` vs `origin/main` drift: `VideoService.cs` differs by 1,067 lines — mostly `agy/base` delegating pure helpers to `CCP.Core`, plus `origin/main` adding `HoldsAudioDuck` `#1762` [TAKEN by `#5903`] and `agy/base` adding `CarryMaxLenCap` `BUG-7NAKK79CZ2` + `SessionLog.RecordVideo`. `VideoService.Browser.cs` differs only by `CarryMaxLenCap` and `SessionLog.RecordVideo`. `VideoService.Controls.cs`, `VideoService.Floating.cs`, `VideoService.FloatingInstances.cs`, `DualMonitorVideoService.cs`, `InlineLoopVideo.cs`, `MiniPlayerWindow.xaml.cs`, `HelpVideoWindow.xaml.cs`, and `EnhancementPlayerWindow.xaml.cs` are byte-identical between `agy/base` and `origin/main`.)*
- **Avalonia/Core head (`agy/base` @ `ab1886865d`):**
  - `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`
  - `CCP.Core/Services/Video/VideoWedgeLadder.cs`
  - `CCP.Core/Services/Video/VideoRenderMath.cs`
  - `CCP.Core/Services/Video/VideoSurfaceHealth.cs`
  - `CCP.Core/Services/Video/VideoSafetyDeadline.cs`
  - `CCP.Core/Services/Video/Browser/BrowserVideoGate.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Controls.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Credit.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Gentle.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.LightsDown.cs` *(Super — owner-skipped)*
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs`
  - `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs`
  - `CCP.Avalonia/Platform/VlcFrameSink.cs`
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Avalonia/Platform/LibVlcAudio.cs`
  - `CCP.Avalonia/Platform/BarkHead.cs`
  - `CCP.Avalonia/Views/Controls/InlineLoopVideo.cs`
  - `CCP.Avalonia/Views/Windows/MiniPlayerWindow.axaml.cs`
  - `CCP.Avalonia/Views/Windows/HelpVideoWindow.axaml.cs`
  - `CCP.Avalonia/Views/Windows/BubbleCountWindow.axaml.cs`
  - `CCP.Avalonia/Views/Deeper/EnhancementPlayerWindow.Fullscreen.cs`

---

#### Summary Counts

- **FREE gaps (actionable runtime/playback candidates, all `<= 300` est. lines incl. tests):** **12**
  - *Highest-priority safety / correctness wins (zero dependencies):* Candidates **#1** (Lockdown strict Esc bypass + fall-open conflict + Possession tripwire), **#2** (Full 3-rung UI-wedge rescue ladder + browser disarm), **#3** (`LibVlcAudio.Retire` 4-retire circuit breaker), **#4** (`VlcFrameSink` 90°/270° rotated portrait aspect + overflow guards), **#5** (Browser `playedMs` credit/cap, `CarryMaxLenCap` + duck retention on fallback, single-seek on `meta`), **#10** (`BarkHead` `CoreEngine.Video` event wiring).
  - *Browser-engine parity & Deeper/telemetry wins:* Candidates **#6** (Browser `meta` dimensions + `BrowserVideoAspect` contain-fit rect for Deeper gaze `#874`), **#7** (Browser Gentle Visuals `rate`/`fadeMs`), **#8–#9** (Browser in-page attention targets, split 2-part <= 220 lines each), **#11** (`VideoWatchCredited` telemetry event), **#12** (`ExternalMuted` on floating instances, stacks on `#5257`).
- **TAKEN by open PRs (diff-verified):** **15** open PRs directly covering playback/runtime slices (`#5903`, `#5877`, `#5652`, `#5790`, `#5257`, `#5336`, `#5342`, `#5887`, `#5658`, `#4769`, `#4280`, `#4028`, `#5382`, `#5978`, `#5166`, plus adjacent EnhancementPlayer/BubbleCount PRs `#4423`, `#5879`, `#5953`, `#3951`, `#5971`).
- **Cross-referenced to `feat-video` (not duplicated here):** **4** items already scoped in `/home/antigravity/scout-cache/reports/feat-video.md` (floating closing vanish `#3`, browser `meta` duration backfill `#4`, browser min-duration loop/fill `#5`, browser blurred fill `#6`).
- **Skipped (Owner Areas & Dead WPF Legacy):** **3** (Super Lights Down, unused `DualMonitorVideoService`, unused `VideoService.PlayUrl`).

---

#### Already Wired on `agy/base` (Verified — Supersedes Stale Ledger Notes)

Confirmed live on `agy/base` (`ab1886865d`), correcting stale historical missing claims in the ledger:
- **`MiniPlayerWindow`, `HelpVideoWindow`, `InlineLoopVideo`:** All three are fully wired over `LibVlcAudio.Shared` + `VlcFrameSink` (`MiniPlayerWindow.axaml.cs:168-436`, `HelpVideoWindow.axaml.cs:120-355`, `InlineLoopVideo.cs:29-192`). Panic closes both `HelpVideoWindow` (off-thread native stop, `PanicSurfaces.cs:46`) and `MiniPlayerWindow` (`PanicSurfaces.cs:201`).
- **Enhancement browser fullscreen & zoom:** Already wired in `CCP.Avalonia/Views/Deeper/EnhancementPlayerWindow.Fullscreen.cs:1-219` (fullscreen entry/exit, `ccp_zoom_in`/`ccp_zoom_out`, dual-monitor mirror, cursor auto-hide, 3 s Esc hold, effect reassertion).
- **Gaze attention input:** Already wired (`CCP.Avalonia/Platform/GazeFocus.cs:116,125,309-311,367,415` -> `MandatoryVideoOverlay.Instance.GazeTargets`).
- **No-activate / click-raise Win32 behavior:** Already wired (`MandatoryVideoOverlay.cs:61-62,633-634` -> `Win32Window.DenyMouseActivate` / `MakeNonActivating`; floating passive via `X11Overlay.SetPassive`).
- **Pop Quiz / Lock Card / Bubble Count deferral & chaos video payloads:** `App.axaml.cs:1206` wires `CoreEngine.Video.DeferTrigger = LockCardWindow.DeferVideo`; `App.axaml.cs:606-618` already handles `Services.Chaos.VideoPayload` with `userEarned: true` and `ArmRandomSegment`.
- **Remote video selection, prefetch, consent & Scrolller cache refusal:** Already wired in `MandatoryVideoScheduler.cs:438-441,575-580,934-1059`.
- **Off-thread primary native teardown, pending-stop 2 s wait, generation guards, and shared engine retirement:** Already wired in `MandatoryVideoOverlay.cs:238-323,1529-1572` and `LibVlcAudio.cs:70-109`.
- **Joined floating video announcements (stale ledger correction):** The ledger noted `Joined floating announcements remain (WPF VideoService.FloatingInstances.cs:198)`. Verification on `origin/main` confirms `VideoService.FloatingInstances.cs:198` is inside `TryStartFloatingRun` (the **first** floating window only, NOT joined `AddFloatingInstance`/`SpawnInstance`). Avalonia's first floating window already goes through `MandatoryVideoScheduler.Trigger` -> `Announce()` (`MandatoryVideoScheduler.cs:609-613,625,686`), so `VideoAboutToStart` already fires for the first floating window.
- **Vout-heal same-LibVLC decision (logged):** `docs/avalonia-decisions.html:161-177` intentionally chose same-LibVLC replay on frame-loss heal because Avalonia uses vmem callbacks rather than native HwndHost vout.

---

#### Skipped (Owner Areas & Dead WPF Legacy)

1. **Super — Lights Down (`MandatoryVideoOverlay.LightsDown.cs`, `VideoService.cs:7910`, `VideoService.FloatingInstances.cs:908-939`):** Skipped under the **Super** owner-area exclusion.
2. **`DualMonitorVideoService.cs` (`ConditioningControlPanel/Services/Video/DualMonitorVideoService.cs`):** Zero `Play`/`PlayFile` callers anywhere in WPF `origin/main` (only constructed/disposed in `App.xaml.cs:2676,6088` and checked in `FlashService.cs:1050`). Its single-decoder vmem multi-monitor design is already Avalonia's native `VlcFrameSink` + `MandatoryVideoOverlay`. Skipped (ponytail: dead legacy).
3. **`VideoService.PlayUrl` (`ConditioningControlPanel/Services/Video/VideoService.cs:2815-2864`):** Zero callers anywhere in WPF `origin/main` (`RemoteControlService.cs:1414` explicitly comments against using it). Skipped (ponytail: dead legacy).

---

#### Cross-Referenced with `feat-video` (Tracked There — Not Duplicated Here)

The following browser/floating playback gaps are already scoped in `/home/antigravity/scout-cache/reports/feat-video.md` and are intentionally not duplicated in this table:
- **Floating natural-end closing shrink (`FloatingSpawnLook.Vanish`) with panic abort** -> `feat-video` Candidate #3 (`Safety: Yes`).
- **Browser `meta` duration backfill to `VideoMetadataCache`** -> `feat-video` Candidate #4.
- **Browser minimum-duration loop and multi-clip fill (`LoopUntilMs` + `FillUrls`, stacks on `#5336`)** -> `feat-video` Candidate #5.
- **Browser blurred background fill (`VideoBlurredBackgroundEnabled`)** -> `feat-video` Candidate #6.

---

#### TAKEN by Open PRs (Diff-Verified)

1. **Audio duck watchdog keep-alive while video holds duck (`HoldsAudioDuck`, ccp-bugs `#1762`) — TAKEN by `#5903`** (`port(audio): keep video duck through watchdog periods`):
   - Adds `MandatoryVideoOverlay.HoldsAudioDuck` (`_didDuck && Scheduler.IsPlaying`) and `DuckOwnerAlive` guards in `LibVlcAudio.cs` and `WindowsDucker.cs`.
2. **DtRH external video mute (`SetExternalMute` on primary/browser) — TAKEN by `#5257`** (`port(dtrh): bridge native video and audio payloads`):
   - Adds `_externalMuted` + `SetExternalMute(bool)` in `MandatoryVideoOverlay.Controls.cs` and wires `mute-state` / `ReleaseDtrhVideo` in `GameWindow.Dtrh*.cs`. *(Note: `#5257` omits floating instances — tracked below as FREE Candidate #12.)*
3. **Off-UI-thread LibVLC volume pump & off-thread floating `CloseInstance` Stop/Dispose (`VlcVolumePump` / `VlcPlaybackRetirement.Retire`) — TAKEN by `#5652`** (`port(video): move LibVLC volume updates off UI thread`):
   - Moves `MediaPlayer.Volume` writes off-thread across `MandatoryVideoOverlay.{cs,Controls.cs,FloatingInstances.cs}`, adds `VlcFrameSink.Detach()`, and moves `FloatingInstances.CloseInstance` native `Stop()`/`Dispose()` off-thread. *(Test flake fix also in `#5990`.)*
4. **Keep Scrolller credit visible on browser-eligible clips (route credited clips to LibVLC) — TAKEN by `#5877`** (`port(video): keep credit visible on eligible clips`):
   - Updates `MandatoryVideoOverlay.Browser.cs` (`TryStartBrowser` skips browser when `HasCredit(_source, CreditLookup)`) and `MandatoryVideoOverlay.Credit.cs`.
5. **Browser process-failure stand-down counter (`RecordProcessFailure` >= 2) — TAKEN by `#5658`** (`port(bubble-count): handle browser process failure`):
   - Updates `BrowserVideoSurface.cs`, `MandatoryVideoOverlay.Browser.cs` (`OnBrowserFailed`), and `BubbleCountWindow.axaml.cs`.
6. **Browser pointer-click relay (`pointerdown` -> `{type:'click'}`) — TAKEN by `#5166`** (`port(bubble-count): report browser pointer clicks`):
   - Adds capture-phase `pointerdown` listener in `BrowserVideoSurface.cs` and tests in `BrowserVideoScript.test.mjs`.
7. **Bounded attention target spawn times (`AttentionSchedule.cs` + `CutShortAttentionBatches`) — TAKEN by `#5790`** (`port(video): bound attention spawn times`):
   - Updates `MandatoryVideoScheduler.cs`, `MandatoryVideoOverlay.cs`, `MandatoryVideoOverlay.Gentle.cs`.
8. **Minimum-duration short-clip rules, LibVLC `input-repeat` loop, and direct panic stop — TAKEN by `#5336` & `#5342`**:
   - `#5336` adds `VideoMinLoop`/`VideoMinFill` and scheduler filter; `#5342` wires LibVLC loop passes and safety deadline scaling in `MandatoryVideoOverlay.cs` and `VideoPlaybackClock.cs`.
9. **Floating window opening reveal animation & Test-button interaction conflict — TAKEN by `#5887`** (`port(video): animate floating reveals`):
   - Updates `FloatingVideoReveal.cs`, `MandatoryVideoOverlay.FloatingInstances.cs`, `MandatoryVideoOverlay.cs`, `MandatoryVideoScheduler.cs`.
10. **Cache-only remote video pool (`RemoteVideoPool`) & `CreditOutroTiming` end card — TAKEN by `#4769`** (`Port cache-only remote videos for empty libraries`):
    - Adds `CCP.Core/Services/Video/RemoteVideoPool.cs`, `CreditOutroTiming.cs`, updates `MandatoryVideoScheduler.cs` and `MandatoryVideoOverlay.cs`.
11. **Defer direct video triggers behind browser media — TAKEN by `#4280` & `#4028`**:
    - Updates `MandatoryVideoOverlay.cs` (`DeferForBrowser`/`CancelDeferredForBrowser`) and `MandatoryVideoScheduler.cs`.
12. **Companion completed-video reactions & EMI Desk `CleanEnd` videoEnded ownership — TAKEN by `#5382` & `#5978`**:
    - `#5382` wires `AvatarTubeWindow.Reactions.cs` to `MandatoryVideoScheduler`; `#5978` adds `MandatoryVideoScheduler.CleanEnd` and `MandatoryVideoOverlay.TryCachedLengthOf`.
13. **Adjacent `EnhancementPlayerWindow` & `BubbleCountWindow` runtime PRs — TAKEN by `#4423`, `#5879`, `#5953`, `#3951`, `#5971`**:
    - `#4423` (browser fullscreen lifecycle), `#5879` (center player video), `#5953` (failed navigation reporting), `#3951` (BubbleCount bounded native teardown), `#5971` (live preview duration reporting on `MandatoryVideoOverlay.Browser.cs` / `.cs`).

---

#### FREE Candidates Table (Ready to Copy)

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| shell-video-playback | Fix strict-video Lockdown Escape bypass, fall-open conflict, and Possession tripwire (`NotifyEscapeAttempt`) | `ConditioningControlPanel/Services/Video/VideoService.cs:5657-5696`, `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:828-858` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:268-276,310-317`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:640-656` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoOverlayTests.cs` | ~95 | Yes (Lockdown / strict Escape / Panic fall-open boundary) |
| shell-video-playback | Complete off-thread UI-wedge rescue ladder (Rung 1 bounded stop, Rung 2 retire, post-wedge cleanup/re-arm, pre-roll/teardown gating, and browser-session disarm) | `ConditioningControlPanel/Services/Video/VideoService.cs:3255-3260,3542-3550,7514-7750`, `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:229-235,254-255,433-434` | `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs:12-77`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:327-328,371-384,671-679,1479-1484` | `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/VideoWedgeWatchdogTests.cs` | ~220 | Yes (strict close veto stand-down, UI-freeze lockout rescue, off-thread native teardown) |
| shell-video-playback | Enforce `VideoWedgeLadder.MaxRetiresPerSession` (4) circuit breaker in `LibVlcAudio.Retire` and `ReplaceVideoEngine` | `ConditioningControlPanel/Services/Video/VideoService.cs:1131-1196` | `CCP.Core/Services/Video/VideoWedgeLadder.cs:15,42-51`, `CCP.Avalonia/Platform/LibVlcAudio.cs:76-98`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:286-312` | `CCP.Avalonia/Platform/LibVlcAudio.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoTeardownTests.cs` | ~90 | No |
| shell-video-playback | Fix `VlcFrameSink` display-aspect geometry for 90°/270° rotated (transposed) videos and SAR/size guards (`#786`) | `ConditioningControlPanel/Services/Video/VideoService.cs:3953-3965,4243-4259,4877-4929` | `CCP.Core/Services/Video/VideoRenderMath.cs:25-38,65-72`, `CCP.Avalonia/Platform/VlcFrameSink.cs:54-86` | `CCP.Avalonia/Platform/VlcFrameSink.cs`, `Tests/CCP.Avalonia.Tests/VlcFrameSinkTests.cs` | ~100 | No |
| shell-video-playback | Browser-engine `playedMs` watch credit/cap, `CarryMaxLenCap` & duck retention on browser-to-LibVLC fallback, and single-seek on `meta` | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:370-463,511-552,648`, `ConditioningControlPanel/Services/Video/VideoService.cs:7171` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:170-174`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:102-109,175-181`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:108-126,1483,1593` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~140 | Yes (audio duck ref balance across browser-to-LibVLC fallback handoff) |
| shell-video-playback | Browser-engine `meta` video dimensions (`videoWidth`/`videoHeight`) and contain-fit `BrowserVideoAspect` rect for Deeper gaze rules (`#874`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:49,77,486-491`, `ConditioningControlPanel/Services/Deeper/VideoServiceTimeSource.cs:180-220` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:166`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:55,107-109`, `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs:64-71`, `CCP.Core/Services/Video/VideoRenderMath.cs:45-58` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~110 | No |
| shell-video-playback | Browser-engine Gentle Visuals (`PlaybackRate` + `FadeInMs`) so gentle-visual clips stay on the browser engine | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:172,175,630`, `ConditioningControlPanel/Resources/web/player/player.js:419,954-976` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33,52-60` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~120 | No |
| shell-video-playback | Browser-engine in-page attention targets — DOM target renderer, click/gaze-move messages, and pause freeze (Part 1/2) | `ConditioningControlPanel/Resources/web/player/player.js:719-907,914,922`, `ConditioningControlPanel/Services/Video/Browser/BrowserVideoEngine.cs:703-716` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:148-190` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs` | ~220 | No |
| shell-video-playback | Wire `MandatoryVideoOverlay` browser attention targets, Focus Gaze bounds, and allow attention clips in browser engine (Part 2/2) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:238,756-800`, `ConditioningControlPanel/Services/Video/AttentionTargets.cs:538-644` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33,79-130`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:212,369,486,1119-1211` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~200 | No |
| shell-video-playback | Wire `CoreEngine.Video` events (`VideoAboutToStart`, `VideoStarted`, `VideoEnded`) into `BarkHead.WireSources` | `ConditioningControlPanel/Services/Companion/BarkService.cs:690-699` | `CCP.Avalonia/Platform/BarkHead.cs:57-130,177`, `CCP.Core/Services/EmiDesk/EmiBarkBridge.cs:84-86`, `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:108-120` | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` | ~55 | No |
| shell-video-playback | Emit `VideoWatchCredited` telemetry on mandatory & floating video teardown (primary & floating) | `ConditioningControlPanel/Services/Video/VideoService.cs:28-36,516,7791-7798`, `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:748-767`, `ConditioningControlPanel/Services/Chaos/DtrhHostService.cs:945,971-976` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:882-899`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:1593-1595`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:381-390` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~110 | No |
| shell-video-playback | Honor `ExternalMuted` in floating instances (`ApplyInstanceVolume` / `InstanceAudioOff`, stacks on `#5257`) | `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:406-414`, `ConditioningControlPanel/Services/Video/VideoService.cs:1659-1676` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:298-309` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~45 | No |

---

#### Detailed FREE Candidate Specs

##### Candidate 1: Fix strict-video Lockdown Escape bypass, fall-open conflict, and Possession tripwire (`NotifyEscapeAttempt`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:5657-5696` and `VideoService.Browser.cs:828-858`:
    1. Under `App.Lockdown?.IsActive == true`, strict `Escape` **never** offers a 60 s grace pause (even if `PanicKeyEnabled` is still true).
    2. Under Lockdown, `LockdownDisablePanicKey` sets `PanicKeyEnabled = false`, and strict `Escape` is **swallowed** (never force-stops the video — the Lockdown secret phrase and timer are the intentional exits).
    3. Every swallowed strict `Escape` calls `App.Lockdown?.NotifyEscapeAttempt(EscapeKinds.SystemKey)` (throttled Possession tripwire; no-op outside Lockdown).
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Haptics/LockdownService.cs:193` sets `settings.PanicKeyEnabled = false` when `LockdownDisablePanicKey` is true (the default!).
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:640-656` computes `live = s.PanicKeyEnabled && PanicListenerLive()` (which becomes `false` during Lockdown!) and passes it to `MandatoryVideoScheduler.GraceKey` (`:310-317`) and `KeyAction` (`:268-276`):
    - With `LockdownDisablePanicKey = true`, `KeyAction(strict: true, "Escape", ..., panicListenerLive: false)` hits the `#875` fall-open branch and **force-stops** the strict video during Lockdown!
    - With `LockdownDisablePanicKey = false`, `GraceKey` does not check `LockdownActive`, allowing `Escape` to engage a 60 s grace pause during Lockdown!
    - Neither LibVLC nor browser strict windows call `LockdownService.Current?.NotifyEscapeAttempt(EscapeKinds.SystemKey)` when swallowing `Escape`.
- **Exact files to change:**
  - `CCP.Core/Services/Video/MandatoryVideoScheduler.cs` (add optional `bool lockdownActive = false` parameter to `GraceKey` and `KeyAction`: suppress grace pause when `lockdownActive`, suppress `#875` fall-open when `lockdownActive`, swallow `Escape` when `strict && lockdownActive`)
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs` (pass `LockdownActive`, call `LockdownService.Current?.NotifyEscapeAttempt(EscapeKinds.SystemKey)` when strict swallows `Escape`)
  - `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoOverlayTests.cs`
- **Test plan (TDD):** Failing Core tests first: (1) `GraceKey(strict: true, "Escape", panicEnabled: true, "F8", panicListenerLive: true, lockdownActive: true)` returns `null`; (2) `KeyAction(strict: true, "Escape", alt: false, panicEnabled: false, "F8", panicListenerLive: false, lockdownActive: true)` returns `Swallow` (not `ForceStop`); (3) non-Lockdown `lockdownActive: false, panicListenerLive: false` still returns `ForceStop` (`#875` preserved). Avalonia headless test verifying `Escape` on a strict video during Lockdown neither pauses nor closes the video and triggers `NotifyEscapeAttempt(EscapeKinds.SystemKey)`.
- **Est. lines (incl. tests):** ~95 lines.
- **Safety-adjacent:** **Yes** (Lockdown / Panic / Strict Escape boundary — must strictly preserve `#875` fall-open when NOT in Lockdown and the global panic listener is down).

##### Candidate 2: Complete off-thread UI-wedge rescue ladder (Rung 1 bounded stop, Rung 2 retire, post-wedge cleanup/re-arm, pre-roll/teardown gating, and browser-session disarm)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:3255-3260,3542-3550,7514-7750`:
    - Arms `StartWedgeWatchdog()` before pre-roll / window creation in observation/escape-only mode (`rescueAllowed = false`), then re-arms with live rescue (`rescueAllowed = true`) once windows and players exist; switches back to escape-only during teardown (`cleaning = true`).
    - `WedgeWatchdogTick` climbs `VideoWedgeLadder`: **Rung 1** (`8 s`, `StopPlayers`) runs per-player `Task.Run(() => player.Stop())` with a 4 s batch wait + generation-guarded `PostWedgeTeardown()` (`ForceCleanup()` + `ScheduleNext()` if dispatcher drains); **Rung 2** (`18 s`, `RetireInstance`) retires the suspect shared `LibVLC` + `PostWedgeTeardown()`; **Rung 3** (`28 s`, `EscapeHatch`) unpins/hides cached window handles off-thread.
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:229-235,254-255,433-434`: disarms the wedge watchdog whenever a clip runs in the browser engine (nothing in-process can wedge, so a UI pause must never flip `_wedgeStallSeen` or stand down the strict Closing veto) and re-arms before LibVLC fallback.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs:46` hardcodes `VideoWedgeLadder.NextRung(ms, 0, rescueAllowed: false, retireRung: true) != EscapeHatch`, skipping Rungs 1 & 2 and post-wedge cleanup/re-arm completely.
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:327-328,371-384` arms `_wedge` only in `PlayReady` (never before window creation/pre-roll, never gates teardown phase) and **never disarms `_wedge` when `TryStartBrowser(path)` succeeds**, so a stall during a browser video wrongly flips `StallSeen` (disabling strict Closing veto) and fires EscapeHatch at 28 s.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `Tests/CCP.Avalonia.Tests/VideoWedgeWatchdogTests.cs`
- **Test plan (TDD):** Failing headless tests with fake clock/callbacks: (1) blocked dispatcher in live phase fires Rung 1 `StopPlayers` at 8 s + posts generation-guarded teardown, Rung 2 `RetireInstance` at 18 s, Rung 3 `EscapeHatch` at 28 s; (2) hung `Stop()` in Rung 1 does not block Rung 2/3 escalation; (3) pre-roll/teardown phases skip Rungs 1 & 2 and run Rung 3 only; (4) browser playback disarms `_wedge` (`StallSeen` stays false; LibVLC fallback re-arms it); (5) stale generation skips `PostWedgeTeardown`.
- **Est. lines (incl. tests):** ~220 lines.
- **Safety-adjacent:** **Yes** (strict close veto stand-down, UI-freeze lockout escape, off-thread native player stop).

##### Candidate 3: Enforce `VideoWedgeLadder.MaxRetiresPerSession` (4) circuit breaker in `LibVlcAudio.Retire` and `ReplaceVideoEngine`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:1131-1196` gates every `RetireSharedLibVLC` call with `_libVLCRetireCount < MaxLibVLCRetiresPerSession` (4), returning `false` once the cap is reached so a chronically failing machine cannot root unbounded native `LibVLC` instances in memory.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/VideoWedgeLadder.cs:15,42-51` already defines `MaxRetiresPerSession = 4` and `DecideRetire(...)`, but nothing in `CCP.Avalonia` calls it.
  - `CCP.Avalonia/Platform/LibVlcAudio.cs:76-98` (`Retire`) and `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:286-312` (`ReplaceVideoEngine`) append retired instances to `_retired` / `_retiredVideoEngines` with no cap.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/LibVlcAudio.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoTeardownTests.cs`
- **Test plan (TDD):** Failing unit test calling `LibVlcAudio.Retire` / `ReplaceVideoEngine` 5 times and asserting the first 4 retire/rebuild and the 5th returns `false` (circuit breaker tripped, `_retired.Count == 4`, clip ends cleanly via `Scheduler.End()`).
- **Est. lines (incl. tests):** ~90 lines.
- **Safety-adjacent:** No.

##### Candidate 4: Fix `VlcFrameSink` display-aspect geometry for 90°/270° rotated (transposed) videos and SAR/size guards (`#786`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:3953-3965,4243-4259,4877-4929` computes true display aspect via `DisplayAspectFrom(v.Width, v.Height, v.SarNum, v.SarDen, transposed)` where `transposed` checks `VideoOrientation.LeftTop | LeftBottom | RightTop | RightBottom`, sanity-fences garbage SAR (`16:1 .. 1:16`), and validates allocation size via `StagingBytesFor`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/VideoRenderMath.cs:25-38,65-72` already ports `DisplayAspectFrom` and `StagingBytesFor`.
  - `CCP.Avalonia/Platform/VlcFrameSink.cs:54-86` (`Format`) ignores `v.Orientation` (overwriting LibVLC's already-rotated portrait vmem dimensions with pre-rotation `v.Width x v.Height`, squishing 90°/270° phone videos into landscape across ALL Avalonia video players!), lacks the SAR sanity fence, and computes `(int)(pitches * lines)` without `StagingBytesFor` overflow protection.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/VlcFrameSink.cs` (extract pure `ResolveFormatSize` helper delegating to `VideoRenderMath.DisplayAspectFrom` + `StagingBytesFor`)
  - `Tests/CCP.Avalonia.Tests/VlcFrameSinkTests.cs`
- **Test plan (TDD):** Failing unit tests on `VlcFrameSink.ResolveFormatSize`: (1) 1920x1080 `RightTop`/`LeftBottom` rotated clip resolves to 1080x1920 (portrait, not squished landscape); (2) anamorphic SAR (e.g. 640x368 SAR 4:3) applies SAR cleanly; (3) bogus SAR (`1000:1`) falls back to decoded dims; (4) absurd dims (`70000x70000`) return 0 via `StagingBytesFor` instead of overflowing `AllocHGlobal`. *(Zero overlap with `#5652`, which only adds `Detach()` at bottom of `VlcFrameSink.cs`.)*
- **Est. lines (incl. tests):** ~100 lines.
- **Safety-adjacent:** No.

##### Candidate 5: Browser-engine `playedMs` watch credit/cap, `CarryMaxLenCap` & duck retention on browser-to-LibVLC fallback, and single-seek on `meta`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:648` and `VideoService.cs:7171`: reads `Browser.PlayedMs` (actual played ranges, excluding seeks/pauses) for watch credit (`_lastWatchPositionMs`) and `VideoLengthCap.Reached`.
  - `VideoService.Browser.cs:370-463` (and `agy/base` `VideoService.Browser.cs:250` `CarryMaxLenCap`, `BUG-7NAKK79CZ2`): keeps the single audio-duck ref and bouncing-text hold across browser-to-LibVLC fallback, and carries prior `playedMs` into the LibVLC replay's max-length cap.
  - `VideoService.Browser.cs:511-552`: seeks once (`_browserSegmentSeeked`) directly on `meta` (`durationMs > 0`) for `VideoCutRandomStart` and chaos `SegmentArmed`, preventing a 0:00 flash before playback starts.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs:170-174` already emits `playedMs` in `time` messages, but `MandatoryVideoOverlay.Browser.cs:102-106` ignores `playedMs` (so `ClosePrimary` credits raw seek position `_watchedMs` and `_cutClock` polls `Time` every 250 ms).
  - `MandatoryVideoOverlay.Browser.cs:175-181` calls `CloseAll()` (dropping `_didDuck`, resuming bouncing text, and discarding `_capSpent`) before `Play(_path, _strict)`.
  - `MandatoryVideoOverlay.Browser.cs:107-109` does not seek on `meta`, waiting until `GuardTick` -> `SampleCutPlayback()` after `playing`.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** Failing headless tests: (1) browser `time` with `ms: 120000, playedMs: 5000` credits 5 s (not 120 s) and drives max-length cap off `playedMs`; (2) mid-clip strict fallback to LibVLC carries `_capSpent` and keeps `CoreAudio.Duck` count at 1 without unduck/re-duck churn; (3) `meta` with `durationMs: 60000` + `VideoCutRandomStart` issues exactly one `seek` even if `meta` fires twice.
- **Est. lines (incl. tests):** ~140 lines.
- **Safety-adjacent:** **Yes** (audio duck ref balance across fallback handoff — must still release the single duck ref cleanly in final `CloseAll` / panic).

##### Candidate 6: Browser-engine `meta` video dimensions (`videoWidth`/`videoHeight`) and contain-fit `BrowserVideoAspect` rect for Deeper gaze rules (`#874`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:49,77,486-491` captures `_browserVideoAspect = (double)width / height` from the page's `meta` message (`width: fg.videoWidth, height: fg.videoHeight`) even when `durationMs == 0`.
  - `ConditioningControlPanel/Services/Deeper/VideoServiceTimeSource.cs:180-220` computes the letterboxed/pillarboxed contain-fit rect (`FitContain`) from `BrowserVideoAspect` so Deeper gaze regions map onto the visible video picture rather than black bars.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs:166` posts only `{type:'meta', durationMs:...}` without `width`/`height`.
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:55` sets `x.Video.IsVisible = false`, so `MandatoryVideoEnhancement.cs:64-71` (`VideoScreenRect`) falls back to `x.Picture` (full window bounds, ignoring letterbox bars) and never uses `VideoRenderMath.FitToAspect`.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** Failing JS test asserting `meta` carries `width`/`height` (`videoWidth`/`videoHeight`); failing Avalonia test sending 9:16 `meta` (`1080x1920`) on a 1920x1080 window and asserting `VideoScreenRect()` returns the pillarboxed `607.5x1080` centered rect via `VideoRenderMath.FitToAspect` (and falls back to full rect before `meta`).
- **Est. lines (incl. tests):** ~110 lines.
- **Safety-adjacent:** No.

##### Candidate 7: Browser-engine Gentle Visuals (`PlaybackRate` + `FadeInMs`) so gentle-visual clips stay on the browser engine
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:172,175,630` passes `PlaybackRate` (`GentleWindowRules.PlaybackRate`) and `FadeInMs` (`GentleVisuals.FadeSeconds * 1000`) into the player page, applies `v.playbackRate` + CSS opacity fade-in from black on `playing`, and shows controls once the fade completes (with `CloseGentleSurface` handling soft exit).
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33` excludes `!Services.Safety.GentleVisuals.On` from `BrowserFits()`, forcing every gentle-visual clip back to LibVLC. `BrowserVideoSurface.cs:60-78,148-190` accepts neither `rate` nor `fadeMs`.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** Failing JS test verifying `rate` sets `v.playbackRate` and `fadeMs > 0` starts `v.style.opacity = '0'` and transitions to `'1'` on `playing`; failing Avalonia test verifying a clip with `GentleVisuals.On` routes to browser, passes `MandatoryVideoPlaybackRules.PlaybackRate`, and delays `LiftControls` via `VideoReveal`.
- **Est. lines (incl. tests):** ~120 lines.
- **Safety-adjacent:** No.

##### Candidate 8 (Part 1/2): Browser-engine in-page attention targets — DOM target renderer, click/gaze-move messages, and pause freeze
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Resources/web/player/player.js:719-907,914,922` and `BrowserVideoEngine.cs:703-716` implement in-page DOM attention targets (`spawnTarget`, `hitTarget`, `removeTarget`, `pauseTargets`) matching `AttentionTargetVisual` styling (gradient pill or floating outlined text), bouncing inside 8% margins, posting `{type:'attentionClick', id}` on pointerdown and throttled `{type:'attentionMove', id, xPct, yPct, wPct, hPct}` (normalized 0–1) for Focus Gaze, and freezing during grace pause.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs:148-190` renders only `<video>` with no DOM target layer or `attentionClick`/`attentionMove` bridge.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BrowserVideoSurface.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`
- **Test plan (TDD):** Failing JS tests in `BrowserVideoScript.test.mjs`: `ccpVideo.spawnTarget(...)` adds a DOM target and clicking it posts `{type:'attentionClick', id}` (suppressing generic `click`); `ccpVideo.hitTarget(id)` fades and removes it; `ccpVideo.pauseTargets(true)` freezes motion; `ccpVideo.removeTarget(id)` cleans up cleanly.
- **Est. lines (incl. tests):** ~220 lines.
- **Safety-adjacent:** No.

##### Candidate 9 (Part 2/2): Wire `MandatoryVideoOverlay` browser attention targets, Focus Gaze bounds, and allow attention clips in browser engine
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:238,756-800` runs `SetupAttention()` on browser sessions, spawns DOM targets on every browser screen via `BrowserAttentionTarget`, scores hits from `attentionClick`, updates Focus Gaze bounds from `attentionMove`, freezes targets on grace pause, and tears them down on `CloseAll`.
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33` excludes `!_attention` from `BrowserFits()`, and `MandatoryVideoOverlay.cs:486` only starts `SetupAttention` on the LibVLC path.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs`
- **Test plan (TDD):** Failing headless tests: (1) clip with `AttentionChecksEnabled = true` now routes to browser (`BrowserFits()` allows `_attention`); (2) `Spawn` sends `spawnTarget` to every browser view, `attentionClick` awards +15 XP / clears mirrors, `attentionMove` updates `GazeTargets` bounds, grace pause sends `pauseTargets(true)`, and `CloseAll`/panic clears all batches and toy bindings. *(Stacks on Candidate 8.)*
- **Est. lines (incl. tests):** ~200 lines.
- **Safety-adjacent:** No.

##### Candidate 10: Wire `CoreEngine.Video` events (`VideoAboutToStart`, `VideoStarted`, `VideoEnded`) into `BarkHead.WireSources`
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Companion/BarkService.cs:690-699` subscribes `App.Video.VideoAboutToStart`, `VideoStarted`, and `VideoEnded` -> `Raise("VideoAboutToStart" | "VideoStarted" | "VideoEnded")` (which also feeds `EmiBarkBridge`'s `videoRunning`/`videoEnded` mirror).
- **What Avalonia does (`agy/base`):**
  - `CCP.Avalonia/Platform/BarkHead.cs:177,193` already seeds `EmiBarkBridge.VideoTitleProbe` and `"video_playing"`, and `App.axaml.cs:1205,1590` initializes `CoreEngine.Video` before `BarkHead.Start()`, yet `BarkHead.WireSources` (`:57-130`) never subscribes to `CoreEngine.Video`'s three events.
- **Exact files to change:**
  - `CCP.Avalonia/Platform/BarkHead.cs`
  - `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs`
- **Test plan (TDD):** Failing test seeding `CoreEngine.Video` + `BarkHead.WireSources`, triggering a clip through pre-roll -> show -> end, asserting `"VideoAboutToStart"`, `"VideoStarted"`, and `"VideoEnded"` are raised on `BarkEngine` and detached on `BarkHead.Stop()`. *(Note: coordinate clean-end vs force-stop `VideoEnded` gating with PR `#5978`'s `CleanEnd` flag if `#5978` lands first.)*
- **Est. lines (incl. tests):** ~55 lines.
- **Safety-adjacent:** No.

##### Candidate 11: Emit `VideoWatchCredited` telemetry on mandatory & floating video teardown (primary & floating)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.cs:28-36,516,7791-7798` and `VideoService.FloatingInstances.cs:748-767` raise `VideoWatchCredited(WatchedSec, DurationSec, EndedNaturally)` whenever `watchedSec >= 1.0`, consumed by `DtrhHostService.cs:945,971-976` to accumulate session video watch time and skip counts.
- **What Avalonia does (`agy/base`):**
  - `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:892` and `MandatoryVideoOverlay.FloatingInstances.cs:388` call `CoreProgression.TrackVideoWatched(watched)` but never emit `VideoWatchCredited` (and `IMandatoryVideoHost.CloseAll()` only returns `double watched`, not clip duration).
- **Exact files to change:**
  - `CCP.Core/Services/Video/MandatoryVideoScheduler.cs` (add `VideoWatchInfo` record + `event Action<VideoWatchInfo>? VideoWatchCredited` + helper `NoteWatchCredited`)
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`
  - `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs`
- **Test plan (TDD):** Failing tests proving primary natural end (`>= 90%` duration) emits `EndedNaturally = true`, early Esc dismiss (`< 90%`) emits `EndedNaturally = false`, sub-1s clips emit nothing, and joined floating clips emit their own `VideoWatchCredited` on close.
- **Est. lines (incl. tests):** ~110 lines.
- **Safety-adjacent:** No.

##### Candidate 12: Honor `ExternalMuted` in floating instances (`ApplyInstanceVolume` / `InstanceAudioOff`, stacks on `#5257`)
- **What WPF does (`origin/main`):**
  - `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:406-414` (`RefreshFloatingVolumes`) applies `GetEffectiveVolume()` (which returns `0` when `_externalMute` is set in `VideoService.cs:1672`) to every open floating instance.
- **What Avalonia does (`agy/base` + `#5257`):**
  - Open PR `#5257` adds `_externalMuted` / `SetExternalMute(bool)` to `MandatoryVideoOverlay.Controls.cs` (covering primary LibVLC and browser players), but does not update `MandatoryVideoOverlay.FloatingInstances.cs:298-309`, where `ApplyInstanceVolume` reads `MandatoryVideoScheduler.EffectiveVolume(...)` directly and `InstanceAudioOff` omits `_externalMuted`.
- **Exact files to change:**
  - `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`
  - `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs`
- **Test plan (TDD):** Failing headless test calling `SetExternalMute(true)` while a joined floating instance holds audio focus and asserting `InstanceAudioOff` mutes its playback immediately, and `SetExternalMute(false)` restores audio only on the focus holder. *(Stacks cleanly on `#5257` and `#5652`.)*
- **Est. lines (incl. tests):** ~45 lines.
- **Safety-adjacent:** No.

---

### 13. `theme-inputs`


- **Lane**: `agy3-scout1`
- **Row ID**: `theme-inputs` (`STATUS: stub`)
- **WPF spec (`origin/main` @ `3e548931e9`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml` (identical to `agy/base`'s WPF copy), `Resources/Theme/InputFx.cs`, `App.xaml`, `App.xaml.cs:1518-1532`, plus local override consumers referenced in ledger (`Views/Deeper/DeeperEditorWindow.xaml`, `Views/Tabs/ProgramsTabView.xaml`, `Dialogs/AwarenessPresetDetailDialog.xaml.cs`)
- **Avalonia head (`agy/base` @ `ab1886865d`)**: `CCP.Avalonia/Theme/Styles.xaml`, `CCP.Avalonia/Theme/InputMenus.axaml`, `CCP.Avalonia/Controls/InputFx.cs`, `CCP.Avalonia/Controls/InputPopupFx.cs`, `CCP.Avalonia/App.axaml`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`, `CCP.Avalonia/Views/Dialogs/AwarenessPresetDetailDialog.axaml.cs`, `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml`
- **Open PR snapshot**: 558 open PRs checked via `check_prs.py search` and `check_prs.py by-file` on every target file across all candidates.

---

#### 1. Already Done on `agy/base` (`ab1886865d`)

| Area | WPF (`origin/main`) | Avalonia (`agy/base`) | Existing Tests |
|---|---|---|---|
| Shared hover border brush (`InputHoverBorderBrush`) | `Inputs.xaml:32` | `Styles.xaml:424` | `InputTextBoxThemeTests`, `InputComboChromeTests` |
| Implicit `CheckBox` (18px dot, wrapping Grid, null/empty margin collapse, 3-state, white core, glow, 140ms check-pop, hover/disabled, local theme precedence) | `Inputs.xaml:222-312` | `Styles.xaml:672-740`, `App.axaml:56-58`, `InputFx.cs:33-40,74-76,84-94` | `InputChromeThemeTests.CheckBoxIsTheHouseDotWithCoreGlowAndThreeState`, `WindowLocalReplacementThemesKeepStockChrome` |
| Implicit `TextBox` + `FocusGlowTextBox` (r8, 8,5 double-inset padding, caret/selection pink, hover/focus borders, 200ms `GlowLevel` fade safe before `ApplyTemplate`, `.transparent` suppression, disabled 0.5) | `Inputs.xaml:315-392`, `InputFx.cs:21-30` | `Styles.xaml:623-668,870`, `App.axaml:35-54`, `InputFx.cs:15-121` | `InputTextBoxThemeTests` |
| Implicit `ListBoxItem` (r6, 4,3 padding, pink20 hover / pink40 selected, disabled 0.45, local `ItemContainerTheme` precedence) | `Inputs.xaml:398-436` | `Styles.xaml:799-824`, `App.axaml:59-61` | `InputChromeThemeTests.ListBoxRowsUseTheAccentSelectionUnlessTheListBringsItsOwn`, `EmiCodexReaderTests`, `SharedDeeperThemeTests` |
| Implicit `ComboBox` & `ComboBoxItem` core chrome (r8 field, 22px chevron, hover/open borders + open glow, r10 elevated popup, 5px selected dot, pointer-entry focus transfer, keyboard highlight, disabled 0.45, compact `DarkComboBoxStyle` & Deeper `EditorComboBoxItem`) | `Inputs.xaml:42-154,161-212`, `DeeperEditorWindow.xaml:433-459` | `Styles.xaml:1058-1229`, `App.axaml:63-65`, `InputFx.cs:43-54,79-82`, `DeeperEditorWindow.axaml:71-103` | `InputComboChromeTests`, `InputChromeThemeTests.DeeperEditorCombosUseTheirKeyedRows`, `ArrowKeysHighlightUnselectedRowsAndKeepSelectedPrecedence` |
| Implicit `ContextMenu` surface & Deeper `TimelineCtxMenu` outer surface | `Inputs.xaml:445-473`, `DeeperEditorWindow.xaml:209-224` | `Styles.xaml:828-850`, `App.axaml:67-69`, `DeeperEditorWindow.axaml:556-559` | `InputMenuThemeTests.ContextMenuUsesHouseSurfaceAndRespectsLocalValues`, `DeeperEditorMenuChromeTests.TimelineMenuUsesDeeperSurface` |
| Standalone & Menu/ContextMenu `Separator` (1px `GlassBorderBrush`, `0,6` standalone vs `6,4` menu inset, Deeper File divider precedence) | `Inputs.xaml:679-713` | `Styles.xaml:853-868`, `App.axaml:70-75`, `DeeperEditorWindow.axaml:111-117` | `InputMenuThemeTests` (`MenuSeparatorUsesTheKeyedWpfInset`, `StandaloneAndMenuBarDividersUseWpfInsets`, `DeeperFileMenuUsesTheKeyedDividerBrush`) |
| `SubmenuItem` core row chrome (ContextMenu + Menu bar dropdown rows), `ContextMenu MenuItem:checked` pink 10px check hiding icon, Deeper File child rows (`TimelineCtxMenuItem` basic row look) | `Inputs.xaml:480-538`, `DeeperEditorWindow.xaml:155-206,476-486` | `InputMenus.axaml:11-39`, `DeeperEditorWindow.axaml:125-140` | `InputMenuItemThemeTests`, `InputMenuThemeTests` (`MenuBarRowsUseHouseChrome`, `DeeperFileRowsKeepTheirLocalRowChrome`) |
| Submenu `Fade` lifecycle (150ms in/out, non-hit-testable closing fade, cancel/reopen, fault/cancel safety, Panic immediate close) | `Inputs.xaml:584,640` | `InputMenus.axaml:4-8`, `InputPopupFx.cs:19-169`, `PanicSurfaces.cs:202` | `InputPopupFadeTests` |

---

#### 2. TAKEN by Open PRs

| Gap | Open PR | Branch & Target | Diff Evidence |
|---|---|---|---|
| **Deeper Hero "+ Effect" flyout surface and rows** (`WPF DeeperEditorWindow.xaml:155,266-288`; `Av DeeperEditorWindow.axaml:461-469`) | **#5891** `port(deeper): style hero effect menu` | `avalonia-port/cloud-r72-s12-theme-inputs-1 -> port/7.2` | Adds `ControlTheme x:Key="HeroEffectMenuPresenter"` (`DarkerBgBrush`, `DeeperAccentBrush`, `BorderThickness="2"`, `CornerRadius="8"`, `Padding="4"`) and `MenuFlyoutPresenter.heroEffect MenuItem` styles (`TimelineCtxMenuItem` chrome: White, 12px, r0, `DeeperMenuItemHoverBgBrush` hover, `#666666` disabled at Opacity 1) on `BtnAddEffectHero`'s `MenuFlyout`, plus `DeeperEditorMenuChromeTests.HeroEffectMenuUsesDeeperSurfaceAndRows`. |
| **Awareness preset Add-Action menu aligned muted note column** (`WPF Inputs.xaml:509-516` + `Dialogs/AwarenessPresetDetailDialog.xaml.cs:1192`; `Av AwarenessPresetDetailDialog.axaml.cs:1222-1236`) | **#5698** `port(theme-inputs): align awareness action notes` | `avalonia-port/cloud-r72-s10-theme-inputs-1 -> port/7.2` | Sets `Grid.SetIsSharedSizeScope(menu, true)` in `ShowAddActionMenu` and replaces the concatenated `Header` string in `AddMenuItem` with a 2-column `Grid` (`SharedSizeGroup="ActionHeader"` + `TextMutedBrush` note at `Margin="18,0,0,0"`), plus `Tests/CCP.Avalonia.Tests/AwarenessActionMenuTests.cs`. |

##### Verified Non-Collisions on Target Files
- `CCP.Avalonia/Theme/Styles.xaml`: `#5182` (`theme-controls`, pink/outline button focus adorners) and `#5878` (`theme-main-window`, collapsible card glow) — neither touches `InputComboBoxTheme`, `DarkComboBoxItem`, or `MenuFlyoutPresenter`.
- `CCP.Avalonia/Theme/InputMenus.axaml` & `CCP.Avalonia/Controls/InputFx.cs`: **0** open PRs.
- `CCP.Avalonia/Controls/InputPopupFx.cs` & `CCP.Avalonia/App.axaml`: `#5221`, `#5288`, `#5294`, `#5743` only carry stale-base diffs; verified `check_prs.py diff` has zero matches for `Slide` or `MenuFlyout`.
- `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`: `#5891` touches only `HeroEffectMenuPresenter` / `BtnAddEffectHero` (verified no edits to `EditorMenuItem` File popup or `TimelineCtxMenu` rows/submenus); `#5892` only changes speak praise pet name.
- `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml`: `#3790` touches only `ProgramsTabView.axaml.cs` (tab-switch perf), not `.axaml`.

---

#### 3. Skipped / Out-of-Row / Platform-Specific Notes

- **Owner areas** (Super, Brain Drain / Undertow, installer, signing, release path, presets door, pink comfort): no `Inputs.xaml` gaps live in these areas.
- **WPF Win32-only runtime quirks**:
  - `SnapsToDevicePixels="True"` and `AllowsTransparency="True"` (`Inputs.xaml` passim): Avalonia renders vector/transparent popups natively; compositor native drop-shadow hints (`HasDropShadow="True"` at `Inputs.xaml:451`) remain platform-compositor dependent.
  - **Important caveat on Candidate 2 (`ComboBox` Slide)**: WPF `Inputs.xaml:125` declares `PopupAnimation="Slide"`, **but** `ConditioningControlPanel/App.xaml.cs:1518-1532` registers a `ComboBox.Loaded` class handler that resets every `ComboBox`'s `PART_Popup` to `AllowsTransparency = false; PopupAnimation = PopupAnimation.None;` strictly to prevent a Win32 single-render-thread layered-window deadlock with `AvatarTubeWindow`. Avalonia does not have that Win32 deadlock and already keeps r10 rounded popups, and the `theme-inputs` / `theme-main-window` ledger rows track `Slide` as missing Part B — flagged explicitly on Candidate 2 so reviewers can confirm whether `Slide` is wanted on Avalonia.
- **Out-of-row local menu consumers** (owned by other parity rows):
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml:87-102` (row `avatar-tube-window`, 15 open PRs).
  - `CCP.Avalonia/Views/Tabs/DeeperTabView.axaml:139-150` (`DeeperMenuItemStyle` row hover/padding/radius, row `shell-deeper-tab` / `views-tab-deeper`).
  - `TimelineItemCtxMenu` (`WPF DeeperEditorWindow.xaml:291-317`): right-click menu on individual timeline items is not yet wired on Avalonia `DeeperEditorWindow` (feature parity for `views-deeper-editor-window`, not `theme-inputs`).
  - `ModManagerDialog.axaml:53-74` carries a pre-existing local copy of `Inputs.xaml:441,476` setters that already matches visually (not a parity gap).

---

#### 4. FREE Candidates Summary Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| `theme-inputs` | ComboBox empty popup minimum height and owner-aligned row content | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:147-149,168-171` | `CCP.Avalonia/Theme/Styles.xaml:1065-1066,1153-1161` | `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputComboChromeTests.cs` | 65 | No |
| `theme-inputs` | ComboBox dropdown Slide animation via `InputPopupFx` | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:122-126` (see `App.xaml.cs:1518-1532` Win32 caveat) | `CCP.Avalonia/Controls/InputPopupFx.cs:21,52-66`; `CCP.Avalonia/Theme/Styles.xaml:1149-1155` | `CCP.Avalonia/Controls/InputPopupFx.cs`, `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputPopupFadeTests.cs` | 110 | Yes |
| `theme-inputs` | Implicit `MenuItem` top-level roles (`TopLevelItem` / `TopLevelHeader`) and dropdown shell | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:543-612` | `CCP.Avalonia/Theme/InputMenus.axaml:1-40` | `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs` | 115 | No |
| `theme-inputs` | Implicit `MenuItem` `SubmenuHeader` chevron, open highlight, popup offsets/shell, gesture text, and menu-bar checked rows | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:486,501-529,615-673` | `CCP.Avalonia/Theme/InputMenus.axaml:11-40` | `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuItemThemeTests.cs` | 135 | No |
| `theme-inputs` | Implicit `MenuFlyoutPresenter` house surface and flyout `MenuItem`/`Separator` chrome (TextBox Cut/Copy/Paste & `MenuFlyout`) | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:445-538,699-713` | `CCP.Avalonia/App.axaml:67-75`; `CCP.Avalonia/Theme/Styles.xaml:828-850`; `CCP.Avalonia/Theme/InputMenus.axaml:11-39` | `CCP.Avalonia/Theme/Styles.xaml`, `CCP.Avalonia/App.axaml`, `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs` | 110 | No |
| `theme-inputs` | Deeper Editor `File` menu entry/popup (`EditorMenuItem`) and `TimelineCtxMenu` rows & submenu shells (`TimelineCtxMenuItem`) | `ConditioningControlPanel/Views/Deeper/DeeperEditorWindow.xaml:112-261,475-488` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml:118-140,155-164,556-589` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`, `Tests/CCP.Avalonia.Tests/DeeperEditorMenuChromeTests.cs` | 150 | No |
| `theme-inputs` | Suppress implicit `InputListBoxItemTheme` pink selection/padding halo on `ProgramsTabView.ProgramLibraryList` cards | `ConditioningControlPanel/Views/Tabs/ProgramsTabView.xaml:88-104` | `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml:131-148` | `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml`, `Tests/CCP.Avalonia.Tests/ProgramsBrowseTests.cs` | 55 | No |

---

#### 5. Detailed Candidate Specs

##### Candidate 1: ComboBox empty popup minimum height and owner-aligned row content
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml:147-149` (`HasItems=False` -> `DropDownBorder.MinHeight="28"`) and `Inputs.xaml:168-171` (`ComboBoxItem` binds `HorizontalContentAlignment` and `VerticalContentAlignment` to ancestor `ItemsControl`).
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Theme/Styles.xaml:1153-1161` has no `:empty` min-height rule on `Border#PopupBorder`; `Styles.xaml:1065-1066` hardcodes `HorizontalContentAlignment="Left"` and `VerticalContentAlignment="Center"` on `DarkComboBoxItem` (and by inheritance `CompactComboBoxItem`).
- **Minimal change (ponytail)**:
  - In `InputComboBoxTheme` (`Styles.xaml`), add `<Style Selector="^:empty /template/ Border#PopupBorder"><Setter Property="MinHeight" Value="28"/></Style>`.
  - In `DarkComboBoxItem` (`Styles.xaml:1065-1066`), bind `HorizontalContentAlignment` and `VerticalContentAlignment` to the parent `ComboBox` (`{Binding HorizontalContentAlignment, RelativeSource={RelativeSource FindAncestor, AncestorType=ComboBox}}` / logical parent fallback so it resolves across `PopupRoot`).
- **TDD test scope**: Add two focused tests in `InputComboChromeTests.cs` (red before green): (1) open an empty implicit + compact `ComboBox`, assert `PopupBorder.MinHeight == 28` and rendered height >= 28; (2) open a `ComboBox` with `HorizontalContentAlignment=Center` and `VerticalContentAlignment=Bottom`, assert realized `ComboBoxItem` and its `PART_ContentPresenter` inherit both alignments (implicit + compact).
- **Files**: `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputComboChromeTests.cs`
- **Est lines**: ~65 (15 XAML + 50 test)
- **Safety-adjacent**: **No** — pure ComboBox popup geometry and item alignment; touches no safety/panic/lockdown/audio/webcam/Chaster paths.

##### Candidate 2: ComboBox dropdown Slide animation via `InputPopupFx`
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml:122-126` (`PART_Popup` `PopupAnimation="Slide"`). *(Caveat: `App.xaml.cs:1518-1532` strips `AllowsTransparency` and `PopupAnimation` on `ComboBox.Loaded` solely to avoid a Win32 single-render-thread layered-window hang with `AvatarTubeWindow`; confirm before landing if Avalonia wants `Inputs.xaml:125` `Slide` as tracked in ledger Part B or WPF's Win32 no-animation runtime.)*
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Controls/InputPopupFx.cs:21` only defines `Motion { None, Fade }`; `Styles.xaml:1149-1155` binds `PART_Popup.IsOpen` directly to `IsDropDownOpen`.
- **Minimal change (ponytail)**:
  - Extend `InputPopupFx.Motion` with `Slide` and update `CreateAnimation(bool opening, Motion motion)` to animate visual slide + opacity cleanly (targeting the Visual, never a Transform directly, respecting Avalonia's Transform cast trap noted in `InputPopupFx.cs:129`).
  - Wire `fx:InputPopupFx.Animation="Slide"`, `OpenRequested`, and `IsOpen="{Binding (fx:InputPopupFx.IsPresented), RelativeSource={RelativeSource Self}}"` on `InputComboBoxTheme`'s `PART_Popup` (`Styles.xaml:1149`). Reuses existing cancel, fault, detach, light-dismiss, and `CloseAllForPanic()` lifecycle.
- **TDD test scope**: Extend `InputPopupFadeTests.cs` with deterministic `CaptureAnimations()` tests for `ComboBox` open slide, close slide, reopen-cancels-close, faulted close, and `PanicSurfaces.All` `"input-popups"` immediate close.
- **Files**: `CCP.Avalonia/Controls/InputPopupFx.cs`, `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputPopupFadeTests.cs`
- **Est lines**: ~110 (35 C# + 5 XAML + 70 test)
- **Safety-adjacent**: **Yes** — modifies `InputPopupFx.cs`, whose `CloseAllForPanic()` is registered as `"input-popups"` in `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:202` and must dismiss active popups immediately on Panic.

##### Candidate 3: Implicit `MenuItem` top-level roles (`TopLevelItem` / `TopLevelHeader`) and dropdown shell
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml:543-612` (`TopLevelItem`: `Padding=10,4`, r6, pink20 highlight, 0.45 disabled; `TopLevelHeader`: `Padding=10,4`, r6, pink20 highlight, **pink40** while `IsSubmenuOpen=True`, `PART_Popup` `Placement=Bottom`, 4px top gap `Margin="0,4,0,0"`, r10 `ElevatedSurfaceBrush` + 1px `TransparentPink20Brush` + `Padding=4` + `ScrollViewer`).
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Theme/InputMenus.axaml:1-40` has no rules for `Menu > MenuItem`; top-level bar items and their dropdown popups render with stock Fluent grey chrome.
- **Minimal change (ponytail)**:
  - Add `Menu > MenuItem` styles in `InputMenus.axaml` covering base properties (`TextLightBrush`, `Transparent`, `Padding=10,4`, `CornerRadius=6`, `Cursor=Hand`, `FocusAdorner={x:Null}`), `:selected` (`TransparentPink20Brush`), `:open` (`TransparentPink40Brush`), `:disabled` (`Opacity=0.45`), and `Menu > MenuItem /template/ Popup#PART_Popup` (`VerticalOffset=4`, popup `Border` `ElevatedSurfaceBrush`, `TransparentPink20Brush` 1px, `CornerRadius=10`, `Padding=4`).
  - Keep selector specificity low enough that `DeeperEditorWindow.axaml`'s local `Menu > MenuItem` override (Candidate 6) wins cleanly.
- **TDD test scope**: Add headless tests in `InputMenuThemeTests.cs` for a bare `Menu` with a click-through `TopLevelItem` and a `TopLevelHeader`: verify padding, r6, hover pink20, open pink40, disabled 0.45, popup `VerticalOffset=4`, and popup surface border (`ElevatedSurfaceBrush`, `TransparentPink20Brush` 1px, r10, padding 4), plus verify Deeper File rows still retain their local chrome.
- **Files**: `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs`
- **Est lines**: ~115 (45 XAML + 70 test)
- **Safety-adjacent**: **No** — pure top-level menu bar chrome; keeps existing `InputPopupFx` `Fade` rule intact.

##### Candidate 4: Implicit `MenuItem` `SubmenuHeader` chevron, open highlight, popup offsets/shell, gesture text, and menu-bar checked rows
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml:486` (`FocusVisualStyle={x:Null}`), `:501-526` (checked pink 10px check hiding icon on all `SubmenuItem` rows), `:513-516,527-529` (`GestureText` `Margin="18,0,0,0"`, `TextMutedBrush`), `:615-673` (`SubmenuHeader` stroked chevron `M 0 0 L 4 4 L 0 8` `StrokeThickness="1.5"` `TextSecondaryBrush` `Margin="18,0,0,0"`, `PART_Popup` `Placement="Right"`, `HorizontalOffset="4"`, `VerticalOffset="-6"`, r10 `ElevatedSurfaceBrush` + 1px `TransparentPink20Brush` + `Padding=4`, and `IsSubmenuOpen=True` -> `TransparentPink20Brush`).
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Theme/InputMenus.axaml:11-40` lacks `:open` background, chevron styling, submenu popup placement/offsets/surface, `PART_InputGestureText` styling, `FocusAdorner={x:Null}`, and `MenuItem MenuItem:checked` selectors.
- **Minimal change (ponytail)**:
  - Extend `InputMenus.axaml`:
    - Add `FocusAdorner="{x:Null}"` to `ContextMenu MenuItem, MenuItem MenuItem`.
    - Add `:open /template/ Border#PART_LayoutRoot` -> `TransparentPink20Brush`.
    - Add `MenuItem MenuItem:checked` beside `ContextMenu MenuItem:checked` so menu-bar and nested submenu checked rows also replace their icon with the pink 10px check.
    - Style `/template/ TextBlock#PART_InputGestureText` (`Margin="18,0,0,0"`, `Foreground="{DynamicResource TextMutedBrush}"`, `VerticalAlignment="Center"`).
    - Style `/template/ Path#PART_ChevronPath` (`Data="M 0 0 L 4 4 L 0 8"`, `Fill="{x:Null}"`, `Stroke="{DynamicResource TextSecondaryBrush}"`, `StrokeThickness="1.5"`, `StrokeLineCap="Round"`, `StrokeJoin="Round"`, `Margin="18,0,0,0"`, `Stretch="None"`).
    - Style `(ContextMenu MenuItem, MenuItem MenuItem) /template/ Popup#PART_Popup` (`Placement="RightEdgeAlignedTop"`, `HorizontalOffset="4"`, `VerticalOffset="-6"`) and its popup border (`ElevatedSurfaceBrush`, `TransparentPink20Brush` 1px, `CornerRadius=10`, `Padding=4`).
- **TDD test scope**: Add headless tests in `InputMenuItemThemeTests.cs` opening a `ContextMenu` and a `Menu` containing a nested `SubmenuHeader`, a checked menu-bar row, and a row with `InputGesture`: verify chevron geometry/stroke/margin, open pink20 highlight, popup offsets (`4`, `-6`) & surface border, gesture text margin/muted brush, and checked icon swap inside a menu bar.
- **Files**: `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuItemThemeTests.cs`
- **Est lines**: ~135 (55 XAML + 80 test)
- **Safety-adjacent**: **No** — pure submenu chrome; preserves existing `InputPopupFx` `Fade` lifecycle.

##### Candidate 5: Implicit `MenuFlyoutPresenter` house surface and flyout `MenuItem`/`Separator` chrome
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Resources/Theme/Inputs.xaml:445-538,699-713` — in WPF, every `TextBox` right-click menu (Cut/Copy/Paste) and button dropdown is a `ContextMenu` that automatically receives Velvet Kit chrome. In Avalonia, `TextBox.ContextFlyout` and `<MenuFlyout>` render via `MenuFlyoutPresenter` + `MenuItem`.
- **Avalonia current (`agy/base`)**: `App.axaml:67-75` and `InputMenus.axaml:11-39` theme only `ContextMenu` and `Menu`, leaving `MenuFlyoutPresenter` (including every `TextBox`'s default Cut/Copy/Paste menu) on stock Fluent grey chrome.
- **Minimal change (ponytail)**:
  - Add `InputMenuFlyoutPresenterTheme` in `Styles.xaml` mirroring `InputContextMenuTheme` (`ElevatedSurfaceBrush`, `TransparentPink20Brush` 1px, `CornerRadius=10`, `Padding=4`, `Grid.IsSharedSizeScope=True`).
  - Wire implicit `MenuFlyoutPresenter` and `MenuFlyoutPresenter Separator` in `App.axaml:67-75` (so a local `FlyoutPresenterTheme`, such as PR `#5891`'s `HeroEffectMenuPresenter`, still wins).
  - Add `MenuFlyoutPresenter MenuItem` to the row selectors in `InputMenus.axaml`.
- **TDD test scope**: Add headless tests in `InputMenuThemeTests.cs` opening a `MenuFlyout` (and a `TextBox`'s default `ContextFlyout` or bare `MenuFlyoutPresenter`), asserting house surface, row padding/margin/r6/pink20 hover, separator inset, AND proving a local `FlyoutPresenterTheme` still overrides it.
- **Files**: `CCP.Avalonia/Theme/Styles.xaml`, `CCP.Avalonia/App.axaml`, `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs`
- **Est lines**: ~110 (45 XAML + 65 test)
- **Safety-adjacent**: **No** — pure flyout presenter styling; `LockCardWindow.axaml:100` and `CCP.Avalonia/Views/Windows/MantraWindow.axaml:147` keep `ContextFlyout="{x:Null}"`.

##### Candidate 6: Deeper Editor `File` menu entry/popup (`EditorMenuItem`) and `TimelineCtxMenu` rows & submenu shells (`TimelineCtxMenuItem`)
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Views/Deeper/DeeperEditorWindow.xaml:112-149` (`EditorMenuItem` top-level File entry + dropdown popup), `:155-208` (`TimelineCtxMenuItem` rows, filled arrow, and submenu popup), `:209-261` (`TimelineCtxMenu`), `:475-488` (File menu).
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml:118-140` only styles `Menu MenuItem MenuItem` (File child rows), and `:556-559` only styles `TimelineCtxMenu`'s outer border. Missing:
  1. `Menu > MenuItem` ("File") local chrome: `Padding=10,6`, `CornerRadius=0`, `DeeperMenuItemHoverBgBrush` on `:selected`/`:open`, and `PART_Popup` `VerticalOffset=2` with Deeper shell (`DarkerBgBrush`, 2px `DeeperAccentBrush`, `CornerRadius=8`, `Padding=4`).
  2. `ContextMenu#TimelineCtxMenu MenuItem` rows ("Add Effect", "Add Rule", and all Effect/Rule children): currently inherit house pink20/r6/0.45-opacity chrome instead of `TimelineCtxMenuItem` (square r0, `Margin=0`, `FontSize=12`, `DeeperMenuItemHoverBgBrush` hover, `#666666` disabled at Opacity 1, while preserving local `DeeperAccentBrush` Bold on "Add Effect"/"Add Rule").
  3. `TimelineCtxMenu` submenu chevron (`Path#PART_ChevronPath` filled `M0,0 L4,4 L0,8`, `Fill` matching row foreground, `Margin="8,0,0,0"`) and submenu `PART_Popup` (`Placement=RightEdgeAlignedTop`, `HorizontalOffset=-2`, `DarkerBgBrush`, 2px `DeeperAccentBrush`, `CornerRadius=8`, `Padding=4`).
  4. File menu gesture column alignment/parity (`DeeperEditorWindow.xaml:166-180,477-482`: either hide `PART_InputGestureText` to match WPF `TimelineCtxMenuItem`'s 3-column template, or confirm shared muted styling if keeping `Ctrl+S` visible).
  - *Explicitly excludes `BtnAddEffectHero` (`MenuFlyout` at `:461`), which is **TAKEN** by PR `#5891`.*
- **TDD test scope**: Extend `DeeperEditorMenuChromeTests.cs` to open the real `DeeperEditorWindow`: (1) open File menu, assert top-level hover/open `DeeperMenuItemHoverBgBrush`, `VerticalOffset=2`, and dropdown border (`DarkerBgBrush`, 2px `DeeperAccentBrush`, r8, padding 4); (2) open `TimelineCtxMenu` and its "Add Effect" submenu, assert row square r0 / `DeeperMenuItemHoverBgBrush` hover / `#666666` disabled at Opacity 1 / chevron fill + margin / submenu `HorizontalOffset=-2` & Deeper popup border.
- **Files**: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`, `Tests/CCP.Avalonia.Tests/DeeperEditorMenuChromeTests.cs`
- **Est lines**: ~150 (70 XAML + 80 test)
- **Safety-adjacent**: **No** — pure Deeper Editor menu styling; no collision with PR `#5891` (different selectors/resources; note minor merge proximity in `DeeperEditorWindow.axaml` `<Window.Styles>`).

##### Candidate 7: Suppress implicit `InputListBoxItemTheme` pink selection/padding halo on `ProgramsTabView.ProgramLibraryList` cards
- **WPF spec (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/ProgramsTabView.xaml:88-104` uses `<ItemsControl x:Name="ProgramLibraryList">`, so the 350x280 hero cards have zero outer container padding and no pink hover/selection box behind their `Margin="0,0,14,14"` gutter.
- **Avalonia current (`agy/base`)**: `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml:131-148` uses `<ListBox x:Name="ProgramLibraryList">` with no local `ItemContainerTheme`, so `App.axaml:59-61` applies `InputListBoxItemTheme` (`Padding=4,3`, `CornerRadius=6`, `TransparentPink20Brush` hover, `TransparentPink40Brush` selected) around every program card.
- **Minimal change (ponytail)**: Add a minimal local `ListBox.ItemContainerTheme` on `ProgramLibraryList` (`Background=Transparent`, `Padding=0`, `FocusAdorner={x:Null}`, template `<ContentPresenter .../>` with transparent hover/selected backgrounds) so `ListBox` selection still drives `ProgramDetailsPanel` and existing `ProgramsBrowseTests` while visually matching WPF's container-less `ItemsControl`.
- **TDD test scope**: Add a focused test in `ProgramsBrowseTests.cs` verifying realized `ListBoxItem` containers in `ProgramLibraryList` have `Padding == 0` and transparent background on hover and selection (fail-proven against inherited `InputListBoxItemTheme`).
- **Files**: `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml`, `Tests/CCP.Avalonia.Tests/ProgramsBrowseTests.cs`
- **Est lines**: ~55 (20 XAML + 35 test)
- **Safety-adjacent**: **No** — pure Browse tab card container chrome.

---

### 14. `views-settings-emidesk`


- **Row ID**: `views-settings-emidesk`
- **Ledger status**: `stub` (from `docs/avalonia-parity.html` on `agy/base` @ `ab1886865d`)
- **WPF spec audited**: `origin/main` @ `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel/`) — verified zero diff on `EmiDeskSettingsSection.xaml(.cs)` between `agy/base` and `origin/main`; checked `Services/EmiDesk/` and `Windows/EmiDesk/` drift where Core extraction moved shared classes on `agy/base`
- **Avalonia head audited**: `agy/base` @ `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel/`)
- **Summary counts**: **4 FREE** candidates | **12 TAKEN** open PRs (`#5978`, `#5979`, `#5895`, `#5880`, `#5727`, `#5276`, `#5241`, `#5889`, `#5168`, `#4645`, `#5432`, `#5993`) | **0 Owner-skipped** (within `views-settings-emidesk` scope; adjacent owner-area calls and sibling ledger rows noted briefly)

---

#### 1. Already Ported on `agy/base` (Verified Against WPF `origin/main`)

The settings section and most runtime readers behind its seven rows are already live on `agy/base`:

- **Settings UI & persistence (`EmiDeskSettingsSection.axaml(.cs)`)**:
  - All 7 rows and `x:Name` controls present (`ChkEnabled`, `BtnHotkey`, `TxtHotkeyHint`, `ChkMuteAvatar`, `CmbSpice`, `ChkOffers`, `ChkGlass`, `BtnRingReset`, `TxtRingHint`, `RingPicker`; `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml:17-173`, WPF `EmiDeskSettingsSection.xaml:34-181`).
  - Self-contained `CoreSettings.Current` load/persist on `OnAttachedToVisualTree` and `CoreSettings.Service.CurrentReplaced` (`EmiDeskSettingsSection.axaml.cs:51-102`; WPF `:56-95`), `CancelCapture()` on detach/lost focus/Escape (`:45, :61, :190, :234`).
  - Enable toggle off dismisses EMI and disarms the chord (`EmiDeskSettingsSection.axaml.cs:119-132`; WPF `:114-131`).
  - Mute toggle clears `EmiDeskMuteDontAsk` (`:134-145`; WPF `:133-144`).
  - Chord capture validates/formats via shared Core `EmiDeskChord.Validate`/`Format`, persists `EmiDeskHotkey`, re-arms via `EmiDeskService.ApplyHotkey()`, and surfaces `emi_desk_hotkey_err_taken` when `!HotkeyArmed` (`:170-232`; WPF `:169-243`).
  - `RingPicker` (`CCP.Avalonia/Views/Controls/EmiRingPicker.axaml.cs:41-245`) builds from `EmiTargets.All`, toggles `EmiSuggester`/`EmiState.Pins`, saves immediately, refreshes an open ring, and updates `TxtRingHint`/`BtnRingReset` via `StateChanged` (`EmiDeskSettingsSection.axaml.cs:275-304`; WPF `:270-296`).
- **Settings readers & runtime hooks**:
  - `EmiDeskEnabled`: `EmiDeskService.Summon` / `ApplyHotkey` (`CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:76, :274`), `EmiTourPresence.cs:40`.
  - `EmiDeskHotkey`: `EmiDeskService.ApplyHotkey()` arms X11 (`Platform/X11SummonChord`) or Windows (`Platform/Win32QuickRecalHotkey`) on `shell.Opened` (`CCP.Avalonia/App.axaml.cs:1756`, `EmiDeskService.cs:269-323`; WPF `EmiDeskService.cs:1638-1718`).
  - `EmiDeskMuteAvatar` + `EmiDeskMuteDontAsk`: `EmiDeskService.AvatarMuted` (`:60`) and `MaybeAskAboutMuting()` (`:219-247`) check settings flags, live Takeover, and remote controller, and submit `avatarMuted`/`avatarKept` with the delayed greeting (`EmiDeskService.Speech.cs:158-160`; WPF `EmiDeskService.cs:80-93, :918-923, :1541-1629`).
  - `EmiDeskSpice`: Core `CCP.Core/Services/EmiDesk/EmiLineEngine.cs:959` filters lines; `EmiDeskService.Speech.cs:39-77, :138-179` drives `Fire`, 2600 ms summon greeting (`firstContact`/`desktopFirstBoot`/`summoned`), `NoteEmiSpoke`, `PanicSilence` (wired in `MainShellWindow.PanicKey.cs:140` and `PanicSurfaces.cs:169`); `EmiDeskWindow.Speech.cs:10-54` drives `SpeakLine`/`HoldFace`.
  - `EmiDeskOffers`: Core `CCP.Core/Services/EmiDesk/EmiLineEngine.cs:981` gates asks; `EmiOffers.cs:10-47` handles `open:*`, `pinTop:*`, `none`, `bedtime`, `rain`; `EmiDeskService.Targets.cs:11-37` handles target availability/open/pin; `EmiDeskWindow.Bubble.cs:59-162` drives the `.`/`..`/`...` ask cadence (420/420/520 ms), ignored reaction (1400/700 ms), `AskLive` bubble guard, and book dodge.
  - `EmiDeskGlass`: `EmiDeskWindow.Glass.cs:25-391` runs the unified `PollGlass` director over `pong`, `spiral`, `rain`, `browsing`, `shop`, `reruns`, `coderain`, `offair`, with `glassOffer` landing + `_glassOffering` guard, 10 s untouched `effectDeclined` hold, motion-level checks/drops, 1-in-40 wrong-channel exit (`EmiChannels.Wrong.cs`), and panic-gated 6 s spiral tap.
  - **Safety holds already wired**: `firstLaunchEver` (`MainShellWindow.FirstRun.cs:61, :129`), `intakeRunning` (`EmiDeskService.cs:33-40`, `GradedIntakeTabView.axaml.cs:235`), `avatarSpeaking` & `awarenessReaction` (`EmiDeskService.Speech.cs:99-137`, `AvatarTubeWindow.axaml.cs:1370`, `AvatarTubeWindow.Chat.cs:50`, `BarkHead.cs:178`), `lockdownCountdown` (`BarkHead.cs:92-94` -> `CCP.Core/Services/EmiDesk/EmiBarkBridge.cs:112-114`), `panicPressed` (`EmiDeskService.Speech.cs:178`).
  - **App events & 60 s clock**: `EmiDeskService.AppMoments.cs:35-177` (wired/unwired at `App.axaml.cs:1757, :2071-2076, :2119`): `xpBigAward`, `takeoverStarted`/`takeoverEnded`, `sheListeningOn`, `dailyFreeToday`, `HapticService.EmiDeskFire`, `dayTurned`, `lateNight`, `smallHours`, `morningFirst`, `longSitting`, `appIdleLong`, `idleShort`, `ambient`, `crashRecovered`, `appClosing` + `EmiState.SaveNow()`.

---

#### 2. Skipped (Owner Areas & Sibling Ledger Rows)

- **Owner areas**: None directly inside `views-settings-emidesk`. (Adjacent `EmergencyExitWindow.cs:50` `SuperPreview.End`, `BrainDrainPlayer` bark hook, and presets/pink-comfort hooks remain out of scope.)
- **Tracked by sibling ledger rows (not duplicated here)**:
  - **Readable Rows visual lift on `EmiDeskSettingsSection.axaml`** (`rows:RowHue.TintSliders`, `rows:RowHue.Hue`, `OptionRow`, `<rows:RowLabel ... Emblem="..." IsOn="..."/>`, `RowComboBoxStyle`; WPF `EmiDeskSettingsSection.xaml:8,39,65-158`): explicitly owned by `s20-rows-settings` (`docs/avalonia-parity.html:869`), which ports Readable Rows uniformly across all 9 `Views/Controls/AppSettings/*SettingsSection.axaml` files.
  - **Window-level desk beats (`win-emi-desk`)**: alive fidget wheel/approach/linger/stretch (`EmiDeskWindow.Alive.cs`), prop plate (TAKEN by `#5280`/`#5946`), onboarding nudge machine (`EmiNudges`), `backSoon`/`weekend`/`dismissed` summon/dismiss beats, Arcademy farewell (`FarewellForArcademy`), and WPF-unreachable `TryKnock` / `SetTubeEmiVisible`.

---

#### 3. Gaps TAKEN by Open PRs (Diff-Verified)

| Gap | Open PR | Diff Evidence |
| --- | --- | --- |
| Video glass channel (`EmiChannels.Video.cs`), `video` offer feasibility/dispatch (`FireVideo`, `VideoCtx`, `TryCachedLengthOf`, `ReassertTopmost`), owned `videoEnded` bookkeeping, panic-gated video tap (WPF `EmiChannels.cs:137,232,468-567`, `EmiOffers.cs:71,439-479,558`, `EmiDeskWindow.Glass.cs:565-594`) | **#5978** (`avalonia-port/agy-views-settings-emidesk` -> `sync/73-linux`) | Adds `EmiChannels.Video.cs`, `MandatoryVideoOverlay.TryCachedLengthOf`, `EmiOffers.FireVideo`/`VideoCtx`/`ReassertTopmost`, `GlassFeasible("video")`, owned `videoEnded` tracking in `EmiDeskWindow.Glass.cs`, and `EmiGlassVideoTests.cs`. |
| Burst glass channel (`EmiChannels.Burst.cs`), `burst` & `spiral` offer feasibility/dispatch (`FireBurst`, `FireSpiral`), panic-gated rain/spiral/burst/video glass taps, and `CloseGlassForPanic` tearing down rain channel/ask/cascade (WPF `EmiChannels.cs:136,138,199-231,574-625`, `EmiOffers.cs:70,73,416-432,482-500`) | **#5979** (`avalonia-port/agy-views-settings-emidesk-2` -> `avalonia-port/agy-views-settings-emidesk`) | Adds `EmiChannels.Burst.cs`, `EmiOffers.FireBurst`/`FireSpiral`/`FireRain`, routes spiral/video/burst taps in `EmiDeskWindow.Glass.cs` and rain tap in `EmiDeskWindow.Rain.cs` through panic-gated `EmiOffers`, extends `CloseGlassForPanic`, and adds `EmiGlassBurstRainTests.cs`. |
| `spiral` offer feasibility & dispatch (`EmiOffers.cs` + `SpiralOverlay.CanShowTimed`/`HasTimedPayload`) (WPF `EmiOffers.cs:70,297,416-432`) | **#5895** (`avalonia-port/cloud-r72-s12-win-emi-desk-2` -> `port/7.2`) | Adds `"spiral"` branch in `EmiOffers.EffectFeasible` and `Run` calling `EmiDeskWindow.GlassSpiralEffect` and firing `effectFired` (overlaps `#5979`), plus `EmiSpiralOfferTests.cs`. |
| `shrink` offer feasibility & dispatch (`CanShrink`, `FireShrink` to `MinBodyWidth`, snap corner, persist `EmiDeskWidth`, fire `resized`) (WPF `EmiOffers.cs:74,247-255,301,514-532`) | **#5880** (`avalonia-port/cloud-r72-s12-views-settings-emidesk-1` -> `port/7.2`) | Adds `"shrink"` feasibility/dispatch in `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs` and tests in `Tests/CCP.Avalonia.Tests/EmiOffersTests.cs`. |
| `tour:shortwalk` and `tour:upgrade` offer feasibility & dispatch (`TourFeasible`, `StartTour`, `EmiState.NoteKnockAnswered()`, `effectFired`) (WPF `EmiOffers.cs:61-62,114-189,283-287`) | **#5727** (`avalonia-port/cloud-r72-s10-win-emi-desk-3` -> `port/7.2`) | Adds `tour:` feasibility and start dispatch in `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs` and tests in `Tests/CCP.Avalonia.Tests/EmiTourOfferTests.cs`. |
| `EmiOffers.LibraryIsEmpty()` / `AnnounceEmptyLibrary()` and 7 s post-greeting `noMediaYet` timer + empty-flash caller (WPF `EmiOffers.cs:348-373`, `EmiDeskService.cs:930,945-999`) | **#5276** (`avalonia-port/cloud-r72-row8-win-emi-desk--emi-no-media-yet`) | Adds `LibraryIsEmpty`/`AnnounceEmptyLibrary` in `EmiOffers.cs`, 7 s `_emptyLibraryTimer` in `EmiDeskService.Speech.cs`, and `FlashOverlay.cs` caller. *(Does NOT implement `packs` or `assets` offer effects.)* |
| `attentionCheckShown` and `emergencyExitOpened` safety holds + releases (WPF `VideoService.cs:5924-5934,6061`, `EmergencyExitHostService.cs:134,559`) | **#5241** (`avalonia-port/cloud-r72-row8-views-settings-emidesk--emi-safety-holds-video-attention-exit` -> `port/7.2`) | Arms/releases `attentionCheckShown` in `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs` (`_attentionHoldArmed`) and `emergencyExitOpened` in `CCP.Avalonia/Views/Windows/EmergencyExitWindow.cs` (`Open`/`Closed`), with tests in `EmergencyExitBarkTests.cs` & `MandatoryVideoToyInputTests.cs`. |
| Wayland global EMI summon shortcut via `org.freedesktop.portal.GlobalShortcuts` (resolving X11/XWayland focus limitation) | **#5889** (`avalonia-port/cloud-r72-s12-shell-global-hotkeys-1` -> `port/7.2`) | Adds `CCP.Avalonia/Platform/PortalEmiHotkey.cs`, wires `EmiDeskService.cs`, `EmiDeskService.Speech.cs`, `EmiDeskSettingsSection.axaml.cs`, 10 language JSONs, and `EmiPortalHotkeyTests.cs`. |
| Bubble voice / Blipese on `SpeakLine` and `ShowAsk` (WPF `EmiDeskWindow.Bubble.cs:113-195,281,293,634`) | **#5168** (`avalonia-port/cloud-r72-row8-win-emi-desk--emi-desk-voice` -> `port/7.2`) | Adds `EmiDeskWindow.Vox.cs`, sets `_voxMood` in `EmiDeskWindow.Bubble.cs` (`AskCadenceStep`/`ShowBubble`/`HideBubble`), and adds `EmiDeskVoxTests.cs`. |
| Tour-finished / tour-skipped delayed `bookOffer` scheduling (WPF `EmiTourNarrator.cs:176-195`, `EmiCodex.cs:636-701`) | **#4645** (`avalonia-port/cloud-r72-row7-shell-settings--tour-end-book-offer`) | Wires `EmiBookOffer.Schedule(...)` in `TutorialHead.cs` and `EmiBookOffer.Stop()` on panic/exit. *(Note: despite an older ledger note attributing parked lines behind an ask to `#4645`, `#4645`'s actual file list touches only `App.axaml.cs`, `TutorialHead.cs`, `EmiBookOffer.cs`, and tests — NOT `EmiDeskWindow.Bubble.cs` or `EmiOffers.cs`.)* |
| `premiumTeaseSeen` reaction on tier denial (WPF `App.xaml.cs:650`) | **#5432** (`avalonia-port/cloud-r72-s9-views-settings-emidesk-1` -> `port/7.2`) | Fires `premiumTeaseSeen` (gated on `!PanicAftermath.TriggersSilenced()`) in `MainShellWindow.Patreon.cs` (`ShowTierDenied`) with `EmiPremiumTeaseTests.cs`. |
| Early `HapticService.EmiDeskFire` seeding before `AutoConnect` (WPF `App.xaml.cs:3376`) | **#5993** (`avalonia-port/gap-app-startup` -> `sync/73-linux`) | Adds `SeedHapticsMoment()` in `App.axaml.cs` and exposes `EmiDeskService.Moment` in `EmiDeskService.AppMoments.cs`. |

---

#### 4. FREE Candidates

##### Candidate 1: Wire `book:open`, `packs`, and `assets` offer effects in `EmiOffers`
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/EmiDesk/EmiOffers.cs:64-65, :78-81, :195-245, :288-292, :303-304, :324-340, :380-413` and `ConditioningControlPanel/Services/EmiDesk/EmiBook.cs:45, :88`:
    - `book:open`: feasible when `!EmiBook.IsOpen && EmiBook.HasContent` (`EmiBookCards.All.Count > 0`); `Run` calls `EmiBook.Open()` and fires `effectFired` `{ channel = "book", fromAsk }`.
    - `packs`: always feasible; `Run` opens `DiscordLinks.PackCatalogue` in the system browser.
    - `assets`: feasible only when `!App.Settings.Current.UsesRemoteMedia && MainWin != null` (so an online/mixed library is never offered a dead chip); `Run` calls `MainWin.ShowFromTray()` and `MainWin.ShowTab("assets")` without mutating settings.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs:10-47`: returns `false` in `EffectFeasible` and no-ops in `Run` for `book:open`, `packs`, and `assets`. These are the **only 3 remaining offer effects** in `desk-lines.json` (`ask.bookOffer.001-003`, `ask.noMediaYet.001-004`) that are neither on `agy/base` nor in any open PR (`#5978`, `#5979`, `#5895`, `#5880`, `#5727`, `#5276`). As a result, `bookOffer` (already scheduled on summon >= 2 at `EmiDeskService.cs:113-114`) and `noMediaYet` (in `#5276`) can never present their ask chips.
  - Every underlying seam already exists on `agy/base`: `AvaloniaEmiBookCards.All` (`CCP.Avalonia/Views/Windows/EmiDesk/AvaloniaEmiBookCards.cs`), `EmiDeskService.Instance.Window?.Book` & `OpenBook()` (`EmiDeskWindow.axaml.cs:1561, :1578`), `DiscordLinks.PackCatalogue` (`CCP.Core/Services/DiscordLinks.cs:14`), `Platform.ExternalOpener.Open` (`MainShellWindow.Notifications.cs:29`), `CoreSettings.Current.UsesRemoteMedia`, and `MainShellWindow.Current` (`ShowFromTray()` at `MainShellWindow.Tray.cs:217`, `ShowTab("assets")` at `MainShellWindow.TabNavigation.cs:141`).
- **Repo-relative Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs`
  - `Tests/CCP.Avalonia.Tests/EmiOffersTests.cs`
- **Estimate**: ~130 lines (incl. TDD tests at the `EmiOffers.EffectFeasible`/`Run` seam covering `book:open` when book closed/open/empty + `effectFired` emission, `packs` URL seam, and `assets` remote-media/null-shell feasibility + `ShowFromTray`/`ShowTab("assets")` dispatch).
- **Safety-adjacent**: **No** — user-confirmed offer chips opening the built-in book, browser URL, or Assets tab; does not touch panic, lockdown, safeword, close, webcam, audio ducking, or Chaster.

---

##### Candidate 2: Ask lifecycle parity — parked line behind a live ask (`_parked` / `ReleaseParked`), `AskKillMoments` + `MomentFired` bus, and `PollGlass`/`MaybeLandWrong`/`SpeakLine` mutual exclusion
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:61, :667, :715-720, :749-769`: `Fire` broadcasts `MomentFired`, exposes `ReleaseHold(string)`, and draws lines/holds normally even while `AskLive` is true so the window decides how to park/handle them.
  - `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:77-81, :99, :267-272, :509-517, :787, :835, :849-856, :872-887, :933`:
    - `SpeakLine` parks at most one line (`_parked`, newest wins) while `AskLive` is true instead of dropping it, and closes any live glass channel (`CloseChannel(declined: true)`) before speaking a normal line.
    - `ReleaseParked()` fires the parked line 900 ms after `AnswerAsk` or after the ignore-reaction completes; `TearDownBubble()` clears `_parked`.
    - `OnMomentForAsk` listens to `MomentFired` and cancels a live ask on any of the 6 `AskKillMoments`: `videoRunning`, `lockdownArmed`, `lockdownCountdown`, `intakeOpened`, `intakeRunning`, `panicPressed`.
  - `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:262-263, :485`: `GlassMayFlip` and wrong-channel exit both refuse when `AskLive` or `_bubble.Visibility == Visibility.Visible`.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:39-77`: has no `MomentFired` event and no `ReleaseHold` facade; at `:57-61` drops ALL non-hold moments while `AskLive == true` (so lines are lost instead of parked, and the 3 non-hold kill moments `videoRunning`, `lockdownArmed`, `intakeOpened` fail to cancel a live ask!).
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:59-149`: has no `_parked` slot, no `ReleaseParked()`, and no `AskKillMoments` subscription. *(Verified `#4645` does NOT touch `EmiDeskWindow.Bubble.cs` or `EmiDeskService.Speech.cs` despite an older ledger note.)*
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs:10-27`: `SpeakLine` does not park behind a live ask and does not call `CloseGlass()` before speaking.
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs:112-115, :170-175`: `PollGlass` and `MaybeLandWrong` check `RainAskLive` instead of `AskLive` and never check `BubbleText != null`, allowing a glass channel or wrong channel to paint over a live ask or speech bubble.
- **Repo-relative Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs`
  - `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs`
- **Estimate**: ~240 lines (incl. TDD tests covering single-slot newest-wins parking behind a live ask, 900 ms release after answer and ignore, panic/dismiss/teardown clearing `_parked`, all 6 `AskKillMoments` cancelling a live ask including non-hold `videoRunning`/`lockdownArmed`/`intakeOpened`, `PollGlass`/`MaybeLandWrong` refusing while `AskLive` or bubble is visible, and `SpeakLine` closing a live glass channel).
- **Safety-adjacent**: **Yes (panic / lockdown)** — `AskKillMoments` includes `lockdownArmed`, `lockdownCountdown`, `intakeOpened`, `intakeRunning`, and `panicPressed`, and panic/teardown must clear `_parked` and stop the 900 ms release timer so no parked line leaks after panic.

---

##### Candidate 3: Ask chip row parity (`MakeChip` pixel styling, clamped chip row below bubble, tunnel `Escape`) + unify legacy `RainOffer` onto the single bubble host (fixes permanent bubble wipe bug)
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:42, :64, :95-96, :235-258, :396-412, :643-758, :858-870`:
    - Renders ask chips in a dedicated `_chips` row 12 DIPs below the bubble (not inline inside the bubble border), styled with `PixelFont` (`ChipFontAtDefaultWidth = 9`, scaled with `BodyWidth`), `BubbleFill`/`BubbleInk` 1 px border, `ChipHoverFill` (`#33FF69B4`) hover fill, and hand cursor.
    - Right-aligns `_chips` when flipped and clamps it into the bubble's own horizontal monitor bounds (`_bubbleClampLo.._bubbleClampRight`) so right-edge placement never clips the `"no"` chip.
    - Hooks `PreviewKeyDown` (tunnel) so `Escape` cancels a live ask even when a chip holds keyboard focus.
  - `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:416-418, :473-478`: rain is a normal glass channel that announces itself via `glassOffer` (`{ channel = "rain" }`) under `_offering` into the ONE `ShowAsk` bubble host, and fires `effectDeclined` (`{ channel = "rain" }`) on untouched 10 s expiry.
- **What Avalonia does (`agy/base`)**:
  - **Runtime bug**: `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs:1-92` maintains a second, legacy `_rainAsk` bubble host that adds a raw `Border` to `_bubbleCanvas` and calls `_bubbleCanvas.Children.Clear()` at `:90` (`ClearRainOffer`). Because `EmiDeskWindow.Bubble.cs:165` (`EnsureBubble`) guards `if (_bubble != null) return;`, closing any rain offer permanently removes `_bubble` and `_bubbleTail` from `_bubbleCanvas` for the rest of the window's life! Meanwhile `EmiDeskWindow.Rain.cs:55, :58, :103` calls `FireRainOffer()` instead of `EmiDeskService.Instance.Fire("glassOffer", new { channel = "rain" })` (with `_glassOffering` reentrancy guard) and drops `effectDeclined` on untouched 10 s expiry (`:58`).
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:24-28, :88-101, :140-260`: puts unstyled default `Button`s inside `_bubbleContent` (no pixel font, no dark/pink chip chrome, no `ChipHoverFill`, no separate clamped row below the bubble), and uses bubble-phase `KeyDown` at `:166` instead of `RoutingStrategies.Tunnel`.
  - *(Rebase note: open PR `#5979` touches `EmiDeskWindow.Rain.cs:128-132` for rain-tap panic gating and `EmiDeskWindow.Glass.cs:372` for `CloseGlassForPanic`; `#5979` does not touch `EmiDeskWindow.RainOffer.cs` or `EmiDeskWindow.Bubble.cs`.)*
- **Repo-relative Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Rain.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs`
  - `Tests/CCP.Avalonia.Tests/EmiRainReviewTests.cs`
  - `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs`
- **Estimate**: ~240 lines (incl. TDD tests proving normal `Say`/`SpeakLine` bubbles remain visible in `_bubbleCanvas` after a rain offer closes, chips render below the bubble with pixel font and stay clamped inside right monitor bounds, tunnel `Escape` cancels an ask while a chip has focus, and untouched 10 s rain expiry fires `effectDeclined` `{ channel = "rain" }`).
- **Safety-adjacent**: **Yes (panic / close)** — rain glass and its ask must cancel cleanly on panic/dismiss/session/video without leaving `_bubbleCanvas.IsHitTestVisible = true` or a running `EmiGifRain` cascade.

---

##### Candidate 4: Settings/service wiring completeness — `RingPicker.Rebuild()` on settings swap, `BarkSpoken` voice-hold belt-and-braces, `FlushEmiDeskOnExit` chord disarm & timer stop, plus `minimizedToTray` & `bedtimeBroken` moments
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Views/Controls/AppSettings/EmiDeskSettingsSection.xaml.cs:83`: calls `RingPicker.Rebuild();` on load so availability/locked/pinned tiles refresh whenever settings reload.
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:1933-1944, :2098`: subscribes `App.Bark.BarkSpoken += _onBarkSpoken` -> `NoteAvatarSpeaking()` (and unsubscribes on shutdown) as belt-and-braces alongside `AvatarTubeWindow` so any bark path arms the `avatarSpeaking` hold.
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:2111-2133`: `Dispose()` unregisters the summon hotkey, stops all timers (including greeting and avatar-hold timers), shuts down the widget window, and saves `EmiState.SaveNow()`.
  - `ConditioningControlPanel/MainWindow/MainWindow.WindowChrome.cs:366`: fires `App.EmiDesk?.Fire("minimizedToTray", null)` on the X-to-tray close branch.
  - `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:397-411`: fires `Fire("bedtimeBroken", new { n = _bedtimeSkips })` when summoned while `EmiLineEngine.BedtimeSet` (closing the `bedtime` offer feedback loop) and resets `_bedtimeSkips = 0` otherwise.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs:70-93`: `SyncFromSettings()` (called on `CurrentReplaced` cloud restore / factory reset) never calls `RingPicker.Rebuild()`, leaving stale ring tiles until detach/re-attach.
  - `CCP.Avalonia/Platform/BarkHead.cs:21-46` & `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:35-64`: `BarkEngine.BarkSpoken` is wired to `CompanionBrain` and `MuteKeywordEcho`, but NOT to `EmiDeskService.Instance.NoteAvatarSpeaking()`.
  - `CCP.Avalonia/App.axaml.cs:2071-2076` (`FlushEmiDeskOnExit`): fires `appClosing`, calls `UnwireAppEvents()`, and saves `EmiState`, but never calls `EmiDeskService.Instance.Disarm()` (leaving X11/Win32 hotkey grab held until process teardown) and never stops `_greetingTimer` or `_avatarHoldTimer`.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs:301`: still carries the stale comment `// ponytail: WPF fires App.EmiDesk "minimizedToTray" here (WindowChrome.cs:362); this head has no EmiDesk Fire moment bus yet.`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:103-118`: `Summon` never checks `EmiLineEngine.BedtimeSet` to increment `_bedtimeSkips` and fire `bedtimeBroken`.
- **Repo-relative Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`
  - `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs`
  - `CCP.Avalonia/App.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs`
  - `Tests/CCP.Avalonia.Tests/EmiDeskSummonBeatsTests.cs`
- **Estimate**: ~170 lines (incl. TDD tests covering `CurrentReplaced` rebuilding `RingPicker`, `BarkEngine.BarkSpoken` arming `avatarSpeaking`, `FlushEmiDeskOnExit` disarming the hotkey and stopping timers, X-to-tray firing `minimizedToTray`, and summoning during bedtime firing `bedtimeBroken` with escalating `n` + reset when bedtime expires).
- **Safety-adjacent**: **Yes (close / shutdown teardown)** — `FlushEmiDeskOnExit` releases the OS hotkey grab and cancels timers on app exit, and `BarkSpoken` arms the voice-ownership safety hold.

---

#### 5. Ready-to-Copy FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| views-settings-emidesk | Wire `book:open`, `packs`, and `assets` offer effects in `EmiOffers` | `ConditioningControlPanel/Services/EmiDesk/EmiOffers.cs:64-65,78-81,195-245,288-292,303-304,324-340,380-413`; `ConditioningControlPanel/Services/EmiDesk/EmiBook.cs:45,88` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs:10-47`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs:1561,1578`; `CCP.Core/Services/DiscordLinks.cs:14` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs`, `Tests/CCP.Avalonia.Tests/EmiOffersTests.cs` | ~130 | No |
| views-settings-emidesk | Ask lifecycle parity: `_parked`/`ReleaseParked`, `AskKillMoments` + `MomentFired`, and `PollGlass`/`MaybeLandWrong`/`SpeakLine` mutual exclusion | `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:77-81,99,267-272,509-517,787,835,849-856,872-887,933`; `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:61,667,715-720,749-769`; `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:262-263,485` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:39-77`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:59-149`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs:10-27`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs:112-115,170-175` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs` | ~240 | Yes (panic / lockdown) |
| views-settings-emidesk | Ask chip row parity (`MakeChip` styling, clamped row below bubble, tunnel `Escape`) and unify legacy `RainOffer` onto single bubble host (fixes `_bubbleCanvas` wipe bug) | `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:42,64,95-96,235-258,396-412,643-758,858-870`; `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:416-418,473-478` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:24-28,88-101,140-260`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs:1-92`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Rain.cs:45-62,103,134-156` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Rain.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs`, `Tests/CCP.Avalonia.Tests/EmiRainReviewTests.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs` | ~240 | Yes (panic / close) |
| views-settings-emidesk | Settings/service wiring: `RingPicker.Rebuild()` on `CurrentReplaced`, `BarkSpoken` voice hold, `FlushEmiDeskOnExit` chord disarm + timer stop, `minimizedToTray` & `bedtimeBroken` | `ConditioningControlPanel/Views/Controls/AppSettings/EmiDeskSettingsSection.xaml.cs:83`; `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:397-411,1933-1944,2098,2111-2133`; `ConditioningControlPanel/MainWindow/MainWindow.WindowChrome.cs:366` | `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs:70-93`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:103-118,317-323`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:35-64`; `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs:301`; `CCP.Avalonia/App.axaml.cs:2071-2076` | `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSummonBeatsTests.cs` | ~170 | Yes (close / shutdown teardown) |

---

### 15. `views-tab-friends`


- **Row ID:** `views-tab-friends`
- **Ledger status (`agy/base` @ `ab1886865d`):** `stub`
- **WPF reference (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Views/Tabs/FriendsTabView.xaml`
  - `ConditioningControlPanel/Views/Tabs/FriendsTabView.xaml.cs`
  - `ConditioningControlPanel/MainWindow/MainWindow.SocialTabs.cs` (+ `MainWindow/MainWindow.Lobby.cs:31-72` `HookLobbyBadge`)
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Blocked.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Dares.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Feed.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Folds.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Honesty.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Juice.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Link.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Pickers.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Platforms.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Presence.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Tables.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Trail.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsFold.cs`
  - `ConditioningControlPanel/Controls/Friends/FriendsLook.cs`
  - `ConditioningControlPanel/Services/Friends/FriendsLanding.cs`, `FriendsSfx.cs`
  - `ConditioningControlPanel/Services/GoonGame/GoonHostService.cs`
- **Avalonia / Core target (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Tabs/FriendsTabView.cs`
  - `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.axaml`, `MainShellWindow.TabNavigation.cs`, `MainShellWindow.NavRail.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Link.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Parity.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Pickers.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Platforms.cs`
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Tables.cs`
  - `CCP.Avalonia/Views/Controls/FriendLeashOffer.cs`
  - `CCP.Avalonia/Views/Controls/FriendsRailChip.cs`
  - `CCP.Avalonia/Platform/FriendsHead.cs`, `FriendsLanding.cs`, `FriendsSfx.cs`, `EscapeClaim.cs`
  - `CCP.Avalonia/Views/Games/GameWindow.cs`, `GameWindow.Goon.cs`, `CCP.Avalonia/Views/Controls/WebHost.axaml.cs`
  - `CCP.Core/Services/Friends/*`, `CCP.Core/Services/Leash/*`, `CCP.Core/Services/Lobby/LobbyPoll.cs`
- **WPF 7.3 vs 7.4.2 drift check (`agy/base` vs `origin/main`):** `ConditioningControlPanel/Controls/Friends/` on `agy/base` already merged WPF 7.4.2 (`FriendsFold.cs`, `FriendsDrawer.Folds.cs`, `FriendsDrawer.Dares.cs`, `f060f66c5`); the only `agy/base..origin/main` diffs in `Controls/Friends/` are minor Core extractions (`FriendsBlockList.Rows`, `FriendsPresenceAsk`, `GoonHostRules`). However, Avalonia's `CCP.Avalonia/Views/Controls/FriendsDrawer*.cs` has NOT yet ported the 7.4.0 fold work (`s20-friends-fold`, tracked as `needs-port` in `docs/avalonia-main-sync-20261125.html:75,77,166,227`).
- **Summary counts:** **3 FREE**, **6 TAKEN groups (11 open PRs)**, **2 Blocked / Prerequisite gaps**, **0 Skipped (Owner Areas)**

---

#### Already Ported on `agy/base` (Verified Against `origin/main`)

- **Page hosting & lifecycle:** `FriendsTabView.cs:15-47` hosts `new FriendsDrawer(service, asPage: true)` inside `Grid { Margin = (32, 20, 32, 20) }`, wires `SettingsRequested`, `SignInRequested`, and `InvitesRequested`, calls `Drawer.OnOpened()` from `OnShown()`, and calls `Drawer.OnClosed()` from `OnHidden()`, `IsVisible -> false`, and `DetachedFromVisualTree` (WPF `FriendsTabView.xaml:7`, `FriendsTabView.xaml.cs:25-44`). `MainShellWindow.axaml:1954` + `MainShellWindow.TabNavigation.cs:100, 329` route `"friends"` -> `FriendsTab.OnShown()` (WPF `MainWindow.SocialTabs.cs:16-18`).
- **Page-mode layout & Escape safety:** `FriendsDrawer.cs:55, 97-102, 174-181, 360, 945-954` gives `AsPage` `MaxWidth = PageMaxWidth` (`620`), `Width = double.NaN`, no `MaxHeight`, no `LeashSection`, no `EscapeClaim.Mark(this)`, and `PageEmptyBlock()` (`social_friends_empty` + `social_friends_empty_add` calling `ToggleAddBox(true)`). Popup mode marks `EscapeClaim.Mark(this)` (`:101`) and `Platform/EscapeClaim.cs:93-96` invokes `EscapeClaim.Taken()` via a Tunnel class handler on Escape inside any marked surface (WPF `FriendsDrawer.cs:166-177, 265-278, 467-481`).
- **Header, presence switch & one-time presence ask:** `FriendsDrawer.cs:241-318` renders `MeName`, `TierPlate(MeTier(), 15)`, signed-out status or clickable presence toggle pill (`friends-me-status`, `TogglePresence()`), and once-only `RenderAsk()` via Core `FriendsPresenceAsk` (WPF `FriendsDrawer.cs:296-378`, `FriendsDrawer.Presence.cs:21-82`).
- **Friends list, open tables, trails, requests, menus & blocks:**
  - `FriendsDrawer.cs:319-457` splits online/offline with `HostingFirst`, renders avatar + presets + shop frame + cached remote photo (`FriendsDrawer.Parity.cs:69-91`), tier plates (`:25-31`), squelched tag, platform marks (`FriendsDrawer.Platforms.cs:19-55`), lock-day chip (`FriendsDrawer.Parity.cs:33-44`), hosting row wash/Join button (`FriendsDrawer.Tables.cs:40-132`), activity line, receipt trail (`FriendsDrawer.Feed.cs:306-364`), row hover wash + 70 px lilac sheen (`FriendsDrawer.cs:677-732`).
  - `FriendsDrawer.cs:473-603, 736-838` implements open card, `FriendLeashOffer` chip, right-click & More menus (squelch, remove/block inline confirmation that preserves actions above the prompt and clears the picker, report by reason), incoming request Accept/Decline/More/right-click Block+Report, translated German pill padding fit (`:639-654`), row-padding hit testing (`:667`), per-account `FriendsBlockList` fallback + migration (`Platform/FriendsLanding.cs:88`), and `UnblockAsync`.
  - `FriendsDrawer.cs:839-926` & `FriendsDrawer.Link.cs:30-211` implement footer settings/notices bell/blocked toggle/add-by-code box, subscriber-only `"Invite them"` link, `"Copy link"` / `"New link"` / pasted link-token claim + 4 s fade note + `LinkBurst` pop/shockwave, 2 s copy-code label reset, and 5 s result hold restarted on repeats.
  - `FriendsDrawer.Pickers.cs:40-294` implements Poke, Invite (Back Room, Ramp, Chess via `GameWindow.ChallengePbpFriend`), and Watch (Catalogue, Flavour, HT) pickers with `PlayLinkFx` bursts and `FriendsSfx` cues (`Platform/FriendsSfx.cs:5-12`). Note: `CatalogueWatches.List` is empty (`Array.Empty`) in WPF `origin/main` too (`FriendsDrawer.Pickers.cs:499-503`), so Avalonia's empty delegate (`:303`) is at parity.
- **Runtime hooks:** `App.axaml.cs:1381-1396, 1493, 1560-1561, 2171-2172` and `MainShellWindow.Tray.cs:130-153` wire `FriendsHead.Service`, `FriendsHead.Feed`, `FriendsLanding.Start()/Stop()`, `WatchSessionStop`, `SeedInvites` (including `LobbyWire`), and the tray unread-feed tooltip.

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---|---|
| views-tab-friends | Port 7.4 collapsible "What happened" feed fold, preview clear, and mark-all-read on open | `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:16-112`; `Controls/Friends/FriendsDrawer.Folds.cs:25-201,217-221`; `Controls/Friends/FriendsDrawer.Feed.cs:137-248` | `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs:99-169`; `CCP.Core/Services/Friends/FriendsFeedRules.cs:15-25` | `CCP.Core/Services/Friends/FriendsFold.cs`, `CCP.Core/Services/Friends/FriendsFeedRules.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs`, `Tests/CCP.Avalonia.Tests/FriendsDrawerTests.cs`, `Tests/CCP.Avalonia.Tests/FriendsFoldFeedTests.cs` | ~265 | No |
| views-tab-friends | Port 7.4 collapsible Leash fold in popup drawer with summary, unseen badge, and live-offer auto-open | `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:132-188`; `Controls/Friends/FriendsDrawer.Folds.cs:204-302`; `Controls/Friends/FriendsDrawer.cs:395-397` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:122-123,337`; `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs:19-120` | `CCP.Core/Services/Friends/FriendsFold.cs`, `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`, `Tests/CCP.Avalonia.Tests/FriendsFoldLeashTests.cs` | ~225 | No |
| views-tab-friends | Match WPF Add-friend `_codeBox` styling/MaxLength and Remove/Block `ConfirmStrip` ink contrast & spacing | `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs:1012-1026`; `Controls/Friends/FriendsDrawer.Blocked.cs:82-124` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:134-135,489-505` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`, `Tests/CCP.Avalonia.Tests/FriendsDrawerFinishTests.cs` | ~45 | No |

---

#### FREE Candidates (Detailed)

##### 1. Port 7.4 collapsible "What happened" feed fold, preview clear, and mark-all-read on open

- **Title:** Port 7.4 collapsible "What happened" feed fold, preview clear, and mark-all-read on open
- **What WPF does (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:16-112` defines `FriendsFoldState` (`LeashOpen`, `FeedOpen`, `DaresOpen`, `FeedClearedUtc`, `DaresDismissed`, `LeashSeen`), persisted to `<UserDataPath>/friends_folds.json` (with `KeepMax = 300`, `UseMemory()` for tests), and `FeedPreviewLines(lines, isNew, nowUtc, clearedUtc)` returning at most `FeedPreview = 2` lines strictly newer than `FeedClearedUtc` that are either new (`isNew`) or younger than `FeedFresh` (24 h).
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Folds.cs:25-201,217-221` defines `FoldHead(name, title, titleTag, open, toggle, summary, badge, right, extra)` with a chevron path (`M0,0 L4,4 L0,8`, 0°↔90° 180 ms CubicEaseOut animation on toggle when `AllowTransitions`), `friends-fold:<name>` / `friends-fold-toggle:<name>` / `friends-fold-chevron`, `friends_fold_open` / `friends_fold_close` tooltip, `FriendsSfx.Click()`, `XButton(tag, tip)` (22×22 round `×`), `FadeAway(rows, then)` (170 ms +14k X slide + opacity fade, instant at Motion Off), and `RiseIn`.
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Feed.cs:137-248` replaces the static `FeedHead` + `FriendsFeedRules.FoldCount`:
    - Uses `FoldHead("feed", Loc.Get("friends_feed_title"), "friends-feed-title", open, ToggleFeed, right: count, extra: clear)`.
    - Shows `friends-feed-count` (`"{0} new"`, pink) when unread, else `friends-feed-total` (`lines.Count`, dim).
    - When folded with preview rows visible, renders `XButton("friends-feed-clear", Loc.Get("friends_feed_clear"))` which calls `ClearFeedPreview()` -> `FadeAway` -> persists `FeedClearedUtc = newest`.
    - When folded, `"N more"` opens the whole feed (`ToggleFeed()`); when open, `"N more"` pages by `FriendsFeedRules.MoreStep` (`ShowMoreFeed()`) and `"less"` resets `_feedExtra` (`ShowLessFeed()`).
    - **Marks ALL unread feed lines read** (`lines.Where(l => !l.Read)`) when `_isOpen` is true so the rail chip's unread badge drops immediately even when folded to 2 preview lines, while `_feedFresh` keeps the pink dots visible until the drawer folds.
- **What Avalonia does (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs:99-169` still runs the pre-7.4 static `FeedHead(fresh)` and `FriendsFeedRules.FoldCount(lines.Count, fresh) + _feedExtra`, has no `FriendsFold` state/persistence, no fold chevron toggle, no 2-line / 24 h preview or `friends-feed-clear` ("Hide these") button, and only marks `shownUnread` read (`:149-155`).
  - `CCP.Core/Services/Friends/FriendsFeedRules.cs:15-25` explicitly carries the compat comment: `// drawer until lane s20-friends-fold ports it, then delete FoldMin/FoldMax/FoldCount.`
  - `docs/avalonia-main-sync-20261125.html:75, 227` tracks `s20-friends-fold` (`a54cfef5d7`) as `needs-port`; all 10 language JSONs in `CCP.Core/Localization/Languages/` already include `friends_fold_open`, `friends_fold_close`, and `friends_feed_clear`.
  - *(Note on commit `a54cfef5d7`'s corner-notice cap: `CCP.Core/Services/Friends/FriendNoticeRules.cs:47` already sets `MaxVisible = 2` and `CCP.Avalonia/Views/Overlays/FriendNotices.cs:233` already reads `Stack.Hidden`, so corner notices already cap at 2 on `agy/base`.)*
- **Open PR verification:** Zero Avalonia PRs touch `FriendsFold`, `FriendsDrawer.Folds.cs`, or `FriendsFeedRules.cs` (only WPF PR `#5560` touched `FriendsFold.cs`). `#5988` touches `FriendsDrawer.Feed.cs` exclusively at `FeedLink` (`:295`), disjoint from `FillFeed` (`:99-169`); `#5324` and `#5935` touch `FriendsDrawerTests.cs` at lines 111-176 only, disjoint from the feed test at line 786.
- **Exact Avalonia/Core files to change:**
  - `CCP.Core/Services/Friends/FriendsFold.cs` (new: `FriendsFoldState`, `FriendsFold` JSON persistence in `CorePaths.UserData`, `UseMemory()`, `FeedPreview = 2`, `FeedFresh = 24h`, `FeedPreviewLines`)
  - `CCP.Core/Services/Friends/FriendsFeedRules.cs` (delete compat `FoldMin`/`FoldMax`/`FoldCount` as noted at `:15`)
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs` (new: `FoldHead`, `XButton`, `FadeAway`, `RiseIn`)
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs` (wire `FoldHead("feed", ...)`, `FeedPreviewLines`, `FeedOpen`, `ToggleFeed`, `ClearFeedPreview`, `friends-feed-total`, `"more"` opening folded list, mark all unread read on open)
  - `Tests/CCP.Avalonia.Tests/FriendsDrawerTests.cs` (update `TheFeedShowsWhatHappenedReadsItAndTheChipBadgeCountsUnread` `:781-869` from `FoldMin` to `FriendsFold.FeedPreview` + `friends-feed-total` + `UseMemory()`)
  - `Tests/CCP.Avalonia.Tests/FriendsFoldFeedTests.cs` (new: red-green TDD headless tests for `FeedPreviewLines` cap=2 / 24 h read expiry / `FeedClearedUtc`, `ToggleFeed` persistence across renders, `ClearFeedPreview` emptying folded preview while open view still lists all, `"N more"` opening folded feed, and marking >2 unread lines read on drawer open while preserving pink dots until fold)
- **Estimate (changed lines incl. test):** ~265 lines (~65 `FriendsFold.cs`, -12 `FriendsFeedRules.cs`, ~95 `FriendsDrawer.Folds.cs`, ~45 `FriendsDrawer.Feed.cs`, ~12 `FriendsDrawerTests.cs`, ~60 `FriendsFoldFeedTests.cs`).
- **Safety-adjacent:** No (display fold state + `friends_folds.json` preference; does not touch Panic/Lockdown/safeword/close/webcam/audio duck/Chaster).

##### 2. Port 7.4 collapsible Leash fold in popup drawer with summary, unseen badge, and live-offer auto-open

- **Title:** Port 7.4 collapsible Leash fold in popup drawer with summary, unseen badge, and live-offer auto-open
- **What WPF does (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:132-188` implements `LeashKeys(snap, sentTo)` (offers, my pending punishments, my assignment, completed/missed held assignments, held receipt steps with `LeashSteps.Rank >= 2`), `LiveOfferKeys(snap, nowUtc)` (`ExpiresAt > nowUtc`), memory-only `OffersFoldedOver`, `LeashShownOpen(storedOpen, liveOffers, foldedOver)`, `LeashUnseen(keys, seen)`, and `LeashSummary(snap)` (`friends_leash_held_by`, `friends_leash_holding` with max 2 names + `"+N"`).
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Folds.cs:204-302` implements `PopBadge` (0.4→1 BackEase 260 ms), `AddLeashFold()`, `OnLeashChanged()`, `FillLeashFold()`, `LeashBadge`, and `ToggleLeash()`:
    - Shown only in popup mode (`FriendsDrawer.cs:397`: `if (!AsPage) AddLeashFold();`), hidden when the leash section has no cards (keeping the section attached so it continues listening).
    - Folded: shows `FoldHead("leash", Loc.Get("friends_leash_section"), "friends-section", open, ToggleLeash, summary, LeashBadge)` with pink unseen bubble (`friends-fold-badge`).
    - First fill initializes `LeashSeen` to existing keys so an existing leash doesn't arrive with a false badge.
    - Opening while `_isOpen` appends unseen keys to `LeashSeen` and drops `LeashBadge` to 0.
    - A live incoming offer opens the fold automatically (`LeashShownOpen`) with `RiseIn` without flipping persisted `LeashOpen`; folding over a live offer records its key in memory-only `OffersFoldedOver` (commit `f060f66c5`).
- **What Avalonia does (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:122-123` wraps `LeashSection` (`new Tabs.LeashTabView(..., asDrawer: true)`) unconditionally above `_list` in a `StackPanel` when `!asPage`, always expanded with no fold header, no summary text, no unseen badge, and no live-offer auto-open.
  - `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs:19-120` does not expose `Current` (`LeashSnapshot`), `Service` (`ILeashService?`), `CardCount` (`SectionHost.Children.Count`), or `event Action? Changed` raised at the end of `Render()`.
  - All required Core leash types (`LeashSnapshot`, `LeashOffer.ExpiresAt`, `AssignStatus`, `ILeashService.SentTo`, `LeashSentItem`, `LeashSteps.Rank`) and all 10 language JSON keys (`friends_leash_section`, `friends_leash_held_by`, `friends_leash_holding`) already exist on `agy/base`.
- **Open PR verification:** Zero Avalonia PRs touch `FriendsFold` or implement leash folding in `FriendsDrawer`. Open PRs `#5719` (`port(leash): show offer look and gold button`) and `#5988` touch `LeashTabView.axaml.cs` on offer-row appearance and `Pill` hover arguments only, completely disjoint from exposing `Current`/`Service`/`CardCount`/`Changed`.
- **Exact Avalonia/Core files to change:**
  - `CCP.Core/Services/Friends/FriendsFold.cs` (add `LeashKeys`, `LiveOfferKeys`, `OffersFoldedOver`, `LeashShownOpen`, `LeashUnseen`, `LeashSummary`; builds on Candidate 1)
  - `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs` (expose `internal LeashSnapshot Current`, `internal ILeashService? Service`, `internal int CardCount`, `internal event Action? Changed` invoked at end of `Render()`)
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs` (add `PopBadge`, `AddLeashFold`, `OnLeashChanged`, `FillLeashFold`, `LeashBadge`, `ToggleLeash`)
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs` (keep `ScrollViewer.Content = _list` and call `if (!AsPage) AddLeashFold();` at top of `RenderList` before `AddFeed()`)
  - `Tests/CCP.Avalonia.Tests/FriendsFoldLeashTests.cs` (new: red-green TDD headless tests verifying `AsPage` omits `leash-fold`, folded popup renders `held by`/`holding` summary + `LeashBadge` count for new items/receipts rank >= 2, opening clears badge and records `LeashSeen`, live incoming offer auto-opens without mutating persisted `LeashOpen`, and folding over a live offer records `OffersFoldedOver`)
- **Estimate (changed lines incl. test):** ~225 lines (~48 `FriendsFold.cs`, ~12 `LeashTabView.axaml.cs`, ~85 `FriendsDrawer.Folds.cs`, ~10 `FriendsDrawer.cs`, ~70 `FriendsFoldLeashTests.cs`).
- **Safety-adjacent:** No (UI fold state, summary, and badge count only; Leash Cut, Panic cleanup in `PanicSurfaces.cs`, Lockdown, and punishment gates inside `LeashSelfCard`/`LeashHolderCard` are untouched).

##### 3. Match WPF Add-friend `_codeBox` styling/MaxLength and Remove/Block `ConfirmStrip` ink contrast & spacing

- **Title:** Match WPF Add-friend `_codeBox` styling/MaxLength and Remove/Block `ConfirmStrip` ink contrast & spacing
- **What WPF does (`origin/main` @ `3e548931e9`):**
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs:1012-1026` configures `_codeBox` with `MaxLength = 64`, `FontFamily = Mono`, `FontSize = 14`, `Foreground = Text`, `Background = Ground` (`#100A1E`), `BorderBrush = Line2`, `CaretBrush = Lilac`, `Padding = (6, 3, 6, 3)`, `VerticalContentAlignment = Center`.
  - `ConditioningControlPanel/Controls/Friends/FriendsDrawer.Blocked.cs:82-124` gives the inline Remove/Block `ConfirmStrip` border `Margin = (0, 6, 0, 2)`, the subtitle `Margin = (0, 2, 0, 6)`, and the destructive `friends-confirm-yes` button dark ink `Rgb(0x2A, 0x06, 0x10)` on `Red` (`#FF5F7A`) with `Padding = (10, 3, 10, 3)` (matching `keep`'s padding) so the destructive CTA has readable contrast.
- **What Avalonia does (`agy/base` @ `ab1886865d`):**
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:134-135` only sets `(_codeBox.FontFamily, _codeBox.Tag) = (Mono, "friends-code-box")`, omitting `MaxLength = 64` and every theme color/size/padding property (unlike `HtBox` in `FriendsDrawer.Pickers.cs:233-237` which already sets `FontFamily`, `FontSize`, `Foreground`, `Background`, `BorderBrush`, `CaretBrush`, `Padding`).
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:489-505` paints `friends-confirm-yes` with light `Text` (`#F1EAFF`) on bright coral `Red` (`#FF5F7A`) instead of dark `#2A0610`, and omits the top/bottom margins on the confirm border and subtitle so the strip sits flush against the button above it.
- **Open PR verification:** Checked `#5324`, `#5988`, `#5935`, and `#5967` diffs. None of them touch `_codeBox` styling/`MaxLength` or fix `friends-confirm-yes` ink or `ConfirmStrip` margins (note `#5988` touches line 489 only to pass `border: Red, hoverBg: Red` while keeping `Text` as foreground; `#5935` touches `FriendsDrawerFinishTests.cs:78` only).
- **Exact Avalonia/Core files to change:**
  - `CCP.Avalonia/Views/Controls/FriendsDrawer.cs` (apply WPF `_codeBox` properties at `:134-135`, apply `Rgb(0x2A, 0x06, 0x10)` ink + `Margin(0, 6, 0, 2)` / `sub` `Margin(0, 2, 0, 6)` at `:489-505`)
  - `Tests/CCP.Avalonia.Tests/FriendsDrawerFinishTests.cs` (add headless test asserting `_codeBox.MaxLength == 64`, `FontSize == 14`, `Ground`/`Line2`/`Lilac` styling, and `friends-confirm-yes` dark `#2A0610` foreground + strip margin)
- **Estimate (changed lines incl. test):** ~45 lines (~15 production + ~30 test).
- **Safety-adjacent:** No (input max-length/styling and confirm strip contrast/margins; confirmation semantics unchanged).

---

#### TAKEN Gaps (Implemented in Open PRs — Verified by Diff)

1. **Lobby rail badge lease (`MainWindow.SocialTabs.cs:23` -> `MainWindow.Lobby.cs:43-72`):**
   - **TAKEN** by `#5122` (`port(shell): connect Lobby badge lease`, adds `CCP.Avalonia/Views/Windows/MainShellWindow.LobbyBadge.cs` and calls `HookLobbyBadge()` in `MainShellWindow.NavRail.cs:98`), `#5395` (`port(shell): feed Social badge from launcher lobby`, adds `MainShellWindow.LobbyBadge.cs` + `AvailableSubjectsTabView.SharedLobby()`), `#4046`, and `#3514`.
   - *(Note: WPF `origin/main` `MainWindow.Lobby.cs:62` uses a 2-minute `WatchBadge()` lease whereas `CCP.Core/Services/Lobby/LobbyPoll.cs:36` currently only exposes `Watch()`; `#5122` and `#5395` already own the Avalonia `HookLobbyBadge` wiring.)*
2. **Drawer juice, breathing online dots, avatar hop + sparks, Copy pop, Add/Accept shockwaves, skinned context menus, responsive Add friend glyph collapse, 10 px mint-glow dot (`FriendsDrawer.Juice.cs:34-247`, `FriendsDrawer.cs:197,256-258,461,909-922,995,1122,1201`, `FriendsDrawer.Honesty.cs:69,80-90`, `FriendsDrawer.Pickers.cs:356-366`, `FriendsLook.cs:227-243`):**
   - **TAKEN** by `#5324` (`port(friends-drawer): juice, remote photos, menu skin and responsive Add friend`): adds `CCP.Avalonia/Views/Controls/FriendsDrawer.Juice.cs` (`PlayEntrance`, `StaggerIn`, `StartAmbient`/`StopAmbient`, `HopAvatar`, `OnSnapshot`), wires `PlayLinkFx` on Copy/Add/Accept, adds `SkinnedMenu`, responsive foot `Add friend` collapse, and 10 px tagged mint-glow online dots (`FriendsDrawer.cs` + `FriendsDrawer.Link.cs` + `FriendsDrawerJuiceTests.cs`).
3. **Drawer popup shadow (`BoxShadow`), header gradient (`HeadBrush`), and `Pill` hover lift/squish + hover colors (`FriendsDrawer.cs:109-114, 125`, `FriendsLook.cs:57, 110-137`):**
   - **TAKEN** by `#5988` (`port(friends): drawer shadow, header gradient and pill hover lift and squish`): adds popup `BoxShadow`, `HeadBrush` gradient, `ClipToBounds = false`, and `Pill(..., hoverBg)` 1.02/150 ms hover lift + 0.97/80 ms press squish across `FriendsDrawer.cs`, `.Feed.cs`, `.Link.cs`, `.Parity.cs`, `.Pickers.cs`, `.Tables.cs`.
4. **Own profile frame & picture (`MeLook`) in drawer header + live repaint on equip/save (`FriendsDrawer.cs:304, 1230-1234`):**
   - **TAKEN** by `#5967` (`port(friends): rail chip wears your own frame and picture`): adds `MeLook` in `FriendsDrawer.cs` and `ProfileEquipSync.OwnLookChanged` repaint hooks.
5. **Dares strip in drawer + friend card in Dares look (`PressTile` 2×2 including More, `Tray`, `Choice` word stamps, `InviteTile` padlock badge + light print face, `EvenOutWords` watch switch, row header right-click tooltip `friends_row_tip`) (`FriendsDrawer.Dares.cs:25-389`, `FriendsDrawer.cs:538-542, 676-743`, `FriendsDrawer.Pickers.cs:31-46, 104-129, 202-342`):**
   - **TAKEN** by `#5935` (`port(dares): Dares strip in the drawer, friend card in the Dares look, even watch switch`), stacked on `#5677` -> `#5734` -> `#5738` -> `#5912` -> `#5917` (with `#5858` adding picker appearance tests and `#5739` documenting the Dare slip menu door prerequisite).
6. **Friend leash offer tile pop/cleanup updates (`FriendLeashOffer.cs`):**
   - **TAKEN** by `#5945` (`port(leash): update friend offer tile`).

---

#### Blocked / Prerequisite Gaps (Cannot Land Cleanly on `agy/base` Alone)

1. **Goon invite room lifecycle (`InviteToGoonAsync` / `OpenGoonRoom` / `CanHostGoon`) & Open-Table `JoinTable` launch** (`WPF FriendsDrawer.Pickers.cs:76-99, 131-161, 460-492`, `FriendsDrawer.Tables.cs:34-41, 125-140`, `Services/GoonGame/GoonHostService.cs:148-216, 1032-1060` vs `Avalonia FriendsDrawer.Pickers.cs:102-116, 298-312`, `FriendsDrawer.Tables.cs:31-38, 121-129`, `GameWindow.cs:73, 79`, `GameWindow.Goon.cs:28-58`, `WebHost.axaml.cs:348, 733`):
   - On `agy/base`, `GameWindow.RegisterGoon` is unimplemented, `WebHost.WebMessage` (`WebHost.axaml.cs:348, 733`) has no trusted sender-origin seam for authenticated `/v2/goon/*` `net-post` proxying, and `FriendsInviteCodes.GoonCode` / `FriendsDrawer.JoinTable` stay disabled/null.
   - Open PR `#5489` (`port(goon): Play button opens the Goon window (offline practice)`) registers `GoonId` for offline practice only, explicitly answering `net-post` with `status = 0` and leaving `joinCode = ""`, `autoHost = false` until a trusted sender-origin seam lands (`#5872` and `#5864` are docs-only blocker records on `port/7.2`).
   - **Safety note:** Implementing the authenticated `net-post` proxy + Goon panic teardown (`GameWindow.Goon.cs`) will be **Safety-adjacent: Yes** (auth-token boundary + Panic teardown).
2. **7.4 Dares fold & dismiss settled dares (`FriendsDrawer.Dares.cs:93-157, 233-239`, `FriendsFold.cs:115-128`):**
   - Blocked on open PR stack `#5677`..`#5935`: `IDaresService`, `DareBet`, `DareCardRules`, and `FriendsDrawer.Dares.cs` do not exist on `agy/base` yet. Once `#5935` and Candidate 1 (`FriendsFold.cs` + `FriendsDrawer.Folds.cs`) land, adding `CanDismiss`/`DareFolded`/`DaresChrono` and `FoldHead("dares", ...)` + `dares-dismiss` X button is ~90 lines.

---

#### Skipped (Owner Areas)

- None. (`FriendsTabView`, `MainWindow.SocialTabs.cs`, and `Controls/Friends/FriendsDrawer*` contain no Super, Brain Drain/Undertow, installer, signing, release path, presets door, or pink comfort code.)

---

### 16. `views-tab-studio`


- **Row ID**: `views-tab-studio`
- **Ledger status**: `stub`
- **WPF spec audited**: `origin/main` @ `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel/`) — verified identical to `agy/base`'s `ConditioningControlPanel/` copy across `Views/Tabs/StudioTabView.xaml`, `Views/Tabs/StudioTabView.xaml.cs`, `Views/Tabs/StudioTabView.Haptics.cs`, and `Views/Controls/Studio/*` (`diff` = 0 lines).
- **Avalonia head audited**: `agy/base` @ `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel/`)
- **Open PRs checked**: All 558 open PRs via `/home/antigravity/scout-cache/check_prs.py` (`search`, `by-file`, `files`, `diff`) across every primary and target file (`StudioTabView`, `StudioTabView.Haptics.cs`, `DoorLabel`, `RowHue.cs`, `HapticsTabView`, `HapticsTabView.Dials.cs`, `MainShellWindow.TabNavigation.cs`, `RampRackPanel`, `SchedulerRackPanel`, `HelpPopover`, `AmbientFxCanvas.cs`, `SessionFeatureLock`).

---

#### Summary Counts

| Category | Count |
|---|---:|
| **FREE gaps (standalone candidates <= 300 lines)** | **3** |
| **TAKEN by open PRs** | **2** (`#5980`, `#5961`; plus `#4018` in Brain Drain owner area and `#5222` already merged) |
| **Skipped (Owner Areas / Explicit Owner Decisions)** | **4** (`Brain Drain / Undertow`, `Super` V2 pills, `Wallpaper` off-Linux decision, `fluent-icons` decision) |

---

#### Already Ported on `agy/base` (Verified Present)

To avoid false positives, the following WPF `views-tab-studio` behaviours were verified present on `agy/base`:
- **Host layout & rack table**: Fixed 230 px rack column (`DarkerBgBrush`), docked `st4_rack_gesture_hint` outside the `ScrollViewer` (`RowDefinitions="*,Auto"`), retired `DetailHeader` (`OwnHeader = true`), all 15 non-Wallpaper module panels instantiated eagerly inside `DetailHost` (`PanelHaptics` raw, all others inside `ScrollViewer`), 4 groups with localized bound captions (`LocalizationManager.Instance[headerKey]`), accent hairline rules, and live group counts (`StudioRackRules.Count`/`CountText`).
- **Selection, navigation & barks**: `DefaultRackKey = "flash"`, `SelectedRackKey`, `FocusRackEntry` (animated + announced), `PreselectRackEntry` (silent, used by `TutorialService`), `OnTabShown` (re-asserts selection, labels, dots, comets, and announces), `CoreBark.NotifyFeatureOpened` on exact popup keys (`SchedulerRamp` shared by scheduler & ramp; null for haptics), `MainShellWindow.TabNavigation.cs:252-255` routes `"studio"`, `"haptics"`, and `"ramp"` (`"scheduler"`), `MainShellWindow.Presets.cs:155` routes mosaic/wall clicks to `FocusRackEntry`.
- **Right-click quick-toggle & motion**: 11 `WallToggleKeys` route to `MainShellWindow.ToggleWallFeature`; Haptics and Ramp flip their panel's own master `CheckBox` via `FlipMasterCheckBox` (honouring `IsEnabled` session-lock); Scheduler right-click is off-only (opening the panel when off); Visuals falls through unhandled. 120 ms `FadeInDetail` crossfade and 260 ms `PingDot` pop (`StudioTabView.Fx.cs`) gated on `AmbientFxCanvas.Env.AllowTransitions`, plus `PerimeterCometAdorner` (8 px radius, 4.0 s lap) on the checked art tile (`SetTileComet`/`RefreshTileComets`).
- **Art, decode widths & mod switches**: 256 px shared decode width for resting chip and active tile (`RefreshRackArt`), 128 px door medallion (`ApplyDoorIcon`), deferred load for never-shown rack art + repaint for previously-loaded art while hidden (`EnsureRackArt`/`RepaintModAwareChrome`), `CoreMods.ModChanged` hook, `CoreMods.MakeModAware` + `StripLeadingGlyph` labels.
- **State dots, V2 pills & Haptics dot hook**: `StudioRackRules` filled disc vs 1.5 px hollow ring, `LabelOpacity` (1.0 / 0.55), row & dot tooltips (`st4_studio_dot_on`/`off`), accent `DropShadowEffect`, `StudioTabView.Haptics.cs` (`HookHapticsModule` -> `ChkHapticsEnabled.IsCheckedChanged` -> `RefreshDots`), `RefreshV2Pills` + measured `ApplyTileCaptionInset` subscribed to `PrizeGrants.GrantsChanged` and `SuperAccess.Changed` with symmetric detach.
- **Settings rebind & Session Feature Lock**: `HostedFeaturePanels` excludes `PanelHaptics` (swept separately by `ApplySessionLockToTabs`) and feeds `MainShellWindow.SessionFeatureLock.cs:178-185`; every hosted panel with `ChkEnable` carries `SessionLock.Owned="True"`; `OnSettingsCurrentReplaced` rebinds `DotProperties` listener and the 5 non-self-subscribing panels (`BubbleCount`, `LockCard`, `MindWipe`, `Subliminal`, `Ramp.Inner`), while the other 7 self-subscribe to `CoreSettings.Service.CurrentReplaced`.
- **Studio wrapper panels**: `RampRackPanel.axaml/.cs` and `SchedulerRackPanel.axaml/.cs` host `IntensityRampFeatureControl` / `SchedulerFeatureControl`, preserve `StackPanel` roots (`StudioRampPanel`/`StudioSchedulerPanel`) for session-lock banner and tutorial spotlights, wire `AdaptiveSideArt.CollapseBelow="700"`, and attach `HelpPopover` (`HelpContentService` is static English + bound `CaptionKey`, so constructor attach matches WPF's `OnLoaded`).

##### Shared Prerequisites Cross-Referenced (`feat-flash.md`)
- **`OptionSection` & `EffectPreview`**: Live inside individual hosted feature panels (not `StudioTabView` itself) and are already tracked in `/home/antigravity/scout-cache/reports/feat-flash.md` (Candidates 10a/10b and 11a/11b; foundation PR `#5794`).
- **`badge_v2` -> `badge_extra` V2 pill text**: WPF `FeatureCard.xaml.cs:187` uses `Loc.Get("badge_extra")`; Avalonia `StudioTabView.axaml.cs:961,1046` delegates directly to `FlashFeatureControl.NewV2Badge` (`CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs:234`), which is already tracked in `/home/antigravity/scout-cache/reports/feat-flash.md` Candidate 9. Fixing `FlashFeatureControl.NewV2Badge` automatically updates `StudioTabView`.

---

#### Skipped (Owner Areas & Explicit Owner Decisions)

1. **Brain Drain / Undertow** (Owner area: `Brain Drain / Undertow`)
   - WPF: `Views/Controls/Studio/BrainDrainFeatureControl.xaml/.cs/.Undertow.cs`, `StudioTabView.xaml:357-361`, `StudioTabView.xaml.cs:533-534,852-885`. Skipped (see also open PR `#4018`).
2. **Super V2 pill rows** (Owner area: `Super`)
   - WPF: `StudioTabView.xaml.cs:1534-1558,1570,1577,1665-1670` (`SuperBase.EffectForRackKey`, `SuperAccess.IsSelected`/`Changed`). Avalonia already gates on `SuperBox.HostedOnThisHead` (`StudioTabView.axaml.cs:823-855`); skipped.
3. **Wallpaper rack module** (Explicit owner decision `2026-11-01` & `2026-11-11` — NOT a gap)
   - WPF: `Views/Controls/Studio/WallpaperFeatureControl.xaml/.cs`, `StudioTabView.xaml:279-283`, `StudioTabView.xaml.cs:502-513,1496`.
   - Verified in git history (`48aa011af`: `CCP.Avalonia/App.axaml.cs:1593` `WallpaperDoorAvailableProvider = () => false // owner 2026-11-01: no door on this head`; `f7a12abcc`: `CCP.Avalonia/Platform/DesktopWallpaper.cs:104` `the Wallpaper feature itself stays off Linux`). Intentionally excluded.
4. **Fluent icons vs WPF emoji glyphs** (Explicit decision `fluent-icons 2026-10-10`)
   - Avalonia `StudioTabView.axaml:119,172` and `StudioTabView.axaml.cs:545-607,1416-1421` intentionally use `IconGlyph`/`IconEntry` instead of WPF `EmojiTextBlock`.

---

#### TAKEN by Open PRs (Verified via Diff Evidence)

1. **`LanguageChanged` repaint & coalesced `Background`-priority `ModChanged` repaint on `StudioTabView`** — **TAKEN by #5980** (`port(shell-ui-updates): Assets Refresh resets asset queues, one Studio rack repaint`, `avalonia-port/agy-shell-ui-updates -> sync/73-linux`).
   - *WPF*: `ConditioningControlPanel/MainWindow/MainWindow.UiUpdates.cs:253,286-294` (ccp-bugs `#1100`: repaint Studio rack on language change and after `RefreshThemeAwareElements` updates `PinkBrush`).
   - *Diff evidence (`#5980`)*: Modifies `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:1562-1648` to subscribe/unsubscribe `LocalizationManager.Instance.LanguageChanged += OnLanguageChanged` alongside `CoreMods.ModChanged`, routing both through a single coalesced `QueueModAwareRepaint()` posted at `DispatcherPriority.Background` (checking `VisualRoot != null`) so `RefreshDots` reads the newly updated `PinkBrush` and captions/tooltips/group counts repaint on language switches.
2. **Host-forward / rebind / bark / nav test proofs & ledger status update for `views-tab-studio`** — **TAKEN by #5961** (`test(studio): prove the rack's host forwards and mark views-tab-studio wired`, `avalonia-port/s21-studio-forwards-a -> sync/73-linux`).
   - *Diff evidence (`#5961`)*: Adds `InlineData` rows in `Tests/CCP.Avalonia.Tests/StudioRackRebindTests.cs` proving cloud restore rebind across `PanelFlash`, `PanelVideo`, `PanelSpiral`, `PanelPinkFilter`, `PanelBubblePop`, `PanelBouncingText`, `PanelScheduler` (in addition to the 5 existing rows), adds `RackBarksOnThePopupKeysAndNavKeysFocusTheirModule` in `Tests/CCP.Avalonia.Tests/StudioRackWireTests.cs`, and updates `docs/avalonia-parity.html`. *(Note: `#5961` is tests + docs only and does NOT address the 3 FREE code gaps below.)*
3. *(Historical / out-of-scope PRs checked)*: `#5222` (`feat/declutter-av-rack -> port/7.2`, already merged into `agy/base`); `#4018` (`port(brain-drain): wire clip library`, Brain Drain owner area); `#5791` (`HapticsTabView.axaml.cs` only hooks `LanguageChanged` for connection error text, does not touch `SyncLiveStatusTimer` or effective visibility); `#5993` (`MainShellWindow.TabNavigation.cs` only changes `"fyp"` launcher call).

---

#### FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
|---|---|---|---|---|---:|---|
| views-tab-studio | Readable Rows Reach on Studio rack: `DoorLabel` control, `RowFonts.DoorSize`, and `MinHeight="38"` wrapping rows | `ConditioningControlPanel/Controls/Rows/DoorLabel.cs:24-85`; `Controls/Rows/RowHue.cs:116`; `Views/Tabs/StudioTabView.xaml:76-88`; `Views/Tabs/StudioTabView.xaml.cs:833-838,988-994` | `CCP.Avalonia/Controls/Rows/RowHue.cs:97-112` (`DoorLabel.cs` absent); `CCP.Avalonia/Views/Tabs/StudioTabView.axaml:53`; `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:903-907,1032-1041` | `CCP.Avalonia/Controls/Rows/DoorLabel.cs`, `CCP.Avalonia/Controls/Rows/RowHue.cs`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/StudioRackDoorLabelTests.cs` | ~165 | No |
| views-tab-studio | Studio rack chrome accent reads `AmbientFxCanvas.Env.GlowColor` (`FxGlowColor`) instead of `CoreMods.GetFilterColorRgb()` | `ConditioningControlPanel/Views/Tabs/StudioTabView.xaml.cs:230-233`; `Services/FxTheme.cs:44` | `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:204-220`; `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1526-1548` | `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/StudioRackWireTests.cs` | ~55 | No |
| views-tab-studio | Stop Haptics 1 Hz live-status timer and toy pattern preview when leaving Studio (effective visibility parity) | `ConditioningControlPanel/Views/Tabs/StudioTabView.Haptics.cs:40-47`; `MainWindow/MainWindow.TabNavigation.cs:393,398` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:191-195`; `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:233-236`; `CCP.Avalonia/Views/Tabs/HapticsTabView.axaml.cs:42`; `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs:171-187` | `CCP.Avalonia/Views/Tabs/StudioTabView.Haptics.cs`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs`, `Tests/CCP.Avalonia.Tests/HapticsHeadTests.cs` | ~75 | No |

---

#### Detailed FREE Candidate Specs

##### 1. Readable Rows Reach on Studio rack: `DoorLabel` control, `RowFonts.DoorSize`, and `MinHeight="38"` wrapping rows
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Rows/DoorLabel.cs:24-85` + `Controls/Rows/RowHue.cs:116` (`RowFonts.DoorSize = LabelSize`): `DoorLabel : TextBlock` styles door-list captions in 16pt Bold `RowFonts.Nunito`, tinted via `EmblemPalette.LabelTint(TextLightBrush, EffectiveHue)` (resolving `HueKey` resource -> inherited `RowHue` -> `PinkBrush`), with `TextWrapping = Wrap`, `TextTrimming = None`, `VerticalAlignment = Center`, and automatic repaint when resources/theme or `RowHue` change.
  - `ConditioningControlPanel/Views/Tabs/StudioTabView.xaml:76-88`: `RackEntryStyle` sets `<Setter Property="MinHeight" Value="38"/>` instead of fixed `Height="38"` so wrapped localized captions grow their resting row instead of clipping (while checked art rows still set `Height = 56` and clear it on uncheck).
  - `ConditioningControlPanel/Views/Tabs/StudioTabView.xaml.cs:836,989-993`: Both `e.Label` (`Margin = (0, 4, 0, 4)`) and `e.TileLabel` (`Margin = (12, 0, TileLabelInset, 0)`) are `DoorLabel` instances with `HueKey = StudioRackRules.SelectedBarBrushKey` (`"SectionHueStudioBrush"`).
  - Verified by WPF `Tests/ConditioningControlPanel.Tests/RowsReachTests.cs:60-94`.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Controls/Rows/` already has `RowHue.cs`, `RowLabel.cs`, `RowValue.cs`, `OptionEmblem.cs`, bundled `RowFonts.Nunito`, and `CCP.Core/Emblems/EmblemPalette.LabelTint`, **but `DoorLabel.cs` and `RowFonts.DoorSize` are absent**.
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml:53` still uses fixed `<Setter Property="Height" Value="38"/>`.
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:903-907` and `:1032-1041` build plain `TextBlock`s with `TextTrimming = TextTrimming.CharacterEllipsis` (12.5pt/13pt, no Nunito, no Studio hue tint, clipped/ellipsized in longer languages).
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Controls/Rows/DoorLabel.cs` (new — subclass `TextBlock`, follow `RowLabel.cs` pattern for `RowHue.FindBrush` / `ActualThemeVariant` / `AttachedToVisualTree` / `HueKeyProperty` / `EffectiveHue`)
  - `CCP.Avalonia/Controls/Rows/RowHue.cs` (add `public const double DoorSize = LabelSize;`)
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml` (line 53: `Height` -> `MinHeight`)
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs` (lines 903-907, 1032-1041: construct `DoorLabel` with `HueKey = StudioRackRules.SelectedBarBrushKey`; `e.Label` / `e.TileLabel` stay `TextBlock`-typed so all existing callers/tests compile unchanged)
  - `Tests/CCP.Avalonia.Tests/StudioRackDoorLabelTests.cs` (new)
- **Test scope (TDD red -> green)**:
  - Failing tests first mirroring `RowsReachTests.cs:60-94`: (1) `DoorLabel` with `HueKey = "SectionHueStudioBrush"` renders `RowFonts.DoorSize` (16), Bold, Nunito, `TextWrapping.Wrap`, `TextTrimming.None`, and `Foreground` equal to `EmblemPalette.LabelTint(TextLightBrush, SectionHueStudioBrush)`; (2) every `StudioTabView` rack row uses `DoorLabel` on both resting strip and checked tile, resting rows have `MinHeight == 38` and `double.IsNaN(Height)`, and checked art row grows to `56` then clears back to `NaN`.
- **Estimate**: ~165 lines (~95 impl + ~70 tests). *(Note: `AppSettingsTabView.axaml` can later adopt `DoorLabel` in its own row.)*
- **Safety-adjacent**: **No** (typography & row height layout only).

##### 2. Studio rack chrome accent reads `AmbientFxCanvas.Env.GlowColor` (`FxGlowColor`) instead of `CoreMods.GetFilterColorRgb()`
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Views/Tabs/StudioTabView.xaml.cs:230-233`: `Accent` reads `FxTheme.GlowColor` (`Services/FxTheme.cs:44`, resource `"FxGlowColor"`, falling back to `#FF69B4`), which honours the full mod chain `fxPalette.glowColor -> filterColor -> accentColor`.
  - Used by `RetintChrome()` for `ChipHueWashBrush`, `DotGlow`, group hairline rules, and the Brain Drain `NEW` pill; tested by `Tests/ConditioningControlPanel.Tests/StudioModArtRenderTests.cs:224-271`.
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:204-220`: Explicitly documents the old workaround of reading `CoreMods.GetFilterColorRgb()` because `FxTheme.GlowColor` did not exist yet when Studio was first ported, so mods setting a distinct `fxPalette.glowColor` paint their filter colour on the Studio rack instead.
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1526-1548` now provides `AmbientFxCanvas.Env.GlowColor` reading `"FxGlowColor"` (seeded by `App.axaml.cs:570,578` via `ApplyPalette(Mods)` both at startup and on `ModChanged` before `CoreMods.ModChanged` fires, with `#FF69B4` fallback).
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs` (lines 204-220: `Accent => AmbientFxCanvas.Env.GlowColor;`)
  - `Tests/CCP.Avalonia.Tests/StudioRackWireTests.cs`
- **Test scope (TDD red -> green)**:
  - Failing test first mirroring `StudioModArtRenderTests.TheRackChromeTakesItsPinkFromTheModAccentNotFromALiteral`: set `Application.Current.Resources["FxGlowColor"]` to a probe colour (`#40E0D0`) distinct from `CoreMods.GetFilterColorRgb()`, call `RepaintModAwareChrome()`, assert lit state dot's `DropShadowEffect.Color == probe` and `ChipHueWashBrush` trailing stop carries `(0x1F, probe.R, probe.G, probe.B)` while leading stop has alpha `0x40` and rotated hue.
- **Estimate**: ~55 lines (~10 impl + ~45 tests). *(Coordinate cleanly with open PR `#5980` which edits lines 1562-1648 of the same file.)*
- **Safety-adjacent**: **No** (accent colour for rack chrome only).

##### 3. Stop Haptics 1 Hz live-status timer and toy pattern preview when leaving Studio (effective visibility parity)
- **What WPF does (`origin/main`)**:
  - `ConditioningControlPanel/Views/Tabs/StudioTabView.Haptics.cs:40-47`: `HapticsTabView.IsVisible` (`UIElement.IsVisible`) is the EFFECTIVE visibility flag (true only while `StudioTab` AND `PanelHaptics` are both visible), driving the 1 Hz live-status poll and stopping any active pattern preview immediately on departure so no timer or preview can leak.
  - `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:393,398`: `ShowTab` also explicitly collapses `HapticsTab` alongside `StudioTab` on tab switches (`StudioTab.OnTabShown()` re-asserts `_selected` on return).
- **What Avalonia does (`agy/base`)**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:191-195` sets `StudioTab.IsVisible = false` when navigating away from Studio, leaving `PanelHaptics.IsVisible == true`.
  - `CCP.Avalonia/Views/Tabs/HapticsTabView.axaml.cs:42` only watches local `IsVisibleProperty` on `HapticsTabView`, and `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs:171-187` (`SyncLiveStatusTimer`) gates on `if (_attached && IsVisible)` — NOT `IsEffectivelyVisible`.
  - Result: navigating to `"haptics"` (or selecting Haptics in Studio) and then switching to another top-level tab (`ShowTab("settings")`) leaves `HapticsTabView.LiveStatusTimer` ticking at 1 Hz indefinitely off-screen and fails to call `StopPreview()` on an active toy pattern preview. (Existing `HapticsHeadTests.AllToyPatternPreviewsWorkWithMasterOffAndStopOnHide` missed this because it hosted `HapticsTabView` standalone and flipped `tab.IsVisible = false` directly.)
- **Exact Avalonia/Core files to change**:
  - `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs` (make `internal void SyncLiveStatusTimer()` and gate on `_attached && IsEffectivelyVisible`)
  - `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs` (line 235 `PropertyChanged` for `IsVisibleProperty`: call `SyncHapticsVisibility()`)
  - `CCP.Avalonia/Views/Tabs/StudioTabView.Haptics.cs` (add `private void SyncHapticsVisibility() => PanelHaptics?.SyncLiveStatusTimer();`)
  - `Tests/CCP.Avalonia.Tests/HapticsHeadTests.cs`
- **Test scope (TDD red -> green)**:
  - Failing test first: host `MainShellWindow` with mock haptics connected, navigate `ShowTab("haptics")`, assert `LiveStatusTimer != null` and start a mock pattern preview (`PreviewRunning == true`), then navigate away via `ShowTab("settings")`, assert `LiveStatusTimer == null` and `LastPreview.Wait(...)` completes with `PreviewRunning == false`; finally return via `ShowTab("studio")` and assert `LiveStatusTimer != null` again.
- **Estimate**: ~75 lines (~15 impl + ~60 tests). *(Touching `StudioTabView.Haptics.cs` + `HapticsTabView.Dials.cs` + `StudioTabView.axaml.cs:235` cleanly avoids `MainShellWindow.TabNavigation.cs` [6 open PRs] and `HapticsTabView.axaml.cs` [`#5791`].)*
- **Safety-adjacent**: **No** (does not touch Panic/Lockdown/safeword/close/webcam/audio duck/Chaster; fixes off-screen 1 Hz timer leak and ensures haptic pattern preview stops on tab departure).

---

### 17. `win-tutorial-overlay`


- **Lane**: `agy3-scout1` (read-only scout; zero tracked repo edits, zero dotnet builds/tests)
- **Avalonia head (`agy/base`)**: `ab1886865d` (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`)
- **WPF spec (`origin/main`)**: `3e548931e9` (`/home/antigravity/wpf-main/ConditioningControlPanel`)
- **Open PR snapshot**: 558 open PRs checked via `check_prs.py` (`search`, `by-file`, `files`, `diff`)

---

#### 1. WPF Spec Drift (`agy/base` WPF vs `origin/main` WPF)

- `ConditioningControlPanel/Windows/TutorialOverlay.xaml`: **identical** between `agy/base` and `origin/main`.
- `ConditioningControlPanel/Services/TutorialService.cs`: **identical** between `agy/base` and `origin/main`.
- `ConditioningControlPanel/Windows/TutorialOverlay.xaml.cs`: functionally identical; `agy/base` only delegates two pure helpers to `CCP.Core` (`SpotlightInputRegion.Create` at `:847` and `TutorialAdvanceRules.TextMatches` at `:1210`) that `origin/main` keeps inline (`:849-868` and `:1213-1230`).

---

#### 2. Already Ported on `agy/base` (Superseding Stale Ledger Notes)

Several follow-ups listed in `win-tutorial-overlay.txt` are **already implemented and tested on `agy/base`**:

- **Live host `OverlayLayer` stage + spotlight input hole + auto-advance rules**: `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`, `.Stage.cs`, `.Advance.cs`, `CCP.Core/CoreTutorial.cs`, `CCP.Core/CoreTutorialEvents.cs`, `CCP.Core/TutorialAdvanceRules.cs` (`TutorialStageTests`, `TutorialAdvanceTests`, `TutorialInputRegionTests`, `NewEnhancementTutorialTests`).
- **300 ms fade-in & 200 ms fade-out (with immediate panic teardown)**: `TutorialOverlay.Stage.cs:47-50, 199-208, 241-261` and `TutorialOverlay.Monitor.cs:84-90, 112, 128-133` (WPF `TutorialOverlay.xaml.cs:99-109, 1324-1329`). Superseded open PRs `#4149` and `#4797` (except `#4797`'s `OnDesktopExit` line — see Taken below).
- **Monitor-wide non-activating owned satellite (Windows/X11, mixed-scale host rect exclusion, Escape, fade, panic/host-close teardown; Wayland host-only)**: `TutorialOverlay.Monitor.cs:1-151`, `Platform/X11Overlay.cs:140-143, 268-273`, `Platform/Win32Overlay.cs:244-249, 309-329` (`TutorialMonitorDimTests`, `TutorialMainWindowDimTests`).
- **Sidebar door / section rail preparation before spotlight**: `TutorialOverlay.axaml.cs:356, 492-510` -> `MainShellWindow.RefreshSectionRail` (WPF `TutorialOverlay.xaml.cs:564, 689-706` -> `MainWindow.ExpandDoorForTab`, `MainWindow.TabNavigation.cs:940-944`). Superseded open PR `#3733`.
- **EMI tour narration, summon, and post-tour book offer**: `Tours/EmiTourPresence.cs:1-133`, `Tours/TutorialHead.cs:114-118, 128, 139`, `Views/Windows/EmiDesk/EmiBookOffer.cs` (WPF `Services/EmiDesk/EmiTourNarrator.cs:61-225`, `MainWindow.Settings.cs:570-577`). Superseded open PRs `#3956`, `#4645`.
- **`?` panel `StartGuide` rows & FullTour button**: `MainShellWindow.axaml:2542-2840`, `MainShellWindow.Settings.cs:154-220` (WPF `MainWindow.xaml:2748-3042`, `MainWindow.Settings.cs:533-709`).
- **Mod Creator section navigation (`mod:*`)**: `Views/Windows/ModCreatorWindow.axaml.cs:353-376` (WPF `Windows/ModCreatorWindow.xaml.cs:250-273`).
- **Demo hooks (Flash 1600 ms & Keyword trigger demo & Deeper player reuse)**: `Tours/TutorialHead.cs:66-69`, `Tours/TutorialService.cs:74-77, 113-126, 1602` (`TutorialFlashDemoTests`, `TutorialPlayerReuseTests`).
- **Weak-referenced shell callbacks (no closed-shell leak)**: `Tours/TutorialHead.cs:145-159`. Superseded open PR `#4745`.
- **Deeper editor interactive Part 1 / Part 2 handoff, file-picker hide/restore, positive close fallback, panic cancellation**: `Views/Deeper/NewEnhancementDialog.axaml.cs:42-152`, `Views/Deeper/DeeperEditorWindow.axaml.cs:107-138, 635-697`, `Views/Windows/PanicSurfaces.cs:44, 52`.

---

#### 3. TAKEN Gaps (Already Implemented in Open PRs)

| Gap | WPF (`origin/main`) | Avalonia (`agy/base`) | Open PR & Diff Evidence |
| --- | --- | --- | --- |
| App exit teardown of live tutorial stages (`OnDesktopExit`) | `Windows/TutorialOverlay.xaml.cs:76, 145, 154-163`; `MainWindow/MainWindow.WindowChrome.cs:305-307` | `CCP.Avalonia/App.axaml.cs:2097-2208` (`OnDesktopExit` does not close live `TutorialOverlay` stages) | **TAKEN (#4797)** `port(tutorial): fade live stage on exit` — diff adds `Views.Windows.TutorialOverlay.ShutdownStages();` at `CCP.Avalonia/App.axaml.cs` `OnDesktopExit` and `TutorialHead.OnPanic`. |
| EMI Desk offered tours (`tour:shortwalk`, `tour:upgrade`) in `EmiOffers` | `Services/EmiDesk/EmiOffers.cs:114-189` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs:10-47` (`tour:*` infeasible / unhandled) | **TAKEN (#5727)** `port(emi-desk): run offered tours` — diff in `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs` implements `TourName`, `TourFeasible` (checking shell, session, `TutorialHead.Service.IsActive`, `ShellStartup.IsCompleted`, `EmiState.HasTourDone`), and `Run` for `tour:shortwalk` / `tour:upgrade`. |
| EMI tour speech typing ticks (`TourSpeech` voice) | `Windows/EmiDesk/EmiDeskWindow.Bubble.cs` | Unwired on `agy/base` | **TAKEN (#4373)** `port(emi): add tour typing ticks` — adds `EmiDeskWindow.TourSpeech.cs`, `EmiVoxOutput.cs`, `EmiTourVoiceTests.cs` (also belongs to `views-settings-emidesk`). |

---

#### 4. Skipped / Out-of-Scope Items

- **Owner-area skip — Presets door**: `WPF MainWindow.Settings.cs:549` calls `RefreshPresetsList()` inside `showPresets` callback (`TutorialHead.cs:151` calls `Show("presets")`). Skipped under owner-area exclusion (`presets door`); also `MainShellWindow.TabNavigation.cs:13` documents that `PresetsTabView` manages its own refresh.
- **Cross-row / non-`TutorialOverlay` items**:
  - `MainWindow.xaml:2742-2747` (`BtnStartHereReplay_Click`, `BtnAssetsNudgeReplay_Click`) in the `?` panel header: replay buttons for the `StartHere` and `AssetsNudge` dialogs, not `TutorialOverlay` tours.
  - `MainWindow.Settings.cs:706` (`ModCreatorWindow.BringOpenToFront()`): single-instance guard belongs to `win-mod-creator`.
  - `MainWindow.DeeperPlayView.cs:39` (`ShowDeeperEditorLayout()`): 7.4 Deeper play-only/editor split; Avalonia's `DeeperTabView` is already the full layout so `Show("deeper")` lands on it directly.
  - `TutorialHead.TargetsNotOnThisHead` (`BtnSettings`, `BtnProgression`): both are also absent from WPF `origin/main` `MainWindow.xaml` after the 2026-10-06 nav rework (`MainWindow.FavoritesRail.cs:68`).
  - Minor hygiene note (not a separate parity candidate): `DeeperEditorWindow.axaml.cs:130-131` does not clear `_part2Overlay = null` on `_part2Overlay.Closed` (cleared on window close at `:308`; panic still closes it via `TutorialOverlay.CloseForPanic()`).
  - Real desktop verification on Windows/X11 remains unrun in headless CI; native Wayland stays host-only by design.

---

#### 5. Open PR `by-file` Verification on Candidate Target Files

Every candidate target file was checked via `check_prs.py by-file` (plus targeted `check_prs.py diff`):

- `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`: `#3733`, `#4149`, `#4797` — none touch waiting-for-window presentation or step-entry `UnsubscribeAdvanceTrigger`.
- `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs`: `#4149`, `#4797` — none touch `RetargetIfNeeded` or `OnWindowLoadedEvent`.
- `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs`: **0 open PRs**.
- `Tests/CCP.Avalonia.Tests/TutorialStageTests.cs`: `#4149`, `#4797` — none test waiting-for-window presentation or `OnWindowLoadedEvent` null-window guard.
- `CCP.Avalonia/Platform/BarkHead.cs`: `#3901`, `#5221`, `#5287`, `#5288`, `#5294`, `#5743`, `#5974`, `#5994` — diff-checked all 8 for `TutorialCompleted`: **0 matches**.
- `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs`: `#5287`, `#5994` — neither touches `TutorialCompleted`.
- `CCP.Core/Services/Progression/AchievementEngine.cs`: `#3464` — diff-checked for `not_a_video_editor` / `mad_scientist` / `EnhancementsBuilt` / `FileSaved`: **0 matches**.
- `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs`: `#5892` (`use active pet name for speak praise`) — does not touch `FileSaved` or achievements.
- `Tests/CCP.Core.Tests/AchievementEngineTests.cs`: **0 open PRs**.

---

#### 6. FREE Candidates (Detailed)

##### Candidate 1: Waiting-for-window card presentation, step-entry trigger cleanup, and `OnWindowLoadedEvent` guard
- **WPF (`origin/main`)**: `ConditioningControlPanel/Windows/TutorialOverlay.xaml.cs:306-338, 451-488`
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs:272-327`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs:333-355`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs:25-33, 67-87`
- **Gap**:
  1. In `UpdateStep`, WPF first calls `UnsubscribeAdvanceTrigger()` (`:453`), then when `step.TargetWindowTypeName != null` and `_targetWindow.GetType().Name != step.TargetWindowTypeName` and `FindWindowByTypeName` returns `null`, WPF renders a clean centered waiting card (`TxtStepCounter`, `TxtIcon`, `TxtTitle`, `TxtDescription`; collapses `BtnSupport`, `BtnSkipStep`, `BtnNext`, `BtnPrevious`, `FollowUpPanel`; shows `BtnSkip` iff `!step.IsFollowUpCard`; stops `_spotlightDelayTimer` & clears `SpotlightCanvas`, calls `DrawFullOverlay(step.BlockBackgroundClicks)` and `CenterTextPanel()`; sets `_subscribedStep = step` for `OnEvent` triggers and `_advanceFiredThisStep = false`) and returns early without touching the wrong `_targetWindow`. Avalonia's `RetargetIfNeeded` (`Stage.cs:338`) returns `false` when `w == null`, so `UpdateStep` falls through: it displays normal step buttons, runs `UpdateSpotlight`/`PrepareDoorForStep`/`PrepareTarget`/`FindElementByName` against the wrong/old window, and calls `SubscribeAdvanceTrigger` against the wrong window.
  2. In `HandleBusEventOnUi` (`WPF :306-338`), when `"WindowLoaded:<T>"` matches `CurrentStep.TargetWindowTypeName == T`, WPF returns even if `FindWindowByTypeName(T)` is null. Avalonia's `OnWindowLoadedEvent` (`Stage.cs:345-354`) puts `FindWindowByTypeName(typeName) is { } w` in the `if` condition, so a null lookup falls into `else` and erroneously calls `Advance()` whenever the next step also targets `T`.
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`
  - `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs`
  - `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs`
  - `Tests/CCP.Avalonia.Tests/TutorialStageTests.cs`
- **TDD scope**: Failing-first headless tests in `TutorialStageTests`: (a) step targeting an unopened window renders centered full overlay, hides Next/Previous/SkipStep/Support/FollowUp, skips `PrepareTarget` and does not hook same-named controls on the current host, while still honoring `OnEvent`; (b) `WindowLoaded:<T>` when current and next step both target `T` and `FindWindowByTypeName(T)` returns null does not advance/skip the current step.
- **Est lines incl. test**: ~95
- **Safety-adjacent**: **No** (card/spotlight waiting presentation and retarget guard only; does not modify Panic/Lockdown/safeword/close/webcam/audio duck/Chaster).

##### Candidate 2: Wire `TutorialCompleted` bark source in `BarkHead`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Companion/BarkService.cs:939-941` (consumed by `"trigger": "TutorialCompleted"` in all four built-in `bark_rules.json` mods, e.g. `builtin-bambisleep/bark_rules.json:3117`)
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/BarkHead.cs:57-130` (`WireSources` wires all other services but omits `TutorialCompleted`)
- **Gap**: When any tutorial ends (finished or skipped), WPF's `BarkService` raises `"TutorialCompleted"` so the companion can speak her tutorial-complete bark / `egg_tutorial_1.mp3`. Avalonia's `BarkHead.WireSources` never subscribes to `CoreTutorial.Finished` (which fires on every tour end from `TutorialHead.cs:75`), so the `"TutorialCompleted"` bark trigger is dead across all built-in mods.
- **Files to change**:
  - `CCP.Avalonia/Platform/BarkHead.cs`
  - `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs`
- **TDD scope**: Failing-first test in `CompanionBarkHeadTests` wiring `BarkHead.WireSources(e)` with a `"TutorialCompleted"` rule, raising `CoreTutorial.RaiseFinished(null, completed)` (and confirming `BarkHead.Stop()` unsubscribes so a subsequent finish does not fire).
- **Est lines incl. test**: ~35
- **Safety-adjacent**: **No** (one bark source subscription + detach in `BarkHead.WireSources`; existing panic silence gate in `BarkEngine` is untouched).

##### Candidate 3: Wire Deeper editor `FileSaved` (`CoreTutorialEvents`) to `not_a_video_editor` & `mad_scientist` achievements
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/GamificationBridge.cs:79, 188, 441-469`
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:2780-2781`; `CCP.Core/Services/Progression/AchievementEngine.cs:260-305` (`AchievementRules.MadScientistRules = 5` at `AchievementRules.cs:79` and `AchievementProgress.EnhancementsBuilt` at `CCP.Core/Models/AchievementProgress.cs:161` already exist, but nothing increments `EnhancementsBuilt` or unlocks `not_a_video_editor` / `mad_scientist`)
- **Gap**: In WPF, `GamificationBridge` listens to `TutorialEventBus.Event` for `"FileSaved"`, increments `Progress.EnhancementsBuilt`, marks dirty, unlocks `"not_a_video_editor"`, and unlocks `"mad_scientist"` when the saved enhancement has `>= 5` rules. Avalonia's `DeeperEditorWindow` emits `CoreTutorialEvents.Emit("FileSaved")` at `:2781` (the sole emitter in the codebase), but has no achievement hook, leaving both achievements and the `EnhancementsBuilt` counter permanently at 0. Following Avalonia's established direct-call pattern (`GazeFocus.cs:478`, `KeywordTriggerHead.cs:395`) and Ponytail minimalism: add `AchievementEngine.TrackEnhancementBuilt(int ruleCount)` in Core and invoke `App.Achievements?.TrackEnhancementBuilt(_enhancement.Rules?.Count ?? 0)` right alongside `CoreTutorialEvents.Emit("FileSaved")` in `DeeperEditorWindow.axaml.cs:2781` (avoids re-reading JSON from disk and avoids touching `App.axaml.cs`).
- **Files to change**:
  - `CCP.Core/Services/Progression/AchievementEngine.cs`
  - `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs`
  - `Tests/CCP.Core.Tests/AchievementEngineTests.cs`
- **TDD scope**: Failing-first unit tests in `AchievementEngineTests` asserting `TrackEnhancementBuilt(4)` increments `EnhancementsBuilt`, marks dirty, unlocks `not_a_video_editor` only, and `TrackEnhancementBuilt(5)` also unlocks `mad_scientist` (threshold pinned to `AchievementRules.MadScientistRules`).
- **Est lines incl. test**: ~45
- **Safety-adjacent**: **No** (pure progression counter and achievement unlock on save).

---

#### 7. Ready-to-Copy FREE Candidates Table

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| win-tutorial-overlay | Waiting-for-window card presentation, step-entry trigger cleanup, and `OnWindowLoadedEvent` guard | `ConditioningControlPanel/Windows/TutorialOverlay.xaml.cs:306-338, 451-488` | `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs:272-327`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs:333-355`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs:25-33` | `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs`, `Tests/CCP.Avalonia.Tests/TutorialStageTests.cs` | 95 | No |
| win-tutorial-overlay | Wire `TutorialCompleted` bark source in `BarkHead` | `ConditioningControlPanel/Services/Companion/BarkService.cs:939-941` | `CCP.Avalonia/Platform/BarkHead.cs:57-130` | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` | 35 | No |
| win-tutorial-overlay | Wire Deeper editor save (`FileSaved`) to `not_a_video_editor` and `mad_scientist` achievements | `ConditioningControlPanel/Services/GamificationBridge.cs:79, 441-469` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:2780-2781`; `CCP.Core/Services/Progression/AchievementEngine.cs:272-305` | `CCP.Core/Services/Progression/AchievementEngine.cs`, `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs`, `Tests/CCP.Core.Tests/AchievementEngineTests.cs` | 45 | No |

---

## Consolidated FREE Candidates Table (All 17 Rows — 88 Unique Verified Candidates)

| row | title | WPF file:line | Avalonia file:line | files | est lines | safety |
| --- | --- | --- | --- | --- | --- | --- |
| avatar-tube-window | Avatar click 50-in-60s collapse trigger & 1-in-25 pop sound | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:59-69,81-85`; `AvatarTubeWindow.Speech.cs:2611-2665` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:16-27` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` | ~110 | Yes (panic: stoppable collapse audio + post-panic quiet gate) |
| avatar-tube-window | Avatar double-click activity comment & random thought fallback | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.ChatInput.cs:91-114,189-357` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs:20-26` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeAvatarClickTests.cs` | ~160 | Yes (panic: cancels in-flight async comment in `Panic.cs`; honors Awareness v2 privacy & drops refusals) |
| avatar-tube-window | Companion switch debounced greeting & regular level-up reactions | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:531-596`; `AvatarTubeWindow.xaml.cs:304-314` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs:14-51` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.CompanionLevels.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeCompanionLevelTests.cs` | ~135 | Yes (panic: cancel 600ms debounce timer + post-panic quiet gate) |
| avatar-tube-window | Ambient service reactions (Subliminal, Bubble pop/miss, MindWipe, EngineStop) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:472-497,505-513,601-611,631-635`; `AvatarTubeWindow.xaml.cs:284-295,326-341` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs:19-35`; `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:235,1141`; `CCP.Avalonia/Platform/MindWipePlayer.cs:261` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.ServiceReactions.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`, `CCP.Avalonia/Platform/MindWipePlayer.cs`, `Tests/CCP.Avalonia.Tests/TubeAmbientReactionsTests.cs` | ~180 | Yes (panic: `EngineStopped` fires on panic teardown; must gate on `!PanicAftermath.TriggersSilenced()`) |
| avatar-tube-window | Speech audio policy (CCP Default giggle mute, muted-VO fallback, enabled phrases) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:315-316`; `AvatarTubeWindow.Speech.cs:533-539,2322-2340,2584`; `ChatInput.cs:859` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1618-1622,1661,1894,1907-1912` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/TubeSpeechAudioPolicyTests.cs` | ~90 | No |
| avatar-tube-window | V1/V2 avatar generation pill (`BtnAvatarGeneration`) & `RefreshRainLook` | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.GenerationPill.cs:29-128`; `AvatarTubeWindow.RainLook.cs:13-17`; `AvatarTubeWindow.xaml:832-853` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml:630-688`; `AvatarTubeWindow.RainPlayback.cs:36-64` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.GenerationPill.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/TubeGenerationPillTests.cs` | ~180 | No |
| avatar-tube-window | Legacy mod animated GIF avatar (`animated{set}_1.gif` loop, pause, 4-click refresh) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Avatar.cs:274-386,444-455,673-684`; `ChatInput.cs:51-57` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:1043-1061`; `AvatarTubeWindow.AvatarClick.cs:16-27` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.LegacyGif.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.AvatarClick.cs`, `Tests/CCP.Avalonia.Tests/TubeLegacyGifTests.cs` | ~150 | No |
| avatar-tube-window | Uninterruptible recorded note clip playback (`PlayNoteClip`) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Speech.cs:69,2487-2524`; `MainWindow.UiUpdates.cs:1976` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:116,1227,1327,1470`; `CCP.Avalonia/Views/Tabs/SettingsTabView.axaml.cs:363` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Panic.cs`, `Tests/CCP.Avalonia.Tests/TubeNoteClipTests.cs` | ~95 | Yes (panic: stop note audio + clear `_isPlayingUninterruptibleClip` latch in `PanicSilence`) |
| chaos-flash-overlay | Multi-monitor per-screen wash tiling (`WashTiles` + `LayoutTiles`) | `ConditioningControlPanel/Chaos/WashTiles.cs:15-41`; `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:217,304-358` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:137-143,191,206,261,274,304` | `CCP.Core/Chaos/WashTiles.cs`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Core.Tests/WashTilesTests.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~145 | No |
| chaos-flash-overlay | Back Room `gif-full` clip stand-in (`IsDrawablePicture` + `StandInFor`) | `ConditioningControlPanel/Services/BackRoom/BackRoomFxServices.cs:183-260,328-331` | `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs:40-61`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:34-35` | `CCP.Core/Services/BackRoom/BackRoomPictureStandIn.cs`; `CCP.Avalonia/Views/BackRoom/BackRoomFlashBridge.cs`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`; `Tests/CCP.Avalonia.Tests/BackRoomFlashBridgeTests.cs`; `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs` | ~135 | No |
| chaos-flash-overlay | `ChaosFlashOverlay.Decode` AnimatedWebp caps, average delay, still fallback & decode gate | `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:231-248`; `ConditioningControlPanel/Services/Media/AnimatedWebp.cs:62-85,89,137-245,357-371` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:146-172` | `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~75 | No |
| chaos-flash-overlay | Honor `OverlayPayload.BraindrainOpacity`/duration in `App.FireChaosPayload` and `ScrolllerCreditRules.IsScrolllerMedia` in `ChaosFlashOverlay` | `ConditioningControlPanel/Services/Chaos/EffectPayload.cs:148-154`; `ConditioningControlPanel/Chaos/ChaosFlashOverlay.cs:227` | `CCP.Avalonia/App.axaml.cs:633-645`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs:260` | `CCP.Avalonia/App.axaml.cs`; `CCP.Avalonia/Views/Overlays/ChaosFlashOverlay.cs`; `Tests/CCP.Avalonia.Tests/ChaosFlashOverlayTests.cs` | ~55 | No |
| chaos-skia-fx | Host `ChaosSkiaFxOverlay` on `SharedOverlayHost` (`CompositorLayers.Fx`) when `UnifiedOverlayHost` is on, plus `EnsureCreated()` hide-if-visible | `ConditioningControlPanel/Chaos/ChaosSkiaFxOverlay.cs:45-59,92-141,156-165`; `ConditioningControlPanel/Services/Compositor/CompositorLayers.cs:40` | `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs:75,107-198,233-252`; `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1134`; `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:14-97` | `CCP.Avalonia/Views/Chaos/ChaosSkiaFxOverlay.cs`, `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs`, `Tests/CCP.Avalonia.Tests/ChaosSkiaFxOverlayTests.cs` | ~200 | Yes (panic / close / video re-stack) |
| ctrl-section-tab-strip | Allow Play's Games (`play`) launcher-door window pill in `CanOpenNavTab` | `ConditioningControlPanel/Services/UI/NavSections.cs:96`; `Controls/NavRail/SectionTabStrip.xaml.cs:102-106,820-824` | `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs:370-374` | `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs`, `Tests/CCP.Avalonia.Tests/PanelDoorLinkShellTests.cs` | ~45 | No |
| ctrl-section-tab-strip | Map `"lab"` to `"playeyes"` in `NavStripTable.PageLabelKey` | `ConditioningControlPanel/Controls/NavRail/SectionTabStrip.xaml.cs:130-138` | `CCP.Core/Services/UI/NavStripTable.cs:98-105` | `CCP.Core/Services/UI/NavStripTable.cs`, `Tests/CCP.Core.Tests/PanelDoorLinkTests.cs` | ~12 | No |
| feat-flash | Natasha's favourite on flashes: red roll, blinking halo, 4 s dodge ring, fling dodge, and Chaster booking | `ConditioningControlPanel/Services/Flash/FlashService.cs:725-744,1878-1936,1989,2042-2047,2171,3158-3234` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:369-410`; `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:187-201,509-546` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashNatashaTests.cs` | ~220 | Yes (Chaster: +5:00 lock add on ring expiry; idle/clickable/Stop/panic gates) |
| feat-flash | Jackpot Remix burst parity: flash voice/ducking/sound-length lifetime, decay haptic, solid-mode click gate, perk-visuals gate, remote feed | `ConditioningControlPanel/Services/Flash/FlashService.cs:1089-1111,1537-1568,1782,1903-1905,2150-2151` | `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs:67,91-107` | `CCP.Avalonia/Views/Overlays/FlashOverlay.Remix.cs`, `Tests/CCP.Avalonia.Tests/JackpotRemixFlowTests.cs` | ~95 | Yes (audio duck: plays flash voice & ref-counted duck/unduck; solid-mode click-through) |
| feat-flash | Live Opacity/Fade ramp & clean fade-out on `FlashOverlayWindow` (fix mid-fade-in `Expire()` race & live slider/GentleVisuals updates) | `ConditioningControlPanel/Services/Flash/FlashService.cs:3496-3502,3555-3647` | `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:142-147,659-685` | `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `Tests/CCP.Avalonia.Tests/FlashFadeRampTests.cs` | ~130 | Yes (GentleVisuals photosensitive fade floor & smooth ramp reversal) |
| feat-flash | Bubble-delivered & specific-image flash (`TriggerOnceWithImage`, `FlashDelivery` fly-out, and `#1716` motion) | `ConditioningControlPanel/Services/Flash/FlashService.cs:787-882,1731,1879,2079-2080,2157,3614-3618`; `Services/Flash/FlashDelivery.cs:8-27`; `Services/Chaos/EffectPayload.cs:104-108` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157`; `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs:113-116` | `CCP.Core/Services/Flash/FlashDelivery.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs`, `CCP.Avalonia/Views/Overlays/BubblePayloadHost.cs`, `Tests/CCP.Core.Tests/FlashDeliveryTests.cs`, `Tests/CCP.Avalonia.Tests/FlashBubbleDeliveryTests.cs` | ~260 | No |
| feat-flash | Authored Back Room `FlashBurst` (`FlashBurstLook`: opacity override, custom stagger, peripheral placement, PreviewV2 drift, distinct source draw) | `ConditioningControlPanel/Services/Flash/FlashService.cs:37,1014-1025,1611-1631,1737,1781-1782,1797,2073-2076,3885-3893`; `Services/BackRoom/BackRoomFxServices.cs:125-134` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:95-157,364-410,969-1008`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:73` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/BackRoomFlashBurstTests.cs` | ~190 | No |
| feat-flash | `CoreFlash` `#1377` disabled-recheck (`FlashScheduleRule`) and `ReloadAssets` voice-queue/bag reset | `ConditioningControlPanel/Services/Flash/FlashScheduleRule.cs:13-34`; `Services/Flash/FlashService.cs:525-531,884-896,915-946` | `CCP.Core/CoreFlash.cs:98-103`; `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:784` | `CCP.Core/CoreFlash.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Core.Tests/CoreFlashScheduleTests.cs`, `Tests/CCP.Avalonia.Tests/FlashVoiceTests.cs` | ~85 | No |
| feat-flash | EMI Desk flash lifecycle moments (`flashesStarted`, `flashesStopped` with `minutes`, `firstFlashEver`) | `ConditioningControlPanel/Services/Flash/FlashService.cs:509-521,533,553,588-589,2218-2223` | `CCP.Core/CoreFlash.cs:59-90`; `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:499-510,792-818` | `CCP.Core/CoreFlash.cs`, `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Avalonia.Tests/FlashEmiMomentsTests.cs` | ~95 | No |
| feat-flash | Decoded image LRU cache (50 entries / 200 MB) and warn-once per-path decode failure logging in `FlashOverlay` | `ConditioningControlPanel/Services/Flash/FlashService.cs:287-297,582,894,1204-1219,1316-1376,5244-5252` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs:771-784,969-1037`; `CCP.Avalonia/Views/Overlays/FlashOverlayWindow.cs:609-651` | `CCP.Avalonia/Views/Overlays/FlashOverlay.cs`, `Tests/CCP.Avalonia.Tests/FlashDecodeCacheTests.cs` | ~210 | No |
| feat-flash | `FlashFeatureControl` Readable Rows (`RowLabel`, `RowValue`, `RowHue.TintSliders`) and `badge_extra` pill rename | `ConditioningControlPanel/Features/FlashFeatureControl.xaml:10,15,79-284,302,319-412,429-465`; `Features/FeatureCard.xaml.cs:187` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:24,78-263,278,289-410`; `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs:234` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs` | ~180 | No |
| feat-flash | Studio `OptionSection` foldable-group control (Part 1/2, shared Studio prerequisite) | `ConditioningControlPanel/Features/OptionSection.cs:1-563` | Absent under `CCP.Avalonia/Views/Features/` (setting persisted on `AppSettings.cs:10884` only) | `CCP.Avalonia/Views/Features/OptionSection.cs`, `Tests/CCP.Avalonia.Tests/OptionSectionTests.cs` | ~260 | No |
| feat-flash | Wrap `FlashFeatureControl` option groups in `OptionSection` (`flash.basics`, `flash.clicking`, `flash.extras`, `flash.gaze`) (Part 2/2) | `ConditioningControlPanel/Features/FlashFeatureControl.xaml:78,157,227,428` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:76-264,370-411` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashFeatureControlTests.cs` | ~80 | No |
| feat-flash | Live preview `EffectPreview` side-card host control (Part 1/2, atop open PR #5794) | `ConditioningControlPanel/Controls/Preview/EffectPreview.cs:1-538` | Absent under `CCP.Avalonia/Controls/Preview/` (foundation only in open PR #5794) | `CCP.Avalonia/Controls/Preview/EffectPreview.cs`, `Tests/CCP.Avalonia.Tests/EffectPreviewTests.cs` | ~260 | No |
| feat-flash | `FlashPreviewScene` and `FlashFeatureControl` live side preview card wiring (Part 2/2, atop Part 1/2 & #5794) | `ConditioningControlPanel/Controls/Preview/Scenes/FlashPreviewScene.cs:1-391`; `Features/FlashFeatureControl.xaml:521-532` | `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml:419-432` (static `SideArt` image) | `CCP.Avalonia/Controls/Preview/Scenes/FlashPreviewScene.cs`, `CCP.Avalonia/Views/Features/FlashFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/FlashPreviewSceneTests.cs` | ~280 | No |
| feat-video | Grey out Mini Game card and show floating note while Floating appearance is picked | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:300-319`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:70-78`, `ConditioningControlPanel/Services/Video/MandatoryVideoPresentation.cs:109-112` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:235-315`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:234,310-318`, `CCP.Core/Services/Video/MandatoryVideoPresentation.cs:126-129` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingTests.cs` | ~70 | No |
| feat-video | Fix duration filter value column clipping (`Width="Auto" MinWidth="80"`, ccp-bugs #1761) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:102-114`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:251` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:88-96`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:270` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/VideoCutSettingsTests.cs` | ~55 | No |
| feat-video | Floating video natural-end closing shrink animation (`FloatingSpawnLook.Vanish`) with immediate panic/stop abort | `ConditioningControlPanel/Services/Video/Floating/FloatingSpawn.cs:56-84`, `ConditioningControlPanel/Services/Video/Floating/FloatingVideoFrame.cs:59,283-290`, `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:696,711,773,814-820,833,843-847` | `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs:36-41`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:180,224,374-425` | `CCP.Core/Services/Video/Floating/FloatingSpawnLook.cs`, `CCP.Avalonia/Views/Overlays/FloatingVideoReveal.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Core.Tests/FloatingSpawnLookTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~200 | Yes (panic / close: panic and `CloseAll` must immediately abort in-flight 180 ms vanish animations and close all windows) |
| feat-video | Browser-engine `meta` duration backfill to `VideoMetadataCache` | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:520-530,595-608` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:107-109`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:173-182`, `CCP.Core/Services/Video/VideoMetadataCache.cs:135-149` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~55 | No |
| feat-video | Browser-engine minimum-duration loop and multi-clip fill (`LoopUntilMs` + `FillUrls`, stacks on `#5336`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:135-153,503-504,555-591`, `ConditioningControlPanel/Resources/web/player/player.js:406-411,607-635` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:36-63` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~220 | Yes (panic/close: intercepts `ended` & extends guillotine `SafetyDeadline`) |
| feat-video | Browser-engine blurred background fill (`VideoBlurredBackgroundEnabled`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:166`, `ConditioningControlPanel/Resources/web/player/index.html:15`, `ConditioningControlPanel/Resources/web/player/player.js:387` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:52-60` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~110 | No |
| feat-video | Wire `<pv:EffectPreview Scene="mandatoryvideo"/>` into `VideoFeatureControl` side card (Part 2/2, stacks on Part 1/2 + `#5801`) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:480-490`, `ConditioningControlPanel/Features/VideoFeatureControl.xaml.cs:594-608` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:358-371`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs:156-183` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml.cs`, `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs` | ~60 | No |
| feat-video | Upgrade `VideoFeatureControl` to Readable Rows (`RowLabel`/`RowValue`/`RowHue`) and `OptionSection` groups (Part 2/2) | `ConditioningControlPanel/Features/VideoFeatureControl.xaml:10,15,76-400` | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml:24-348`, `CCP.Avalonia/Controls/Rows/{RowHue,RowLabel,RowValue,OptionEmblem}.cs` *(controls already in Avalonia)* | `CCP.Avalonia/Views/Features/VideoFeatureControl.axaml`, `Tests/CCP.Avalonia.Tests/VideoFeatureCompletionTests.cs` | ~180 | No |
| rt-engine-fetch | Gate `LinuxRaceHost.TryLaunch` on `RaceEngineFetcher.IsInstalled` (receipt, licences, symlinks) | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-86` (`origin/main`); `docs/avalonia-linux-install.html:27-31,50-52` (`agy/base` only) | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:34-41`; `CCP.Core/Services/Race/RaceEngineFetcher.cs:22-31` | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `Tests/CCP.Avalonia.Tests/LinuxRaceHostTests.cs` | 70 | Yes (trust boundary: refuses unverified/symlinked/licence-missing engine binary) |
| rt-engine-fetch | Cancel engine fetch on app exit, sweep orphaned `.fetch-*` dirs, and map `UnauthorizedAccessException`/`PlatformNotSupportedException` | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:145-150` (`origin/main`); `docs/avalonia-linux-install.html:27-31` (`agy/base` only) | `CCP.Core/Services/Race/RaceEngineFetcher.cs:54-55,117-128`; `CCP.Avalonia/Platform/RaceEngineDownload.cs:51-53,64-68`; `CCP.Avalonia/App.axaml.cs:2097-2100`; `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs:64-65` | `CCP.Core/Services/Race/RaceEngineFetcher.cs`, `CCP.Avalonia/Platform/RaceEngineDownload.cs`, `CCP.Avalonia/App.axaml.cs`, `CCP.Avalonia/Views/Games/GameWindow.FirstRace.cs`, `Tests/CCP.Core.Tests/RaceEngineFetcherTests.cs`, `Tests/CCP.Avalonia.Tests/RaceEngineDownloadTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.FirstRace.cs` | 85 | Yes (cache symlink confinement on `.fetch-*` sweep + deterministic exit cancellation) |
| rt-engine-fetch | Wire `rt-engine-check.sh` sandbox probe into `LinuxRaceHost.TryLaunch` with panic/watchdog cancellation (sequence after TAKEN `#5128`; cross-row `rt-linux-packaging`/`rt-linux-host`) | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:82-120` (`origin/main`); `docs/avalonia-linux-install.html:38-49` (`agy/base` only) | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs:36-53`; `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:55`; `CCP.Avalonia/Platform/PanicWatchdog.cs:134-135` | `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs`, `CCP.Avalonia/Platform/PanicWatchdog.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.LinuxRace.cs` | 120 | Yes (sandbox policy gate + panic/watchdog kill of probe process tree) |
| shell-clickthrough-overlays | Fix `X11Overlay.RestackXid` ignoring `detail` (`Below` sent as `Above`) | `ConditioningControlPanel/Chaos/ChaosTunnelService.cs:435-444,513-535`; `Services/Notifications/OverlayService.cs:3553-3559` | `CCP.Avalonia/Platform/X11Overlay.cs:802,825,858,863-895` | `CCP.Avalonia/Platform/X11Overlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayBackendDispatchTests.cs` | ~35 | No |
| shell-clickthrough-overlays | Use pre-`Show()` `SetClickThrough` + `SetOverrideRedirect` for `PinkFilterOverlay` (`TintOverlayWindow`) and `PinkRushHost` | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:1588-1652` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:226-245,365-384`; `Views/Overlays/TintOverlayWindow.cs:64-86`; `Views/Windows/PinkRushHost.cs:127-134` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `CCP.Avalonia/Views/Overlays/TintOverlayWindow.cs`, `CCP.Avalonia/Views/Windows/PinkRushHost.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~75 | Yes |
| shell-clickthrough-overlays | Enforce physical-pixel bounds and `ScalingChanged` restore on Windows mixed-DPI overlays (`Win32Overlay`) (consolidates `chaos-flash-overlay` Win32 `PlacePhysical` + 4-try `ScalingChanged` cap) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:3113-3136,3169-3210`; `Services/Compositor/CompositorHostWindow.cs:113-150`; `LayeredCompositorHost.cs:111,138` | `CCP.Avalonia/Platform/Win32Overlay.cs:74-77,235-241`; `Platform/X11Overlay.cs:346-357` | `CCP.Avalonia/Platform/Win32Overlay.cs`, `CCP.Avalonia/Platform/X11Overlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~90 | No |
| shell-clickthrough-overlays | Refuse `SpeakCueOverlay` and `TakeoverAnnouncerOverlay` when X11 has no compositor (`!X11Overlay.IsCompositing`) | `ConditioningControlPanel/Overlays/SpeakCueOverlay.cs:79-81`; `Overlays/TakeoverAnnouncerOverlay.cs:140-142` | `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs:43-45`; `Views/Overlays/TakeoverAnnouncerOverlay.cs:93-105` | `CCP.Avalonia/Views/Overlays/SpeakCueOverlay.cs`, `CCP.Avalonia/Views/Overlays/TakeoverAnnouncerOverlay.cs`, `Tests/CCP.Avalonia.Tests/SpeakCueOverlayTests.cs`, `Tests/CCP.Avalonia.Tests/TakeoverTests.cs` | ~45 | Yes |
| shell-clickthrough-overlays | Pin Deeper enhancement overlay bands above playing mandatory video (`DeeperOverlayBandActive`) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:64-95,3282,3459-3467`; `Services/Deeper/IActionDispatcher.cs:402,420` | `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs:35-47`; `Views/Overlays/PinkFilterOverlay.cs:247,267-277`; `Platform/Deeper/BrowserEnhancementRuntime.cs:24-36,141-170` | `CCP.Avalonia/Views/Overlays/SharedOverlayHost.cs`, `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs`, `Tests/CCP.Avalonia.Tests/DeeperOverlayBandZOrderTests.cs` | ~110 | No |
| shell-clickthrough-overlays | Notify `DisplayChangeCoordinator` on `Screens.Changed` (`"display-settings"`) | `ConditioningControlPanel/App.xaml.cs:945-951,1862,5917` | `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs:33-46` | `CCP.Avalonia/Views/Windows/MainShellWindow.WindowChrome.cs`, `Tests/CCP.Avalonia.Tests/WindowChromeLifecycleTests.cs` | ~40 | No |
| shell-clickthrough-overlays | Refresh live `PinkFilterOverlay` on `SettingsService.CurrentReplaced` (cloud restore / settings reset) | `ConditioningControlPanel/Services/Notifications/OverlayService.cs:181,194-207` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs:396-410`; `Views/Controls/AppSettings/AccountSettingsSection.axaml.cs:588-589` | `CCP.Avalonia/Views/Overlays/PinkFilterOverlay.cs`, `Tests/CCP.Avalonia.Tests/OverlayPerMonitorBoundsTests.cs` | ~55 | No |
| shell-just-drop | Rent `Topmost`, toggle `CanResize`, call `Activate()`, and ellipsis-trim title in Just Drop `HostOwnedFullscreen` | `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:131`; `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:622,656,707-713,732,744,753,762,765,778` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:164-205,250-286` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`, `Tests/CCP.Avalonia.Tests/JustDropWindowTests.cs` | ~65 | No |
| shell-just-drop | Isolate Just Drop persistent browser profile on Linux (WebKitGTK/WPE) via `WebHost.PersistentUserDataFolder` | `ConditioningControlPanel/Services/JustDrop/JustDropHostService.cs:125`; `ConditioningControlPanel/Services/JustDrop/JustDropService.cs:29-31` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs:141`; `CCP.Avalonia/Views/Controls/WebHost.axaml.cs:93-122` | `CCP.Avalonia/Views/Games/GameWindow.JustDrop.cs`, `Tests/CCP.Avalonia.Tests/JustDropBrowserOptionsTests.cs` | ~40 | No |
| shell-just-drop | Guard `JustDropOwner` on `BuildingHiddenForBoot`, run immediate repair when owner is down, and add element visibility bounce to `ResyncRenderVisibility` | `ConditioningControlPanel/Chaos/ChaosWebViewHost.cs:980-985,1159-1202` | `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs:33-57`; `CCP.Avalonia/Platform/NativeWindowOwner.cs:90-103` | `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs`, `CCP.Avalonia/Platform/NativeWindowOwner.cs`, `Tests/CCP.Avalonia.Tests/JustDropOwnerTests.cs` | ~95 | No |
| shell-play-tab | Persist Breakout non-audio `room-option` settings & niche list via `BackRoomWire.ApplyRoomOption` | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:64-91,123-150,440-445`; `Services/BackRoom/BackRoomBridge.cs:240-244,262-321` | `CCP.Core/Services/BackRoom/BackRoomWire.cs:7-30`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:278-298` | `CCP.Core/Services/BackRoom/BackRoomWire.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `Tests/CCP.Core.Tests/BackRoomWireTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutAudio.cs` | ~115 | No |
| shell-play-tab | Handle Breakout spoken subliminal words (`word.speak` / `word.stop` -> `word-ack`, recorded clips only) | `ConditioningControlPanel/Services/BackRoom/BackRoomVoice.cs:41-192,256-267,352-369`; `Services/BackRoom/BackRoomBridge.cs:218-224,521-547`; `Services/BackRoom/BackRoomHostService.cs:189-190,231,431` | `CCP.Avalonia/Views/Games/GameWindow.cs:315,500-578`; `CCP.Avalonia/Views/Games/GameWindow.BreakoutPanic.cs:24-26`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:22` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.BreakoutVoice.cs`, `CCP.Avalonia/Views/Games/GameWindow.BreakoutPanic.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BreakoutVoice.cs` | ~190 | Yes |
| shell-play-tab | Send `bubbleSkin` in Breakout `init`/`settings` frames and push live on `WornLooks.Changed` | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:691,697-698,712` | `CCP.Avalonia/Views/Games/GameWindow.cs:611-631`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:256-267,312-355` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs` | ~65 | No |
| shell-play-tab | Push live `sp` & `UnifiedId` access updates, note `station-open` in `FeatureDayLog`, and award Breakout picture FX Flash XP | `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:435,793,799-800`; `Services/BackRoom/BackRoomBridge.cs:186-192`; `Services/BackRoom/BackRoomFxServices.cs:33,39-43` | `CCP.Avalonia/Views/Games/GameWindow.cs:500-578`; `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs:232-254`; `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs:33-37` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `CCP.Avalonia/Views/Games/GameWindow.Breakout.cs`, `CCP.Avalonia/Views/Games/GameWindow.BackRoomRain.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.Breakout.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.BackRoomRain.cs` | ~105 | No |
| shell-she-listening | Guard SldSL_MicSensitivity seeding during RefreshSheListeningTab and paint 0% readout | `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:308-324,417-426`; `ConditioningControlPanel/Views/Tabs/SheListeningTabView.xaml.cs:111-114` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:90-100`; `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs:86-96` | `CCP.Avalonia/Views/Tabs/SheListeningTabView.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`, `Tests/CCP.Avalonia.Tests/SheListeningTests.cs` | 45 | No |
| shell-she-listening | Sync BambiTakeoverTab voice checkbox on RevokeMicConsent and refresh SheListeningGate in RefreshSheListeningTab | `ConditioningControlPanel/MainWindow/MainWindow.SheListening.cs:288-295,334` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs:81-109,268-279` | `CCP.Avalonia/Views/Windows/MainShellWindow.SheListening.cs`, `Tests/CCP.Avalonia.Tests/SheListeningTests.cs` | 45 | No |
| shell-she-listening | Reconcile voice input modes when Takeover starts | `ConditioningControlPanel/Services/AutonomyService.cs:512` | `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs:93-99` | `CCP.Avalonia/Views/Windows/MainShellWindow.Autonomy.cs`, `Tests/CCP.Avalonia.Tests/VoiceCommandsTests.cs` | 40 | No |
| shell-video-playback | Fix strict-video Lockdown Escape bypass, fall-open conflict, and Possession tripwire (`NotifyEscapeAttempt`) | `ConditioningControlPanel/Services/Video/VideoService.cs:5657-5696`, `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:828-858` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:268-276,310-317`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:640-656` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoOverlayTests.cs` | ~95 | Yes (Lockdown / strict Escape / Panic fall-open boundary) |
| shell-video-playback | Complete off-thread UI-wedge rescue ladder (Rung 1 bounded stop, Rung 2 retire, post-wedge cleanup/re-arm, pre-roll/teardown gating, and browser-session disarm) | `ConditioningControlPanel/Services/Video/VideoService.cs:3255-3260,3542-3550,7514-7750`, `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:229-235,254-255,433-434` | `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs:12-77`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:327-328,371-384,671-679,1479-1484` | `CCP.Avalonia/Platform/VideoWedgeWatchdog.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/VideoWedgeWatchdogTests.cs` | ~220 | Yes (strict close veto stand-down, UI-freeze lockout rescue, off-thread native teardown) |
| shell-video-playback | Enforce `VideoWedgeLadder.MaxRetiresPerSession` (4) circuit breaker in `LibVlcAudio.Retire` and `ReplaceVideoEngine` | `ConditioningControlPanel/Services/Video/VideoService.cs:1131-1196` | `CCP.Core/Services/Video/VideoWedgeLadder.cs:15,42-51`, `CCP.Avalonia/Platform/LibVlcAudio.cs:76-98`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:286-312` | `CCP.Avalonia/Platform/LibVlcAudio.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoTeardownTests.cs` | ~90 | No |
| shell-video-playback | Fix `VlcFrameSink` display-aspect geometry for 90°/270° rotated (transposed) videos and SAR/size guards (`#786`) | `ConditioningControlPanel/Services/Video/VideoService.cs:3953-3965,4243-4259,4877-4929` | `CCP.Core/Services/Video/VideoRenderMath.cs:25-38,65-72`, `CCP.Avalonia/Platform/VlcFrameSink.cs:54-86` | `CCP.Avalonia/Platform/VlcFrameSink.cs`, `Tests/CCP.Avalonia.Tests/VlcFrameSinkTests.cs` | ~100 | No |
| shell-video-playback | Browser-engine `playedMs` watch credit/cap, `CarryMaxLenCap` & duck retention on browser-to-LibVLC fallback, and single-seek on `meta` | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:370-463,511-552,648`, `ConditioningControlPanel/Services/Video/VideoService.cs:7171` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:170-174`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:102-109,175-181`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:108-126,1483,1593` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~140 | Yes (audio duck ref balance across browser-to-LibVLC fallback handoff) |
| shell-video-playback | Browser-engine `meta` video dimensions (`videoWidth`/`videoHeight`) and contain-fit `BrowserVideoAspect` rect for Deeper gaze rules (`#874`) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:49,77,486-491`, `ConditioningControlPanel/Services/Deeper/VideoServiceTimeSource.cs:180-220` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:166`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:55,107-109`, `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs:64-71`, `CCP.Core/Services/Video/VideoRenderMath.cs:45-58` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoEnhancement.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~110 | No |
| shell-video-playback | Browser-engine Gentle Visuals (`PlaybackRate` + `FadeInMs`) so gentle-visual clips stay on the browser engine | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:172,175,630`, `ConditioningControlPanel/Resources/web/player/player.js:419,954-976` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:60-78,148-190`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33,52-60` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~120 | No |
| shell-video-playback | Browser-engine in-page attention targets — DOM target renderer, click/gaze-move messages, and pause freeze (Part 1/2) | `ConditioningControlPanel/Resources/web/player/player.js:719-907,914,922`, `ConditioningControlPanel/Services/Video/Browser/BrowserVideoEngine.cs:703-716` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs:148-190` | `CCP.Avalonia/Platform/BrowserVideoSurface.cs`, `Tests/CCP.Avalonia.Tests/BrowserVideoScript.test.mjs` | ~220 | No |
| shell-video-playback | Wire `MandatoryVideoOverlay` browser attention targets, Focus Gaze bounds, and allow attention clips in browser engine (Part 2/2) | `ConditioningControlPanel/Services/Video/VideoService.Browser.cs:238,756-800`, `ConditioningControlPanel/Services/Video/AttentionTargets.cs:538-644` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs:33,79-130`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:212,369,486,1119-1211` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.Browser.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoBrowserTests.cs` | ~200 | No |
| shell-video-playback | Wire `CoreEngine.Video` events (`VideoAboutToStart`, `VideoStarted`, `VideoEnded`) into `BarkHead.WireSources` | `ConditioningControlPanel/Services/Companion/BarkService.cs:690-699` | `CCP.Avalonia/Platform/BarkHead.cs:57-130,177`, `CCP.Core/Services/EmiDesk/EmiBarkBridge.cs:84-86`, `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:108-120` | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` | ~55 | No |
| shell-video-playback | Emit `VideoWatchCredited` telemetry on mandatory & floating video teardown (primary & floating) | `ConditioningControlPanel/Services/Video/VideoService.cs:28-36,516,7791-7798`, `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:748-767`, `ConditioningControlPanel/Services/Chaos/DtrhHostService.cs:945,971-976` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs:882-899`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:1593-1595`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:381-390` | `CCP.Core/Services/Video/MandatoryVideoScheduler.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs`, `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Core.Tests/MandatoryVideoSchedulerTests.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~110 | No |
| shell-video-playback | Honor `ExternalMuted` in floating instances (`ApplyInstanceVolume` / `InstanceAudioOff`, stacks on `#5257`) | `ConditioningControlPanel/Services/Video/VideoService.FloatingInstances.cs:406-414`, `ConditioningControlPanel/Services/Video/VideoService.cs:1659-1676` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs:298-309` | `CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.FloatingInstances.cs`, `Tests/CCP.Avalonia.Tests/MandatoryVideoFloatingHostTests.cs` | ~45 | No |
| theme-inputs | ComboBox empty popup minimum height and owner-aligned row content | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:147-149,168-171` | `CCP.Avalonia/Theme/Styles.xaml:1065-1066,1153-1161` | `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputComboChromeTests.cs` | 65 | No |
| theme-inputs | ComboBox dropdown Slide animation via `InputPopupFx` | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:122-126` (see `App.xaml.cs:1518-1532` Win32 caveat) | `CCP.Avalonia/Controls/InputPopupFx.cs:21,52-66`; `CCP.Avalonia/Theme/Styles.xaml:1149-1155` | `CCP.Avalonia/Controls/InputPopupFx.cs`, `CCP.Avalonia/Theme/Styles.xaml`, `Tests/CCP.Avalonia.Tests/InputPopupFadeTests.cs` | 110 | Yes |
| theme-inputs | Implicit `MenuItem` top-level roles (`TopLevelItem` / `TopLevelHeader`) and dropdown shell | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:543-612` | `CCP.Avalonia/Theme/InputMenus.axaml:1-40` | `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs` | 115 | No |
| theme-inputs | Implicit `MenuItem` `SubmenuHeader` chevron, open highlight, popup offsets/shell, gesture text, and menu-bar checked rows | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:486,501-529,615-673` | `CCP.Avalonia/Theme/InputMenus.axaml:11-40` | `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuItemThemeTests.cs` | 135 | No |
| theme-inputs | Implicit `MenuFlyoutPresenter` house surface and flyout `MenuItem`/`Separator` chrome (TextBox Cut/Copy/Paste & `MenuFlyout`) | `ConditioningControlPanel/Resources/Theme/Inputs.xaml:445-538,699-713` | `CCP.Avalonia/App.axaml:67-75`; `CCP.Avalonia/Theme/Styles.xaml:828-850`; `CCP.Avalonia/Theme/InputMenus.axaml:11-39` | `CCP.Avalonia/Theme/Styles.xaml`, `CCP.Avalonia/App.axaml`, `CCP.Avalonia/Theme/InputMenus.axaml`, `Tests/CCP.Avalonia.Tests/InputMenuThemeTests.cs` | 110 | No |
| theme-inputs | Deeper Editor `File` menu entry/popup (`EditorMenuItem`) and `TimelineCtxMenu` rows & submenu shells (`TimelineCtxMenuItem`) | `ConditioningControlPanel/Views/Deeper/DeeperEditorWindow.xaml:112-261,475-488` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml:118-140,155-164,556-589` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml`, `Tests/CCP.Avalonia.Tests/DeeperEditorMenuChromeTests.cs` | 150 | No |
| theme-inputs | Suppress implicit `InputListBoxItemTheme` pink selection/padding halo on `ProgramsTabView.ProgramLibraryList` cards | `ConditioningControlPanel/Views/Tabs/ProgramsTabView.xaml:88-104` | `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml:131-148` | `CCP.Avalonia/Views/Tabs/ProgramsTabView.axaml`, `Tests/CCP.Avalonia.Tests/ProgramsBrowseTests.cs` | 55 | No |
| views-settings-emidesk | Wire `book:open`, `packs`, and `assets` offer effects in `EmiOffers` | `ConditioningControlPanel/Services/EmiDesk/EmiOffers.cs:64-65,78-81,195-245,288-292,303-304,324-340,380-413`; `ConditioningControlPanel/Services/EmiDesk/EmiBook.cs:45,88` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs:10-47`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.axaml.cs:1561,1578`; `CCP.Core/Services/DiscordLinks.cs:14` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiOffers.cs`, `Tests/CCP.Avalonia.Tests/EmiOffersTests.cs` | ~130 | No |
| views-settings-emidesk | Ask lifecycle parity: `_parked`/`ReleaseParked`, `AskKillMoments` + `MomentFired`, and `PollGlass`/`MaybeLandWrong`/`SpeakLine` mutual exclusion | `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:77-81,99,267-272,509-517,787,835,849-856,872-887,933`; `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:61,667,715-720,749-769`; `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:262-263,485` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs:39-77`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:59-149`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs:10-27`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs:112-115,170-175` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Glass.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs` | ~240 | Yes (panic / lockdown) |
| views-settings-emidesk | Ask chip row parity (`MakeChip` styling, clamped row below bubble, tunnel `Escape`) and unify legacy `RainOffer` onto single bubble host (fixes `_bubbleCanvas` wipe bug) | `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:42,64,95-96,235-258,396-412,643-758,858-870`; `ConditioningControlPanel/Windows/EmiDesk/EmiDeskWindow.Glass.cs:416-418,473-478` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs:24-28,88-101,140-260`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs:1-92`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Rain.cs:45-62,103,134-156` | `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Bubble.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.Rain.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskWindow.RainOffer.cs`, `Tests/CCP.Avalonia.Tests/EmiRainReviewTests.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs` | ~240 | Yes (panic / close) |
| views-settings-emidesk | Settings/service wiring: `RingPicker.Rebuild()` on `CurrentReplaced`, `BarkSpoken` voice hold, `FlushEmiDeskOnExit` chord disarm + timer stop, `minimizedToTray` & `bedtimeBroken` | `ConditioningControlPanel/Views/Controls/AppSettings/EmiDeskSettingsSection.xaml.cs:83`; `ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:397-411,1933-1944,2098,2111-2133`; `ConditioningControlPanel/MainWindow/MainWindow.WindowChrome.cs:366` | `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs:70-93`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs:103-118,317-323`; `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs:35-64`; `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs:301`; `CCP.Avalonia/App.axaml.cs:2071-2076` | `CCP.Avalonia/Views/Controls/AppSettings/EmiDeskSettingsSection.axaml.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.Speech.cs`, `CCP.Avalonia/Views/Windows/EmiDesk/EmiDeskService.AppMoments.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.Tray.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSettingsSpeechTests.cs`, `Tests/CCP.Avalonia.Tests/EmiDeskSummonBeatsTests.cs` | ~170 | Yes (close / shutdown teardown) |
| views-tab-friends | Port 7.4 collapsible "What happened" feed fold, preview clear, and mark-all-read on open | `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:16-112`; `Controls/Friends/FriendsDrawer.Folds.cs:25-201,217-221`; `Controls/Friends/FriendsDrawer.Feed.cs:137-248` | `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs:99-169`; `CCP.Core/Services/Friends/FriendsFeedRules.cs:15-25` | `CCP.Core/Services/Friends/FriendsFold.cs`, `CCP.Core/Services/Friends/FriendsFeedRules.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Feed.cs`, `Tests/CCP.Avalonia.Tests/FriendsDrawerTests.cs`, `Tests/CCP.Avalonia.Tests/FriendsFoldFeedTests.cs` | ~265 | No |
| views-tab-friends | Port 7.4 collapsible Leash fold in popup drawer with summary, unseen badge, and live-offer auto-open | `ConditioningControlPanel/Controls/Friends/FriendsFold.cs:132-188`; `Controls/Friends/FriendsDrawer.Folds.cs:204-302`; `Controls/Friends/FriendsDrawer.cs:395-397` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:122-123,337`; `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs:19-120` | `CCP.Core/Services/Friends/FriendsFold.cs`, `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.Folds.cs`, `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`, `Tests/CCP.Avalonia.Tests/FriendsFoldLeashTests.cs` | ~225 | No |
| views-tab-friends | Match WPF Add-friend `_codeBox` styling/MaxLength and Remove/Block `ConfirmStrip` ink contrast & spacing | `ConditioningControlPanel/Controls/Friends/FriendsDrawer.cs:1012-1026`; `Controls/Friends/FriendsDrawer.Blocked.cs:82-124` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs:134-135,489-505` | `CCP.Avalonia/Views/Controls/FriendsDrawer.cs`, `Tests/CCP.Avalonia.Tests/FriendsDrawerFinishTests.cs` | ~45 | No |
| views-tab-studio | Readable Rows Reach on Studio rack: `DoorLabel` control, `RowFonts.DoorSize`, and `MinHeight="38"` wrapping rows | `ConditioningControlPanel/Controls/Rows/DoorLabel.cs:24-85`; `Controls/Rows/RowHue.cs:116`; `Views/Tabs/StudioTabView.xaml:76-88`; `Views/Tabs/StudioTabView.xaml.cs:833-838,988-994` | `CCP.Avalonia/Controls/Rows/RowHue.cs:97-112` (`DoorLabel.cs` absent); `CCP.Avalonia/Views/Tabs/StudioTabView.axaml:53`; `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:903-907,1032-1041` | `CCP.Avalonia/Controls/Rows/DoorLabel.cs`, `CCP.Avalonia/Controls/Rows/RowHue.cs`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/StudioRackDoorLabelTests.cs` | ~165 | No |
| views-tab-studio | Studio rack chrome accent reads `AmbientFxCanvas.Env.GlowColor` (`FxGlowColor`) instead of `CoreMods.GetFilterColorRgb()` | `ConditioningControlPanel/Views/Tabs/StudioTabView.xaml.cs:230-233`; `Services/FxTheme.cs:44` | `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:204-220`; `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1526-1548` | `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `Tests/CCP.Avalonia.Tests/StudioRackWireTests.cs` | ~55 | No |
| views-tab-studio | Stop Haptics 1 Hz live-status timer and toy pattern preview when leaving Studio (effective visibility parity) | `ConditioningControlPanel/Views/Tabs/StudioTabView.Haptics.cs:40-47`; `MainWindow/MainWindow.TabNavigation.cs:393,398` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:191-195`; `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs:233-236`; `CCP.Avalonia/Views/Tabs/HapticsTabView.axaml.cs:42`; `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs:171-187` | `CCP.Avalonia/Views/Tabs/StudioTabView.Haptics.cs`, `CCP.Avalonia/Views/Tabs/StudioTabView.axaml.cs`, `CCP.Avalonia/Views/Tabs/HapticsTabView.Dials.cs`, `Tests/CCP.Avalonia.Tests/HapticsHeadTests.cs` | ~75 | No |
| win-tutorial-overlay | Waiting-for-window card presentation, step-entry trigger cleanup, and `OnWindowLoadedEvent` guard | `ConditioningControlPanel/Windows/TutorialOverlay.xaml.cs:306-338, 451-488` | `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs:272-327`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs:333-355`; `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs:25-33` | `CCP.Avalonia/Views/Windows/TutorialOverlay.axaml.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.Stage.cs`, `CCP.Avalonia/Views/Windows/TutorialOverlay.Advance.cs`, `Tests/CCP.Avalonia.Tests/TutorialStageTests.cs` | 95 | No |
| win-tutorial-overlay | Wire `TutorialCompleted` bark source in `BarkHead` | `ConditioningControlPanel/Services/Companion/BarkService.cs:939-941` | `CCP.Avalonia/Platform/BarkHead.cs:57-130` | `CCP.Avalonia/Platform/BarkHead.cs`, `Tests/CCP.Avalonia.Tests/CompanionBarkHeadTests.cs` | 35 | No |
| win-tutorial-overlay | Wire Deeper editor save (`FileSaved`) to `not_a_video_editor` and `mad_scientist` achievements | `ConditioningControlPanel/Services/GamificationBridge.cs:79, 441-469` | `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs:2780-2781`; `CCP.Core/Services/Progression/AchievementEngine.cs:272-305` | `CCP.Core/Services/Progression/AchievementEngine.cs`, `CCP.Avalonia/Views/Deeper/DeeperEditorWindow.axaml.cs`, `Tests/CCP.Core.Tests/AchievementEngineTests.cs` | 45 | No |
