using System.Text.Json;

namespace RecipeCheck;

/// The `fm27_query` arguments a skill doc's fenced json block holds.
public sealed record Recipe(string Path, IReadOnlyList<string> Fields, int? Max);

/// Reads and validates the recipes of a skill markdown file.
public static class RecipeBlocks
{
    private static readonly string[] Keys = { "path", "fields", "max" };

    /// Every fenced `json` block, parsed as one `fm27_query` call; other fences and inline spans are ignored.
    public static IReadOnlyList<Recipe> Parse(string markdown)
    {
        var recipes = new List<Recipe>();
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].TrimStart();
            if (!line.StartsWith("```")) continue;
            var info = line[3..].Trim();
            var first = i + 1;
            var body = new List<string>();
            while (++i < lines.Length && !lines[i].TrimStart().StartsWith("```")) body.Add(lines[i]);
            if (i == lines.Length) throw Invalid(first, "fence is not terminated");
            if (info == "json") recipes.Add(ParseBlock(string.Join('\n', body), first));
            else if (info.StartsWith("json", StringComparison.OrdinalIgnoreCase)) throw Invalid(first, "fence info must be exactly json");
        }
        return recipes;
    }

    private static Recipe ParseBlock(string text, int line)
    {
        JsonDocument document;
        try { document = JsonDocument.Parse(text); }
        catch (JsonException) { throw Invalid(line, "recipe is not valid JSON"); }
        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw Invalid(line, "recipe must be a JSON object");
            foreach (var property in root.EnumerateObject())
                if (!Keys.Contains(property.Name)) throw Invalid(line, $"unknown key \"{property.Name}\"");

            var path = root.TryGetProperty("path", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            if (string.IsNullOrEmpty(path)) throw Invalid(line, "path must be a non-empty string");

            var fields = new List<string>();
            if (root.TryGetProperty("fields", out var list))
            {
                if (list.ValueKind != JsonValueKind.Array) throw Invalid(line, "fields must be an array of non-empty strings without commas");
                foreach (var item in list.EnumerateArray())
                {
                    var field = item.ValueKind == JsonValueKind.String ? item.GetString() : null;
                    if (string.IsNullOrEmpty(field) || field.Contains(',')) throw Invalid(line, "fields must be an array of non-empty strings without commas");
                    fields.Add(field);
                }
                if (fields.Count == 0) throw Invalid(line, "fields must be an array of non-empty strings without commas");
            }

            int? max = null;
            if (root.TryGetProperty("max", out var number))
            {
                if (number.ValueKind != JsonValueKind.Number || !number.TryGetInt32(out var integer) || integer < 1 || integer > 100)
                    throw Invalid(line, "max must be an integer 1..100");
                max = integer;
            }
            return new Recipe(path, fields, max);
        }
    }

    private static FormatException Invalid(int line, string rule) => new($"line {line}: {rule}");
}
