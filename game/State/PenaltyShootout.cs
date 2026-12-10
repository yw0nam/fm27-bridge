using Fm27Bridge.Runtime;
using Node = SI.Bindable.Bindings.Node;

namespace Fm27Bridge.State;

/// The penalty shootout score; its hashed container is rebuilt, so it is found by its PenaltyShootoutHomeScore child on every read.
public static class PenaltyShootout
{
    // Seen at hash/1/1/1/1/1/1/penalty, 8 levels below the root (macOS arm64, build 27.0.1).
    private const int MaxDepth = 10;

    /// Null when no shootout node exists. Must run on the main thread.
    public static object Read(Node root)
    {
        var node = BindingNodes.FindParentOf(root, "PenaltyShootoutHomeScore", MaxDepth);
        if (node == null) return null;
        int? Number(string name) => BindingNodes.Child(node, name) is { } c && int.TryParse(BindingNodes.ValueText(c), out var n) ? n : null;
        return new
        {
            home = Number("PenaltyShootoutHomeScore"),
            away = Number("PenaltyShootoutAwayScore"),
            home_round = Number("PenaltyShootoutHomeRound"),
            away_round = Number("PenaltyShootoutAwayRound"),
        };
    }
}
