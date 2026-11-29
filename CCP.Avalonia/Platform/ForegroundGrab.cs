using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Threading;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Platform;

/// <summary>
/// Gives a typed-answer card (lock card, bubble count answer) the real keyboard foreground.
///
/// <para>Port of WPF <c>Services/UI/ForegroundGrab.cs</c> (ccp-bugs #1698): a plain
/// <c>SetForegroundWindow</c> / <c>Activate</c> fails silently while another process (e.g. Discord)
/// owns the foreground. On Windows this borrows the foreground thread's input state via
/// <c>AttachThreadInput</c> for one call (always detaching in <c>finally</c>); on X11 it calls
/// <see cref="X11Overlay.ActivateClickThrough"/>. <see cref="RecheckSoon"/> re-checks at
/// <see cref="DispatcherPriority.ContextIdle"/> once the show has settled, retakes on a miss, and
/// logs a warning. No key is ever injected; panic, Escape and Deactivated reclaim are unchanged.</para>
/// </summary>
internal static class ForegroundGrab
{
    internal enum Step
    {
        /// <summary>The target already owns the foreground: nothing to do.</summary>
        AlreadyOwned,
        /// <summary>The foreground is ours (or nobody's): a plain SetForegroundWindow is allowed.</summary>
        Direct,
        /// <summary>Another thread owns it: plain call first, borrow its input state if that misses.</summary>
        BorrowInput,
    }

    // Test seams (null in production).
    internal static Func<Window, bool>? TakeOverride;
    internal static Func<Window, bool>? OwnsOverride;

    /// <summary>Pure decision half, unit tested (no Win32).</summary>
    internal static Step Plan(IntPtr foreground, IntPtr target, uint foregroundThread, uint ourThread)
    {
        if (target != IntPtr.Zero && foreground == target) return Step.AlreadyOwned;
        if (foregroundThread == 0 || foregroundThread == ourThread) return Step.Direct;
        return Step.BorrowInput;
    }

    internal static IntPtr HandleOf(Window window)
    {
        try { return window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero; }
        catch { return IntPtr.Zero; }
    }

    /// <summary>Take the foreground for <paramref name="hwnd"/> on Windows. Returns true when it owns it after the call.</summary>
    public static bool Take(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero || !OperatingSystem.IsWindows()) return false;
        try
        {
            var fg = GetForegroundWindow();
            uint fgThread = fg == IntPtr.Zero ? 0 : GetWindowThreadProcessId(fg, out _);
            uint ours = GetCurrentThreadId();

            switch (Plan(fg, hwnd, fgThread, ours))
            {
                case Step.AlreadyOwned:
                    return true;
                case Step.Direct:
                    SetForegroundWindow(hwnd);
                    break;
                case Step.BorrowInput:
                    if (SetForegroundWindow(hwnd) && GetForegroundWindow() == hwnd) return true;
                    // Always detach in finally: threads left attached wedge keyboard input desktop-wide.
                    bool attached = false;
                    try
                    {
                        attached = AttachThreadInput(ours, fgThread, true);
                        BringWindowToTop(hwnd);
                        SetForegroundWindow(hwnd);
                    }
                    finally
                    {
                        if (attached) { try { AttachThreadInput(ours, fgThread, false); } catch { } }
                    }
                    break;
            }
            return GetForegroundWindow() == hwnd;
        }
        catch (Exception ex)
        {
            Log.Debug("ForegroundGrab: take failed: {E}", ex.Message);
            return false;
        }
    }

    /// <summary>Take the real foreground for <paramref name="window"/> using the platform's focus path.</summary>
    public static bool Take(Window window)
    {
        if (TakeOverride is { } custom) return custom(window);
        if (OperatingSystem.IsWindows()) return Take(HandleOf(window));
        // shortcut: native Wayland forbids unsolicited focus stealing; X11 takes input focus directly.
        return X11Overlay.ActivateClickThrough(window);
    }

    /// <summary>True when <paramref name="hwnd"/> owns the Windows foreground right now.</summary>
    public static bool Owns(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero || !OperatingSystem.IsWindows()) return false;
        try { return GetForegroundWindow() == hwnd; }
        catch { return false; }
    }

    /// <summary>True when <paramref name="window"/> owns the keyboard foreground right now.</summary>
    public static bool Owns(Window window)
    {
        if (OwnsOverride is { } custom) return custom(window);
        if (OperatingSystem.IsWindows()) return Owns(HandleOf(window));
        return window.IsActive;
    }

    /// <summary>
    /// Once the show has settled (ContextIdle: after layout and pending input), check the card really
    /// owns the keyboard; if not, take it again and re-run <paramref name="refocus"/>. One retry, one
    /// log line on a miss. <paramref name="stillWanted"/> is re-read at that moment so a card that was
    /// solved, closed or panicked in the meantime is left alone.
    /// </summary>
    public static void RecheckSoon(Window window, Func<bool> stillWanted, Action refocus, string who)
    {
        try
        {
            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    if (!stillWanted()) return;
                    if (OperatingSystem.IsWindows() && TakeOverride == null && HandleOf(window) == IntPtr.Zero) return;
                    if (Owns(window)) return;
                    bool ok = Take(window);
                    try { window.Activate(); } catch { }
                    refocus();
                    Log.Warning("{Who}: shown without the keyboard foreground, retake {Result}",
                        who, ok ? "worked" : "failed (a click on the card gives it the keyboard)");
                }
                catch (Exception ex) { Log.Debug("ForegroundGrab: recheck failed: {E}", ex.Message); }
            }, DispatcherPriority.ContextIdle);
        }
        catch (Exception ex) { Log.Debug("ForegroundGrab: recheck not queued: {E}", ex.Message); }
    }

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern bool BringWindowToTop(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    [DllImport("user32.dll")] private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
}
