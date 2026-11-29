using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.LogicalTree;
using ConditioningControlPanel.Avalonia.Controls.Rows;

namespace ConditioningControlPanel.Avalonia.Views.Features
{
    /// <summary>
    /// PORTED from ConditioningControlPanel/Features/SessionLock.cs: the XAML marker for "this
    /// control sets a value a running session OWNS" (dosage; comfort stays unmarked). See the WPF
    /// class remarks for the classification rule. MainShellWindow.SessionFeatureLock.cs sweeps it.
    /// </summary>
    public sealed class SessionLock : AvaloniaObject
    {
        public static readonly AttachedProperty<bool> OwnedProperty =
            AvaloniaProperty.RegisterAttached<SessionLock, Control, bool>("Owned");

        private static readonly AttachedProperty<IDisposable?> SavedToolTipOverrideProperty =
            AvaloniaProperty.RegisterAttached<SessionLock, Control, IDisposable?>("SavedToolTipOverride");

        private static readonly AttachedProperty<bool> ToolTipSavedProperty =
            AvaloniaProperty.RegisterAttached<SessionLock, Control, bool>("ToolTipSaved");

        public static void SetOwned(Control element, bool value) => element.SetValue(OwnedProperty, value);
        public static bool GetOwned(Control element) => element.GetValue(OwnedProperty);

        /// <summary>True while a lock has borrowed this element's tool tip (RowComboFit stands aside).</summary>
        internal static bool HoldsToolTip(AvaloniaObject element) => element.GetValue(ToolTipSavedProperty);

        /// <summary>WPF ApplyLockToolTip (8c038583a8): borrow the tooltip while locked (via an
        /// Animation-priority overlay so authored values, bindings and UnsetValue stay intact
        /// underneath), show it on disabled controls, release RowComboFit first, and re-measure
        /// RowComboFit after unlock. Idempotent both ways; unlocked with nothing saved is a no-op.</summary>
        internal static void ApplyLockToolTip(Control element, bool locked, string? reason)
        {
            if (element == null) return;

            if (locked)
            {
                if (!element.GetValue(ToolTipSavedProperty))
                {
                    if (element is ComboBox fit) RowComboFit.ReleaseTip(fit);
                    element.SetValue(ToolTipSavedProperty, true);
                }
                element.GetValue(SavedToolTipOverrideProperty)?.Dispose();
                element.SetValue(SavedToolTipOverrideProperty,
                    element.SetValue(ToolTip.TipProperty, reason, BindingPriority.Animation));
                ToolTip.SetShowOnDisabled(element, true);
                return;
            }

            if (!element.GetValue(ToolTipSavedProperty)) return;

            element.GetValue(SavedToolTipOverrideProperty)?.Dispose();
            element.ClearValue(SavedToolTipOverrideProperty);
            element.ClearValue(ToolTipSavedProperty);
            element.ClearValue(ToolTip.ShowOnDisabledProperty);

            if (element is ComboBox fitted) RowComboFit.Refresh(fitted);
        }

        /// <summary>Every marked control under <paramref name="root"/>, collapsed ones included
        /// (logical tree, so a hidden tab is still painted - WPF FindOwnedControls).</summary>
        internal static IEnumerable<Control> FindOwnedControls(Control root) =>
            root.GetLogicalDescendants().OfType<Control>().Where(GetOwned);
    }
}
