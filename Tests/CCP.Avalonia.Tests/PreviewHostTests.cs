using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls.Preview;
using ConditioningControlPanel.Avalonia.Controls.Preview.Scenes;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using SkiaSharp;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Live Preview host, desktop slice, wake gate and Flash scene (parity row s20-preview-host).
/// </summary>
public sealed class PreviewHostTests
{
    private sealed class CountingScene : IPreviewScene
    {
        public int Ticks, Changes, Clicks, Starts, Renders;
        public string? LastChanged;
        public string[] Settings { get; }
        public CountingScene(params string[] settings)
            => Settings = settings.Length > 0 ? settings : new[] { nameof(AppSettings.ImageScale), nameof(AppSettings.FlashFrequency) };
        public void Layout(SKRect screen, SKRect visible) { }
        public void Start() => Starts++;
        public void Tick(double dt) => Ticks++;
        public void Render(SKCanvas canvas, SKRect screen, SKRect visible) => Renders++;
        public void SettingChanged(string name) { Changes++; LastChanged = name; }
        public void Click(SKPoint at) => Clicks++;
        public void Dispose() { }
    }

    private static (PreviewDriver Driver, CountingScene Scene, Func<double> Now, Action<double> Advance) Rig(params string[] watched)
    {
        double now = 100;
        var scene = new CountingScene(watched);
        var driver = new PreviewDriver(scene, () => now);
        return (driver, scene, () => now, s => now += s);
    }

    private static int RunFrames(PreviewDriver d, Action<double> advance, double seconds)
    {
        int moved = 0;
        for (double t = 0; t < seconds; t += 1 / 30.0)
        {
            advance(1 / 30.0);
            if (d.WantsClock && d.Frame()) moved++;
        }
        return moved;
    }

    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .WithInterFont()
                .With(global::ConditioningControlPanel.Avalonia.Platform.AppFonts.Options())
                .ConfigureFonts(global::ConditioningControlPanel.Avalonia.Platform.AppFonts.Register)
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
        LocalizationManager.Instance.SetLanguage("en");
    }

    // ---- PreviewGate ----

    [Theory]
    [InlineData(MotionLevel.Full, false, true, true, PreviewPace.Live)]
    [InlineData(MotionLevel.Full, false, false, true, PreviewPace.Still)]
    [InlineData(MotionLevel.Full, true, true, true, PreviewPace.Hold)]
    [InlineData(MotionLevel.Reduced, false, false, true, PreviewPace.Live)]
    [InlineData(MotionLevel.Reduced, false, false, false, PreviewPace.Still)]
    [InlineData(MotionLevel.Reduced, true, false, true, PreviewPace.Hold)]
    [InlineData(MotionLevel.Off, false, true, true, PreviewPace.Still)]
    [InlineData(MotionLevel.Off, true, true, true, PreviewPace.Hold)]
    public void PreviewGate_Pace_matches_motion_and_quiet_rules(MotionLevel level, bool quiet, bool ambient, bool tier, PreviewPace expected)
        => Assert.Equal(expected, PreviewGate.Pace(level, quiet, ambient, tier));

    [Theory]
    [InlineData(true, true, true, false, true)]
    [InlineData(false, true, true, false, false)]
    [InlineData(true, false, true, false, false)]
    [InlineData(true, true, false, false, false)]
    [InlineData(true, true, true, true, false)]
    public void PreviewGate_CanShow_requires_loaded_visible_active_and_unminimized(bool loaded, bool visible, bool active, bool minimized, bool expected)
        => Assert.Equal(expected, PreviewGate.CanShow(loaded, visible, active, minimized));

    // ---- PreviewDriver ----

    [Fact]
    public void PreviewDriver_wakes_only_on_watched_settings()
    {
        var (d, scene, _, advance) = Rig();
        Assert.False(d.WantsClock);
        Assert.False(d.SettingChanged(nameof(AppSettings.SubliminalFrequency)));
        Assert.False(d.WantsClock);
        Assert.Equal(0, scene.Changes);

        Assert.True(d.SettingChanged(nameof(AppSettings.ImageScale)));
        Assert.Equal(1, scene.Changes);
        Assert.True(d.WantsClock);
        Assert.True(RunFrames(d, advance, 1) > 20);
    }

    [Fact]
    public void PreviewDriver_sleeps_after_wake_window_and_click_wakes_again()
    {
        var (d, scene, _, advance) = Rig();
        d.Open();
        Assert.Equal(1, scene.Starts);
        RunFrames(d, advance, PreviewDriver.WakeSeconds + 0.5);
        Assert.False(d.WantsClock);
        int ticks = scene.Ticks;
        Assert.Equal(0, RunFrames(d, advance, 5));
        Assert.Equal(ticks, scene.Ticks);

        Assert.True(d.Click(new SKPoint(10, 10)));
        Assert.Equal(1, scene.Clicks);
        Assert.True(d.WantsClock);
        Assert.InRange(RunFrames(d, advance, 12), 280, 310);
    }

    [Fact]
    public void PreviewDriver_holds_when_quiet_and_settles_when_still()
    {
        var (d, scene, _, advance) = Rig();
        d.Pace = PreviewPace.Hold;
        Assert.False(d.SettingChanged(nameof(AppSettings.FlashFrequency)));
        Assert.False(d.Click(new SKPoint(1, 1)));
        Assert.Equal(0, scene.Clicks);
        Assert.Equal(0, RunFrames(d, advance, 3));
        Assert.Equal(0, scene.Ticks);

        d.Pace = PreviewPace.Still;
        Assert.True(d.SettingChanged(nameof(AppSettings.FlashFrequency)));
        Assert.False(d.WantsClock);
        Assert.Equal(0, d.Ticks);
        Assert.True(scene.Ticks >= 40); // settled forward by SettleSeconds
    }

    // ---- PreviewDesktop & PreviewPictures ----

    [Fact]
    public void PreviewDesktop_paints_with_and_without_wallpaper_and_respects_taskbar_on_short_cards()
    {
        // Full card with wallpaper: top-right area has non-transparent blue-ish wallpaper.
        using (var bmp = new SKBitmap(360, 1100, SKColorType.Bgra8888, SKAlphaType.Premul))
        using (var c = new SKCanvas(bmp))
        {
            c.Clear(SKColors.Transparent);
            PreviewDesktop.Paint(c, 360, 1100, wallpaper: true);
            var wall = bmp.GetPixel(300, 10);
            Assert.True(wall.Alpha == 255 && wall.Blue > wall.Red, $"expected blue wallpaper, got {wall}");
            var bar = bmp.GetPixel(180, 1090);
            Assert.True(bar.Alpha > 200, $"expected taskbar, got {bar}");
        }

        // Without wallpaper: empty space stays transparent, taskbar still drawn.
        using (var bmp = new SKBitmap(360, 260, SKColorType.Bgra8888, SKAlphaType.Premul))
        using (var c = new SKCanvas(bmp))
        {
            c.Clear(SKColors.Transparent);
            PreviewDesktop.Paint(c, 360, 260, wallpaper: false);
            var empty = bmp.GetPixel(350, 10);
            Assert.Equal(0, empty.Alpha);
            // Short card (260 tall, floor = 226): bottom taskbar row is intact, no icon label drawn across taskbar.
            var bar = bmp.GetPixel(180, 248);
            Assert.True(bar.Alpha > 200);
        }
    }

    [Fact]
    public void PreviewPictures_Make_returns_valid_non_empty_images()
    {
        for (int h = 0; h < PreviewPictures.Hues.Length; h++)
        {
            var aspect = PreviewPictures.Aspects[h % PreviewPictures.Aspects.Length];
            using var img = PreviewPictures.Make(h, aspect, 135, 160);
            Assert.NotNull(img);
            Assert.True(img.Width >= 8 && img.Height >= 8);
            Assert.Equal(160, Math.Max(img.Width, img.Height));
        }
    }

    // ---- FlashPreviewScene ----

    private static AppSettings FlashSettings() => new()
    {
        FlashFrequency = 180,
        SimultaneousImages = 4,
        SimultaneousImagesRandom = false,
        HydraLimit = 8,
        FlashClickable = true,
        FlashStayUntilPopped = false,
        CorruptionMode = true,
        HydraLinkedTiming = true,
        ImageScale = 100,
        FlashOpacity = 100,
        FadeDuration = 30,
        FlashGlowEnabled = false,
        FlashAvoidCenter = false,
    };

    private static FlashPreviewScene MakeFlash(AppSettings s, MotionLevel level = MotionLevel.Full, bool owns = false, int seed = 7, float height = 1100, SKRect? visible = null)
    {
        var scene = new FlashPreviewScene(() => s, () => level, () => false, _ => owns, new Random(seed));
        var screen = new SKRect(0, 0, 378, height - 22);
        scene.Layout(screen, visible ?? screen);
        return scene;
    }

    private static void RunScene(IPreviewScene scene, double seconds)
    {
        for (double t = 0; t < seconds; t += 1 / 30.0) scene.Tick(1 / 30.0);
    }

    [Fact]
    public void FlashPreviewScene_respects_HydraLimit_and_click_pop_and_Hydra_spawn()
    {
        var s = FlashSettings();
        s.SimultaneousImages = 12;
        s.HydraLimit = 3;
        s.FlashStayUntilPopped = true;
        using (var scene = MakeFlash(s))
        {
            Assert.Contains(nameof(AppSettings.FlashFrequency), scene.Settings);
            Assert.Contains(nameof(AppSettings.HydraLimit), scene.Settings);
            Assert.Contains(nameof(AppSettings.FlashAvoidCenter), scene.Settings);

            scene.Start();
            for (int i = 0; i < 240; i++)
            {
                scene.Tick(1 / 30.0);
                Assert.True(scene.OnScreen <= 3, $"exceeded HydraLimit: {scene.OnScreen}");
                if (i % 20 == 0 && scene.Items.FirstOrDefault() is { } first)
                    scene.Click(new SKPoint(first.X + first.W / 2, first.Y + first.H / 2));
            }
            s.HydraLimit = 2;
            scene.SettingChanged(nameof(AppSettings.HydraLimit));
            RunScene(scene, 1);
            Assert.True(scene.OnScreen <= 2);
        }

        // Hydra spawns 2 children when CorruptionMode is on; plain click only pops when off.
        var s2 = FlashSettings();
        s2.SimultaneousImages = 1;
        s2.FlashStayUntilPopped = true;
        s2.FlashFrequency = 1;
        using (var scene = MakeFlash(s2))
        {
            scene.Start();
            RunScene(scene, 0.8);
            Assert.Equal(1, scene.OnScreen);
            var item = scene.Items.Single();
            scene.Click(new SKPoint(item.X + item.W / 2, item.Y + item.H / 2));
            Assert.Equal(2, scene.OnScreen);

            s2.CorruptionMode = false;
            RunScene(scene, 0.5);
            var first = scene.Items.First();
            scene.Click(new SKPoint(first.X + first.W / 2, first.Y + first.H / 2));
            Assert.Equal(1, scene.OnScreen);
        }

        // Click does nothing when FlashClickable is off.
        var s3 = FlashSettings();
        s3.SimultaneousImages = 2;
        s3.FlashClickable = false;
        s3.FlashFrequency = 1;
        using (var scene = MakeFlash(s3))
        {
            scene.Start();
            RunScene(scene, 0.8);
            int before = scene.OnScreen;
            Assert.True(before > 0);
            foreach (var it in scene.Items.ToList())
                scene.Click(new SKPoint(it.X + it.W / 2, it.Y + it.H / 2));
            Assert.Equal(before, scene.OnScreen);
        }
    }

    [Fact]
    public void FlashPreviewScene_AvoidCenter_keeps_center_free_and_draws_ring_on_change()
    {
        var s = FlashSettings();
        s.SimultaneousImages = 1;
        s.HydraLimit = 20;
        s.FlashStayUntilPopped = true;
        s.FlashAvoidCenter = true;
        s.FlashCenterExclusionPercent = 40;
        s.ImageScale = 50;
        var band = new SKRect(0, 400, 378, 1000);
        using var scene = MakeFlash(s, height: 1800, visible: band);
        scene.Start();
        RunScene(scene, 14);
        Assert.True(scene.OnScreen >= 5);
        Assert.All(scene.Items, i => Assert.False(
            i.X + i.W / 2 > 160 && i.X + i.W / 2 < 218 && i.Y + i.H / 2 > 671 && i.Y + i.H / 2 < 729,
            $"a picture sits in the keep-out at {i.X + i.W / 2:0},{i.Y + i.H / 2:0}"));

        // Changing FlashCenterExclusionPercent triggers the dashed keep-out ring render without throwing.
        scene.SettingChanged(nameof(AppSettings.FlashCenterExclusionPercent));
        scene.Tick(0.2);
        using var surface = SKSurface.Create(new SKImageInfo(378, 600, SKColorType.Bgra8888, SKAlphaType.Premul));
        surface.Canvas.Clear(SKColors.Transparent);
        scene.Render(surface.Canvas, new SKRect(0, 0, 378, 1778), band);
    }

    // ---- EffectPreview host, WakeOnPageInput, nested Haptics hook, Feature controls ----

    [Fact]
    public async Task EffectPreview_instantiates_scene_by_convention_renders_headless_and_hooks_page_and_nested_haptics()
    {
        await AvaloniaTestDispatcher.RunAsync(() =>
        {
            EnsureApp();

            // Convention: Scene="flash" creates FlashPreviewScene.
            var flashPreview = new EffectPreview { Scene = "flash", Width = 360, Height = 640 };
            Assert.IsType<FlashPreviewScene>(flashPreview.Driver?.Scene);

            // Headless render without throwing, PanelQuiet holds preview without disabling AllowAmbientLoops,
            // and clearing Scene to null drops the scene cleanly.
            var prevSession = CoreSession.IsSessionRunningProvider;
            var prevAutoPerf = CoreSettings.Current.AutoPerformanceMode;
            var prevMotion = CoreSettings.Current.MotionLevel;
            var prevPerf = CoreSettings.Current.PerformanceMode;
            var prevLighter = CoreSettings.Current.LighterEffects;
            var prevGentle = CoreSettings.Current.GentleVisuals;
            var host = new Window { Width = 400, Height = 680, Content = flashPreview };
            try
            {
                CoreSettings.Current.MotionLevel = MotionLevel.Full;
                CoreSettings.Current.PerformanceMode = false;
                CoreSettings.Current.AutoPerformanceMode = true;
                CoreSettings.Current.LighterEffects = LighterEffectsMode.Off;
                CoreSettings.Current.GentleVisuals = false;
                host.Show();
                Dispatcher.UIThread.RunJobs();
                flashPreview.Driver!.Open();
                RunScene(flashPreview.Driver.Scene, 1.5);
                flashPreview.Repaint();
                using var rtb = new RenderTargetBitmap(new PixelSize(400, 680), new Vector(96, 96));
                rtb.Render(flashPreview);

                // PanelQuiet holds the preview, without turning off Env.AllowAmbientLoops for show-time surfaces.
                CoreSession.IsSessionRunningProvider = () => true;
                Assert.True(global::ConditioningControlPanel.Avalonia.Controls.AmbientFxCanvas.Env.PanelQuiet);
                Assert.True(global::ConditioningControlPanel.Avalonia.Controls.AmbientFxCanvas.Env.AllowAmbientLoops);
                global::ConditioningControlPanel.Avalonia.Controls.AmbientFxCanvas.Env.RaiseMotionGateChanged();
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(PreviewPace.Hold, flashPreview.Driver.Pace);
                Assert.False(flashPreview.IsTicking);

                // Clearing Scene to null drops the driver/scene and renders without throwing.
                flashPreview.Scene = null;
                Dispatcher.UIThread.RunJobs();
                Assert.Null(flashPreview.Driver);
                rtb.Render(flashPreview);
            }
            finally
            {
                CoreSession.IsSessionRunningProvider = prevSession;
                CoreSettings.Current.AutoPerformanceMode = prevAutoPerf;
                CoreSettings.Current.MotionLevel = prevMotion;
                CoreSettings.Current.PerformanceMode = prevPerf;
                CoreSettings.Current.LighterEffects = prevLighter;
                CoreSettings.Current.GentleVisuals = prevGentle;
                host.Close();
            }

            // WakeOnPageInput hooks Slider, CheckBox and ComboBox on its owning page.
            double now = 0;
            var slider = new Slider { Minimum = 0, Maximum = 10, Value = 1 };
            var toggle = new CheckBox();
            var combo = new ComboBox { ItemsSource = new[] { "a", "b" }, SelectedIndex = 0 };
            var preview = new EffectPreview { Width = 300, Height = 300, WakeOnPageInput = true };
            var panel = new StackPanel();
            panel.Children.Add(slider);
            panel.Children.Add(toggle);
            panel.Children.Add(combo);
            panel.Children.Add(preview);
            var page = new UserControl { Content = panel, Width = 400, Height = 600 };
            var wakeWin = new Window { Width = 400, Height = 600, Content = page };
            try
            {
                var counting = new CountingScene(nameof(HapticSettings.GlobalIntensity), nameof(AudioSyncSettings.Sensitivity));
                preview.UseScene(counting, () => now);
                wakeWin.Show();
                Dispatcher.UIThread.RunJobs();

                now = 100;
                Assert.False(preview.Driver!.IsAwake);

                slider.Value = 5;
                Assert.True(preview.Driver.IsAwake);
                now += PreviewDriver.WakeSeconds + 1;
                Assert.False(preview.Driver.IsAwake);

                toggle.IsChecked = true;
                Assert.True(preview.Driver.IsAwake);
                now += PreviewDriver.WakeSeconds + 1;
                Assert.False(preview.Driver.IsAwake);

                combo.SelectedIndex = 1;
                Assert.True(preview.Driver.IsAwake);
                now += PreviewDriver.WakeSeconds + 1;
                Assert.False(preview.Driver.IsAwake);

                // Nested haptics settings (AppSettings.Haptics and AppSettings.Haptics.AudioSync) reach the scene.
                var prevIntensity = CoreSettings.Current.Haptics.GlobalIntensity;
                var prevSens = CoreSettings.Current.Haptics.AudioSync.Sensitivity;
                try
                {
                    CoreSettings.Current.Haptics.GlobalIntensity = prevIntensity > 0.5 ? 0.4 : 0.8;
                    Dispatcher.UIThread.RunJobs();
                    Assert.Equal(nameof(HapticSettings.GlobalIntensity), counting.LastChanged);
                    Assert.True(preview.Driver.IsAwake);

                    now += PreviewDriver.WakeSeconds + 1;
                    CoreSettings.Current.Haptics.AudioSync.Sensitivity = prevSens > 1.0 ? 0.8 : 1.5;
                    Dispatcher.UIThread.RunJobs();
                    Assert.Equal(nameof(AudioSyncSettings.Sensitivity), counting.LastChanged);
                    Assert.True(preview.Driver.IsAwake);
                }
                finally
                {
                    CoreSettings.Current.Haptics.GlobalIntensity = prevIntensity;
                    CoreSettings.Current.Haptics.AudioSync.Sensitivity = prevSens;
                }
            }
            finally { wakeWin.Close(); }

            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Flash_and_Visuals_feature_controls_host_EffectPreview()
    {
        await AvaloniaTestDispatcher.RunAsync(() =>
        {
            EnsureApp();

            foreach (UserControl control in new UserControl[] { new FlashFeatureControl(), new VisualsFeatureControl() })
            {
                var win = new Window { Width = 1100, Height = 800, Content = control };
                try
                {
                    win.Show();
                    Dispatcher.UIThread.RunJobs();
                    var preview = control.GetVisualDescendants().OfType<EffectPreview>().Single();
                    Assert.Equal("flash", preview.Scene);
                    Assert.IsType<FlashPreviewScene>(preview.Driver?.Scene);
                }
                finally { win.Close(); }
            }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public void Nothing_under_Controls_Preview_touches_media_packs_scrolller_audio_or_saves()
    {
        var root = RepoRoot();
        var dir = Path.Combine(root, "CCP.Avalonia", "Controls", "Preview");
        Assert.True(Directory.Exists(dir));
        var files = Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories);
        Assert.True(files.Length >= 5);
        string[] banned =
        {
            "GetChaosImagePaths", "GetNextImages", "LoadImageAsync", "ImagePaths", "assets/images", @"assets\images",
            "PackEncryption", "DecryptFile", "ContentPack", "ModResourceResolver", "Scrolller",
            "NAudio", "WaveOut", "LibVLC", "MediaPlayer", "SoundPlayer", "AudioService", "App.Audio", "PlaySound", "App.Haptics", "Services.Haptics",
            "Settings?.Save", "Settings.Save", "CoreSettings.Save", "SaveSettings", "App.Flash",
        };
        var hits = (from f in files
                    let text = File.ReadAllText(f)
                    from word in banned
                    where text.Contains(word, StringComparison.Ordinal)
                    select $"{Path.GetFileName(f)}: {word}").ToList();
        Assert.True(hits.Count == 0, "the preview reaches for real media or effects: " + string.Join(", ", hits));
    }

    private static string RepoRoot([CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", ".."));
}
