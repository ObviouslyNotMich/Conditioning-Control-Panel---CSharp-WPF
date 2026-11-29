// PORTED from ConditioningControlPanel/Services/BubbleService.cs:62-72, 702-835:
// Companion "I'll pop this one for you" easter egg for lingering ambient effect bubbles.
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.AvatarTube;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Overlays;

internal static partial class BubbleOverlay
{
    internal const double AvatarEggAgeMs = 4000;
    internal const int AvatarEggChancePct = 10;
    internal const double AvatarEggCooldownSec = 60;
    internal const int AvatarEggPostPopDelayMs = 2500;

    private static bool _avatarEggActive;
    private static DateTime _avatarEggCooldownUntil = DateTime.MinValue;
    private static CancellationTokenSource? _eggCts;
    private static AvatarTubeWindow? _eggAvatar;
    private static Task? _eggTask;

    internal static bool IsAvatarEggActive => _avatarEggActive;
    internal static DateTime AvatarEggCooldownUntil { get => _avatarEggCooldownUntil; set => _avatarEggCooldownUntil = value; }
    internal static Task? AvatarEggTask => _eggTask;

    // Test seams (production defaults; tests restore in finally).
    internal static Func<AvatarTubeWindow?> AvatarEggTubeProvider = () => AvatarTubeWindow.Live;
    internal static Func<int, int> AvatarEggRoll = DefaultEggRoll;
    internal static Func<int, CancellationToken, Task> AvatarEggDelay = (ms, ct) => Task.Delay(ms, ct);
    internal static Func<bool> AvatarEggVideoPlaying = () => CoreEngine.Video?.IsPlaying == true;
    internal static Func<string, (string Text, string? Audio)?> AvatarEggPickLine = rule => BarkHead.Engine?.PickVoiceLine(rule);
    internal static Func<string, double?> AvatarEggAudioDurationMs = ProbeEggAudioDurationMs;
    private static int DefaultEggRoll(int max) => Field.Random.Next(max);

    /// <summary>#628: never claim fullscreen-takeover payloads ("video"/"htlink"); benign ambient payloads
    /// and null/empty ids are claimable.</summary>
    internal static bool IsEggClaimableEffect(string? effectKindId) => effectKindId is not ("video" or "htlink");

    /// <summary>WPF BubbleService.cs:710: per-step scan; latches the 10% roll once at the 4s crossing.</summary>
    internal static void TryTriggerAvatarBubbleEgg()
    {
        if (_avatarEggActive || _chaosPopped != null) return;   // ambient pop-game only
        var s = CoreSettings.Current;
        if (!s.BubbleAvatarEggEnabled || !s.BubbleTriggersEnabled || AvatarEggVideoPlaying()) return;
        var now = Field.Clock();
        if (now < _avatarEggCooldownUntil) return;
        var avatar = AvatarEggTubeProvider();
        if (avatar?.CanPerformBubbleEgg != true) return;

        for (int i = Field.Bubbles.Count - 1; i >= 0; i--)
        {
            var b = Field.Bubbles[i];
            if (b.RolledForEgg || !b.IsAmbientEffectBubble || b.AgeMs(now) <= AvatarEggAgeMs) continue;
            if (!IsEggClaimableEffect(b.EffectKindId)) continue;
            b.RolledForEgg = true;
            if (AvatarEggRoll(100) < AvatarEggChancePct)
            {
                _avatarEggActive = true;
                _eggTask = RunAvatarBubbleEggAsync(b, avatar);
                break;
            }
        }
    }

    /// <summary>WPF BubbleService.cs:743: claim -> glide beside -> narrate -> pop 1.5x -> settle -> return home.</summary>
    private static async Task RunAvatarBubbleEggAsync(AmbientBubble bubble, AvatarTubeWindow avatar)
    {
        var cts = new CancellationTokenSource();
        _eggCts = cts;
        _eggAvatar = avatar;
        var ct = cts.Token;
        bubble.ClaimForAvatar();
        try
        {
            var center = CenterPx(bubble);
            var radiusPx = bubble.Size / 2.0 * ScaleFor(bubble);
            await avatar.GlideToBubbleAsync(new PixelPoint((int)Math.Round(center.X), (int)Math.Round(center.Y)), radiusPx, ct);
            if (ct.IsCancellationRequested || !Field.Bubbles.Contains(bubble) || bubble.Popping) return;

            var line = PickEggVoiceLine(bubble.EffectKindId);
            avatar.GigglePriority(line.Text, playSound: line.Audio != null, aiGenerated: false,
                phraseAudioPath: line.Audio, barkVoice: line.Audio != null, mood: "playful");
            await AvatarEggDelay(EstimateEggSpeechMs(line.Text, line.Audio), ct);
            if (ct.IsCancellationRequested || !Field.Bubbles.Contains(bubble) || bubble.Popping) return;

            PopByAvatar(bubble, 1.5f);
            RequestFrame();
            await AvatarEggDelay(AvatarEggPostPopDelayMs, ct);
        }
        catch (OperationCanceledException) { /* swallow: egg cancelled */ }
        catch (Exception ex) { Log.Debug("Avatar bubble egg failed: {E}", ex.Message); }
        finally
        {
            bubble.ReleaseAvatarClaim();
            if (ReferenceEquals(_eggCts, cts))
            {
                try { await avatar.ReturnFromBubbleAsync(CancellationToken.None); }
                catch (Exception ex) { Log.Debug("Avatar bubble egg return failed: {E}", ex.Message); }
                if (ReferenceEquals(_eggCts, cts)) { _eggCts = null; _avatarEggActive = false; _eggAvatar = null; }
            }
            _avatarEggCooldownUntil = Field.Clock() + TimeSpan.FromSeconds(AvatarEggCooldownSec);
            cts.Dispose();
        }
    }

    /// <summary>WPF BubbleService.cs:792: cancel any in-flight egg, release claims, and snap tube home.</summary>
    internal static void CancelAvatarEgg()
    {
        var cts = _eggCts;
        _eggCts = null;
        try { cts?.Cancel(); } catch (Exception ex) { Diag.Swallowed(ex); }
        foreach (var b in Field.Bubbles) if (b.ClaimedByAvatar) b.ReleaseAvatarClaim();
        try { _eggAvatar?.StopPossessionMove(); } catch (Exception ex) { Diag.Swallowed(ex); }
        _eggAvatar = null;
        _avatarEggActive = false;
    }

    /// <summary>WPF BubbleService.cs:801: variant id -> mod-themed voiceline, generic fallback, then localized text.</summary>
    internal static (string Text, string? Audio) PickEggVoiceLine(string? variantId)
    {
        string rule = variantId switch
        {
            "flash" => "egg_avatar_pop_flash",
            "subliminal" => "egg_avatar_pop_subliminal",
            "pink" => "egg_avatar_pop_pink",
            "spiral" => "egg_avatar_pop_spiral",
            "braindrain" => "egg_avatar_pop_braindrain",
            "video" => "egg_avatar_pop_video",
            "htlink" => "egg_avatar_pop_gifrain",
            "glitch" => "egg_avatar_pop_glitch",
            _ => "egg_avatar_pop_generic",
        };
        var pick = AvatarEggPickLine(rule) ?? AvatarEggPickLine("egg_avatar_pop_generic");
        return pick.HasValue ? (pick.Value.Text, pick.Value.Audio) : (Loc.Get("egg_avatar_pop_fallback"), null);
    }

    /// <summary>WPF BubbleService.cs:822: real clip length + 900 ms (clamped 1.5-6 s), else text reading speed.</summary>
    internal static int EstimateEggSpeechMs(string? text, string? audioPath)
    {
        try
        {
            if (audioPath != null && File.Exists(audioPath) && AvatarEggAudioDurationMs(audioPath) is { } ms and > 0)
                return (int)Math.Clamp(ms + 900, 1500, 6000);
        }
        catch (Exception ex) { Diag.Swallowed(ex); }
        return (int)Math.Clamp((text?.Length ?? 0) * 55 + 600, 1500, 4500);
    }

    private static double? ProbeEggAudioDurationMs(string audioPath)
    {
        if (!audioPath.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase)) return null;
        using var file = new NLayer.MpegFile(audioPath);
        return file.Duration.TotalMilliseconds;
    }
}
