namespace Fm27Bridge.Query;

public enum QueryError { None, PathRequired, TimedOut, PathNeverFilled, BindingSubsystemNotFound }

/// What a path holds: a single value, a reference's fields, or a list of references.
public enum QueryShape { Value, Reference, List }

/// The typed outcome of BindingQuery.Run; ToJson is the /query response body.
public sealed class QueryResult
{
    public QueryError Error { get; init; }
    public QueryShape Shape { get; init; }
    public string Path { get; init; }
    public string Type { get; init; }
    public string Value { get; init; }
    public bool Filled { get; init; }
    /// The full list length (a list), which can exceed Rows.Count.
    public int? Count { get; init; }
    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; init; } = Array.Empty<IReadOnlyDictionary<string, string>>();
    /// Per row, the fields the engine never filled; the same order as Rows.
    public IReadOnlyList<string[]> UnfilledFields { get; init; } = Array.Empty<string[]>();

    public static QueryResult Fail(QueryError error) => new() { Error = error };

    public object ToJson() => Error != QueryError.None ? new { error = ErrorText(Error) } : Shape switch
    {
        QueryShape.Value => new { path = Path, type = Type, value = Value, filled = Filled },
        QueryShape.Reference => new { path = Path, type = Type, fields = Rows[0], unfilled = UnfilledFields[0] },
        _ => new { path = Path, type = Type, count = Count, items = Rows, unfilled = UnfilledFields.Sum(u => u.Length) },
    };

    private static string ErrorText(QueryError error) => error switch
    {
        QueryError.PathRequired => "path required",
        QueryError.TimedOut => "main thread did not run the job within 10 s",
        QueryError.PathNeverFilled => "path never filled",
        _ => "BindingSubsystem not found",
    };
}
