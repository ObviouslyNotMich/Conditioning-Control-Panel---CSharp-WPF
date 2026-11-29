// WPF Services/Haptics/LockdownDoseKeeper.cs:217-543 on origin/main, reusing Core LockdownDoseRules and LockdownDoseRecovery.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Threading;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Haptics;
using ConditioningControlPanel.Services.Possession;
using ConditioningControlPanel.Services.Safety;
using Newtonsoft.Json;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Windows;

public partial class MainShellWindow
{
    private bool _doseEngineArmed, _doseEngineWasRunning, _doseEngineRequested, _doseEngineStarted, _doseBusy, _doseWasEmpty;
    private int _doseEngineIdle, _doseEngineGeneration, _doseRound, _doseIdle;
    private HashSet<string> _doseSnapshot = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _doseFlipped = new(StringComparer.OrdinalIgnoreCase);
    private DispatcherTimer? _doseEngineKickoff;

    private void InitializeLockdownDoseEngine()
    {
        if (LockdownService.Current is not { } ld) return;
        void OnUi(Action action)
        {
            if (Dispatcher.UIThread.CheckAccess()) action();
            else Dispatcher.UIThread.Post(action);
        }
        void Activate() => OnUi(() =>
        {
            if (!ld.IsActive || !CoreSettings.Current.LockdownDoseKeeperEnabled) { _doseEngineArmed = false; return; }
            _doseEngineArmed = true;
            _doseEngineWasRunning = CoreEngine.IsRunning;
            _doseEngineRequested = false;
            _doseEngineStarted = false;
            _doseEngineIdle = _doseIdle = _doseRound = 0;
            _doseFlipped.Clear();
            _doseSnapshot = new HashSet<string>(LockdownDoseRules.KeysOn(CoreSettings.Current), StringComparer.OrdinalIgnoreCase);
            _doseWasEmpty = LockdownDoseRules.DoseIsEmpty(CoreSettings.Current, Autonomy.IsEnabled);
            DeleteDoseRecovery();
            // WPF DoseKeeper:246-247: switching Lockdown on is the user's own act, so an old panic no longer holds the engine.
            PanicAftermath.ReleaseEngineHold();
            _doseEngineKickoff?.Stop();
            _doseEngineKickoff = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _doseEngineKickoff.Tick += (_, _) =>
            {
                _doseEngineKickoff?.Stop();
                EnforceLockdownDoseEngine(atActivation: true);
            };
            _doseEngineKickoff.Start();
        });
        void Tick(TimeSpan _) => OnUi(() => EnforceLockdownDoseEngine(atActivation: false));
        void Deactivate() => OnUi(() =>
        {
            _doseEngineKickoff?.Stop();
            if (!_doseEngineArmed) { DeleteDoseRecovery(); return; }
            _doseEngineArmed = false;
            var (stillFlipped, gaveBack) = RestoreDoseFeatures();
            // Stop also invalidates a start waiting for the Wayland portal (StartStop.cs).
            if (!_doseEngineWasRunning && !IsSessionFeatureLockActive
                && _pendingUserEngineGen != _engineGen
                && ((_doseEngineStarted && CoreEngine.IsRunning) || (_doseEngineRequested && !CoreEngine.IsRunning && _engineGen == _doseEngineGeneration)))
                StopEngine();
            if (stillFlipped.Count > 0) WriteDoseRecovery();
            else if (!gaveBack || CoreSettings.Service?.TrySaveImmediate() != false) DeleteDoseRecovery();
            else Log.Warning("Lockdown dose: settings save failed on restore; recovery journal kept");
        });
        ld.LockdownActivated += Activate;
        ld.CountdownTick += Tick;
        ld.LockdownDeactivated += Deactivate;
        Closed += (_, _) =>
        {
            _doseEngineKickoff?.Stop();
            ld.LockdownActivated -= Activate;
            ld.CountdownTick -= Tick;
            ld.LockdownDeactivated -= Deactivate;
        };
    }

    // WPF DoseKeeper:81-90,107-116 through the shared Core census (wall flags + the off-wall dose).
    private bool HasLockdownDose() => !LockdownDoseRules.DoseIsEmpty(CoreSettings.Current, Autonomy.IsEnabled);

    // A pending user engine or session start owns the portal request until it runs or Stop invalidates it.
    private bool CanStartLockdownDoseEngine() => _doseEngineArmed && LockdownActive
        && _pendingUserEngineGen != _engineGen
        && CoreSettings.Current.LockdownDoseKeeperEnabled && !IsSessionFeatureLockActive
        && !PanicAftermath.HoldsEngineRestart && HasLockdownDose();

    internal void EnforceLockdownDoseEngine(bool atActivation)
    {
        if (_doseBusy || !_doseEngineArmed || !CoreSettings.Current.LockdownDoseKeeperEnabled) return;
        if (!LockdownActive) { _doseEngineArmed = false; return; }
        _doseBusy = true;
        try
        {
            // WPF LockdownDoseKeeper.cs:301-310: preserve _doseWasEmpty across session lock.
            if (IsSessionFeatureLockActive) { _doseEngineIdle = _doseIdle = 0; return; }
            var s = CoreSettings.Current;
            var empty = LockdownDoseRules.DoseIsEmpty(s, Autonomy.IsEnabled);
            if (empty && !_doseWasEmpty && !atActivation)
                try { LockdownService.Current?.NotifyEscapeAttempt(EscapeKinds.Starve); } catch { }
            _doseWasEmpty = empty;
            if (!CoreEngine.IsRunning)
            {
                if (PanicAftermath.HoldsEngineRestart || _pendingUserEngineGen == _engineGen) { _doseEngineIdle = 0; return; }
                if (!atActivation && ++_doseEngineIdle < LockdownDoseRules.EngineGraceSeconds) return;
                var names = empty ? ConscriptLockdownDose(s) : null;
                _doseEngineIdle = _doseIdle = 0;
                if (!CanStartLockdownDoseEngine()) return;
                _doseEngineRequested = true;
                StartEngine(systemInitiated: true, lockdownDose: true);
                _doseEngineGeneration = _engineGen;
                BarkDose(names, engineStarted: true);
                return;
            }
            _doseEngineIdle = 0;
            if (!empty) { _doseIdle = 0; return; }
            if (!atActivation && ++_doseIdle < LockdownDoseRules.DoseGraceFor(_doseRound)) return;
            var selected = ConscriptLockdownDose(s);
            _doseIdle = 0;
            BarkDose(selected, engineStarted: false);
        }
        finally { _doseBusy = false; }
    }

    // WPF LockdownDoseKeeper.cs:355-387: pick conscripts, switch on, persist recovery, pulse edges.
    private string? ConscriptLockdownDose(AppSettings s)
    {
        var round = _doseRound + 1;
        var starter = LockdownDoseRules.Catalog.Where(f => f.Tier == 0).Select(f => f.Key).ToList();
        var escalation = LockdownDoseRules.Catalog.Where(f => f.Tier == 1 && HasDoseAssets(f.Key)).Select(f => f.Key).ToList();
        var picks = LockdownDoseRules.PickConscripts(round, _doseSnapshot, starter, escalation, LockdownDoseRules.KeysOn(s), Random.Shared);
        if (picks.Count == 0) return null;
        _doseRound = round;
        var names = new List<string>(picks.Count);
        foreach (var key in picks)
        {
            SetWallFeature(key, true);
            if (!IsWallFeatureOn(key)) continue;
            _doseFlipped.Add(key);
            names.Add(LockdownDoseRules.Catalog.First(f => f.Key == key).Name);
        }
        WriteDoseRecovery();
        // WPF LockdownDoseKeeper.cs:383-385: ember edge pulse when Possession is haunting.
        if (names.Count > 0)
            try { (PossessionDirectorOverride ?? App.Possession)?.PulseEdges(0.8); } catch { }
        return names.Count switch { 0 => null, 1 => names[0], 2 => names[0] + " and " + names[1], _ => string.Join(", ", names.Take(names.Count - 1)) + " and " + names[^1] };
    }

    private void BarkDose(string? names, bool engineStarted)
    {
        try { Platform.BarkHead.Engine?.Raise(PossessionBarkTriggers.Conscript, c => c.Set("features", string.IsNullOrWhiteSpace(names) ? "something" : names).Set("round", (double)_doseRound).Set("engine", engineStarted ? 1.0 : 0.0)); }
        catch { }
    }

    private static bool HasDoseAssets(string key)
    {
        if (key != "video") return true;
        try
        {
            var dir = Path.Combine(CorePaths.EffectiveAssets, "videos");
            return Directory.Exists(dir) && Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories)
                .Any(f => MandatoryVideoScheduler.SupportedVideoExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));
        }
        catch { return false; }
    }

    private (List<string> StillFlipped, bool GaveBack) RestoreDoseFeatures()
    {
        var stillFlipped = new List<string>();
        var gaveBack = false;
        foreach (var key in _doseFlipped.ToList())
        {
            if (_doseSnapshot.Contains(key)) continue;
            SetWallFeature(key, false);
            if (IsWallFeatureOn(key)) stillFlipped.Add(key); else gaveBack = true;
        }
        _doseFlipped.Clear();
        foreach (var key in stillFlipped) _doseFlipped.Add(key);
        return (stillFlipped, gaveBack);
    }

    private static string DoseRecoveryPath => Path.Combine(CorePaths.UserData, "lockdown-dose.json");

    private void WriteDoseRecovery()
    {
        try
        {
            var toRestore = _doseFlipped.Where(k => !_doseSnapshot.Contains(k)).ToList();
            if (toRestore.Count == 0) { DeleteDoseRecovery(); return; }
            Directory.CreateDirectory(CorePaths.UserData);
            var tmp = DoseRecoveryPath + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(new { Flipped = toRestore }));
            File.Move(tmp, DoseRecoveryPath, overwrite: true);
        }
        catch (Exception ex) { Log.Warning(ex, "Lockdown dose: recovery write failed"); }
    }

    private static void DeleteDoseRecovery()
    {
        try { if (File.Exists(DoseRecoveryPath)) File.Delete(DoseRecoveryPath); }
        catch (Exception ex) { Log.Warning(ex, "Lockdown dose: recovery delete failed"); }
    }
}
