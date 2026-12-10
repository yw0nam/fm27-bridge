using Fm27Bridge.Capture.Inbox;
using Fm27Bridge.Query;
using Xunit;

namespace Fm27Bridge.Tests;

public class InboxDiffTests
{
    private static IReadOnlyDictionary<string, string> Row(string id, string body = "lead", string attachment = null, string sender = "Gary Worthington",
        string important = "True", string priority = "False", string canRespond = "False") => new Dictionary<string, string>
    {
        ["UniqueId"] = id,
        ["NewsItemAction"] = "184",
        ["NewsTitleString"] = "Scout report",
        ["NewsPersonSender.Name"] = sender,
        ["NewsItemIsImportant"] = important,
        ["NewsItemIsPriority"] = priority,
        ["CanRespond"] = canRespond,
        ["AttachmentsNewsItem.NewsBodyString"] = attachment,
        ["NewsBodyString"] = body,
    };

    private static QueryResult List(params IReadOnlyDictionary<string, string>[] rows) => new()
    {
        Shape = QueryShape.List,
        Path = "Human.HumanPortalNewMessages",
        Count = rows.Length,
        Rows = rows,
        UnfilledFields = rows.Select(_ => Array.Empty<string>()).ToList(),
    };

    private static IReadOnlySet<string> Seen(params string[] ids) => new HashSet<string>(ids);

    [Fact]
    public void BaselineRecordsIdsAndEmitsNothing()
    {
        var outcome = InboxDiff.Apply(Seen(), baseline: true, List(Row("9312"), Row("9293")));

        Assert.Empty(outcome.Events);
        Assert.Equal(new[] { "9293", "9312" }, outcome.Seen.OrderBy(i => i));
    }

    [Fact]
    public void NewIdEmitsOneEventWithFieldsMapped()
    {
        var outcome = InboxDiff.Apply(Seen("9293"), baseline: false, List(Row("9312"), Row("9293")));

        var data = Assert.Single(outcome.Events);
        Assert.Equal("9312", data["unique_id"]);
        Assert.Equal("184", data["kind"]);
        Assert.Equal("Scout report", data["title"]);
        Assert.Equal("Gary Worthington", data["sender"]);
        Assert.Equal(true, data["important"]);
        Assert.Equal(false, data["priority"]);
        Assert.Equal(false, data["can_respond"]);
        Assert.Equal("lead", data["body"]);
        Assert.Equal(new[] { "9293", "9312" }, outcome.Seen.OrderBy(i => i));
    }

    [Fact]
    public void NoNewIdEmitsNothing()
    {
        var outcome = InboxDiff.Apply(Seen("9293", "9312"), baseline: false, List(Row("9312")));

        Assert.Empty(outcome.Events);
        Assert.Equal(new[] { "9293", "9312" }, outcome.Seen.OrderBy(i => i));
    }

    [Fact]
    public void NewIdsEmitOldestFirst()
    {
        var outcome = InboxDiff.Apply(Seen(), baseline: false, List(Row("9312"), Row("9293")));

        Assert.Equal(new object[] { "9293", "9312" }, outcome.Events.Select(e => e["unique_id"]));
    }

    [Fact]
    public void ForwardedBodyIsPreferredOverTheLeadLine()
    {
        var outcome = InboxDiff.Apply(Seen(), baseline: false, List(Row("9312", body: "lead line", attachment: "the article")));

        Assert.Equal("the article", Assert.Single(outcome.Events)["body"]);
    }

    [Fact]
    public void NonBooleanStringsBecomeNull()
    {
        var outcome = InboxDiff.Apply(Seen(), baseline: false, List(Row("9312", important: "yes", priority: null, canRespond: "")));

        var data = Assert.Single(outcome.Events);
        Assert.Null(data["important"]);
        Assert.Null(data["priority"]);
        Assert.Null(data["can_respond"]);
    }

    [Fact]
    public void NullUniqueIdRowIsSkippedAndSeenAgainNextRead()
    {
        var outcome = InboxDiff.Apply(Seen(), baseline: false, List(Row(null), Row("9293")));

        Assert.Equal("9293", Assert.Single(outcome.Events)["unique_id"]);
        Assert.Equal(new[] { "9293" }, outcome.Seen);
    }
}
