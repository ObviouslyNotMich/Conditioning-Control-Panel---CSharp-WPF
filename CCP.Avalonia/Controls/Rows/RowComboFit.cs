using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ConditioningControlPanel.Localization;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Controls.Rows
{
    /// <summary>
    /// Readable Rows (WPF <c>Controls/Rows/RowComboFit.cs</c>, cc6f0aa976 + 8c038583a8 + 90d988a3b1):
    /// a combo on a rows-look row shows its longest value whole.
    /// <list type="bullet">
    /// <item>The box grows (MinWidth, which beats a fixed Width) to its widest item, measured in its own
    /// face, whatever filled the items (XAML, code, monitor or device lists) and in whatever language.</item>
    /// <item>It never takes more than <see cref="RowShare"/> of its row (nor <see cref="HardCap"/>), so the
    /// label column keeps its room; the authored Width/MinWidth stays the floor.</item>
    /// <item>Only past that cap (a long device or file name, a narrow window) the value ends in an
    /// ellipsis and the box's tool tip carries the whole value above the box's own tip.</item>
    /// </list>
    /// A box that stretches across its column (device pickers) is never widened; it only trims.
    /// </summary>
    public static class RowComboFit
    {
        /// <summary>Presenter margin 8+2, arrow column 18, border 1+1 and one pixel of rounding.</summary>
        public const double Chrome = 8 + 2 + 18 + 2 + 1;

        /// <summary>Most of its row a box may take, so the label keeps at least the rest.</summary>
        public const double RowShare = 0.6;

        /// <summary>Most a box may take on any row.</summary>
        public const double HardCap = 360;

        /// <summary>A list this long (the font pickers: every installed family) keeps its widest-item width
        /// until its items, face or language change, so a resize does not re-measure hundreds of names.
        /// Shorter lists re-measure every pass, as their items may be relabelled in place.</summary>
        internal const int CacheFromItems = 40;

        public static readonly AttachedProperty<bool> FitProperty =
            AvaloniaProperty.RegisterAttached<Control, bool>("Fit", typeof(RowComboFit), false);

        public static bool GetFit(AvaloniaObject d) => d.GetValue(FitProperty);
        public static void SetFit(AvaloniaObject d, bool value) => d.SetValue(FitProperty, value);

        private static readonly AttachedProperty<FitState?> StateProperty =
            AvaloniaProperty.RegisterAttached<Control, FitState?>("State", typeof(RowComboFit), null);

        static RowComboFit()
        {
            FitProperty.Changed.AddClassHandler<ComboBox>(OnFitChanged);
        }

        private sealed class FitState
        {
            public ComboBox Box = null!;
            public double OriginalMinWidth;
            public Control? Row;
            public bool OwnTip;
            public IDisposable? TipOverride;      // Animation-priority overlay so authored tip/bindings stay intact
            public bool Queued;
            public EventHandler? OnLanguage;
            public int ItemsVersion;              // bumped on every item list change
            public string? NeedKey;               // what the cached Need was measured for
            public double NeedValue;
        }

        private static void OnFitChanged(ComboBox c, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.NewValue is not true || c.GetValue(StateProperty) != null) return;
            var st = new FitState { Box = c, OriginalMinWidth = c.MinWidth };
            c.SetValue(StateProperty, st);
            c.ItemsView.CollectionChanged += (_, _) => { st.ItemsVersion++; Queue(st); };
            c.SelectionChanged += (_, _) => Queue(st);
            c.SizeChanged += (_, _) => Apply(st);
            c.TemplateApplied += (_, _) => Queue(st);
            c.AttachedToVisualTree += (_, _) => OnAttached(st);
            c.DetachedFromVisualTree += (_, _) => OnDetached(st);
            if (c.IsAttachedToVisualTree()) OnAttached(st);
        }

        private static void OnAttached(FitState st)
        {
            // Pages re-read {loc:Str} item bindings on a language switch without touching the item list,
            // so the box re-measures then too. Subscribed while attached only.
            if (st.OnLanguage == null)
            {
                st.OnLanguage = (_, _) => Queue(st);
                LocalizationManager.Instance.LanguageChanged += st.OnLanguage;
            }
            Apply(st);
        }

        private static void OnDetached(FitState st)
        {
            if (st.OnLanguage != null) LocalizationManager.Instance.LanguageChanged -= st.OnLanguage;
            st.OnLanguage = null;
            if (st.Row != null)
            {
                st.Row.SizeChanged -= RowSizeChanged;
                st.Row = null;
            }
        }

        private static void Queue(FitState st)
        {
            if (st.Queued) return;
            st.Queued = true;
            Dispatcher.UIThread.Post(() =>
            {
                st.Queued = false;
                Apply(st);
            }, DispatcherPriority.Normal);
        }

        /// <summary>Re-measures now (tests, and every size change).</summary>
        public static void Refresh(ComboBox c)
        {
            if (c.GetValue(StateProperty) is FitState st) Apply(st);
        }

        private static void Apply(FitState st)
        {
            var c = st.Box;
            try
            {
                if (!GetFit(c)) return;
                HookRow(st);
                double need = CachedNeed(st);
                bool stretches = double.IsNaN(c.Width) && c.HorizontalAlignment == HorizontalAlignment.Stretch;
                if (!stretches)
                {
                    double min = Math.Max(st.OriginalMinWidth, Math.Min(need, Cap(c)));
                    if (Math.Abs(c.MinWidth - min) > 0.5) c.MinWidth = min;
                }
                Trim(c);
                Tip(st);
            }
            catch (Exception ex) { Log.Debug("RowComboFit: {E}", ex.Message); }
        }

        /// <summary>The row's width bounds the box, so a row that changes width re-measures it.</summary>
        private static void HookRow(FitState st)
        {
            var row = st.Box.GetVisualParent() as Control ?? st.Box.Parent as Control;
            if (ReferenceEquals(row, st.Row)) return;
            if (st.Row != null) st.Row.SizeChanged -= RowSizeChanged;
            st.Row = row;
            if (row != null) row.SizeChanged += RowSizeChanged;
        }

        private static void RowSizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged || sender is not Panel p) return;
            foreach (var child in p.Children.OfType<ComboBox>())
                if (child.GetValue(StateProperty) is FitState st && ReferenceEquals(st.Row, p)) Queue(st);
        }

        /// <summary>
        /// The widest the box may grow: <see cref="RowShare"/> of a Grid row it sits in (the label keeps
        /// the rest), and never past <see cref="HardCap"/>. A box in a StackPanel line only meets the hard cap.
        /// </summary>
        internal static double Cap(ComboBox c)
        {
            double cap = HardCap;
            if ((c.GetVisualParent() ?? c.Parent) is Grid g && g.Bounds.Width > 0)
            {
                cap = Math.Min(cap, g.Bounds.Width * RowShare);
                // ...and never so wide that the rest of the row loses what it needs: a label in a star
                // column can wrap down to its longest word, one in an Auto column keeps its width, and
                // every other part of the row (a refresh button, a value) keeps its own.
                double others = c.Margin.Left + c.Margin.Right;
                bool measured = true;
                foreach (var child in g.Children)
                {
                    if (ReferenceEquals(child, c) || !child.IsVisible) continue;
                    if (Grid.GetRow(child) != Grid.GetRow(c)) continue;
                    double margins = child.Margin.Left + child.Margin.Right;
                    if (child is RowLabel label && InStarColumn(g, label) && label.TextPart is { } tb && !string.IsNullOrEmpty(tb.Text))
                    {
                        if (tb.Bounds.Width <= 0) { measured = false; continue; }
                        others += label.Bounds.Width - tb.Bounds.Width + LongestWord(tb) + 2 + margins;
                    }
                    else others += child.Bounds.Width + margins;
                }
                if (measured) cap = Math.Min(cap, g.Bounds.Width - others);
            }
            return cap;
        }

        private static bool InStarColumn(Grid g, Control el)
        {
            int col = Grid.GetColumn(el);
            return col < g.ColumnDefinitions.Count ? g.ColumnDefinitions[col].Width.IsStar : g.ColumnDefinitions.Count == 0;
        }

        private static double LongestWord(TextBlock tb)
        {
            if (tb.FontSize <= 0 || double.IsNaN(tb.FontSize) || string.IsNullOrEmpty(tb.Text)) return 0;
            double word = 0;
            var face = new Typeface(tb.FontFamily, tb.FontStyle, tb.FontWeight, tb.FontStretch);
            foreach (var w in tb.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                word = Math.Max(word, new FormattedText(w, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    face, tb.FontSize, Brushes.White).Width);
            return word;
        }

        private static double CachedNeed(FitState st)
        {
            var c = st.Box;
            if (c.ItemsView.Count < CacheFromItems) return Need(c);
            double scale = TopLevel.GetTopLevel(c)?.RenderScaling ?? 1.0;
            string key = string.Join("|", st.ItemsVersion, c.ItemsView.Count, c.FontFamily?.Name, c.FontStyle, c.FontWeight,
                c.FontStretch, c.FontSize.ToString(CultureInfo.InvariantCulture), scale.ToString(CultureInfo.InvariantCulture),
                DisplayPath(c), LocalizationManager.Instance.CurrentLanguage);
            if (key != st.NeedKey)
            {
                st.NeedValue = Need(c);
                st.NeedKey = key;
            }
            return st.NeedValue;
        }

        /// <summary>The width the widest item needs, box chrome included.</summary>
        internal static double Need(ComboBox c)
        {
            double widest = 0;
            foreach (var item in c.ItemsView) widest = Math.Max(widest, ItemWidth(c, item));
            return widest <= 0 ? 0 : Math.Ceiling(widest + Chrome);
        }

        /// <summary>What an item shows as text (ComboBoxItem content, a TextBlock, a row of them, a string,
        /// the DisplayMemberBinding property), or null when it shows none.</summary>
        public static string? TextOf(ComboBox c, object? item)
        {
            object? content = item is ComboBoxItem ci ? ci.Content : item;
            switch (content)
            {
                case null: return null;
                case string s: return s;
                case TextBlock tb: return tb.Text;
                case Panel p:
                    var sb = new StringBuilder();
                    foreach (var t in p.Children.OfType<TextBlock>())
                    {
                        if (sb.Length > 0) sb.Append(' ');
                        sb.Append(t.Text);
                    }
                    return sb.ToString();
                case Control: return null;
            }
            if (DisplayPath(c) is { Length: > 0 } path)
            {
                var prop = content.GetType().GetProperty(path);
                if (prop != null) return prop.GetValue(content)?.ToString();
            }
            return content.ToString();
        }

        private static string? DisplayPath(ComboBox c) =>
            c.DisplayMemberBinding is ReflectionBinding rb ? rb.Path : null;

        /// <summary>The width of an item's value in the box's face, plus any non-text part beside it
        /// (the V2 pill on the motion pickers).</summary>
        public static double ItemWidth(ComboBox c, object? item)
        {
            string? text = TextOf(c, item);
            double w = string.IsNullOrEmpty(text) ? 0 : TextWidth(c, text);
            if ((item is ComboBoxItem ci ? ci.Content : item) is Panel p)
            {
                foreach (var child in p.Children)
                {
                    if (child is TextBlock) continue;
                    child.Measure(Size.Infinity);
                    w += child.DesiredSize.Width;
                }
            }
            return w;
        }

        public static double TextWidth(ComboBox c, string text)
        {
            if (string.IsNullOrEmpty(text) || c.FontSize <= 0 || double.IsNaN(c.FontSize)) return 0;
            var face = new Typeface(c.FontFamily, c.FontStyle, c.FontWeight, c.FontStretch);
            var ft = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, face,
                c.FontSize, Brushes.White);
            return ft.WidthIncludingTrailingWhitespace;
        }

        /// <summary>The room the box gives its value: its width less the chrome.</summary>
        public static double Room(ComboBox c) => c.Bounds.Width - Chrome;

        /// <summary>The selection box's own TextBlock (the presenter's), so a value past the cap ends in an
        /// ellipsis instead of being cut at the arrow.</summary>
        internal static TextBlock? ValueText(ComboBox c)
        {
            var cp = c.GetVisualDescendants().OfType<ContentPresenter>()
                .FirstOrDefault(x => ReferenceEquals(x.TemplatedParent, c));
            if (cp == null) return null;
            if (cp.Child is TextBlock tb) return tb;
            return cp.GetVisualChildren().OfType<TextBlock>().FirstOrDefault();
        }

        private static void Trim(ComboBox c)
        {
            if (ValueText(c) is { } tb && tb.TextTrimming != TextTrimming.CharacterEllipsis)
                tb.TextTrimming = TextTrimming.CharacterEllipsis;
        }

        /// <summary>True when the shown value does not fit the box (so it is trimmed).</summary>
        public static bool SelectionCut(ComboBox c)
        {
            if (c.SelectedItem == null || c.Bounds.Width <= 0) return false;
            return ItemWidth(c, c.SelectedItem) > Room(c) + 0.5;
        }

        /// <summary>A trimmed value puts the whole value in the box's tool tip, above the box's own tip.
        /// While a session lock (or offline mode) has borrowed the tip through
        /// <see cref="Views.Features.SessionLock.ApplyLockToolTip"/>, the lock's reason wins and nothing
        /// here runs: <see cref="ReleaseTip"/> / <see cref="Refresh"/> hand it back and forth.</summary>
        private static void Tip(FitState st)
        {
            var c = st.Box;
            if (Views.Features.SessionLock.HoldsToolTip(c)) return;
            bool cut = SelectionCut(c);
            if (!cut)
            {
                if (st.OwnTip) Restore(st);
                return;
            }
            string value = TextOf(c, c.SelectedItem) ?? "";
            var baseTip = c.GetBaseValue(ToolTip.TipProperty);
            object? authored = baseTip.HasValue ? baseTip.Value : null;
            var tip = new StackPanel { MaxWidth = 420 };
            tip.Children.Add(new TextBlock { Text = value, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap });
            if (authored is string a && a.Length > 0)
                tip.Children.Add(new TextBlock { Text = a, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
            st.TipOverride?.Dispose();
            st.TipOverride = c.SetValue(ToolTip.TipProperty, tip, BindingPriority.Animation);
            st.OwnTip = true;
        }

        /// <summary>Puts the box's own tip back before a lock saves it, so the lock never saves our
        /// full-value tip (which would come back stale after the session).</summary>
        internal static void ReleaseTip(ComboBox c)
        {
            if (c.GetValue(StateProperty) is FitState st && st.OwnTip) Restore(st);
        }

        private static void Restore(FitState st)
        {
            st.OwnTip = false;
            st.TipOverride?.Dispose();
            st.TipOverride = null;
        }
    }
}
