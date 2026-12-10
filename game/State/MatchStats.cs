using BepInEx.Logging;
using Fm27Bridge.Query;

namespace Fm27Bridge.State;

/// Live team stats and team names from the root `Match` node; `Stats` resolves only under an `isHomeTeam` context, as in the game's stats panel.
public static class MatchStats
{
    private static readonly string[] Fields =
    {
        "TotalShots", "ShotsOnTarget", "ExpectedGoals", "TotalPossession", "PassCompleted", "PassCompletionPercentage",
        "CrossesCompleted", "CrossCompletionPercentage", "ProgressivePasses", "ChancesCreated", "Corners", "FoulsMade",
        "YellowCards", "RedCards", "DistanceRan", "AverageRatingFloat", "OppositionPassesPerDefensiveAction",
    };
    private static readonly string[] StatPaths = Fields.Select(f => $"Stats.{f}").ToArray();
    private static readonly string[] Teams = { "HomeTeam.Name", "HomeTeam.IsHuman", "AwayTeam.Name", "AwayTeam.IsHuman" };
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(5);
    private static readonly string[] Scopes = { "home", "away", "teams" };
    private static readonly bool[] Warned = new bool[3];

    /// Adds stats, home_team, away_team and human_side; adds nothing when `Match` is absent or the read fails. Must not run on the main thread.
    public static void AddTo(Dictionary<string, object> answer, ManualLogSource log)
    {
        (Dictionary<string, string> Fields, string[] Unfilled)[] read;
        try
        {
            read = BindingQuery.ReadUnderContexts(new[]
            {
                ("Match", new Dictionary<string, bool> { ["isHomeTeam"] = true }, StatPaths),
                ("Match", new Dictionary<string, bool> { ["isHomeTeam"] = false }, StatPaths),
                ("Match", new Dictionary<string, bool>(), Teams),
            }, Deadline, log);
        }
        catch (Exception e)
        {
            log.LogWarning($"match stats: {e.GetBaseException().Message}");
            return;
        }
        if (read == null) return;
        for (var i = 0; i < read.Length; i++)
        {
            if (Warned[i] || read[i].Unfilled.Length < read[i].Fields.Count) continue;
            Warned[i] = true;
            log.LogWarning($"match stats: no {Scopes[i]} field filled (logged once)");
        }

        var teams = read[2].Fields;
        answer["stats"] = new { home = Side(read[0].Fields), away = Side(read[1].Fields) };
        answer["home_team"] = teams["HomeTeam.Name"];
        answer["away_team"] = teams["AwayTeam.Name"];
        answer["human_side"] = teams["HomeTeam.IsHuman"] == "True" ? "home" : teams["AwayTeam.IsHuman"] == "True" ? "away" : null;
    }

    private static Dictionary<string, string> Side(Dictionary<string, string> read)
    {
        var side = new Dictionary<string, string>();
        foreach (var f in Fields) side[f] = read[$"Stats.{f}"];
        return side;
    }
}
