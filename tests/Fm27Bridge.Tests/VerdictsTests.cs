using RecipeCheck;
using Xunit;

namespace Fm27Bridge.Tests;

public class VerdictsTests
{
    [Theory]
    // A reference names every field that did not fill.
    [InlineData(200, "{\"path\": \"Human.Team\", \"type\": \"Team\", \"fields\": {\"LeaguePosition\": \"1\"}, \"unfilled\": [\"NextMatchOpponent.Name\", \"MediaExpectedPosition\"]}",
        VerdictStatus.Fail, "NextMatchOpponent.Name, MediaExpectedPosition")]
    [InlineData(200, "{\"path\": \"Human.Team\", \"type\": \"Team\", \"fields\": {\"LeaguePosition\": \"1\"}, \"unfilled\": []}",
        VerdictStatus.Ok, null)]
    // An empty list has nothing to judge.
    [InlineData(200, "{\"path\": \"Human.Team.Players\", \"type\": \"Players\", \"count\": 0, \"items\": [], \"unfilled\": 0}",
        VerdictStatus.Skip, null)]
    // A field the game nulls on every row is a hint beside the count, not a second failure.
    [InlineData(200, "{\"path\": \"Human.Team.Players\", \"type\": \"Players\", \"count\": 2, \"items\": [{\"Name\": \"A\", \"LoanClub\": null}, {\"Name\": \"B\", \"LoanClub\": null}], \"unfilled\": 3}",
        VerdictStatus.Fail, "unfilled 3; null in every row: LoanClub")]
    [InlineData(200, "{\"path\": \"Human.NumberUnreadMessages\", \"type\": \"System.Int32\", \"value\": null, \"filled\": false}",
        VerdictStatus.Fail, "not filled")]
    [InlineData(200, "{\"error\": \"path never filled\"}", VerdictStatus.Fail, "path never filled")]
    [InlineData(504, "main thread did not run the job within 10 s", VerdictStatus.Fail,
        "HTTP 504: main thread did not run the job within 10 s")]
    [InlineData(200, "{ not json }", VerdictStatus.Fail, "invalid JSON")]
    [InlineData(200, "{\"path\": \"Human.Team.Players\", \"count\": 2, \"items\": [1, 2], \"unfilled\": 1}",
        VerdictStatus.Fail, "items holds a value that is not an object")]
    public void AnAnswerIsJudgedByItsShape(int status, string body, VerdictStatus expected, string detail)
    {
        var verdict = Verdicts.Judge(status, body);

        Assert.Equal(expected, verdict.Status);
        Assert.Equal(detail, verdict.Detail);
    }
}
