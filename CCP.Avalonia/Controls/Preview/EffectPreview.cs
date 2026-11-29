using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ConditioningControlPanel.Avalonia.Controls.Fx;
using ConditioningControlPanel.Avalonia.Controls.Preview.Scenes;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using Serilog;
using SkiaSharp;

namespace ConditioningControlPanel.Avalonia.Controls.Preview
{
    /// <summary>
    /// The live preview in the side-art card of a Studio effect page: a framed slice of a plain
    /// desktop filling the whole card, where the effect plays with fake pictures and answers clicks.
    /// No buttons, no caption, no words.
    ///
    /// <para>The desktop is static: painted once per size into a cached bitmap. The scene draws over it
    /// into a half-resolution Skia bitmap that covers only the band of the slice that is on screen, so a
    /// frame rasters the visible part and nothing else. Wakes when touched (<see cref="PreviewDriver"/>):
    /// a watched setting changes, a click lands in it, or the page opens.</para>
    /// </summary>
    public sealed class EffectPreview : Control
    {
        public static readonly StyledProperty<string?> SceneProperty =
            AvaloniaProperty.Register<EffectPreview, string?>(nameof(Scene));

        /// <summary>Which scene plays: "flash", or any id whose class is Scenes.&lt;Id&gt;PreviewScene.</summary>
        public string? Scene
        {
            get => GetValue(SceneProperty);
            set => SetValue(SceneProperty, value);
        }

        public static readonly StyledProperty<bool> WakeOnPageInputProperty =
            AvaloniaProperty.Register<EffectPreview, bool>(nameof(WakeOnPageInput));

        /// <summary>
        /// On a page whose settings raise no change event of their own (Haptics), the preview wakes
        /// whenever a slider, switch or dropdown of its own page is touched. Off by default.
        /// </summary>
        public bool WakeOnPageInput
        {
            get => GetValue(WakeOnPageInputProperty);
            set => SetValue(WakeOnPageInputProperty, value);
        }

        /// <summary>Tests: the pixel scale the desktop is painted at, instead of the top-level scaling.</summary>
        internal static double? DesktopScaleOverride;

        private const int FaultLimit = 5;
        private static readonly Stopwatch Clock = Stopwatch.StartNew();
        private static readonly IBrush BezelBrush = new SolidColorBrush(Color.FromRgb(0x06, 0x05, 0x0d)).ToImmutable();
        private static readonly IPen EdgeLine = new Pen(new SolidColorBrush(Color.FromRgb(0x45, 0x40, 0x6e)).ToImmutable(), 1.5).ToImmutable();
        private static readonly IPen EdgeBand = new Pen(new SolidColorBrush(Color.FromRgb(0x10, 0x0e, 0x20)).ToImmutable(), 3.5).ToImmutable();

        private readonly FrameClock _clock;
        private PreviewDriver? _driver;
        private IPreviewScene? _scene;
        private Window? _window;
        private ScrollViewer? _scroll;
        private IDisposable? _visWatch;
        private WriteableBitmap? _desk, _furniture, _fxBmp;
        private (int W, int H) _deskSize, _furnitureSize, _fxSize;
        private Rect _screen, _fxRect;
        private int _faults;
        private bool _attached, _hooked, _wasVisible;
        private AppSettings? _hookedSettings;
        private readonly List<INotifyPropertyChanged> _nested = new();
        private Control? _inputRoot;
        private EventHandler<RangeBaseValueChangedEventArgs>? _rangeHandler;
        private EventHandler<RoutedEventArgs>? _toggleHandler;
        private EventHandler<SelectionChangedEventArgs>? _selectHandler;

        static EffectPreview()
        {
            SceneProperty.Changed.AddClassHandler<EffectPreview>((p, _) => p.OnSceneChanged());
            WakeOnPageInputProperty.Changed.AddClassHandler<EffectPreview>((p, _) => p.OnWakeOnPageInputChanged());
        }

        public EffectPreview()
        {
            ClipToBounds = true;
            Focusable = false;
            _clock = new FrameClock(this) { Interval = TimeSpan.FromMilliseconds(33) };
            _clock.Tick += (_, _) => OnFrame();
            AutomationProperties.SetName(this, Loc.Get("section_preview"));
        }

        /// <summary>The driver (tests).</summary>
        internal PreviewDriver? Driver => _driver;
        /// <summary>True while the frame clock runs (tests).</summary>
        internal bool IsTicking => _clock.IsEnabled;
        /// <summary>Share of the screen's pixels the scene rasters at (half by default).</summary>
        internal double RasterScale { get; set; } = 0.5;
        /// <summary>The scene's raster window inside the element (tests).</summary>
        internal Rect RasterBand => _fxRect;

        /// <summary>
        /// A scene id names its class by convention: "bubbles" is Scenes.BubblesPreviewScene (case ignored),
        /// so a new scene is one new file and needs no edit here.
        /// </summary>
        private static IPreviewScene? Create(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            var trimmed = id.Trim();
            if (trimmed.Equals("flash", StringComparison.OrdinalIgnoreCase)) return new FlashPreviewScene();
            var type = typeof(FlashPreviewScene).Assembly.GetType(
                typeof(FlashPreviewScene).Namespace + "." + trimmed + "PreviewScene", throwOnError: false, ignoreCase: true);
            if (type == null || type.IsAbstract || !typeof(IPreviewScene).IsAssignableFrom(type)) return null;
            return Activator.CreateInstance(type, nonPublic: true) as IPreviewScene;
        }

        private void OnSceneChanged()
        {
            _scene?.Dispose();
            _scene = Create(Scene);
            _driver = _scene == null ? null : new PreviewDriver(_scene, () => Clock.Elapsed.TotalSeconds);
            _fxBmp?.Dispose();
            _fxBmp = null;
            _fxSize = default;
            InvalidateArrange();
            InvalidateVisual();
        }

        private void OnWakeOnPageInputChanged()
        {
            if (!_attached) return;
            if (WakeOnPageInput) HookPageInput(FindPage(this));
            else UnhookPageInput();
        }

        /// <summary>Use this scene (tests and pages that build their own).</summary>
        internal void UseScene(IPreviewScene scene, Func<double>? clock = null)
        {
            _scene?.Dispose();
            _scene = scene;
            _driver = new PreviewDriver(scene, clock ?? (() => Clock.Elapsed.TotalSeconds));
            InvalidateArrange();
            InvalidateVisual();
        }

        // ---- layout ----

        protected override Size MeasureOverride(Size availableSize) => new(0, 0);

        protected override Size ArrangeOverride(Size finalSize)
        {
            var b = PreviewDesktop.Bezel;
            _screen = new Rect(b, b, Math.Max(0, finalSize.Width - 2 * b), Math.Max(0, finalSize.Height - 2 * b));
            var band = _screen.Intersect(VisibleInSelf(finalSize));
            _fxRect = band.Width > 0 && band.Height > 0 ? band : new Rect(_screen.X, _screen.Y, 0, 0);
            _scene?.Layout(new SKRect(0, 0, (float)_screen.Width, (float)_screen.Height), VisibleInScreen());
            Evaluate();
            Repaint();
            return finalSize;
        }

        private Rect VisibleInSelf(Size size)
        {
            var full = new Rect(size);
            if (_scroll == null) return full;
            try
            {
                if (_scroll.TransformToVisual(this) is not { } m) return full;
                var viewport = new Rect(0, 0, _scroll.Bounds.Width, _scroll.Bounds.Height);
                if (viewport.Width <= 0 || viewport.Height <= 0) return full;
                return viewport.TransformToAABB(m).Intersect(full);
            }
            catch { return full; }
        }

        private SKRect VisibleInScreen()
        {
            if (_fxRect.Height <= 0) return new SKRect(0, 0, (float)_screen.Width, 0);
            return new SKRect((float)(_fxRect.X - _screen.X), (float)(_fxRect.Y - _screen.Y),
                (float)(_fxRect.Right - _screen.X), (float)(_fxRect.Bottom - _screen.Y));
        }

        // ---- drawing ----

        public override void Render(DrawingContext dc)
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w <= 0 || h <= 0) return;
            dc.DrawRectangle(BezelBrush, null, new RoundedRect(new Rect(0, 0, w, h), PreviewDesktop.OuterRadius));
            dc.DrawRectangle(null, EdgeBand, new RoundedRect(Inset(new Rect(0, 0, w, h), 3.25), PreviewDesktop.OuterRadius - 3));
            dc.DrawRectangle(null, EdgeLine, new RoundedRect(Inset(new Rect(0, 0, w, h), 0.75), PreviewDesktop.OuterRadius - 0.75));
            if (_screen.Width <= 0 || _screen.Height <= 0) return;

            var desk = Bake(true, ref _desk, ref _deskSize);
            var over = _scene is IPreviewWallpaperScene ? Bake(false, ref _furniture, ref _furnitureSize) : null;
            using (dc.PushClip(new RoundedRect(_screen, PreviewDesktop.ScreenRadius)))
            {
                if (desk != null) dc.DrawImage(desk, _screen);
                if (_fxBmp != null && _fxRect.Width > 0 && _fxRect.Height > 0) dc.DrawImage(_fxBmp, _fxRect);
                if (over != null) dc.DrawImage(over, _screen);
            }
        }

        private WriteableBitmap? Bake(bool wallpaper, ref WriteableBitmap? cache, ref (int W, int H) cacheSize)
        {
            double scale = DesktopScaleOverride ?? Scale();
            int pw = Math.Max(1, (int)Math.Ceiling(_screen.Width * scale));
            int ph = Math.Max(1, (int)Math.Ceiling(_screen.Height * scale));
            if (cache != null && cacheSize == (pw, ph)) return cache;
            try
            {
                var bmp = new WriteableBitmap(new PixelSize(pw, ph), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
                using (var fb = bmp.Lock())
                {
                    var info = new SKImageInfo(pw, ph, SKColorType.Bgra8888, SKAlphaType.Premul);
                    using var surface = SKSurface.Create(info, fb.Address, fb.RowBytes);
                    if (surface != null)
                    {
                        surface.Canvas.Clear(SKColors.Transparent);
                        surface.Canvas.Scale(pw / (float)_screen.Width, ph / (float)_screen.Height);
                        PreviewDesktop.Paint(surface.Canvas, (float)_screen.Width, (float)_screen.Height, wallpaper);
                        surface.Canvas.Flush();
                    }
                }
                cache?.Dispose();
                cache = bmp;
                cacheSize = (pw, ph);
            }
            catch (Exception ex) { Log.Debug("EffectPreview desktop: {E}", ex.Message); }
            return cache;
        }

        private double Scale()
        {
            try { return TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0; } catch { return 1.0; }
        }

        /// <summary>Paint the scene band now (tests and one-off repaints).</summary>
        internal void Repaint()
        {
            var scene = _scene;
            if (scene == null)
            {
                _fxBmp?.Dispose();
                _fxBmp = null;
                _fxSize = default;
                InvalidateVisual();
                return;
            }
            if (_fxRect.Width <= 0 || _fxRect.Height <= 0) { InvalidateVisual(); return; }
            try
            {
                double rs = Math.Clamp(RasterScale, 0.1, 4.0);
                int pw = Math.Max(1, (int)Math.Ceiling(_fxRect.Width * rs));
                int ph = Math.Max(1, (int)Math.Ceiling(_fxRect.Height * rs));
                if (_fxBmp == null || _fxSize != (pw, ph))
                {
                    _fxBmp?.Dispose();
                    _fxBmp = new WriteableBitmap(new PixelSize(pw, ph), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
                    _fxSize = (pw, ph);
                }
                using (var fb = _fxBmp.Lock())
                {
                    var info = new SKImageInfo(pw, ph, SKColorType.Bgra8888, SKAlphaType.Premul);
                    using var surface = SKSurface.Create(info, fb.Address, fb.RowBytes);
                    if (surface != null)
                    {
                        var c = surface.Canvas;
                        c.Clear(SKColors.Transparent);
                        c.Save();
                        c.Scale(pw / (float)_fxRect.Width, ph / (float)_fxRect.Height);
                        c.Translate((float)(_screen.X - _fxRect.X), (float)(_screen.Y - _fxRect.Y));
                        var screen = new SKRect(0, 0, (float)_screen.Width, (float)_screen.Height);
                        c.ClipRoundRect(new SKRoundRect(screen, PreviewDesktop.ScreenRadius, PreviewDesktop.ScreenRadius), antialias: true);
                        scene.Render(c, screen, VisibleInScreen());
                        c.Restore();
                        c.Flush();
                    }
                }
                InvalidateVisual();
            }
            catch (Exception ex) { Fault(ex); }
        }

        // ---- lifecycle ----

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            _attached = true;
            try
            {
                HookWindow(TopLevel.GetTopLevel(this) as Window);
                _scroll = this.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault();
                if (_scroll != null) _scroll.ScrollChanged += OnScrollChanged;
                _visWatch?.Dispose();
                _visWatch = EffectiveVisibility.Watch(this, OnVisibilityMaybeChanged);
                if (!_hooked)
                {
                    _hooked = true;
                    CoreMods.ModChanged += OnModChanged;
                    AmbientFxCanvas.Env.MotionGateChanged += OnAmbientChanged;
                    if (CoreSettings.Service is { } svc) svc.CurrentReplaced += OnSettingsReplaced;
                    RebindSettings();
                    HookNested();
                }
                if (WakeOnPageInput) HookPageInput(FindPage(this));
                OnVisibilityMaybeChanged();
            }
            catch (Exception ex) { Log.Debug("EffectPreview.OnAttached: {E}", ex.Message); }
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            _attached = false;
            try
            {
                _clock.Stop();
                _visWatch?.Dispose();
                _visWatch = null;
                UnhookWindow();
                if (_scroll != null) _scroll.ScrollChanged -= OnScrollChanged;
                _scroll = null;
                if (_hooked)
                {
                    _hooked = false;
                    CoreMods.ModChanged -= OnModChanged;
                    AmbientFxCanvas.Env.MotionGateChanged -= OnAmbientChanged;
                    if (CoreSettings.Service is { } svc) svc.CurrentReplaced -= OnSettingsReplaced;
                    UnhookSettings();
                    UnhookNested();
                }
                UnhookPageInput();
                _wasVisible = false;
            }
            catch (Exception ex) { Log.Debug("EffectPreview.OnDetached: {E}", ex.Message); }
            base.OnDetachedFromVisualTree(e);
        }

        private void OnVisibilityMaybeChanged()
        {
            bool now = _attached && IsEffectivelyVisible;
            if (now && !_wasVisible && _driver != null) _driver.Open();
            _wasVisible = now;
            Evaluate();
            if (now) Repaint();
        }

        private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (e.OffsetDelta.Y != 0 || e.ViewportDelta.Y != 0 || e.ExtentDelta.Y != 0) InvalidateArrange();
        }

        private void OnAmbientChanged()
        {
            if (Dispatcher.UIThread.CheckAccess()) Evaluate();
            else Dispatcher.UIThread.Post(Evaluate);
        }

        private void OnModChanged(object? sender, ModPackage mod)
        {
            try { Dispatcher.UIThread.Post(Evaluate); } catch { }
        }

        private void OnSettingsReplaced()
        {
            try { Dispatcher.UIThread.Post(() => { if (!_hooked) return; RebindSettings(); HookNested(); }); } catch { }
        }

        private void RebindSettings()
        {
            UnhookSettings();
            _hookedSettings = CoreSettings.Current;
            _hookedSettings.PropertyChanged += OnSettingChanged;
        }

        private void UnhookSettings()
        {
            if (_hookedSettings != null) _hookedSettings.PropertyChanged -= OnSettingChanged;
            _hookedSettings = null;
        }

        /// <summary>
        /// Settings objects that live inside AppSettings and raise their own change events (Haptics and
        /// its audio sync) reach the scene through the same handler, under their own property names.
        /// </summary>
        private void HookNested()
        {
            UnhookNested();
            var haptics = CoreSettings.Current?.Haptics;
            if (haptics is INotifyPropertyChanged h) { h.PropertyChanged += OnSettingChanged; _nested.Add(h); }
            if (haptics?.AudioSync is INotifyPropertyChanged a) { a.PropertyChanged += OnSettingChanged; _nested.Add(a); }
        }

        private void UnhookNested()
        {
            foreach (var n in _nested) n.PropertyChanged -= OnSettingChanged;
            _nested.Clear();
        }

        private static Control? FindPage(Visual from) =>
            from.GetVisualAncestors().OfType<UserControl>().FirstOrDefault();

        /// <summary>Wake on any slider, switch or dropdown of <paramref name="page"/> (see <see cref="WakeOnPageInput"/>).</summary>
        internal void HookPageInput(Control? page)
        {
            UnhookPageInput();
            if (page == null) return;
            _inputRoot = page;
            _rangeHandler = (_, _) => Poke();
            _toggleHandler = (_, _) => Poke();
            _selectHandler = (_, _) => Poke();
            const RoutingStrategies routes = RoutingStrategies.Bubble | RoutingStrategies.Direct;
            page.AddHandler(RangeBase.ValueChangedEvent, _rangeHandler, routes, handledEventsToo: true);
            page.AddHandler(ToggleButton.IsCheckedChangedEvent, _toggleHandler, routes, handledEventsToo: true);
            page.AddHandler(SelectingItemsControl.SelectionChangedEvent, _selectHandler, routes, handledEventsToo: true);
        }

        private void UnhookPageInput()
        {
            if (_inputRoot != null)
            {
                if (_rangeHandler != null) _inputRoot.RemoveHandler(RangeBase.ValueChangedEvent, _rangeHandler);
                if (_toggleHandler != null) _inputRoot.RemoveHandler(ToggleButton.IsCheckedChangedEvent, _toggleHandler);
                if (_selectHandler != null) _inputRoot.RemoveHandler(SelectingItemsControl.SelectionChangedEvent, _selectHandler);
            }
            _inputRoot = null;
            _rangeHandler = null;
            _toggleHandler = null;
            _selectHandler = null;
        }

        private void Poke()
        {
            if (_driver == null) return;
            try
            {
                Evaluate();
                if (_driver.Wake()) { Evaluate(); Repaint(); }
            }
            catch (Exception ex) { Fault(ex); }
        }

        private void OnSettingChanged(object? sender, PropertyChangedEventArgs e)
        {
            var name = e.PropertyName;
            if (name == null || _driver == null || !_driver.Watches(name)) return;
            void Apply()
            {
                if (!_hooked) return;
                var d = _driver;
                if (d == null) return;
                try
                {
                    Evaluate();
                    if (d.SettingChanged(name)) { Evaluate(); Repaint(); }
                }
                catch (Exception ex) { Fault(ex); }
            }
            if (Dispatcher.UIThread.CheckAccess()) Apply();
            else Dispatcher.UIThread.Post(Apply);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            // Never a window drag from inside the preview, and nothing below it sees the click.
            e.Handled = true;
            if (_driver == null) return;
            var p = e.GetPosition(this);
            if (!_screen.Contains(p)) return;
            try
            {
                Evaluate();
                if (_driver.Click(new SKPoint((float)(p.X - _screen.X), (float)(p.Y - _screen.Y)))) { Evaluate(); Repaint(); }
            }
            catch (Exception ex) { Fault(ex); }
        }

        private void HookWindow(Window? window)
        {
            if (ReferenceEquals(_window, window)) return;
            UnhookWindow();
            _window = window;
            if (_window == null) return;
            _window.Activated += OnWindowStateish;
            _window.Deactivated += OnWindowStateish;
            _window.PropertyChanged += OnWindowPropertyChanged;
        }

        private void UnhookWindow()
        {
            if (_window == null) return;
            _window.Activated -= OnWindowStateish;
            _window.Deactivated -= OnWindowStateish;
            _window.PropertyChanged -= OnWindowPropertyChanged;
            _window = null;
        }

        private void OnWindowStateish(object? sender, EventArgs e) => Evaluate();

        private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == Window.WindowStateProperty) Evaluate();
        }

        private void Evaluate()
        {
            var d = _driver;
            if (d == null) { _clock.Stop(); return; }
            try
            {
                d.Pace = PreviewGate.Pace(AmbientFxCanvas.Env.Level, AmbientFxCanvas.Env.PanelQuiet,
                    AmbientFxCanvas.Env.AllowAmbientLoops,
                    AmbientFxCanvas.Env.AllowAmbientMotion(AmbientFxCanvas.Env.CurrentTier));
                var w = _window;
                d.CanShow = _faults < FaultLimit && _fxRect.Height > 0
                    && PreviewGate.CanShow(_attached, IsEffectivelyVisible, w == null || w.IsActive, w?.WindowState == WindowState.Minimized);
                if (d.WantsClock) _clock.Start();
                else _clock.Stop();
            }
            catch (Exception ex) { _clock.Stop(); Log.Debug("EffectPreview.Evaluate: {E}", ex.Message); }
        }

        private void OnFrame()
        {
            try
            {
                if (_driver == null || !_driver.Frame()) { _clock.Stop(); return; }
                Repaint();
            }
            catch (Exception ex) { Fault(ex); }
        }

        private void Fault(Exception ex)
        {
            _faults++;
            Log.Debug("EffectPreview: {E}", ex.Message);
            if (_faults >= FaultLimit) _clock.Stop();
        }

        private static Rect Inset(Rect r, double by) =>
            new(r.X + by, r.Y + by, Math.Max(0, r.Width - 2 * by), Math.Max(0, r.Height - 2 * by));
    }
}
