using FM.GamePlugin;
using Fm27Bridge.Events;
using Fm27Bridge.Query;
using HarmonyLib;
using Il2CppInterop.Runtime;
using SI.Core;
using SI.Interop;

namespace Fm27Bridge.Capture.Inbox;

/// Announces each new Portal message as `inbox.message`. No game event announces a message, so engine and UI events
/// only set a flag; a background worker then reads the new-message list and diffs it by id.
/// Read only: the patches are prefixes that copy an id out.
public static class InboxCapture
{
    private const string ListPath = "Human.HumanPortalNewMessages";
    // The /query row cap.
    private const int MaxRows = 100;
    private static readonly TimeSpan BaselineRetry = TimeSpan.FromSeconds(1);

    private static readonly object Gate = new();
    private static readonly SemaphoreSlim Wake = new(0);
    private static EventBuffer _sink;
    private static BepInEx.Logging.ManualLogSource _log;
    private static CancellationToken _stop;
    private static bool _pending;
    private static bool _baselinePending;
    private static int _generation;
    private static IReadOnlySet<string> _seen = new HashSet<string>();
    private static bool _warnedCount;
    private static string _failure;

    public static void Install(Harmony harmony, EventBuffer sink, BepInEx.Logging.ManualLogSource log, CancellationToken stop)
    {
        _sink = sink;
        _log = log;
        _stop = stop;
        harmony.PatchAll(typeof(InboxCapture));
        new Thread(Work) { IsBackground = true, Name = "Fm27Bridge.Inbox" }.Start();
    }

    // The class pointer is compared first: UI-internal events on this method are frequent.
    [HarmonyPrefix]
    [HarmonyPatch(typeof(EventSubsystem), nameof(EventSubsystem.SendEvent))]
    private static void OnEngineEvent(EventBase evt)
    {
        try
        {
            if (evt == null || IL2CPP.il2cpp_object_get_class(evt.Pointer) != Il2CppClassPointerStore<EventFromPlugin>.NativeClassPtr) return;
            switch ((InteropEventIDs)new EventFromPlugin(evt.Pointer).ID)
            {
                case InteropEventIDs.EventFmxDateChange: Signal(newBaseline: false); break;
                // Only a save load: LoadGameHandlerReady also fires at the title screen and on the way back from a match.
                case InteropEventIDs.EventFmxLoadedSaveGame: Signal(newBaseline: true); break;
            }
        }
        catch (Exception e) { _log.LogWarning($"inbox engine event patch failed: {e.GetType().Name}: {e.Message}"); }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameInteropSubsystem), nameof(GameInteropSubsystem.SendEvent))]
    private static void OnUserEvent(uint eventID)
    {
        try
        {
            switch ((InteropEventIDs)eventID)
            {
                case InteropEventIDs.EventFmxBreakIntoProcessing:
                // A Continue inside one day sends no date change or break, but the game opens the message it stops on.
                case InteropEventIDs.EventFmxStoreLastOpenedMessage:
                // Full-time messages arrive while the match screen is up.
                case InteropEventIDs.EventFmxIsInGameWorldScene:
                    Signal(newBaseline: false);
                    break;
            }
        }
        catch (Exception e) { _log.LogWarning($"inbox user event patch failed: {e.GetType().Name}: {e.Message}"); }
    }

    private static void Signal(bool newBaseline)
    {
        lock (Gate)
        {
            if (newBaseline)
            {
                _generation++;
                _baselinePending = true;
                _seen = new HashSet<string>();
            }
            _pending = true;
        }
        Wake.Release();
    }

    private static void Work()
    {
        while (!_stop.IsCancellationRequested)
        {
            try { Wake.Wait(_stop); }
            catch (OperationCanceledException) { return; }
            try { Cycle(); }
            catch (Exception e) { _log.LogWarning($"inbox worker failed: {e.GetType().Name}: {e.Message}"); }
        }
    }

    // A signal that arrives while a baseline is pending is served by the baseline read, so it emits nothing.
    private static void Cycle()
    {
        int generation;
        bool baseline;
        lock (Gate)
        {
            if (!_pending) return;
            _pending = false;
            generation = _generation;
            baseline = _baselinePending;
        }
        while (!_stop.IsCancellationRequested)
        {
            var read = BindingQuery.Run(ListPath, InboxDiff.Fields, MaxRows, _log);
            var failure = read.Error != QueryError.None ? read.Error.ToString() : read.Shape != QueryShape.List ? "UnexpectedShape" : null;
            if (failure == null)
            {
                if (read.Count > MaxRows && !_warnedCount) { _warnedCount = true; _log.LogWarning($"inbox: {read.Count} new messages, only the first {MaxRows} are read"); }
                _failure = null;
                Commit(generation, baseline, read);
                return;
            }
            if (!baseline) { WarnOnce(failure); return; }
            // A baseline retries silently until the list fills.
            if (_stop.WaitHandle.WaitOne(BaselineRetry)) return;
            lock (Gate) if (generation != _generation) return;
        }
    }

    private static void Commit(int generation, bool baseline, QueryResult read)
    {
        lock (Gate)
        {
            if (generation != _generation) return;
            var outcome = InboxDiff.Apply(_seen, baseline, read);
            _seen = outcome.Seen;
            if (baseline) _baselinePending = false;
            foreach (var data in outcome.Events)
            {
                if (_stop.IsCancellationRequested) return;
                _sink.Add("inbox.message", data);
            }
        }
    }

    private static void WarnOnce(string failure)
    {
        if (_failure == failure) return;
        _failure = failure;
        _log.LogWarning($"inbox read failed: {failure}");
    }
}
