using BepInEx.Logging;
using HarmonyLib;
using System.Collections.ObjectModel;

namespace Fm27Bridge.Runtime;

/// One feature's install outcome: on, or off with the reason its log line names.
public sealed class FeatureState
{
    public FeatureState(bool on, string reason)
    {
        On = on;
        Reason = reason;
    }

    public bool On { get; }

    /// Null while the feature is on.
    public string Reason { get; }
}

/// Installs each feature on its own Harmony instance, so a failed patch disables only that feature.
public sealed class Features
{
    private readonly ManualLogSource _log;
    private readonly Dictionary<string, FeatureState> _states = new();
    private readonly ReadOnlyDictionary<string, FeatureState> _snapshot;

    public Features(ManualLogSource log)
    {
        _log = log;
        _snapshot = new ReadOnlyDictionary<string, FeatureState>(_states);
    }

    /// Each feature's state in install order, readable once every install has run.
    public IReadOnlyDictionary<string, FeatureState> Snapshot => _snapshot;

    public void Install(string name, Action<Harmony> install, params string[] needs)
    {
        foreach (var need in needs)
            if (!_states.TryGetValue(need, out var state) || !state.On)
            {
                var reason = "needs " + need;
                _log.LogWarning($"feature {name} skipped: {reason}");
                _states[name] = new FeatureState(false, reason);
                return;
            }

        var harmony = new Harmony("yui.fm27.bridge." + name);
        try
        {
            install(harmony);
            _states[name] = new FeatureState(true, null);
        }
        catch (Exception e)
        {
            try { harmony.UnpatchSelf(); }
            catch (Exception cleanup) { _log.LogError($"feature {name} cleanup failed: {cleanup.GetType().Name}: {cleanup.Message}"); }
            var cause = e.GetBaseException();
            var reason = $"{cause.GetType().Name}: {cause.Message}";
            _log.LogError($"feature {name} disabled: {reason}");
            _states[name] = new FeatureState(false, reason);
        }
    }
}
