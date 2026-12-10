using Fm27Bridge.Capture;
using Xunit;

namespace Fm27Bridge.Tests;

public class IncidentDiffTests
{
    private static IReadOnlyDictionary<string, string> P(string name, int? goals = 0, int? assists = 0, bool? yellow = false, bool? red = false, int? slot = -1)
        => new Dictionary<string, string>
        {
            ["Player.Name"] = name,
            ["Goals"] = goals?.ToString(),
            ["Assists"] = assists?.ToString(),
            ["YellowCardedInMatch"] = yellow == null ? null : yellow.Value ? "True" : "False",
            ["RedCardedInMatch"] = red == null ? null : red.Value ? "True" : "False",
            ["PlayerTeamSelectionIndex"] = slot?.ToString(),
        };

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> Side(params IReadOnlyDictionary<string, string>[] rows) => rows;

    private static Scoreboard Board(string clock, int home, int away, int slice = 1000) => new(clock, slice, home, away);

    private static IncidentDiff.Outcome Step(IncidentState previous, IReadOnlyList<IReadOnlyDictionary<string, string>> home,
        IReadOnlyList<IReadOnlyDictionary<string, string>> away, Scoreboard board = null) => IncidentDiff.Apply(previous, home, away, board);

    private static IncidentState Baseline(IReadOnlyList<IReadOnlyDictionary<string, string>> home, IReadOnlyList<IReadOnlyDictionary<string, string>> away, Scoreboard board = null)
    {
        var outcome = Step(null, home, away, board);
        Assert.Empty(outcome.Events);
        return outcome.State;
    }

    private static IReadOnlyDictionary<string, object> Single(IncidentDiff.Outcome outcome, string kind)
    {
        var (k, data) = Assert.Single(outcome.Events);
        Assert.Equal(kind, k);
        return data;
    }

    [Fact]
    public void BaselineRecordsCountersAndEmitsNothing()
    {
        var state = Baseline(Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("00:00", 0, 0));

        var outcome = Step(state, Side(P("Matheus Nunes", goals: 1)), Side(P("Evanilson")), Board("49:17", 0, 0, 11000));

        Assert.Single(outcome.Events);
    }

    [Fact]
    public void NoChangeEmitsNothing()
    {
        var rows = Side(P("Matheus Nunes", goals: 1, assists: 1, yellow: true, slot: 6));
        var state = Baseline(rows, Side(P("Evanilson")), Board("50:00", 1, 0));

        var outcome = Step(state, rows, Side(P("Evanilson")), Board("50:15", 1, 0));

        Assert.Empty(outcome.Events);
    }

    [Fact]
    public void GoalRiseEmitsGoalWithClockAndSliceFromTheScoreboard()
    {
        var state = Baseline(Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("00:00", 0, 0));

        var data = Single(Step(state, Side(P("Matheus Nunes", goals: 1)), Side(P("Evanilson")), Board("49:17", 0, 0, 11000)), "match.goal");

        Assert.Equal("home", data["side"]);
        Assert.Equal("Matheus Nunes", data["scorer"]);
        Assert.Equal(false, data["own_goal"]);
        Assert.Equal("49:17", data["clock"]);
        Assert.Equal(11000, data["time_slice"]);
    }

    [Fact]
    public void ClockAndSliceAreNullWhenTheScoreboardIsOffScreen()
    {
        var state = Baseline(Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("00:00", 0, 0));

        var data = Single(Step(state, Side(P("Matheus Nunes")), Side(P("Evanilson", goals: 1)), null), "match.goal");

        Assert.Equal("away", data["side"]);
        Assert.Null(data["clock"]);
        Assert.Null(data["time_slice"]);
    }

    [Fact]
    public void AssistArrivingOneReadLaterPairsWithTheGoal()
    {
        var state = Baseline(Side(P("Matheus Nunes"), P("Enzo Fernández")), Side(), Board("00:00", 0, 0));
        var afterGoal = Step(state, Side(P("Matheus Nunes", goals: 1), P("Enzo Fernández")), Side(), Board("49:17", 0, 0));
        Assert.Equal("match.goal", Assert.Single(afterGoal.Events).Kind);

        var data = Single(Step(afterGoal.State, Side(P("Matheus Nunes", goals: 1), P("Enzo Fernández", assists: 1)), Side(), Board("51:30", 1, 0, 12000)), "match.assist");

        Assert.Equal("home", data["side"]);
        Assert.Equal("Enzo Fernández", data["player"]);
        Assert.Equal("Matheus Nunes", data["scorer"]);
        Assert.Equal("51:30", data["clock"]);
        Assert.Equal(12000, data["time_slice"]);
    }

    [Fact]
    public void AssistsPairWithTheEarliestUnassistedGoalsInOrder()
    {
        var state = Baseline(Side(P("Nunes"), P("Haaland"), P("Fernández"), P("Doku")), Side(), Board("00:00", 0, 0));
        var goals = Step(state, Side(P("Nunes", goals: 1), P("Haaland", goals: 1), P("Fernández"), P("Doku")), Side(), Board("57:00", 2, 0));
        Assert.Equal(new[] { "Nunes", "Haaland" }, goals.Events.Select(e => e.Data["scorer"]));

        var assists = Step(goals.State, Side(P("Nunes", goals: 1), P("Haaland", goals: 1), P("Fernández", assists: 1), P("Doku", assists: 1)), Side(), Board("58:00", 2, 0));

        Assert.Equal(new[] { ("Fernández", "Nunes"), ("Doku", "Haaland") }, assists.Events.Select(e => ((string)e.Data["player"], (string)e.Data["scorer"])));
    }

    [Fact]
    public void GoalNeverAssistedEmitsNoAssist()
    {
        var state = Baseline(Side(P("Fernández")), Side(), Board("00:00", 0, 0));
        var goal = Step(state, Side(P("Fernández", goals: 1)), Side(), Board("91:06", 1, 0));
        Assert.Single(goal.Events);

        var later = Step(goal.State, Side(P("Fernández", goals: 1)), Side(), Board("93:00", 1, 0));

        Assert.Empty(later.Events);
    }

    [Fact]
    public void ScoreGapPersistingAcrossTwoReadsIsAnOwnGoal()
    {
        var state = Baseline(Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("00:00", 0, 0));
        var first = Step(state, Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("30:00", 1, 0));
        Assert.Empty(first.Events);

        var second = Step(first.State, Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("30:15", 1, 0, 7000));

        var data = Single(second, "match.goal");
        Assert.Equal("home", data["side"]);
        Assert.Null(data["scorer"]);
        Assert.Equal(true, data["own_goal"]);
        Assert.Equal("30:15", data["clock"]);
        Assert.Empty(Step(second.State, Side(P("Matheus Nunes")), Side(P("Evanilson")), Board("30:30", 1, 0)).Events);
    }

    [Fact]
    public void ScoreGapSeenOnOneReadOnlyIsNotAnOwnGoal()
    {
        var state = Baseline(Side(P("Matheus Nunes")), Side(), Board("00:00", 0, 0));
        var lag = Step(state, Side(P("Matheus Nunes")), Side(), Board("49:20", 1, 0));
        Assert.Empty(lag.Events);

        var caughtUp = Step(lag.State, Side(P("Matheus Nunes", goals: 1)), Side(), Board("49:35", 1, 0));

        Assert.Equal(new[] { ("match.goal", "Matheus Nunes") }, caughtUp.Events.Select(e => (e.Kind, (string)e.Data["scorer"])));
        Assert.Empty(Step(caughtUp.State, Side(P("Matheus Nunes", goals: 1)), Side(), Board("49:50", 1, 0)).Events);
    }

    [Fact]
    public void OwnGoalAlreadyOnTheScoreboardAtBaselineIsNotAnnounced()
    {
        var rows = Side(P("Matheus Nunes"));
        var state = Baseline(rows, Side(), Board("60:00", 1, 0));

        Assert.Empty(Step(Step(state, rows, Side(), Board("60:15", 1, 0)).State, rows, Side(), Board("60:30", 1, 0)).Events);
    }

    [Fact]
    public void YellowCardFalseToTrueEmitsYellow()
    {
        var state = Baseline(Side(P("Nico O'Reilly", slot: 3)), Side(), Board("00:00", 0, 0));

        var data = Single(Step(state, Side(P("Nico O'Reilly", yellow: true, slot: 3)), Side(), Board("12:45", 0, 0, 3000)), "match.card");

        Assert.Equal("home", data["side"]);
        Assert.Equal("Nico O'Reilly", data["player"]);
        Assert.Equal("yellow", data["card"]);
        Assert.Equal("12:45", data["clock"]);
    }

    [Fact]
    public void SecondYellowShowsAsRed()
    {
        var state = Baseline(Side(P("Nico O'Reilly", yellow: true, slot: 3)), Side(), Board("40:00", 0, 0));

        var data = Single(Step(state, Side(P("Nico O'Reilly", yellow: true, red: true, slot: -1)), Side(), Board("41:10", 0, 0)), "match.card");

        Assert.Equal("red", data["card"]);
    }

    [Fact]
    public void RedCardExitPairsWithNoSubstitution()
    {
        var state = Baseline(Side(P("Rodri", slot: 4), P("Nico González", slot: -1)), Side(), Board("40:00", 0, 0));

        var outcome = Step(state, Side(P("Rodri", red: true, slot: -1), P("Nico González", slot: 4)), Side(), Board("41:10", 0, 0));

        Assert.Equal(new[] { "match.card", "match.substitution" }, outcome.Events.Select(e => e.Kind));
        var sub = outcome.Events[1].Data;
        Assert.Equal("Nico González", sub["on"]);
        Assert.Null(sub["off"]);
    }

    [Fact]
    public void OneForOneSubstitutionPairsThroughAFourSlotReshuffle()
    {
        var before = Side(P("Tavernier", slot: 9), P("Tóth", slot: -1), P("Scott", slot: 6), P("Kluivert", slot: 8));
        var after = Side(P("Tavernier", slot: -1), P("Tóth", slot: 6), P("Scott", slot: 8), P("Kluivert", slot: 9));
        var state = Baseline(Side(), before, Board("50:00", 0, 0));

        var data = Single(Step(state, Side(), after, Board("51:30", 1, 0, 12000)), "match.substitution");

        Assert.Equal("away", data["side"]);
        Assert.Equal("Tóth", data["on"]);
        Assert.Equal("Tavernier", data["off"]);
        Assert.Equal("51:30", data["clock"]);
    }

    [Fact]
    public void TripleSubstitutionPairsByEqualSlot()
    {
        var before = Side(P("A", slot: 2), P("B", slot: 5), P("C", slot: 7), P("X", slot: -1), P("Y", slot: -1), P("Z", slot: -1));
        var after = Side(P("A", slot: -1), P("B", slot: -1), P("C", slot: -1), P("X", slot: 7), P("Y", slot: 2), P("Z", slot: 5));
        var state = Baseline(before, Side(), Board("60:00", 0, 0));

        var outcome = Step(state, after, Side(), Board("61:00", 0, 0));

        Assert.All(outcome.Events, e => Assert.Equal("match.substitution", e.Kind));
        Assert.Equal(new[] { ("Y", "A"), ("Z", "B"), ("X", "C") }, outcome.Events.Select(e => ((string)e.Data["on"], (string)e.Data["off"])).OrderBy(p => p.Item2));
    }

    [Fact]
    public void UnequalSlotsPairInListOrder()
    {
        var before = Side(P("A", slot: 2), P("B", slot: 5), P("X", slot: -1), P("Y", slot: -1));
        var after = Side(P("A", slot: -1), P("B", slot: -1), P("X", slot: 8), P("Y", slot: 9));
        var state = Baseline(before, Side(), Board("60:00", 0, 0));

        var outcome = Step(state, after, Side(), Board("61:00", 0, 0));

        Assert.Equal(new[] { ("X", "A"), ("Y", "B") }, outcome.Events.Select(e => ((string)e.Data["on"], (string)e.Data["off"])));
    }

    [Fact]
    public void PositionSwapEmitsNothing()
    {
        var state = Baseline(Side(P("Scott", slot: 5), P("Cook", slot: 6)), Side(), Board("00:00", 0, 0));

        var outcome = Step(state, Side(P("Scott", slot: 6), P("Cook", slot: 5)), Side(), Board("00:00", 0, 0));

        Assert.Empty(outcome.Events);
    }

    [Fact]
    public void NullFieldKeepsThePreviousValueAndIsNotATransition()
    {
        var state = Baseline(Side(P("Nunes", goals: 1, yellow: false, slot: 6)), Side(), Board("50:00", 1, 0));

        var unknown = Step(state, Side(P("Nunes", goals: null, yellow: null, slot: null)), Side(), Board("50:15", 1, 0));
        Assert.Empty(unknown.Events);

        var back = Step(unknown.State, Side(P("Nunes", goals: 1, yellow: true, slot: 6)), Side(), Board("50:30", 1, 0));

        Assert.Equal("yellow", Single(back, "match.card")["card"]);
    }

    [Fact]
    public void FieldNullAtBaselineBecomingKnownIsNotATransition()
    {
        var state = Baseline(Side(P("Nunes", goals: null, yellow: null)), Side(), Board("50:00", 0, 0));

        Assert.Empty(Step(state, Side(P("Nunes", goals: 0, yellow: true)), Side(), Board("50:15", 0, 0)).Events);
    }

    [Fact]
    public void RowsSharingANameOnOneSideAreSkippedAndReported()
    {
        var state = Baseline(Side(P("Smith"), P("Smith"), P("Nunes")), Side(), Board("00:00", 0, 0));

        var outcome = Step(state, Side(P("Smith", goals: 1), P("Smith"), P("Nunes", goals: 1)), Side(), Board("10:00", 0, 0));

        Assert.Equal(new[] { "Nunes" }, outcome.Events.Select(e => (string)e.Data["scorer"]));
        Assert.Equal(new[] { "home: Smith" }, outcome.DuplicateNames);
    }
}
