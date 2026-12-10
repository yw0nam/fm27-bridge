using System.Text.Json;

namespace RecipeCheck;

/// The status a recipe line prints before its file and path.
public enum VerdictStatus { Ok, Skip, Fail }

/// One recipe's outcome and the text after `FAIL`.
public sealed record Verdict(VerdictStatus Status, string Detail);

/// Judges one `/query` answer by the shape its recipe asked for.
public static class Verdicts
{
    /// A non-200 status, invalid JSON or an unexpected shape is a FAIL, never a throw.
    public static Verdict Judge(int status, string body)
    {
        if (status != 200) return Fail($"HTTP {status}: {body.Trim()}");

        JsonDocument document;
        try { document = JsonDocument.Parse(body); }
        catch (JsonException) { return Fail("invalid JSON"); }
        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return Fail("answer is not a JSON object");
            if (root.TryGetProperty("error", out var error)) return Fail(error.ToString());
            if (root.TryGetProperty("count", out var count)) return JudgeList(root, count);
            if (root.TryGetProperty("fields", out _)) return JudgeReference(root);
            if (root.TryGetProperty("filled", out var filled)) return JudgeScalar(filled);
            return Fail("answer has no recipe shape");
        }
    }

    private static Verdict JudgeReference(JsonElement root)
    {
        if (!root.TryGetProperty("unfilled", out var unfilled) || unfilled.ValueKind != JsonValueKind.Array)
            return Fail("unfilled is not an array of names");
        var names = new List<string>();
        foreach (var name in unfilled.EnumerateArray())
        {
            if (name.ValueKind != JsonValueKind.String) return Fail("unfilled is not an array of names");
            names.Add(name.GetString());
        }
        return names.Count == 0 ? Ok() : Fail(string.Join(", ", names));
    }

    private static Verdict JudgeList(JsonElement root, JsonElement count)
    {
        if (count.ValueKind != JsonValueKind.Number || !count.TryGetInt32(out var total)) return Fail("count is not an integer");
        if (total == 0) return Skip();
        if (!root.TryGetProperty("unfilled", out var unfilled) || unfilled.ValueKind != JsonValueKind.Number || !unfilled.TryGetInt32(out var missing))
            return Fail("unfilled is not an integer");
        if (missing == 0) return Ok();
        if (!root.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array) return Fail("items is not an array");

        var rows = items.EnumerateArray().ToArray();
        foreach (var row in rows)
            if (row.ValueKind != JsonValueKind.Object) return Fail("items holds a value that is not an object");
        var names = rows.Length == 0 ? Array.Empty<string>() : rows[0].EnumerateObject().Select(property => property.Name).ToArray();
        var keys = names.ToHashSet(StringComparer.Ordinal);
        if (rows.Any(row => !row.EnumerateObject().Select(property => property.Name).ToHashSet(StringComparer.Ordinal).SetEquals(keys)))
            return Fail("items rows have different fields");
        // A field the game sets to null for every row is a hint, not a failure: LoanClub is null on active players.
        var nulls = names.Where(name => rows.All(row => row.GetProperty(name).ValueKind == JsonValueKind.Null)).ToArray();
        return Fail(nulls.Length == 0 ? $"unfilled {missing}" : $"unfilled {missing}; null in every row: {string.Join(", ", nulls)}");
    }

    private static Verdict JudgeScalar(JsonElement filled) => filled.ValueKind switch
    {
        JsonValueKind.True => Ok(),
        JsonValueKind.False => Fail("not filled"),
        _ => Fail("filled is not a boolean"),
    };

    private static Verdict Ok() => new(VerdictStatus.Ok, null);

    private static Verdict Skip() => new(VerdictStatus.Skip, null);

    private static Verdict Fail(string detail) => new(VerdictStatus.Fail, detail);
}
