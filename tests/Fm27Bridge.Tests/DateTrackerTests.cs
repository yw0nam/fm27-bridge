using Fm27Bridge.Capture.Date;
using Xunit;

namespace Fm27Bridge.Tests;

public class DateTrackerTests
{
    private static readonly DateTime T0 = new(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);

    private static (DateTracker Tracker, int Generation, int ChangeSeq) Baseline(string date = "2026-08-01")
    {
        var tracker = new DateTracker();
        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);
        tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot(date, null, null, null));
        return (tracker, generation, changeSeq);
    }

    private static Dictionary<string, object> Settle(DateTracker tracker, string date, string days = null,
        string opponent = null, string competition = null)
    {
        var (_, _, generation, changeSeq) = tracker.NextAction(T0.AddHours(1));
        return tracker.Apply(generation, changeSeq, wasBaseline: false, new DateSnapshot(date, days, opponent, competition));
    }

    [Fact]
    public void BaselineRecordsTheDateAndEmitsNothing()
    {
        var tracker = new DateTracker();

        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);
        var emitted = tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot("2026-08-01", null, null, null));

        Assert.Null(emitted);
        Assert.Equal(generation, readGeneration);
        var (readBaseline, wait, _, _) = tracker.NextAction(T0);
        Assert.False(readBaseline);
        Assert.Null(wait);
    }

    [Fact]
    public void UnfilledBaselineReadKeepsTheBaselinePending()
    {
        var tracker = new DateTracker();
        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);

        Assert.Null(tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot(null, null, null, null)));
        Assert.True(tracker.NextAction(T0).ReadBaseline);

        Assert.Null(tracker.Apply(generation, changeSeq, wasBaseline: true, new DateSnapshot("2026-08-01", null, null, null)));
        Assert.False(tracker.NextAction(T0).ReadBaseline);
    }

    [Fact]
    public void DateChangeWhileTheBaselineIsPendingSchedulesNoDebounce()
    {
        var tracker = new DateTracker();
        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);

        tracker.OnDateChanged(T0);

        var (readBaseline, wait, _, _) = tracker.NextAction(T0 + DateTracker.DebounceWindow);
        Assert.True(readBaseline);
        Assert.Equal(TimeSpan.Zero, wait);

        tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot("2026-08-01", null, null, null));
        var (_, settledWait, _, _) = tracker.NextAction(T0 + DateTracker.DebounceWindow);
        Assert.Null(settledWait);
        Assert.Equal(generation, readGeneration);
    }

    [Fact]
    public void RapidDateChangesEmitOnlyTheFinalSettledDate()
    {
        var (tracker, _, _) = Baseline();

        tracker.OnDateChanged(T0);
        tracker.OnDateChanged(T0.AddSeconds(1));
        tracker.OnDateChanged(T0.AddSeconds(2));

        Assert.Equal(TimeSpan.FromSeconds(1.5), tracker.NextAction(T0.AddSeconds(3)).WaitRemaining);
        var settled = tracker.NextAction(T0.AddSeconds(4.5));
        Assert.Equal(TimeSpan.Zero, settled.WaitRemaining);
        Assert.Null(tracker.NextAction(T0.AddSeconds(4.5)).WaitRemaining);

        var emitted = tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false, new DateSnapshot("2026-08-04", null, null, null));

        Assert.Equal("2026-08-04", emitted["date"]);
    }

    [Fact]
    public void SameDateAsTheBaselineEmitsNothing()
    {
        var (tracker, generation, changeSeq) = Baseline("2026-08-01");

        var emitted = tracker.Apply(generation, changeSeq, wasBaseline: false, new DateSnapshot("2026-08-01", null, null, null));

        Assert.Null(emitted);
    }

    [Fact]
    public void DuplicateDateEmitsNothing()
    {
        var (tracker, _, _) = Baseline();

        var first = Settle(tracker, "2026-08-02");
        Assert.Equal("2026-08-02", first["date"]);
        Assert.Null(Settle(tracker, "2026-08-02"));
    }

    [Fact]
    public void NextMatchFieldsPassThroughWithTheirExactValues()
    {
        var (tracker, _, _) = Baseline();
        tracker.OnDateChanged(T0);
        var settled = tracker.NextAction(T0 + DateTracker.DebounceWindow);

        var emitted = tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false,
            new DateSnapshot("2026-08-02", "3", "Inter", "UCL"));

        Assert.Equal("2026-08-02", emitted["date"]);
        Assert.Equal(3, emitted["days_to_match"]);
        Assert.Equal("Inter", emitted["next_opponent"]);
        Assert.Equal("UCL", emitted["next_competition"]);
    }

    [Fact]
    public void ADateChangeDuringTheReadDropsTheStaleRead()
    {
        var (tracker, generation, _) = Baseline("2026-09-01");
        tracker.OnDateChanged(T0);
        var first = tracker.NextAction(T0 + DateTracker.DebounceWindow);

        tracker.OnDateChanged(T0.AddSeconds(3));

        Assert.Null(tracker.Apply(generation, first.ChangeSeq, wasBaseline: false, new DateSnapshot("2026-09-02", null, null, null)));
        var next = tracker.NextAction(T0.AddSeconds(6));
        Assert.Equal(TimeSpan.Zero, next.WaitRemaining);
        var emitted = tracker.Apply(next.Generation, next.ChangeSeq, wasBaseline: false, new DateSnapshot("2026-09-02", null, null, null));
        Assert.Equal("2026-09-02", emitted["date"]);
    }

    [Fact]
    public void NonIsoDateIsIgnoredAndLeavesTheTrackedStateUntouched()
    {
        const string fallback = "GameDate { Data1 = 265709369 }";
        var tracker = new DateTracker();
        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);

        Assert.Null(tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot(fallback, null, null, null)));
        Assert.True(tracker.NextAction(T0).ReadBaseline);

        Assert.Null(tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot("2026-09-01", null, null, null)));
        tracker.OnDateChanged(T0);
        var settled = tracker.NextAction(T0 + DateTracker.DebounceWindow);
        Assert.Null(tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false, new DateSnapshot(fallback, null, null, null)));
        var emitted = tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false, new DateSnapshot("2026-09-02", null, null, null));

        Assert.Equal(generation, settled.Generation);
        Assert.Equal("2026-09-02", emitted["date"]);
    }

    [Fact]
    public void ReloadingAnEarlierSaveEmitsItsAdvance()
    {
        var (tracker, _, _) = Baseline("2026-09-01");
        Assert.Equal("2026-09-02", Settle(tracker, "2026-09-02")["date"]);

        var generation = tracker.OnSaveLoaded();
        var (_, _, readGeneration, changeSeq) = tracker.NextAction(T0);
        Assert.Null(tracker.Apply(readGeneration, changeSeq, wasBaseline: true, new DateSnapshot("2026-07-01", null, null, null)));
        tracker.OnDateChanged(T0);

        var emitted = Settle(tracker, "2026-07-02");

        Assert.Equal(generation, readGeneration);
        Assert.Equal("2026-07-02", emitted["date"]);
    }

    [Fact]
    public void AStaleReadFromAReloadedAwayGenerationIsDropped()
    {
        var (tracker, generation, changeSeq) = Baseline("2026-09-01");

        tracker.OnSaveLoaded();

        Assert.Null(tracker.Apply(generation, changeSeq, wasBaseline: false, new DateSnapshot("2026-09-02", null, null, null)));
    }

    [Fact]
    public void UnfilledDateOnASettledReadKeepsTheLastEmittedDate()
    {
        var (tracker, _, _) = Baseline("2026-09-01");
        Assert.Equal("2026-09-02", Settle(tracker, "2026-09-02")["date"]);

        Assert.Null(Settle(tracker, ""));
        Assert.Null(Settle(tracker, "2026-09-02"));
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("1", 1)]
    [InlineData("5", 5)]
    [InlineData("-1", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    [InlineData("abc", null)]
    public void DaysToMatchIsAParsedNonNegativeInteger(string raw, int? expected)
    {
        var (tracker, _, _) = Baseline();
        tracker.OnDateChanged(T0);
        var settled = tracker.NextAction(T0 + DateTracker.DebounceWindow);

        var emitted = tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false,
            new DateSnapshot("2026-08-02", raw, null, null));

        Assert.Equal(expected, emitted["days_to_match"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankNextMatchFieldsBecomeNull(string blank)
    {
        var (tracker, _, _) = Baseline();
        tracker.OnDateChanged(T0);
        var settled = tracker.NextAction(T0 + DateTracker.DebounceWindow);

        var emitted = tracker.Apply(settled.Generation, settled.ChangeSeq, wasBaseline: false,
            new DateSnapshot("2026-08-02", "3", blank, blank));

        Assert.Null(emitted["next_opponent"]);
        Assert.Null(emitted["next_competition"]);
    }
}
