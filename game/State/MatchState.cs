using BepInEx.Logging;
using Fm27Bridge.Runtime;

namespace Fm27Bridge.State;

/// The `/match/state` answer: scoreboard, penalty shootout and live stats; the scoreboard's hashed container is rebuilt, so it is found by its MatchTime child on every read.
public static class MatchState
{
    private const int MaxDepth = 6;
    private static readonly TimeSpan JobWait = TimeSpan.FromSeconds(10);

    /// Null when the main thread did not take the snapshot within 10 s. Must not run on the main thread.
    public static Dictionary<string, object> Read(ManualLogSource log)
    {
        var job = MainThread.Run(ReadScoreboard);
        if (!job.Wait(JobWait)) return null;
        var answer = job.Result;
        if ((bool)answer["in_match"]) MatchStats.AddTo(answer, log);
        return answer;
    }

    /// The scoreboard alone, for callers that must not start any other read. Must run on the main thread.
    public static Dictionary<string, object> ReadScoreboard()
    {
        var root = BindingNodes.Find()?.m_root;
        var board = root == null ? null : BindingNodes.FindParentOf(root, "MatchTime", MaxDepth);
        var penalties = root == null ? null : PenaltyShootout.Read(root);
        if (board == null && penalties == null) return new Dictionary<string, object> { ["in_match"] = false };

        string Text(string name) => board != null && BindingNodes.Child(board, name) is { } c ? BindingNodes.ValueText(c) : null;
        int? Number(string name) => int.TryParse(Text(name), out var n) ? n : null;
        bool? Flag(string name) => board == null ? null : Text(name) == "True";
        var added = Number("MatchInjuryTime");
        var answer = new Dictionary<string, object>
        {
            ["in_match"] = true,
            ["clock"] = Text("MatchTime"),
            ["period"] = Text("MatchStatePeriod"),
            ["home_score"] = Number("MatchHomeScore"),
            ["away_score"] = Number("MatchAwayScore"),
            ["added_minutes"] = added >= 0 ? added : null,
            ["time_slice"] = Number("MatchCurrentTimeSlice"),
            ["live"] = Flag("MatchIsLive"),
            ["extra_time"] = Flag("IsInExtraTime"),
        };
        if (penalties != null) answer["penalties"] = penalties;
        return answer;
    }
}
