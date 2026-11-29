using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using ConditioningControlPanel.Emblems;

namespace ConditioningControlPanel.Avalonia.Controls.Rows
{
    /// <summary>
    /// Readable Rows reach (WPF <c>Controls/Rows/DoorLabel.cs</c>, f1a7638472): the caption of an
    /// entry in a door list (Studio rack, Settings mini-rail) in the row label look: 16 Bold Nunito
    /// in 70% TextLight + 30% hue, like <see cref="RowLabel"/>. No emblem: the door keeps its own
    /// chip or icon beside it.
    ///
    /// <para>A TextBlock on purpose, so code that holds an entry's caption as a TextBlock keeps
    /// working, and a door's on/off dimming stays Opacity. Foreground is set locally so hover/checked
    /// triggers on the host leave it readable; it wraps rather than trims.</para>
    /// </summary>
    public class DoorLabel : TextBlock
    {
        /// <summary>Resource key of the brush whose colour tints this label; null = inherited RowHue, then PinkBrush.</summary>
        public static readonly StyledProperty<string?> HueKeyProperty =
            AvaloniaProperty.Register<DoorLabel, string?>(nameof(HueKey));

        private static readonly StyledProperty<IBrush?> HueBrushProperty =
            AvaloniaProperty.Register<DoorLabel, IBrush?>("HueBrush");

        private static readonly StyledProperty<IBrush?> FallbackBrushProperty =
            AvaloniaProperty.Register<DoorLabel, IBrush?>("FallbackBrush");

        private static readonly StyledProperty<IBrush?> TextLightBrushProperty =
            AvaloniaProperty.Register<DoorLabel, IBrush?>("TextLightBrush");

        private IDisposable? _hueBinding;

        public DoorLabel()
        {
            FontFamily = RowFonts.Nunito;
            FontSize = RowFonts.DoorSize;
            FontWeight = FontWeight.Bold;
            TextWrapping = TextWrapping.Wrap;
            TextTrimming = TextTrimming.None;
            VerticalAlignment = VerticalAlignment.Center;
            Bind(FallbackBrushProperty, this.GetResourceObservable("PinkBrush"));
            Bind(TextLightBrushProperty, this.GetResourceObservable("TextLightBrush"));
            Repaint();
        }

        public string? HueKey
        {
            get => GetValue(HueKeyProperty);
            set => SetValue(HueKeyProperty, value);
        }

        /// <summary>The colour this label is tinted with right now (own key, inherited, PinkBrush).</summary>
        public Color EffectiveHue
        {
            get
            {
                if (GetValue(HueBrushProperty) is ISolidColorBrush own && own.Color.A != 0)
                    return own.Color;
                if (!string.IsNullOrEmpty(HueKey) && RowHue.FindBrush(this, HueKey) is ISolidColorBrush keyBrush && keyBrush.Color.A != 0)
                    return keyBrush.Color;
                return RowHue.Resolve(this, Colors.Transparent,
                    GetValue(FallbackBrushProperty) ?? RowHue.FindBrush(this, "PinkBrush"));
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            Repaint();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == HueKeyProperty)
            {
                OnHueKey(change.GetNewValue<string?>());
                return;
            }
            if (change.Property == HueBrushProperty
                || change.Property == FallbackBrushProperty
                || change.Property == TextLightBrushProperty
                || change.Property == RowHue.HueProperty
                || change.Property == ThemeVariantScope.ActualThemeVariantProperty)
            {
                Repaint();
            }
        }

        private void OnHueKey(string? key)
        {
            _hueBinding?.Dispose();
            _hueBinding = null;
            if (string.IsNullOrEmpty(key))
            {
                ClearValue(HueBrushProperty);
            }
            else
            {
                _hueBinding = Bind(HueBrushProperty, this.GetResourceObservable(key));
            }
            Repaint();
        }

        private void Repaint()
        {
            var lightBrush = GetValue(TextLightBrushProperty) ?? RowHue.FindBrush(this, "TextLightBrush");
            var light = lightBrush is ISolidColorBrush l ? RowHue.ToArgb(l.Color) : EmblemPalette.TextLight;
            Foreground = RowHue.Brush(EmblemPalette.LabelTint(light, RowHue.ToArgb(EffectiveHue)));
        }
    }
}
