using System.Text.RegularExpressions;
using BepInEx.Logging;
using Fm27Bridge.Runtime;
using Il2CppInterop.Runtime;
using SI.Bindable;
using TypedValue = SI.Core.TypedValue;
using Key = SI.Bindable.Bindings.Key;
using Node = SI.Bindable.Bindings.Node;

namespace Fm27Bridge.Query;

/// Binds, fills, reads and releases a binding path off screen; each IL2CPP step is a main-thread job the HTTP thread waits on.
public static class BindingQuery
{
    private const string TimedOut = "main thread did not run the job within 10 s";
    private static readonly TimeSpan JobWait = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan FillWait = TimeSpan.FromSeconds(3);
    private static readonly Regex Link = new("\u0001[^\u0002]*\u0002([^\u0001]*)\u0001");
    private static Bindings.ValueChangedCallback _noop;
    private static int _calls;
    private static int _scratchId;

    /// Must not run on the main thread.
    public static QueryResult Run(string path, string[] fields, int max, ManualLogSource log)
    {
        if (string.IsNullOrEmpty(path)) return QueryResult.Fail(QueryError.PathRequired);
        var call = Interlocked.Increment(ref _calls);
        var bound = new List<Key>();
        var scratch = new List<Key>();
        try
        {
            if (!OnMain(BindingNodes.Find, out var bindings)) return QueryResult.Fail(QueryError.TimedOut);
            if (bindings == null) return QueryResult.Fail(QueryError.BindingSubsystemNotFound);

            if (!OnMain(() => new List<(string Path, Key Key)> { (path, Bind(bindings, path, bound)) }, out var root)) return QueryResult.Fail(QueryError.TimedOut);
            if (!WaitFilled(bindings, root, out var rootUnfilled)) return QueryResult.Fail(QueryError.TimedOut);

            if (fields.Length == 0)
            {
                if (!OnMain(() => (Type: TypeName(NodeAt(bindings, path)), Value: Text(NodeAt(bindings, path))), out var read)) return QueryResult.Fail(QueryError.TimedOut);
                return new QueryResult { Shape = QueryShape.Value, Path = path, Type = read.Type, Value = read.Value, Filled = rootUnfilled.Count == 0 };
            }
            if (rootUnfilled.Count > 0) return QueryResult.Fail(QueryError.PathNeverFilled);

            if (!OnMain(() => Expand(bindings, path, fields, max, call, bound, scratch), out var expanded)) return QueryResult.Fail(QueryError.TimedOut);
            var (type, count, pending) = expanded;
            if (!WaitFilled(bindings, pending, out var unfilled)) return QueryResult.Fail(QueryError.TimedOut);
            if (!OnMain(() => pending.Select(p => Text(NodeAt(bindings, p.Path))).ToArray(), out var texts)) return QueryResult.Fail(QueryError.TimedOut);

            var rows = new List<IReadOnlyDictionary<string, string>>();
            var rowUnfilled = new List<string[]>();
            for (var i = 0; i < texts.Length; i++)
            {
                if (i % fields.Length == 0) rows.Add(new Dictionary<string, string>());
                ((Dictionary<string, string>)rows[^1])[fields[i % fields.Length]] = texts[i];
            }
            for (var r = 0; r < rows.Count; r++)
                rowUnfilled.Add(fields.Where((f, j) => unfilled.Contains(pending[r * fields.Length + j].Path)).ToArray());
            return new QueryResult
            {
                Shape = count == null ? QueryShape.Reference : QueryShape.List,
                Path = path, Type = type, Count = count, Rows = rows, UnfilledFields = rowUnfilled,
            };
        }
        finally
        {
            // FIFO: a timed-out job still queued runs before this, so its keys are in the lists.
            MainThread.Run(() => Cleanup(bound, scratch, log));
        }
    }

    /// Reads each scope's fields from a scratch node holding its Boolean context constants and an alias `t` to its path, within budget; null when a path is absent. Must not run on the main thread.
    public static (Dictionary<string, string> Fields, string[] Unfilled)[] ReadUnderContexts(
        (string Path, Dictionary<string, bool> Contexts, string[] Fields)[] scopes, TimeSpan budget, ManualLogSource log)
    {
        var until = DateTime.UtcNow + budget;
        var late = $"read did not finish within {budget.TotalSeconds:0} s";
        var bound = new List<Key>();
        var scratch = new List<Key>();
        try
        {
            if (!OnMain(() => BindUnderContexts(scopes, bound, scratch), out var setup, until)) throw new TimeoutException(late);
            if (setup.Pending == null) return null;
            var (bindings, pending) = setup;
            var all = new List<(string Path, Key Key)>();
            foreach (var p in pending) all.AddRange(p);
            if (!WaitFilled(bindings, all, out var unfilled, until)) throw new TimeoutException(late);
            if (!OnMain(() => all.Select(k => Text(NodeAt(bindings, k.Path))).ToArray(), out var texts, until)) throw new TimeoutException(late);
            var result = new (Dictionary<string, string> Fields, string[] Unfilled)[scopes.Length];
            for (int i = 0, n = 0; i < scopes.Length; i++)
            {
                var fields = scopes[i].Fields;
                result[i] = (new Dictionary<string, string>(), fields.Where((_, j) => unfilled.Contains(pending[i][j].Path)).ToArray());
                foreach (var f in fields) result[i].Fields[f] = texts[n++];
            }
            return result;
        }
        finally
        {
            MainThread.Run(() => Cleanup(bound, scratch, log));
        }
    }

    /// Must run on the main thread; records every key as it is acquired, parents before children.
    private static (Bindings Bindings, List<(string Path, Key Key)>[] Pending) BindUnderContexts(
        (string Path, Dictionary<string, bool> Contexts, string[] Fields)[] scopes, List<Key> bound, List<Key> scratch)
    {
        var bindings = BindingNodes.Find() ?? throw new InvalidOperationException("BindingSubsystem not found");
        if (scopes.Any(s => NodeAt(bindings, s.Path) == null)) return (bindings, null);
        var id = ++_scratchId;
        var pending = new List<(string Path, Key Key)>[scopes.Length];
        for (var i = 0; i < scopes.Length; i++)
        {
            var name = $"fm27ctx{id}_{i}";
            if (NodeAt(bindings, name) != null) throw new InvalidOperationException($"{name} already exists");
            var span = Il2CppSystem.MemoryExtensions.AsSpan(name);
            scratch.Add(bindings.Create(ref span, Bindings.NodeFlags.None));
            foreach (var (context, value) in scopes[i].Contexts)
            {
                var c = Il2CppSystem.MemoryExtensions.AsSpan($"{name}.{context}");
                scratch.Add(bindings.Set(ref c, TypedValue.Create(value), Bindings.NodeFlags.None, (Bindings.SetFlags)0));
            }
            var t = Il2CppSystem.MemoryExtensions.AsSpan($"{name}.t");
            var source = Il2CppSystem.MemoryExtensions.AsSpan(scopes[i].Path);
            scratch.Add(bindings.SetAlias(ref t, Bindings.MakeKey(ref source), Bindings.NodeFlags.None));
            pending[i] = scopes[i].Fields.Select(f => ($"{name}.t.{f}", Bind(bindings, $"{name}.t.{f}", bound))).ToList();
        }
        return (bindings, pending);
    }

    private static bool OnMain<T>(Func<T> body, out T result, DateTime? until = null)
    {
        var job = MainThread.Run(body);
        var ran = job.Wait(until is { } u ? (u > DateTime.UtcNow ? u - DateTime.UtcNow : TimeSpan.Zero) : JobWait);
        result = ran ? job.Result : default;
        return ran;
    }

    private static bool WaitFilled(Bindings bindings, List<(string Path, Key Key)> keys, out HashSet<string> unfilled, DateTime? until = null)
    {
        unfilled = null;
        var left = keys.ToList();
        var deadline = DateTime.UtcNow + FillWait;
        while (true)
        {
            if (!OnMain(() => left.RemoveAll(k => bindings.IsDataSet(k.Key) || Text(NodeAt(bindings, k.Path)) != null), out _, until)) return false;
            if (left.Count == 0 || DateTime.UtcNow >= deadline) break;
            Thread.Sleep(50);
        }
        unfilled = left.Select(k => k.Path).ToHashSet();
        return true;
    }

    /// Must run on the main thread; Count is null when the path holds a reference, not a list.
    private static (string Type, int? Count, List<(string Path, Key Key)> Pending) Expand(
        Bindings bindings, string path, string[] fields, int max, int call, List<Key> bound, List<Key> scratch)
    {
        var node = NodeAt(bindings, path);
        var list = node?.Value?.Get()?.TryCast<Il2CppSystem.Collections.Generic.List<TypedValue>>();
        var prefixes = new List<string>();
        if (list == null) prefixes.Add(path);
        else
        {
            // Fields such as Morale resolve only with the list's ancestor context, so a scratch node outside it never fills; the call number keeps concurrent queries apart.
            var dot = path.LastIndexOf('.');
            var parentPath = dot < 0 ? "" : path[..dot] + ".";
            for (var i = 0; i < list.Count && i < max; i++)
            {
                var scratchPath = $"{parentPath}fm27q{call}_{i}";
                var span = Il2CppSystem.MemoryExtensions.AsSpan(scratchPath);
                scratch.Add(bindings.Set(ref span, TypedValue.CreateCopyFrom(list[i]), Bindings.NodeFlags.None, (Bindings.SetFlags)0));
                prefixes.Add(scratchPath);
            }
        }
        var pending = new List<(string Path, Key Key)>();
        foreach (var prefix in prefixes)
            foreach (var f in fields)
                pending.Add(($"{prefix}.{f}", Bind(bindings, $"{prefix}.{f}", bound)));
        return (TypeName(node), list?.Count, pending);
    }

    private static Key Bind(Bindings bindings, string path, List<Key> bound)
    {
        _noop ??= NoOp(bindings);
        var span = Il2CppSystem.MemoryExtensions.AsSpan(path);
        var key = bindings.Bind(ref span, bindings, _noop);
        bound.Add(key);
        return key;
    }

    private static bool Cleanup(List<Key> bound, List<Key> scratch, ManualLogSource log)
    {
        var bindings = BindingNodes.Find();
        if (bindings == null)
        {
            log.LogWarning($"query cleanup: BindingSubsystem gone, {bound.Count} bindings and {scratch.Count} scratch nodes left");
            return false;
        }
        for (var i = 0; i < bound.Count; i++)
        {
            var key = bound[i];
            try { bindings.Unbind(ref key, _noop); }
            catch (Exception e) { log.LogWarning($"query cleanup: Unbind of binding {i} failed: {e.Message}"); }
        }
        // Children before parents: a scratch parent is recorded before its children.
        for (var i = scratch.Count - 1; i >= 0; i--)
        {
            var key = scratch[i];
            try { if (bindings.Exists(ref key)) bindings.Remove(ref key); }
            catch (Exception e) { log.LogWarning($"query cleanup: Remove of scratch node {i} failed: {e.Message}"); }
        }
        return true;
    }

    private static Node NodeAt(Bindings bindings, string path)
    {
        var node = bindings.m_root;
        foreach (var name in path.Split('.'))
            if ((node = BindingNodes.Child(node, name)) == null) return null;
        return node;
    }

    private static string TypeName(Node node) => node?.Value?.DataType?.FullName;

    private static string Text(Node node)
    {
        var v = node?.Value;
        if (v == null || v.IsNull) return null;
        if (v.DataType?.FullName == "FM.GamePlugin.GameDate")
        {
            try
            {
                if (v.TryGet<FM.GamePlugin.GameDate>(out var gameDate))
                {
                    var dt = FM.GamePlugin.GameDate.ToDateTime(gameDate);
                    if (dt.Year > 1) return $"{dt.Year:D4}-{dt.Month:D2}-{dt.Day:D2}";
                }
            }
            catch { }
        }
        return v.AsString() is { } s ? Link.Replace(s, "$1") : null;
    }

    /// A native delegate over the game's shared empty method body, so no managed code is injected (ClassInjector fails on arm64 macOS).
    private static Bindings.ValueChangedCallback NoOp(Il2CppSystem.Object target)
    {
        var method = IL2CPP.il2cpp_class_get_method_from_name(
            Il2CppClassPointerStore<StreamedTable>.NativeClassPtr, "OnFocusedItemBindingValueChanged", 2);
        if (method == IntPtr.Zero) throw new InvalidOperationException("StreamedTable.OnFocusedItemBindingValueChanged not found");
        return new Bindings.ValueChangedCallback(target, method);
    }
}
