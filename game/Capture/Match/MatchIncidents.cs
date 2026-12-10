using Fm27Bridge.Events;
using Fm27Bridge.Query;
using Fm27Bridge.Runtime;
using Fm27Bridge.State;

namespace Fm27Bridge.Capture;

/// Announces goals, assists, cards and substitutions as `match.*` events. Commentary trigger lines, kick-off and the
/// end of a period only set a flag; a background worker then reads both sides' player counters and the scoreboard and
/// diffs them against the previous read. Read only: nothing here touches the game outside a query and one main-thread job.
public static class MatchIncidents
{
    private const string HomePath = "Match.MatchHomeTeamPlayers";
    private const string AwayPath = "Match.MatchAwayTeamPlayers";
    // 20 rows per side, measured.
    private const int MaxRows = 30;
    // Counters lead or lag their commentary line by about 2 game minutes, measured; a read costs 0.15-0.31 s.
    private static readonly TimeSpan Tick = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan BaselineRetry = TimeSpan.FromSeconds(1);
    private const int BaselineAttempts = 10;
    private static readonly TimeSpan JobWait = TimeSpan.FromSeconds(10);

    private static readonly object Gate = new();
    private static readonly SemaphoreSlim Wake = new(0);
    private static readonly HashSet<string> WarnedNames = new();
    private static EventBuffer _sink;
    private static BepInEx.Logging.ManualLogSource _log;
    private static CancellationToken _stop;
    private static bool _pending;
    private static bool _atKickOff;
    private static bool _dropAfterRead;
    private static IncidentState _state;
    // Set at full time: until a read finds the Match node gone, a baseline would come from the finished match.
    private static bool _latched;
    // The scoreboard binds no time slice, so incidents take the latest commentary line's.
    private static int? _lastTimeSlice;
    private static string _failure;

    public static void Install(EventBuffer sink, BepInEx.Logging.ManualLogSource log, CancellationToken stop)
    {
        _sink = sink;
        _log = log;
        _stop = stop;
        new Thread(Work) { IsBackground = true, Name = "Fm27Bridge.MatchIncidents" }.Start();
    }

    /// Every commentary line; `trigger` when it names a goal, card or substitution.
    public static void OnLine(int timeSlice, bool trigger)
    {
        lock (Gate)
        {
            _lastTimeSlice = timeSlice;
            if (!trigger || _latched) return;
            _pending = true;
        }
        Wake.Release();
    }

    /// `finished` is the engine's flag on PeriodEnded.
    public static void OnMatchState(string kind, bool finished)
    {
        lock (Gate)
        {
            switch (kind)
            {
                // Fires three times around each phase, so only a missing baseline makes it a request.
                case "StateStarted" when _state == null:
                    _pending = true;
                    _atKickOff = true;
                    break;
                case "PeriodEnded" when _state != null:
                    _pending = true;
                    _dropAfterRead |= finished;
                    break;
                default:
                    return;
            }
        }
        Wake.Release();
    }

    private static void Work()
    {
        while (!_stop.IsCancellationRequested)
        {
            bool signaled;
            try { signaled = Wake.Wait(Tick, _stop); }
            catch (OperationCanceledException) { return; }
            try { Cycle(tick: !signaled); }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { return; }
            catch (Exception e) { _log.LogWarning($"match incidents worker failed: {e.GetType().Name}: {e.Message}"); }
        }
    }

    private static void Cycle(bool tick)
    {
        bool drop, atKickOff, baseline, probe;
        lock (Gate)
        {
            baseline = _state == null;
            probe = _latched;
            // A latched read only checks whether the Match node is gone; it never commits.
            if (!_pending && !(tick && (probe || !baseline))) return;
            _pending = false;
            drop = _dropAfterRead;
            _dropAfterRead = false;
            atKickOff = _atKickOff;
            _atKickOff = false;
        }
        if (probe)
        {
            if (BindingQuery.Run(HomePath, IncidentDiff.Fields, 1, _log).Error == QueryError.PathNeverFilled)
                lock (Gate) _latched = false;
            return;
        }
        try
        {
            for (var attempt = 1; !_stop.IsCancellationRequested; attempt++)
            {
                var failure = TryRead(baseline, atKickOff);
                if (failure == null) { _failure = null; return; }
                // The Match node is gone: TryRead dropped the baseline, which is not a failure to report.
                if (failure == nameof(QueryError.PathNeverFilled) && !baseline) return;
                // A baseline has no later tick to retry it, so it retries here until the lists fill.
                if (!baseline || attempt >= BaselineAttempts) { WarnOnce(failure); return; }
                if (_stop.WaitHandle.WaitOne(BaselineRetry)) return;
            }
        }
        finally
        {
            // Full time ends the match's baseline even when its last read failed.
            if (drop)
                lock (Gate)
                {
                    _state = null;
                    _latched = true;
                }
        }
    }

    // Null on success, else the failure kind.
    private static string TryRead(bool baseline, bool atKickOff)
    {
        var home = BindingQuery.Run(HomePath, IncidentDiff.Fields, MaxRows, _log);
        var away = BindingQuery.Run(AwayPath, IncidentDiff.Fields, MaxRows, _log);
        foreach (var read in new[] { home, away })
        {
            if (read.Error == QueryError.PathNeverFilled)
            {
                lock (Gate) _state = null;
                return read.Error.ToString();
            }
            if (read.Error != QueryError.None) return read.Error.ToString();
            if (read.Shape != QueryShape.List) return "UnexpectedShape";
        }
        var job = MainThread.Run(MatchState.ReadScoreboard);
        if (!job.Wait((int)JobWait.TotalMilliseconds, _stop)) return "ScoreboardTimedOut";
        lock (Gate)
        {
            var board = ToScoreboard(job.Result, _lastTimeSlice);
            var outcome = IncidentDiff.Apply(_state, home.Rows, away.Rows, board);
            _state = outcome.State;
            foreach (var name in outcome.DuplicateNames)
                if (WarnedNames.Add(name)) _log.LogWarning($"match incidents: two players share a name, both skipped ({name})");
            if (baseline) _log.LogInfo(atKickOff ? "match incidents: baseline read at kick-off" : "match incidents: baseline read mid-match, the incident that triggered it is not announced");
            foreach (var (kind, data) in outcome.Events)
            {
                if (_stop.IsCancellationRequested) return null;
                _sink.Add(kind, data);
            }
        }
        return null;
    }

    private static Scoreboard ToScoreboard(Dictionary<string, object> state, int? timeSlice)
    {
        if (!(bool)state["in_match"]) return new Scoreboard(null, timeSlice, null, null);
        return new Scoreboard((string)state["clock"], timeSlice, (int?)state["home_score"], (int?)state["away_score"]);
    }

    private static void WarnOnce(string failure)
    {
        if (_failure == failure) return;
        _failure = failure;
        _log.LogWarning($"match incidents read failed: {failure}");
    }
}
