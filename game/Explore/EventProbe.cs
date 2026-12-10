using System.Runtime.InteropServices;
using FM.GamePlugin;
using HarmonyLib;
using Il2CppInterop.Runtime;
using SI.Core;
using SI.Interop;

namespace Fm27Bridge.Explore;

/// Exploration only: records which events cross the UI/engine boundary while the user plays,
/// so the moments worth a companion turn can be chosen from what the game really emits.
///   engine -> UI: every event raised on SI.Core.EventSubsystem; EventFromPlugin carries an InteropEventIDs id
///   UI -> engine: GameInteropSubsystem.SendEvent / SendSicoreEvent (the user's actions, e.g. FmxContinueGame)
/// Every target has its own native address (tools/addrdump). Prefixes read and copy only.
public static class EventProbe
{
    private const int Capacity = 3000;
    private const int MaxValueLength = 160;
    private static readonly object Lock = new();
    private sealed class Entry
    {
        public Entry(long seq, DateTimeOffset ts, string dir, string name, string value) { Seq = seq; Ts = ts; Dir = dir; Name = name; Value = value; }
        public long Seq { get; }
        public DateTimeOffset Ts { get; }
        public string Dir { get; }
        public string Name { get; }
        public string Value { get; }
    }
    private static readonly Queue<Entry> Timeline = new();
    private static readonly Dictionary<string, long> Counts = new();
    private static readonly Dictionary<IntPtr, string> ClassNames = new();
    private static long _seq;
    private static BepInEx.Logging.ManualLogSource _log;

    public static void Install(Harmony harmony, BepInEx.Logging.ManualLogSource log)
    {
        _log = log;
        harmony.PatchAll(typeof(EventProbe));
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(EventSubsystem), nameof(EventSubsystem.SendEvent))]
    private static void OnEngineEvent(EventBase evt)
    {
        Guard(() =>
        {
            if (evt == null) return;
            var cls = IL2CPP.il2cpp_object_get_class(evt.Pointer);
            if (cls == Il2CppClassPointerStore<EventFromPlugin>.NativeClassPtr)
            {
                var e = new EventFromPlugin(evt.Pointer);
                Record("engine", ((InteropEventIDs)e.ID).ToString(), Text(e.Value));
            }
            else Record("engine_type", ClassName(cls), null);
        });
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameInteropSubsystem), nameof(GameInteropSubsystem.SendEvent))]
    private static void OnUserEvent(uint eventID, TypedValue data)
    {
        Guard(() => Record("user", ((InteropEventIDs)eventID).ToString(), Text(data)));
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameInteropSubsystem), nameof(GameInteropSubsystem.SendSicoreEvent))]
    private static void OnUserSicoreEvent(uint eventID)
    {
        Guard(() => Record("user_sicore", ((InteropEventIDs)eventID).ToString(), null));
    }

    /// Counts per (direction, name) and the timeline entries after `since`.
    public static object Snapshot(long since, int max)
    {
        lock (Lock)
        {
            return new
            {
                last_seq = _seq,
                counts = Counts.OrderByDescending(kv => kv.Value).Select(kv => new { name = kv.Key, count = kv.Value }).ToList(),
                timeline = Timeline.Where(t => t.Seq > since).Take(max).ToList(),
            };
        }
    }

    private static void Record(string dir, string name, string value)
    {
        lock (Lock)
        {
            var key = $"{dir}:{name}";
            Counts[key] = Counts.TryGetValue(key, out var n) ? n + 1 : 1;
            if (dir == "engine_type") return; // counted only: non-plugin events are UI-internal and frequent
            Timeline.Enqueue(new Entry(++_seq, DateTimeOffset.UtcNow, dir, name, value));
            while (Timeline.Count > Capacity) Timeline.Dequeue();
        }
    }

    private static string ClassName(IntPtr cls)
    {
        if (ClassNames.TryGetValue(cls, out var name)) return name;
        name = Marshal.PtrToStringAnsi(IL2CPP.il2cpp_class_get_name(cls)) ?? "?";
        ClassNames[cls] = name;
        return name;
    }

    private static string Text(TypedValue v)
    {
        try
        {
            if (v == null || v.IsNull) return null;
            var s = v.AsString();
            return s != null && s.Length > MaxValueLength ? s[..MaxValueLength] : s;
        }
        catch (Exception e) { return $"<{e.GetType().Name}>"; }
    }

    private static void Guard(Action body)
    {
        try { body(); }
        catch (Exception e) { _log.LogWarning($"event probe failed: {e.GetType().Name}: {e.Message}"); }
    }
}
