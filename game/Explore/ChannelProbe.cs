using FM.GamePlugin;
using HarmonyLib;
using System.Text.Json;

namespace Fm27Bridge.Explore;

/// Exploration only: records which value types the engine sends to the UI and a few
/// distinct sample values per type, so the ids of date / news / tactics can be found.
/// Writes a summary file; it is not part of the event feed.
public static class ChannelProbe
{
    private const int SamplesPerType = 25;
    private static readonly Dictionary<string, (long Count, HashSet<string> Samples)> Seen = new();
    private static string _outPath;
    private static DateTime _lastFlush = DateTime.MinValue;
    private static BepInEx.Logging.ManualLogSource _log;

    public static void Install(Harmony harmony, string outPath, BepInEx.Logging.ManualLogSource log)
    {
        _outPath = outPath;
        _log = log;
        harmony.PatchAll(typeof(ChannelProbe));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameReceiver), nameof(GameReceiver.SendDataResponseInternal))]
    private static void AfterResponse(GameReceiver __instance)
    {
        try
        {
            var values = __instance.m_resusableTypedList;
            if (values == null) return;
            for (var i = 0; i < values.Count; i++)
            {
                var v = values[i];
                if (v == null) continue;
                var type = v.DataType?.FullName ?? "null";
                if (!Seen.TryGetValue(type, out var entry)) entry = (0, new HashSet<string>());
                if (entry.Samples.Count < SamplesPerType)
                {
                    string s;
                    try { s = v.AsString(); } catch { s = "<AsString failed>"; }
                    if (s != null && s.Length > 200) s = s[..200];
                    entry.Samples.Add(s ?? "<null>");
                }
                Seen[type] = (entry.Count + 1, entry.Samples);
            }
            if ((DateTime.UtcNow - _lastFlush).TotalSeconds >= 10) Flush();
        }
        catch (Exception e) { _log.LogWarning($"channel probe failed: {e.GetType().Name}: {e.Message}"); }
    }

    private static void Flush()
    {
        _lastFlush = DateTime.UtcNow;
        var snapshot = Seen.OrderByDescending(kv => kv.Value.Count)
            .Select(kv => new { type = kv.Key, count = kv.Value.Count, samples = kv.Value.Samples.ToArray() });
        File.WriteAllText(_outPath, JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true }));
    }
}
