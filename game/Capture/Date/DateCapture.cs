using System.Globalization;
using FM.GamePlugin;
using Fm27Bridge.Events;
using Fm27Bridge.Query;
using HarmonyLib;
using Il2CppInterop.Runtime;
using SI.Core;
using SI.Interop;

namespace Fm27Bridge.Capture.Date;

/// Announces a settled game date as `game.date`; the patch only wakes a worker that reads after the debounce.
public static class DateCapture
{
    private const string DatePath = "game.CurrentGameDate";
    private const string TeamPath = "Human.Team";
    private static readonly TimeSpan BaselineRetry = TimeSpan.FromSeconds(1);

    private static readonly object Gate = new();
    private static readonly SemaphoreSlim Wake = new(0);
    private static readonly DateTracker Tracker = new();
    private static EventBuffer _sink;
    private static BepInEx.Logging.ManualLogSource _log;
    private static CancellationToken _stop;
    private static string _failure;

    public static void Install(Harmony harmony, EventBuffer sink, BepInEx.Logging.ManualLogSource log, CancellationToken stop)
    {
        _sink = sink;
        _log = log;
        _stop = stop;
        harmony.PatchAll(typeof(DateCapture));
        new Thread(Work) { IsBackground = true, Name = "Fm27Bridge.Date" }.Start();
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
                case InteropEventIDs.EventFmxLoadedSaveGame:
                    lock (Gate) Tracker.OnSaveLoaded();
                    Wake.Release();
                    break;
                case InteropEventIDs.EventFmxDateChange:
                    lock (Gate) Tracker.OnDateChanged(System.DateTime.UtcNow);
                    Wake.Release();
                    break;
            }
        }
        catch (Exception e) { _log.LogWarning($"date engine event patch failed: {e.GetType().Name}: {e.Message}"); }
    }

    private static void Work()
    {
        while (!_stop.IsCancellationRequested)
        {
            try { Cycle(); }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { return; }
            catch (Exception e) { _log.LogWarning($"date worker failed: {e.GetType().Name}: {e.Message}"); }
        }
    }

    private static void Cycle()
    {
        bool baseline;
        TimeSpan? wait;
        int generation;
        int changeSeq;
        lock (Gate) (baseline, wait, generation, changeSeq) = Tracker.NextAction(System.DateTime.UtcNow);
        if (wait is not { } remaining)
        {
            Wake.Wait(_stop);
            return;
        }
        if (remaining > TimeSpan.Zero)
        {
            Wake.Wait(remaining, _stop);
            return;
        }
        if (baseline) ReadBaseline(generation, changeSeq);
        else ReadSettled(generation, changeSeq);
    }

    // A save load records the date silently; an unfilled or failing read retries until the save's date fills.
    private static void ReadBaseline(int generation, int changeSeq)
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                var date = ReadDate();
                if (date != null)
                {
                    lock (Gate) Tracker.Apply(generation, changeSeq, wasBaseline: true, new DateSnapshot(date, null, null, null));
                    return;
                }
            }
            catch (Exception e) { WarnOnce($"baseline read failed: {e.GetType().Name}: {e.Message}"); }
            if (_stop.WaitHandle.WaitOne(BaselineRetry)) return;
            lock (Gate) if (generation != Tracker.Generation) return;
        }
    }

    // The next-match fields degrade to null; an unfilled date keeps the last emitted date and emits nothing.
    private static void ReadSettled(int generation, int changeSeq)
    {
        string date;
        try { date = ReadDate(); }
        catch (Exception e)
        {
            WarnOnce($"date read failed: {e.GetType().Name}: {e.Message}");
            return;
        }
        if (date == null) { WarnOnce("date read did not fill"); return; }
        var (days, opponent, competition) = ReadTeam();
        lock (Gate)
        {
            var data = Tracker.Apply(generation, changeSeq, wasBaseline: false, new DateSnapshot(date, days, opponent, competition));
            if (data == null || _stop.IsCancellationRequested) return;
            _sink.Add("game.date", data);
        }
    }

    // The tracker needs an exact YYYY-MM-DD date; a raw GameDate fallback string is not one.
    private static string ReadDate()
    {
        var read = BindingQuery.Run(DatePath, Array.Empty<string>(), 1, _log);
        var failure = read.Error != QueryError.None ? read.Error.ToString() : read.Shape != QueryShape.Value ? "UnexpectedShape" : null;
        if (failure != null)
        {
            WarnOnce($"date read failed: {failure}");
            return null;
        }
        var date = read.Value?.Trim();
        if (date == null) return null;
        if (!System.DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            WarnOnce($"date read is not YYYY-MM-DD: {date}");
            return null;
        }
        _failure = null;
        return date;
    }

    private static (string Days, string Opponent, string Competition) ReadTeam()
    {
        try
        {
            var read = BindingQuery.Run(TeamPath, DateTracker.TeamFields, 1, _log);
            var failure = read.Error != QueryError.None ? read.Error.ToString() : read.Shape != QueryShape.Reference ? "UnexpectedShape" : null;
            if (failure != null)
            {
                WarnOnce($"team read failed: {failure}");
                return (null, null, null);
            }
            var row = read.Rows[0];
            string Get(int index) => row.TryGetValue(DateTracker.TeamFields[index], out var value) ? value : null;
            return (Get(0), Get(1), Get(2));
        }
        catch (Exception e)
        {
            WarnOnce($"team read failed: {e.GetType().Name}: {e.Message}");
            return (null, null, null);
        }
    }

    private static void WarnOnce(string failure)
    {
        if (_failure == failure) return;
        _failure = failure;
        _log.LogWarning($"date read failed: {failure}");
    }
}
