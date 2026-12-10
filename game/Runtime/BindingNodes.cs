using SI.Bindable;
using SI.Core;
using Node = SI.Bindable.Bindings.Node;

namespace Fm27Bridge.Runtime;

/// Lookups on the UI binding tree. Must run on the main thread.
public static class BindingNodes
{
    private const int MaxValueLength = 200;

    /// The registered BindingSubsystem. Walks the subsystem list instead of calling the
    /// generic GameSubsystems.Get<T>().
    public static BindingSubsystem Find()
    {
        var all = GameSubsystems.s_subsystems;
        if (all == null) return null;
        for (var i = 0; i < all.Count; i++)
        {
            var b = all[i]?.TryCast<BindingSubsystem>();
            if (b != null) return b;
        }
        return null;
    }

    public static Node Child(Node node, string name)
    {
        for (var c = node.FirstChild; c != null; c = c.NextSibling)
            if (c.Name == name) return c;
        return null;
    }

    /// The first node, depth first, at most depth levels below node, that has a child named childName.
    public static Node FindParentOf(Node node, string childName, int depth)
    {
        if (Child(node, childName) != null) return node;
        if (depth == 0) return null;
        for (var c = node.FirstChild; c != null; c = c.NextSibling)
            if (FindParentOf(c, childName, depth - 1) is { } hit) return hit;
        return null;
    }

    public static string ValueText(Node node)
    {
        try
        {
            var v = node.Value;
            if (v == null || v.IsNull) return null;
            var s = v.AsString();
            return s != null && s.Length > MaxValueLength ? s[..MaxValueLength] : s;
        }
        catch (Exception e) { return $"<{e.GetType().Name}>"; }
    }
}
