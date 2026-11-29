using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Windows.EmiDesk;

public partial class EmiDeskWindow
{
    private static readonly FontFamily GlassPixelFont =
        new("avares://CCP.Avalonia/Resources/emi/fonts#Press Start 2P, Consolas, monospace");

    // WPF Services/EmiDesk/EmiChannels.cs:468-567: film strip with sprockets, play glyph, title, and scanlines.
    internal sealed class VideoPainter
    {
        private readonly double _w, _h;
        private readonly string _path;
        private readonly List<Rectangle> _scan = new(6);

        private VideoPainter(double w, double h, string path) { _w = w; _h = h; _path = path; }
        internal string Path => _path;

        internal static VideoPainter? TryBuild(double w, double h) =>
            EmiOffers.RandomVideo() is { } path ? new VideoPainter(w, h, path) : null;

        internal void Attach(Canvas host)
        {
            host.Children.Add(new Rectangle
            {
                Width = _w, Height = _h, IsHitTestVisible = false,
                Fill = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                    GradientStops = new GradientStops { new(Color.FromRgb(0x3A, 0x24, 0x50), 0), new(Color.FromRgb(0x8B, 0x2C, 0x6A), 1) }
                }
            });

            double hole = Math.Max(2, _h * 0.055);
            for (double x = hole; x < _w - hole; x += hole * 2.2)
            {
                AddGlassBox(host, x, hole * 0.5, hole, hole, "#F5F0E1", 0.35);
                AddGlassBox(host, x, _h - hole * 1.5, hole, hole, "#F5F0E1", 0.35);
            }

            double r = Math.Min(_w, _h) * 0.20;
            var disc = new Ellipse { Width = r * 2, Height = r * 2, Fill = new SolidColorBrush(Color.FromArgb(0x8C, 0, 0, 0)), IsHitTestVisible = false };
            Canvas.SetLeft(disc, _w / 2 - r); Canvas.SetTop(disc, _h / 2 - r);
            host.Children.Add(disc);

            host.Children.Add(new Polygon
            {
                Fill = Brush.Parse("#FF69B4"), IsHitTestVisible = false,
                Points = new List<Point>
                {
                    new(_w / 2 - r * 0.35, _h / 2 - r * 0.55),
                    new(_w / 2 + r * 0.60, _h / 2),
                    new(_w / 2 - r * 0.35, _h / 2 + r * 0.55)
                }
            });

            var name = new TextBlock
            {
                Text = EmiOffers.DisplayName(_path), FontFamily = GlassPixelFont, FontSize = Math.Max(5, _h * 0.075),
                Foreground = Brush.Parse("#F5F0E1"), MaxWidth = Math.Max(1, _w - 6),
                TextTrimming = TextTrimming.CharacterEllipsis, IsHitTestVisible = false
            };
            Canvas.SetLeft(name, 3); Canvas.SetTop(name, _h - Math.Max(9, _h * 0.16));
            host.Children.Add(name);

            for (int i = 0; i < 6; i++)
                _scan.Add(AddGlassBox(host, 0, 0, _w, Math.Max(1.5, _h * 0.04), "#F5F0E1", 0.06));
        }

        internal void Tick(double ms)
        {
            double step = _h / _scan.Count, drift = (ms / 40.0) % step;
            for (int i = 0; i < _scan.Count; i++)
            {
                Canvas.SetTop(_scan[i], i * step + drift - step);
                _scan[i].Opacity = 0.04 + 0.03 * Math.Sin(ms / 300.0 + i);
            }
        }
    }

    // WPF Services/EmiDesk/EmiChannels.cs:574-625: up to four rotated still-frame tiles pulsing on dark glass.
    internal sealed class BurstPainter : IDisposable
    {
        private const int DecodeWidth = 96;
        private readonly double _w, _h;
        private readonly List<Bitmap> _bitmaps;
        private readonly List<Image> _tiles = new(4);

        private BurstPainter(double w, double h, List<Bitmap> bitmaps) { _w = w; _h = h; _bitmaps = bitmaps; }

        internal static BurstPainter? TryBuild(double w, double h)
        {
            var files = EmiOffers.RandomImages(4);
            var bitmaps = new List<Bitmap>(files.Count);
            foreach (var file in files)
            {
                try { using var stream = System.IO.File.OpenRead(file); bitmaps.Add(Bitmap.DecodeToWidth(stream, DecodeWidth)); }
                catch (Exception ex) { Log.Debug(ex, "[EmiDesk] burst thumbnail failed for {Path}", file); }
            }
            return bitmaps.Count == 0 ? null : new BurstPainter(w, h, bitmaps);
        }

        internal void Attach(Canvas host)
        {
            AddGlassBox(host, 0, 0, _w, _h, "#0E0E1C", 1);
            double tile = Math.Min(_w, _h) * 0.52;
            for (int i = 0; i < _bitmaps.Count; i++)
            {
                var img = new Image
                {
                    Source = _bitmaps[i], Width = tile, Height = tile, Stretch = Stretch.UniformToFill,
                    IsHitTestVisible = false, RenderTransformOrigin = RelativePoint.Center,
                    RenderTransform = new RotateTransform((i % 2 == 0 ? -1 : 1) * (4 + i * 2))
                };
                Canvas.SetLeft(img, (i % 2) * (_w - tile) * 0.85 + _w * 0.06);
                Canvas.SetTop(img, (i / 2) * (_h - tile) * 0.85 + _h * 0.06);
                _tiles.Add(img); host.Children.Add(img);
            }
        }

        internal void Tick(double ms)
        {
            for (int i = 0; i < _tiles.Count; i++)
                _tiles[i].Opacity = 0.35 + 0.65 * (1.0 - (((ms / 900.0) + i * 0.37) % 1.0));
        }

        public void Dispose()
        {
            foreach (var tile in _tiles) tile.Source = null;
            _tiles.Clear();
            foreach (var bmp in _bitmaps) bmp.Dispose();
            _bitmaps.Clear();
        }
    }
}
