using RecipeCheck;

// Runs every fm27_query recipe in the skill docs against a running bridge and reports the fields that no longer fill.
// usage: recipecheck [skills dir]
var skills = args.Length > 0 ? args[0] : FindSkillsDir();
if (skills == null || !Directory.Exists(skills))
{
    Console.Error.WriteLine($"{skills ?? "plugin/skills/fm27"} not found");
    return 2;
}

var port = Environment.GetEnvironmentVariable("FM27_BRIDGE_PORT") is { Length: > 0 } value ? value : "8790";
var baseUrl = $"http://127.0.0.1:{port}";
using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

var files = Directory.GetFiles(skills, "*.md");
Array.Sort(files, StringComparer.Ordinal);
var failed = false;
foreach (var file in files)
{
    foreach (var recipe in RecipeBlocks.Parse(File.ReadAllText(file)))
    {
        var verdict = await Query(http, Url(baseUrl, recipe));
        if (verdict == null)
        {
            Console.Error.WriteLine($"FM27 bridge did not answer at {baseUrl}");
            return 2;
        }
        var name = Path.GetFileName(file);
        switch (verdict.Status)
        {
            case VerdictStatus.Fail:
                Console.WriteLine($"FAIL {name} {recipe.Path}: {verdict.Detail}");
                failed = true;
                break;
            case VerdictStatus.Skip:
                Console.WriteLine($"skip {name} {recipe.Path}");
                break;
            default:
                Console.WriteLine($"ok   {name} {recipe.Path}");
                break;
        }
    }
}
return failed ? 1 : 0;

static string FindSkillsDir()
{
    for (var dir = Directory.GetCurrentDirectory(); dir != null; dir = Path.GetDirectoryName(dir))
    {
        var skills = Path.Combine(dir, "plugin", "skills", "fm27");
        if (Directory.Exists(skills)) return skills;
    }
    return null;
}

static string Url(string baseUrl, Recipe recipe)
{
    var parameters = new List<string> { $"path={Uri.EscapeDataString(recipe.Path)}" };
    if (recipe.Fields.Count > 0) parameters.Add($"fields={Uri.EscapeDataString(string.Join(",", recipe.Fields))}");
    if (recipe.Max is { } max) parameters.Add($"max={max}");
    return $"{baseUrl}/query?{string.Join("&", parameters)}";
}

static async Task<Verdict> Query(HttpClient http, string url)
{
    try
    {
        using var response = await http.GetAsync(url);
        return Verdicts.Judge((int)response.StatusCode, await response.Content.ReadAsStringAsync());
    }
    catch (HttpRequestException)
    {
        return null;
    }
    catch (TaskCanceledException)
    {
        return new(VerdictStatus.Fail, "no answer within 15 s");
    }
}
