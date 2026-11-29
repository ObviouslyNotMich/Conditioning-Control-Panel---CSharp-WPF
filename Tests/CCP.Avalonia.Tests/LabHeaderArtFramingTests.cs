using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Views.Controls.Companion;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>WPF MainWindow.xaml.cs:2963-2987 (labHeroMap) + :3084-3151 (ApplyArtFraming):
/// Intake (SurfaceIntakeStrip) and AI memory (SurfacePageHeader) header art framing across
/// attach, mod switch, unframed mod override, corrupt fallback, detach and reattach.</summary>
public sealed class LabHeaderArtFramingTests
{
    [Fact]
    public void IntakeAndAiMemoryHeadersFrameModArtResetOnStockAndCleanUpOnDetach()
    {
        AvaloniaTestDispatcher.Run(() =>
        {
            if (Application.Current is null)
                global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                    .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                    .SetupWithoutStarting();
            LocalizationManager.Instance.SetLanguage("en");

            var dir = Directory.CreateTempSubdirectory("ccp-lab-header-framing-");
            var png = Path.Combine(dir.FullName, "art.png");
            var corrupt = Path.Combine(dir.FullName, "corrupt.png");
            using (var image = new WriteableBitmap(new PixelSize(200, 100), new Vector(96, 96)))
                image.Save(png);
            File.WriteAllText(corrupt, "not a png");

            const string intakePath = "features/lab_quiz_hero.png";
            const string aiPath = "features/lab_aimemory_hero.png";

            // Backslash + uppercase keys verify case/separator-insensitive matching (WPF MainWindow.xaml.cs:3140-3146).
            var framedMap = new Dictionary<string, Dictionary<string, ModArtFraming>>
            {
                [intakePath.Replace('/', '\\').ToUpperInvariant()] = new()
                {
                    [ModArtFramingRegistry.SurfaceIntakeStrip.ToUpperInvariant()] = new ModArtFraming { CenterX = 0.3, CenterY = 0.4, Zoom = 2.0 },
                },
                [aiPath.Replace('/', '\\').ToUpperInvariant()] = new()
                {
                    [ModArtFramingRegistry.SurfacePageHeader.ToUpperInvariant()] = new ModArtFraming { CenterX = 0.3, CenterY = 0.4, Zoom = 2.0 },
                },
            };

            var framedMod = new ModPackage(new ModManifest { Id = "framed-lab", ArtFraming = framedMap }, null, false);
            var unframedMod = new ModPackage(new ModManifest { Id = "unframed-lab" }, null, false);
            var stockMod = new ModPackage(new ModManifest { Id = "stock" }, null, true);

            var active = framedMod;
            bool useCorrupt = false;
            var previousModProvider = CoreMods.ActiveModPackageProvider;
            var previousArtProvider = CoreModArt.OverridePathProvider;
            Window? window = null;
            try
            {
                CoreMods.ActiveModPackageProvider = () => active;
                CoreModArt.OverridePathProvider = path =>
                    active != stockMod && (path == intakePath || path == aiPath)
                        ? (useCorrupt ? corrupt : png)
                        : null;

                int handlersBefore = ModChangedCount();
                var intake = new GradedIntakeTabView();
                var aiGrid = new AiPermissionsGrid();
                var hostPanel = new StackPanel { Children = { intake, aiGrid } };
                window = new Window { Width = 1100, Height = 900, Content = hostPanel };
                window.Show();
                Dispatcher.UIThread.RunJobs();

                // Both views registered on attach (without coupling to child subscriptions).
                int handlersAttached = ModChangedCount();
                Assert.True(handlersAttached >= handlersBefore + 2);

                ImageBrush IntakeBrush() => Assert.IsType<ImageBrush>(intake.FindControl<Border>("GradedIntakeHeroArtHost")!.Background);
                ImageBrush AiBrush() => Assert.IsType<ImageBrush>(aiGrid.FindControl<Border>("LabAiMemoryHeroArt")!.Background);

                static void AssertRect(ImageBrush brush, double x, double y, double w, double h)
                {
                    Assert.Equal(RelativeUnit.Relative, brush.SourceRect.Unit);
                    Assert.Equal(x, brush.SourceRect.Rect.X, 5);
                    Assert.Equal(y, brush.SourceRect.Rect.Y, 5);
                    Assert.Equal(w, brush.SourceRect.Rect.Width, 5);
                    Assert.Equal(h, brush.SourceRect.Rect.Height, 5);
                }

                // 1. Framed mod override: exact ResolveViewbox for 2:1 source against 240:68 and 680:138.
                var intakeBrush = IntakeBrush();
                Assert.Equal(0.9, intakeBrush.Opacity);
                Assert.Equal(AlignmentX.Right, intakeBrush.AlignmentX);
                Assert.Equal(Stretch.UniformToFill, intakeBrush.Stretch);
                AssertRect(intakeBrush, 0.05, 0.2583333, 0.5, 0.2833333);

                var aiBrush = AiBrush();
                Assert.Equal(1.0, aiBrush.Opacity);
                Assert.Equal(Stretch.UniformToFill, aiBrush.Stretch);
                AssertRect(aiBrush, 0.05, 0.2985294, 0.5, 0.2029412);

                // 2. Unframed mod override: honest centre crop for each surface aspect (not 0,0,1,1).
                active = unframedMod;
                CoreMods.RaiseModChanged(null, unframedMod);
                Dispatcher.UIThread.RunJobs();
                AssertRect(IntakeBrush(), 0.0, 0.2166667, 1.0, 0.5666667);
                AssertRect(AiBrush(), 0.0, 0.2970588, 1.0, 0.4058824);

                // 3. Switch back to stock mod: resets to shipped art and full (0,0,1,1) viewbox.
                active = stockMod;
                CoreMods.RaiseModChanged(null, stockMod);
                Dispatcher.UIThread.RunJobs();
                AssertRect(IntakeBrush(), 0, 0, 1, 1);
                AssertRect(AiBrush(), 0, 0, 1, 1);

                // 4. Corrupt override file: falls back to shipped art with shipped (0,0,1,1) viewbox.
                active = framedMod;
                useCorrupt = true;
                CoreMods.RaiseModChanged(null, framedMod);
                Dispatcher.UIThread.RunJobs();
                AssertRect(IntakeBrush(), 0, 0, 1, 1);
                AssertRect(AiBrush(), 0, 0, 1, 1);

                // 5. Detach unsubscribes ModChanged; switching while detached is picked up on reattach.
                window.Content = null;
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(handlersBefore, ModChangedCount());

                useCorrupt = false;
                CoreMods.RaiseModChanged(null, framedMod);
                Dispatcher.UIThread.RunJobs();

                window.Content = hostPanel;
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(handlersAttached, ModChangedCount());
                AssertRect(IntakeBrush(), 0.05, 0.2583333, 0.5, 0.2833333);
                AssertRect(AiBrush(), 0.05, 0.2985294, 0.5, 0.2029412);
            }
            finally
            {
                CoreMods.ActiveModPackageProvider = previousModProvider;
                CoreModArt.OverridePathProvider = previousArtProvider;
                window?.Close();
                dir.Delete(true);
            }
        });
    }

    private static int ModChangedCount()
        => (typeof(CoreMods).GetField(nameof(CoreMods.ModChanged), BindingFlags.Static | BindingFlags.NonPublic)!
            .GetValue(null) as Delegate)?.GetInvocationList().Length ?? 0;
}
