using Fm27Bridge.Query;

namespace Fm27Bridge.Capture.Inbox;

/// Turns one read of the Portal's new-message list into events. No IL2CPP types.
public static class InboxDiff
{
    public static readonly string[] Fields =
    {
        "UniqueId", "NewsItemAction", "NewsTitleString", "NewsPersonSender.Name", "NewsItemIsImportant",
        "NewsItemIsPriority", "CanRespond", "AttachmentsNewsItem.NewsBodyString", "NewsBodyString",
    };

    public sealed class Outcome
    {
        public Outcome(IReadOnlyList<IReadOnlyDictionary<string, object>> events, IReadOnlySet<string> seen) { Events = events; Seen = seen; }
        public IReadOnlyList<IReadOnlyDictionary<string, object>> Events { get; }
        public IReadOnlySet<string> Seen { get; }
    }

    /// `read` is a successful list read, newest first. A baseline records ids and emits nothing.
    public static Outcome Apply(IReadOnlySet<string> seen, bool baseline, QueryResult read)
    {
        var nextSeen = new HashSet<string>(seen);
        var events = new List<IReadOnlyDictionary<string, object>>();
        for (var i = read.Rows.Count - 1; i >= 0; i--)
        {
            var row = read.Rows[i];
            var id = Get(row, "UniqueId");
            if (id == null || !nextSeen.Add(id) || baseline) continue;
            events.Add(new Dictionary<string, object>
            {
                ["unique_id"] = id,
                ["kind"] = Get(row, "NewsItemAction"),
                ["title"] = Get(row, "NewsTitleString"),
                ["sender"] = Get(row, "NewsPersonSender.Name"),
                ["important"] = Bool(Get(row, "NewsItemIsImportant")),
                ["priority"] = Bool(Get(row, "NewsItemIsPriority")),
                ["can_respond"] = Bool(Get(row, "CanRespond")),
                ["body"] = Get(row, "AttachmentsNewsItem.NewsBodyString") ?? Get(row, "NewsBodyString"),
            });
        }
        return new Outcome(events, nextSeen);
    }

    private static string Get(IReadOnlyDictionary<string, string> row, string field) => row.TryGetValue(field, out var v) ? v : null;

    private static object Bool(string text) => text switch { "True" => true, "False" => false, _ => null };
}
