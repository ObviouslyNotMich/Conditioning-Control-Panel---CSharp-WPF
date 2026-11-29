using System;
using System.Collections.Generic;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services.Flash;
using ConditioningControlPanel.Services.Prizes;
using ConditioningControlPanel.Services.Safety;
using SkiaSharp;

namespace ConditioningControlPanel.Avalonia.Controls.Preview.Scenes
{
    /// <summary>
    /// Flash Images in the live preview. Uses the shared Core flash physics (placement, corners,
    /// motion, pop exits and Shatter) with a compact Skia draw list matching WPF's FlashLayer
    /// (since FlashLayer lives only in the WPF head). Generated pictures only.
    /// </summary>
    public sealed class FlashPreviewScene : IPreviewScene
    {
        public static readonly string[] Watched =
        {
            nameof(AppSettings.FlashFrequency), nameof(AppSettings.SimultaneousImages),
            nameof(AppSettings.SimultaneousImagesRandom), nameof(AppSettings.SimultaneousImagesMin),
            nameof(AppSettings.HydraLimit), nameof(AppSettings.FlashClickable), nameof(AppSettings.FlashStayUntilPopped),
            nameof(AppSettings.CorruptionMode), nameof(AppSettings.HydraLinkedTiming), nameof(AppSettings.FlashShatterEnabled),
            nameof(AppSettings.FlashExitStyle), nameof(AppSettings.ImageScale), nameof(AppSettings.FlashOpacity),
            nameof(AppSettings.FadeDuration), nameof(AppSettings.FlashGlowEnabled), nameof(AppSettings.FlashRoundedCorners),
            nameof(AppSettings.FlashAvoidCenter), nameof(AppSettings.FlashCenterExclusionPercent),
            nameof(AppSettings.FlashMotionStyle), nameof(AppSettings.FlashDriftSpeed),
        };

        /// <summary>How long a picture stays when "Stay until popped" is off.</summary>
        public const double LifeSeconds = 2.6;
        /// <summary>A picture at Size 100 is this share of the slice's width.</summary>
        public const double SizeShare = 0.30;
        private const float GlowRadiusDip = 14f;
        private const double GlowOpacity = 0.85;
        private const int VirtualMonitorWidth = 1920;
        private const double RingSeconds = 2.2, RingFade = 0.4;
        private static readonly SKColor SparkPink = new(0xFF, 0x69, 0xB4);

        /// <summary>One rendered flash item (live card or leaving exit/shatter).</summary>
        public sealed class PreviewFlashItem : IDisposable
        {
            internal SKImage? Face;
            public float X, Y, W, H;
            public float PaddingPx;
            public float CornerRadiusPx;
            public double Opacity;
            internal bool HasGlow;
            internal SKColor GlowColor;
            internal float GlowSigmaPx;
            internal double GlowOpacity;
            public FlashMotionState? Motion;
            public FlashShatterState? Shatter;
            public FlashExitState? Exit;
            internal SKMaskFilter? BlurCache;
            internal float BlurCacheSigma = -1f;

            public void Dispose()
            {
                Face?.Dispose();
                Face = null;
                BlurCache?.Dispose();
                BlurCache = null;
            }
        }

        private sealed class Card
        {
            public PreviewFlashItem Item = null!;
            public double Born, Expire = double.PositiveInfinity, LeaveAt = -1, LeaveFrom, LeaveSecs;
            public bool Leaving => LeaveAt >= 0;
        }

        private readonly List<PreviewFlashItem> _items = new();
        private readonly List<Card> _cards = new();
        private readonly Func<AppSettings?> _settings;
        private readonly Func<MotionLevel> _level;
        private readonly Func<bool> _gentle;
        private readonly Func<string, bool> _owns;
        private readonly Random _rng;
        private readonly SKPaint _imagePaint = new() { IsAntialias = true };
        private readonly SKPaint _fillPaint = new() { IsAntialias = true };
        private readonly SKPaint _ringPaint = new()
        {
            IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2,
            PathEffect = SKPathEffect.CreateDash(new[] { 7f, 5f }, 0),
        };
        private readonly Random _probe = new(1);
        private static AppSettings? _defaults;

        private SKRect _screen, _visible, _band;
        private double _t, _next = 0.5, _ringUntil = -1, _ringStart = -1;
        private FlashExitStyle? _lastExit;
        private bool _disposed;

        public FlashPreviewScene(Func<AppSettings?>? settings = null, Func<MotionLevel>? level = null,
            Func<bool>? gentle = null, Func<string, bool>? owns = null, Random? rng = null)
        {
            _settings = settings ?? (() => CoreSettings.Current);
            _level = level ?? (() => AmbientFxCanvas.Env.Level);
            _gentle = gentle ?? (() => GentleVisuals.On);
            _owns = owns ?? PrizeGrants.IsGranted;
            _rng = rng ?? new Random();
        }

        public string[] Settings => Watched;

        /// <summary>Pictures on screen (fading ones included; popped ones leaving through exit/shatter are not).</summary>
        public int OnScreen => _cards.Count;
        public double Clock => _t;
        public SKRect SpawnBand => _band;
        internal IEnumerable<PreviewFlashItem> Items { get { foreach (var c in _cards) yield return c.Item; } }

        private AppSettings S => _settings() ?? (_defaults ??= new AppSettings());
        private bool OwnsV2 => _owns(PrizeGrants.FlashDriftBounce) || _owns(PrizeGrants.FlashPendulum);
        private float FieldBottom => Math.Max(_screen.Top + 1, _screen.Bottom - PreviewDesktop.TaskbarHeight);

        public void Layout(SKRect screen, SKRect visible)
        {
            _screen = screen;
            _visible = visible;
            float top = Math.Clamp(visible.Top, screen.Top, FieldBottom), bottom = Math.Clamp(visible.Bottom, screen.Top, FieldBottom);
            if (bottom - top < 160) { top = screen.Top; bottom = Math.Min(FieldBottom, screen.Top + 560); }
            _band = new SKRect(screen.Left, top, screen.Right, bottom);
        }

        public void Start() => _next = Math.Min(_next, _t + 0.15);

        public void Tick(double dt)
        {
            if (_disposed || dt <= 0) return;
            _t += dt;
            if (_t >= _next) { Burst(); _next = _t + Gap(); }

            var s = S;
            double max = Math.Clamp(s.FlashOpacity / 100.0, 0, 1), fade = FadeSeconds(s), rise = RiseSeconds(fade);
            for (int i = _cards.Count - 1; i >= 0; i--)
            {
                var c = _cards[i];
                if (!c.Leaving && _t >= c.Expire) { c.LeaveAt = _t; c.LeaveFrom = c.Item.Opacity; c.LeaveSecs = fade; }
                if (c.Leaving)
                {
                    double a = c.LeaveSecs <= 0 ? 0 : c.LeaveFrom * (1 - (_t - c.LeaveAt) / c.LeaveSecs);
                    if (a <= 0) { RemoveItem(c.Item); _cards.RemoveAt(i); continue; }
                    c.Item.Opacity = a;
                }
                else c.Item.Opacity = (rise <= 0 ? 1 : Math.Clamp((_t - c.Born) / rise, 0, 1)) * max;
            }

            // Step motion, shatter and pop exits (WPF FlashLayer.Update).
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                var item = _items[i];
                if (item.Shatter is { } shatter)
                {
                    FlashShatter.Step(shatter, dt);
                    if (shatter.Done) { item.Dispose(); _items.RemoveAt(i); }
                    continue;
                }
                if (item.Exit is { } exit)
                {
                    FlashExit.Step(exit, dt);
                    if (exit.Done) { item.Dispose(); _items.RemoveAt(i); }
                    continue;
                }
                if (item.Motion != null && FlashMotion.Step(item.Motion, dt))
                    SyncRect(item, item.Motion);
            }
        }

        public void Render(SKCanvas canvas, SKRect screen, SKRect visible)
        {
            if (_disposed) return;
            DrawRing(canvas);
            var boundsPx = new SKRectI((int)Math.Floor(visible.Left), (int)Math.Floor(visible.Top),
                (int)Math.Ceiling(visible.Right), (int)Math.Ceiling(visible.Bottom));
            for (int i = 0; i < _items.Count; i++)
                RenderItem(canvas, _items[i], boundsPx);
        }

        public void SettingChanged(string name)
        {
            if (_disposed) return;
            var s = S;
            switch (name)
            {
                case nameof(AppSettings.HydraLimit):
                    for (int i = 0, extra = Live() - s.HydraLimit; i < _cards.Count && extra > 0; i++)
                        if (!_cards[i].Leaving) { Leave(_cards[i], 0.25); extra--; }
                    break;
                case nameof(AppSettings.FlashStayUntilPopped):
                case nameof(AppSettings.FlashClickable):
                    foreach (var c in _cards) if (!c.Leaving) c.Expire = Stays(s) ? double.PositiveInfinity : _t + 1.4;
                    break;
                case nameof(AppSettings.FlashGlowEnabled):
                case nameof(AppSettings.FlashRoundedCorners):
                    foreach (var c in _cards) Restyle(c, s);
                    break;
                case nameof(AppSettings.ImageScale):
                case nameof(AppSettings.FlashMotionStyle):
                case nameof(AppSettings.FlashDriftSpeed):
                    foreach (var c in _cards) Leave(c, 0.2);
                    break;
                case nameof(AppSettings.FlashAvoidCenter):
                case nameof(AppSettings.FlashCenterExclusionPercent):
                    _ringStart = _t; _ringUntil = _t + RingSeconds;
                    if (s.FlashAvoidCenter)
                        foreach (var c in _cards)
                            if (!c.Leaving && InKeepOut(c.Item.X, c.Item.Y, c.Item.W, c.Item.H)) Leave(c, 0.25);
                    break;
            }
            if (Live() < Math.Max(2, Math.Min(s.SimultaneousImages, s.HydraLimit))) _next = Math.Min(_next, _t + 0.15);
        }

        public void Click(SKPoint at)
        {
            if (_disposed) return;
            var s = S;
            if (!s.FlashClickable) return;
            Card? hit = null;
            for (int i = _cards.Count - 1; i >= 0; i--)
            {
                var c = _cards[i];
                if (c.Leaving || c.Item.Opacity <= 0.02) continue;
                if (at.X >= c.Item.X && at.X <= c.Item.X + c.Item.W && at.Y >= c.Item.Y && at.Y <= c.Item.Y + c.Item.H) { hit = c; break; }
            }
            if (hit == null) return;
            var parent = hit.Item;
            float px = parent.X, py = parent.Y, pw = parent.W, ph = parent.H;
            double expire = hit.Expire;
            _cards.Remove(hit);
            Pop(parent, s);

            if (!s.CorruptionMode) return;
            int room = Math.Min(2, s.HydraLimit - _cards.Count);
            for (int k = 0; k < room; k++)
            {
                int side = k == 0 ? -1 : 1;
                Spawn(px + side * pw * 0.75f + (float)Rnd(-8, 8), py + (float)Rnd(-ph * 0.5, ph * 0.5),
                    s.HydraLinkedTiming ? expire : Life(s));
            }
        }

        // ---- driver ----

        private double Gap() => 5.6 - 4.4 * (Math.Clamp(S.FlashFrequency, 1, 180) - 1) / 179.0;
        private static bool Stays(AppSettings s) => s.FlashStayUntilPopped && s.FlashClickable;
        private double Life(AppSettings s) => Stays(s) ? double.PositiveInfinity : _t + LifeSeconds;
        private int Live() { int n = 0; foreach (var c in _cards) if (!c.Leaving) n++; return n; }
        private double Rnd(double a, double b) => a + _rng.NextDouble() * (b - a);
        private bool Gentle => _gentle() || _level() == MotionLevel.Reduced;

        private double FadeSeconds(AppSettings s)
        {
            if (_level() == MotionLevel.Off) return 0;
            double fade = Math.Clamp(s.FadeDuration, 0, 200) * 0.01;
            if (!Gentle) return fade;
            var gentle = GentleVisuals.On ? GentleVisuals.FadeSeconds : GentleVisuals.DefaultFadeSeconds;
            return GentleVisuals.Fade(fade, true, gentle);
        }

        private double RiseSeconds(double fade) => _level() == MotionLevel.Off ? 0 : Gentle ? Math.Max(fade, GentleVisuals.RiseFloorMs / 1000.0) : fade;

        private void Burst()
        {
            var s = S;
            int n = AppSettings.RollFlashImageCount(s.SimultaneousImagesRandom, s.SimultaneousImagesMin, s.SimultaneousImages, _rng);
            for (int i = 0; i < n; i++)
                if (Spawn(null, null, Life(s)) == null) break;
        }

        private (float W, float H) ContentSize(AppSettings s, float aspect)
        {
            float b = (float)(_screen.Width * SizeShare * Math.Clamp(s.ImageScale, 50, 250) / 100.0);
            float w = b * MathF.Sqrt(aspect), h = b / MathF.Sqrt(aspect);
            float room = Math.Max(40, (_band.Height - 12) * 0.9f);
            if (h > room) { w *= room / h; h = room; }
            if (w > _screen.Width - 8) { h *= (_screen.Width - 8) / w; w = _screen.Width - 8; }
            return (w, h);
        }

        private Card? Spawn(float? atX, float? atY, double expire)
        {
            if (_disposed || _screen.Width <= 0) return null;
            var s = S;
            if (_cards.Count >= s.HydraLimit) return null;

            float aspect = PreviewPictures.Aspects[_rng.Next(PreviewPictures.Aspects.Length)];
            var (cw, ch) = ContentSize(s, aspect);
            bool glow = s.FlashGlowEnabled;
            float pad = glow ? GlowRadiusDip / 2 : 0;
            float w = cw + 2 * pad, h = ch + 2 * pad;
            float x, y;
            if (atX is { } ax && atY is { } ay) { x = ax; y = ay; }
            else (x, y) = Place(s, w, h);
            x = Math.Clamp(x, _screen.Left + 2, Math.Max(_screen.Left + 2, _screen.Right - w - 2));
            y = Math.Clamp(y, _screen.Top + 2, Math.Max(_screen.Top + 2, FieldBottom - h - 2));

            var level = _level();
            var style = level == MotionLevel.Full
                ? FlashMotion.Resolve(s.FlashMotionStyle, _owns(PrizeGrants.FlashDriftBounce), _owns(PrizeGrants.FlashPendulum), level, _rng)
                : FlashMotionStyle.Still;
            FlashMotionState? motion = null;
            if (style != FlashMotionStyle.Still)
            {
                motion = FlashMotion.Create(style, x, y, w, h, _band.Left, _band.Top, _band.Width, _band.Height, level, _rng);
                if (motion.Style == FlashMotionStyle.DriftBounce) { var k = AppSettings.ClampDriftSpeed(s.FlashDriftSpeed); motion.Vx *= k; motion.Vy *= k; }
            }

            var face = PreviewPictures.Make(_rng.Next(PreviewPictures.Hues.Length), aspect, Rnd(110, 160));
            var radius = (float)FlashCorners.Resolve(s.FlashRoundedCorners, OwnsV2, glow, Math.Min(cw, ch), 0.5);
            var item = new PreviewFlashItem
            {
                Face = face,
                X = x, Y = y, W = w, H = h,
                PaddingPx = pad,
                CornerRadiusPx = radius,
                HasGlow = glow,
                GlowColor = SKColors.HotPink,
                GlowSigmaPx = glow ? GlowRadiusDip / 3 : 0,
                GlowOpacity = GlowOpacity,
                Motion = motion,
                Opacity = 0,
            };
            if (motion != null && motion.Style != FlashMotionStyle.Still) SyncRect(item, motion);
            _items.Add(item);
            var card = new Card { Item = item, Born = _t, Expire = expire };
            _cards.Add(card);
            return card;
        }

        private (float X, float Y) Place(AppSettings s, float w, float h)
        {
            float bandH = _band.Height;
            if (s.FlashAvoidCenter && _screen.Width > 0)
            {
                double k = VirtualMonitorWidth / _screen.Width;
                if (FlashPlacement.TryPickAvoidCenterPointAdaptive(VirtualMonitorWidth, (int)(bandH * k), (int)(w * k), (int)(h * k),
                        s.FlashCenterExclusionPercent, _rng, out int vx, out int vy, out _))
                    return ((float)(_screen.Left + vx / k), (float)(_band.Top + vy / k));
            }
            float x = (float)Rnd(_screen.Left + _screen.Width * 0.03, Math.Max(_screen.Left + _screen.Width * 0.03, _screen.Left + _screen.Width * 0.97 - w));
            float y = (float)Rnd(_band.Top + 6, Math.Max(_band.Top + 8, _band.Bottom - h - 6));
            return (x, y);
        }

        private SKRect KeepOut(float w, float h)
        {
            var s = S;
            double k = VirtualMonitorWidth / Math.Max(1, _screen.Width);
            int pct = Math.Clamp(s.FlashCenterExclusionPercent, 5, 60);
            if (w > 0 && FlashPlacement.TryPickAvoidCenterPointAdaptive(VirtualMonitorWidth, (int)(_band.Height * k), (int)(w * k), (int)(h * k),
                    pct, _probe, out _, out _, out int eff)) pct = eff;
            float side = (float)(pct / 100.0 * Math.Min(_screen.Width, _band.Height));
            float cx = _screen.MidX, cy = _band.MidY;
            return new SKRect(cx - side / 2, cy - side / 2, cx + side / 2, cy + side / 2);
        }

        private bool InKeepOut(float x, float y, float w, float h)
        {
            var r = KeepOut(w, h);
            return x < r.Right && x + w > r.Left && y < r.Bottom && y + h > r.Top;
        }

        private void DrawRing(SKCanvas canvas)
        {
            if (_ringUntil < 0 || _t >= _ringUntil || !S.FlashAvoidCenter) return;
            double a = Math.Min(Math.Clamp((_t - _ringStart) / RingFade, 0, 1), Math.Clamp((_ringUntil - _t) / RingFade, 0, 1));
            var (cw, ch) = ContentSize(S, 1f);
            var r = KeepOut(cw, ch);
            _ringPaint.Color = SKColors.White.WithAlpha((byte)(204 * a));
            canvas.DrawRoundRect(r, r.Width * 0.18f, r.Width * 0.18f, _ringPaint);
        }

        private void Restyle(Card c, AppSettings s)
        {
            if (c.Leaving) return;
            var item = c.Item;
            bool glow = s.FlashGlowEnabled;
            float pad = glow ? GlowRadiusDip / 2 : 0, grow = pad - item.PaddingPx;
            item.X -= grow; item.Y -= grow; item.W += 2 * grow; item.H += 2 * grow;
            if (item.Motion is { } m) { m.X -= grow; m.Y -= grow; m.W += 2 * grow; m.H += 2 * grow; m.MediaW = m.W; m.MediaH = m.H; }
            item.PaddingPx = pad;
            item.HasGlow = glow;
            item.GlowSigmaPx = glow ? GlowRadiusDip / 3 : 0;
            item.GlowOpacity = GlowOpacity;
            item.CornerRadiusPx = (float)FlashCorners.Resolve(s.FlashRoundedCorners, OwnsV2, glow,
                Math.Min(item.W - 2 * pad, item.H - 2 * pad), 0.5);
        }

        private void Leave(Card c, double inSeconds)
        {
            if (c.Leaving) return;
            var fade = FadeSeconds(S);
            c.Expire = Math.Min(c.Expire, _t);
            c.LeaveAt = _t;
            c.LeaveFrom = c.Item.Opacity;
            c.LeaveSecs = Gentle ? fade : Math.Min(fade, inSeconds);
        }

        private void Pop(PreviewFlashItem item, AppSettings s)
        {
            var level = _level();
            if (s.FlashShatterEnabled && OwnsV2)
            {
                var shatter = FlashShatter.Create(item.X, item.Y, item.W, item.H, _screen.Left, _screen.Top, _screen.Width, _screen.Height, level, _rng);
                if (shatter.Shards.Length > 0 && item.Face != null && !shatter.Done)
                {
                    item.Shatter = shatter;
                    if (item.Motion is { Style: FlashMotionStyle.Pendulum } pend)
                        FlashShatter.TakeOverHangingRect(shatter, pend.PivotX, pend.PivotY, pend.Rope, pend.AngleRad, pend.MediaW, pend.MediaH);
                    else
                        FlashShatter.TakeOverDrawnRect(shatter, item.X, item.Y, item.W, item.H);
                    return;
                }
            }
            if (_gentle())
            {
                BeginExit(item, FlashExit.Gentle(Math.Max(0.25, FadeSeconds(s)), _rng.Next()));
                return;
            }
            if (FlashExit.Pick(s.FlashExitStyle, _lastExit, _rng) is { } style)
            {
                _lastExit = style;
                BeginExit(item, FlashExit.Begin(style, level, _rng.Next()));
            }
            else RemoveItem(item);
        }

        private void BeginExit(PreviewFlashItem item, FlashExitState exit)
        {
            if (item.Face == null || item.Opacity <= 0) { RemoveItem(item); return; }
            item.Exit = exit;
        }

        private void RemoveItem(PreviewFlashItem item)
        {
            item.Dispose();
            _items.Remove(item);
        }

        // ---- Skia draw (WPF FlashLayer parity) ----

        private void RenderItem(SKCanvas canvas, PreviewFlashItem item, SKRectI boundsPx)
        {
            var image = item.Face;
            if (image == null || item.Opacity <= 0) return;

            var rect = new SKRect(item.X, item.Y, item.X + item.W, item.Y + item.H);
            if (item.Shatter is { } shatter) { DrawShards(canvas, item, shatter, image, boundsPx); return; }
            if (item.Exit == null && !rect.IntersectsWith(boundsPx)) return;

            FlashExitSample? exit = item.Exit is { } exitState ? FlashExit.Sample(exitState) : null;
            var alpha = (byte)Math.Clamp(item.Opacity * (exit?.Alpha ?? 1.0) * 255, 0, 255);
            if (alpha == 0 && item.Exit != null) { DrawSparks(canvas, item); return; }

            int saves = canvas.Save();
            if (item.Motion is { Style: FlashMotionStyle.Pendulum } pend)
            {
                canvas.RotateDegrees((float)(pend.AngleRad * 180.0 / Math.PI), (float)pend.PivotX, (float)pend.PivotY);
                float cx = (float)pend.PivotX, cy = (float)(pend.PivotY + pend.Rope);
                float hw = (float)(pend.MediaW / 2.0), hh = (float)(pend.MediaH / 2.0);
                rect = new SKRect(cx - hw, cy - hh, cx + hw, cy + hh);
            }
            if (exit is { } ex)
            {
                float px = rect.MidX, py = rect.Top + (float)(rect.Height * ex.PivotY);
                canvas.Translate(px, py + (float)(ex.OffsetY * rect.Height));
                if (ex.RotationDeg != 0) canvas.RotateDegrees((float)ex.RotationDeg);
                canvas.Scale((float)Math.Max(0.0001, ex.ScaleX), (float)Math.Max(0.0001, ex.ScaleY));
                canvas.Translate(-px, -py);
            }

            var inner = new SKRect(rect.Left + item.PaddingPx, rect.Top + item.PaddingPx,
                rect.Right - item.PaddingPx, rect.Bottom - item.PaddingPx);
            var fit = UniformFit(image.Width, image.Height, inner);

            if (item.HasGlow)
            {
                float q = MathF.Round(item.GlowSigmaPx * 2f) / 2f;
                if (item.BlurCache == null || Math.Abs(q - item.BlurCacheSigma) > 0.01f)
                {
                    item.BlurCache?.Dispose();
                    item.BlurCache = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, Math.Max(0.5f, q));
                    item.BlurCacheSigma = q;
                }
                _fillPaint.MaskFilter = item.BlurCache;
                _fillPaint.Color = item.GlowColor.WithAlpha((byte)Math.Clamp(item.GlowOpacity * item.Opacity * 255, 0, 255));
                canvas.DrawRoundRect(new SKRoundRect(fit, item.CornerRadiusPx), _fillPaint);
                _fillPaint.MaskFilter = null;
                canvas.ClipRoundRect(new SKRoundRect(fit, item.CornerRadiusPx), antialias: true);
            }
            else
            {
                _fillPaint.Color = new SKColor(0, 0, 0, alpha);
                if (item.CornerRadiusPx > 0)
                {
                    canvas.DrawRoundRect(new SKRoundRect(inner, item.CornerRadiusPx), _fillPaint);
                    canvas.ClipRoundRect(new SKRoundRect(fit, item.CornerRadiusPx), antialias: true);
                }
                else canvas.DrawRect(inner, _fillPaint);
            }

            _imagePaint.Color = new SKColor(255, 255, 255, alpha);
            if (exit is { Glitch: > 0 } && item.Exit is { } glitchState)
                DrawGlitch(canvas, image, fit, alpha, glitchState, exit.Value.Glitch);
            else
                canvas.DrawImage(image, fit, _imagePaint);

            if (exit is { Whiten: > 0 } lit)
            {
                _fillPaint.MaskFilter = null;
                _fillPaint.Color = new SKColor(255, 255, 255, (byte)Math.Clamp(lit.Whiten * alpha, 0, 255));
                canvas.DrawRoundRect(new SKRoundRect(fit, item.CornerRadiusPx), _fillPaint);
            }
            canvas.RestoreToCount(saves);
            if (item.Exit != null) DrawSparks(canvas, item);
        }

        private void DrawSparks(SKCanvas canvas, PreviewFlashItem item)
        {
            if (item.Exit is not { } exit) return;
            int n = FlashExit.SparkCount(exit);
            if (n == 0) return;
            float cx = item.X + item.W / 2, cy = item.Y + item.H / 2, half = Math.Max(item.W, item.H) / 2;
            _fillPaint.MaskFilter = null;
            for (int i = 0; i < n; i++)
            {
                var sp = FlashExit.Spark(exit, i);
                if (sp.Alpha <= 0 || sp.RadiusPx <= 0.2) continue;
                _fillPaint.Color = SparkPink.WithAlpha((byte)Math.Clamp(sp.Alpha * 255, 0, 255));
                canvas.DrawCircle(cx + (float)(sp.Dx * sp.Distance * half), cy + (float)(sp.Dy * sp.Distance * half),
                    (float)sp.RadiusPx, _fillPaint);
            }
        }

        private void DrawGlitch(SKCanvas canvas, SKImage image, SKRect fit, byte alpha, FlashExitState state, double amount)
        {
            const int slices = 7;
            float split = (float)(amount * 0.04 * fit.Width);
            if (split > 0.5f)
            {
                using var red = SKColorFilter.CreateBlendMode(new SKColor(255, 40, 90, (byte)(alpha / 2)), SKBlendMode.Modulate);
                using var cyan = SKColorFilter.CreateBlendMode(new SKColor(40, 230, 255, (byte)(alpha / 2)), SKBlendMode.Modulate);
                _imagePaint.ColorFilter = red;
                canvas.DrawImage(image, new SKRect(fit.Left - split, fit.Top, fit.Right - split, fit.Bottom), _imagePaint);
                _imagePaint.ColorFilter = cyan;
                canvas.DrawImage(image, new SKRect(fit.Left + split, fit.Top, fit.Right + split, fit.Bottom), _imagePaint);
                _imagePaint.ColorFilter = null;
            }
            _imagePaint.Color = new SKColor(255, 255, 255, alpha);
            for (int k = 0; k < slices; k++)
            {
                float t0 = (float)k / slices, t1 = (float)(k + 1) / slices;
                var src = new SKRect(0, image.Height * t0, image.Width, image.Height * t1);
                float dx = (float)(FlashExit.SliceOffset(state, k) * fit.Width);
                var dst = new SKRect(fit.Left + dx, fit.Top + fit.Height * t0, fit.Right + dx, fit.Top + fit.Height * t1);
                canvas.DrawImage(image, src, dst, _imagePaint);
            }
        }

        private void DrawShards(SKCanvas canvas, PreviewFlashItem item, FlashShatterState shatter, SKImage image, SKRectI boundsPx)
        {
            var rect = new SKRect((float)shatter.RectX, (float)shatter.RectY,
                (float)(shatter.RectX + shatter.RectW), (float)(shatter.RectY + shatter.RectH));
            int saves = canvas.Save();
            bool tilted = shatter.FrozenAngleRad != 0;
            if (tilted)
                canvas.RotateDegrees((float)(shatter.FrozenAngleRad * 180.0 / Math.PI), (float)shatter.PivotX, (float)shatter.PivotY);
            var inner = new SKRect(rect.Left + item.PaddingPx, rect.Top + item.PaddingPx,
                rect.Right - item.PaddingPx, rect.Bottom - item.PaddingPx);
            var fit = UniformFit(image.Width, image.Height, inner);
            if (fit.Width <= 0 || fit.Height <= 0) { canvas.RestoreToCount(saves); return; }

            foreach (var shard in shatter.Shards)
            {
                var a = shard.Alpha * item.Opacity;
                if (a <= 0) continue;
                float dx = (float)shard.Dx, dy = (float)shard.Dy;
                var dest = new SKRect(fit.Left + (float)(shard.U0 * fit.Width) + dx, fit.Top + (float)(shard.V0 * fit.Height) + dy,
                    fit.Left + (float)(shard.U1 * fit.Width) + dx, fit.Top + (float)(shard.V1 * fit.Height) + dy);
                if (dest.Width <= 0 || dest.Height <= 0) continue;
                if (!tilted)
                {
                    float slack = Math.Max(dest.Width, dest.Height);
                    if (!SKRect.Create(dest.Left - slack, dest.Top - slack, dest.Width + 2 * slack, dest.Height + 2 * slack).IntersectsWith(boundsPx))
                        continue;
                }
                var src = new SKRect((float)(shard.U0 * image.Width), (float)(shard.V0 * image.Height),
                    (float)(shard.U1 * image.Width), (float)(shard.V1 * image.Height));
                byte sa = (byte)Math.Clamp(a * 255, 0, 255);
                int shardSaves = canvas.Save();
                canvas.RotateDegrees((float)(shard.AngleRad * 180.0 / Math.PI), dest.MidX, dest.MidY);
                if (!item.HasGlow) { _fillPaint.Color = new SKColor(0, 0, 0, sa); canvas.DrawRect(dest, _fillPaint); }
                _imagePaint.Color = new SKColor(255, 255, 255, sa);
                canvas.DrawImage(image, src, dest, _imagePaint);
                canvas.RestoreToCount(shardSaves);
            }
            canvas.RestoreToCount(saves);
        }

        private static void SyncRect(PreviewFlashItem item, FlashMotionState m)
        {
            item.X = (float)m.X; item.Y = (float)m.Y; item.W = (float)m.W; item.H = (float)m.H;
        }

        private static SKRect UniformFit(int srcW, int srcH, SKRect dest)
        {
            if (srcW <= 0 || srcH <= 0 || dest.Width <= 0 || dest.Height <= 0) return dest;
            var ratio = Math.Min(dest.Width / srcW, dest.Height / srcH);
            float w = srcW * ratio, h = srcH * ratio;
            return new SKRect(dest.Left + (dest.Width - w) / 2f, dest.Top + (dest.Height - h) / 2f,
                dest.Left + (dest.Width + w) / 2f, dest.Top + (dest.Height + h) / 2f);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cards.Clear();
            foreach (var it in _items) it.Dispose();
            _items.Clear();
            _imagePaint.Dispose();
            _fillPaint.Dispose();
            _ringPaint.Dispose();
        }
    }
}
