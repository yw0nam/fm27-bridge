using System.Globalization;

namespace Fm27Bridge.Capture.Date;

/// One game date read: the date and the next-match fields, as the game displays them. No IL2CPP types.
public sealed class DateSnapshot
{
    public DateSnapshot(string date, string daysToMatchRaw, string nextOpponent, string nextCompetition)
    {
        Date = date;
        DaysToMatchRaw = daysToMatchRaw;
        NextOpponent = nextOpponent;
        NextCompetition = nextCompetition;
    }

    public string Date { get; }
    public string DaysToMatchRaw { get; }
    public string NextOpponent { get; }
    public string NextCompetition { get; }
}

/// Turns date changes into one `game.date` event each. No IL2CPP types.
public sealed class DateTracker
{
    // Coalesces multi-day Continue bursts so each intermediate day does not stall the main-thread query queue.
    public static readonly TimeSpan DebounceWindow = TimeSpan.FromMilliseconds(2500);

    public static readonly string[] TeamFields =
    {
        "NextFixture.FixtureDateDistanceInDays", "NextMatchOpponent.Name", "NextMatchCompetition.Name",
    };

    private int _generation;
    private int _changeSeq;
    private bool _baselinePending;
    private string _lastEmittedDate;
    private DateTime? _deadlineUtc;

    public int Generation => _generation;

    public int OnSaveLoaded()
    {
        _generation++;
        _changeSeq++;
        _baselinePending = true;
        _lastEmittedDate = null;
        _deadlineUtc = null;
        return _generation;
    }

    public void OnDateChanged(DateTime nowUtc)
    {
        _changeSeq++;
        if (_baselinePending)
        {
            _deadlineUtc = null;
            return;
        }
        _deadlineUtc = nowUtc + DebounceWindow;
    }

    public (bool ReadBaseline, TimeSpan? WaitRemaining, int Generation, int ChangeSeq) NextAction(DateTime nowUtc)
    {
        if (_baselinePending) return (true, TimeSpan.Zero, _generation, _changeSeq);
        if (_deadlineUtc is { } deadline)
        {
            if (nowUtc >= deadline)
            {
                _deadlineUtc = null;
                return (false, TimeSpan.Zero, _generation, _changeSeq);
            }
            return (false, deadline - nowUtc, _generation, _changeSeq);
        }
        return (false, null, _generation, _changeSeq);
    }

    /// Null when nothing is emitted; a baseline records the date, and an unchanged date emits nothing.
    public Dictionary<string, object> Apply(int generation, int changeSeq, bool wasBaseline, DateSnapshot snapshot)
    {
        if (generation != _generation) return null;
        if (!wasBaseline && changeSeq != _changeSeq) return null;
        var date = snapshot?.Date?.Trim();
        if (string.IsNullOrEmpty(date)) return null;
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) return null;
        if (wasBaseline)
        {
            _baselinePending = false;
            _lastEmittedDate = date;
            return null;
        }
        if (string.Equals(date, _lastEmittedDate, StringComparison.Ordinal)) return null;
        _lastEmittedDate = date;
        var daysToMatch = int.TryParse(snapshot.DaysToMatchRaw?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) && days >= 0
            ? (int?)days
            : null;
        return new Dictionary<string, object>
        {
            ["date"] = date,
            ["days_to_match"] = daysToMatch,
            ["next_opponent"] = NonEmpty(snapshot.NextOpponent),
            ["next_competition"] = NonEmpty(snapshot.NextCompetition),
        };
    }

    private static string NonEmpty(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
