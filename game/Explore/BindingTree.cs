using Fm27Bridge.Runtime;
using Node = SI.Bindable.Bindings.Node;

namespace Fm27Bridge.Explore;

/// Exploration only: reads the UI binding tree (the values the engine has pushed to the UI)
/// so the paths of screen data can be found. Calls getters on the main thread; patches nothing.
public static class BindingTree
{
    private const int MaxNodes = 4000;

    /// Must run on the main thread. path: child names from the root, separated by '/'.
    public static object Dump(string path, int depth)
    {
        var root = BindingNodes.Find()?.m_root;
        if (root == null) return new { error = "BindingSubsystem not found" };

        var node = root;
        foreach (var name in (path ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            node = BindingNodes.Child(node, name);
            if (node == null) return new { error = $"no child '{name}' on the path" };
        }
        var budget = MaxNodes;
        return Describe(node, depth, ref budget);
    }

    private static object Describe(Node node, int depth, ref int budget)
    {
        budget--;
        string type = null;
        try { type = node.Value?.DataType?.FullName; } catch { type = "<error>"; }
        List<object> children = null;
        if (depth > 0 && node.HasChildren)
        {
            children = new List<object>();
            for (var c = node.FirstChild; c != null && budget > 0; c = c.NextSibling)
                children.Add(Describe(c, depth - 1, ref budget));
        }
        return new { name = node.Name, value = BindingNodes.ValueText(node), type, child_count = node.ChildCount, children };
    }
}
