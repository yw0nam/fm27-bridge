using System.Reflection;
using System.Text.Json;
using SI.Bindable.Reference.Core;
using PropertyIdList = Il2CppSystem.Collections.Generic.List<SI.Bindable.Reference.Core.PropertyID>;

namespace Fm27Bridge.Explore;

/// Exploration only: asks every *Reference type in the game's UI assemblies for the
/// properties the engine can provide, joins each id to its registered name, and writes
/// one JSON file. Calls game code (managed -> native) on the main thread; patches nothing.
public static class SchemaDump
{
    private static readonly string[] Assemblies = { "FM.UI", "SI.Bindable", "FM.Input", "FM.Lattice" };
    private const BindingFlags Static = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

    /// Must run on the main thread. Returns a short summary.
    public static object Write(string outPath)
    {
        var propNames = Names(IdentifierSet<PropertyIdentifierSet, PropertyID, PropertyIDInfo>.Instance?.m_idToInfo);
        var refNames = Names(IdentifierSet<ReferenceIdentifierSet, ReferenceID, ReferenceIDInfo>.Instance?.m_idToInfo);

        var types = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => Assemblies.Contains(a.GetName().Name))
            .SelectMany(SafeTypes)
            .Where(t => t.GetMethod("GetPropertiesInternal", Static) != null)
            .OrderBy(t => t.FullName)
            .ToList();

        var result = new List<object>();
        int failed = 0, props = 0, named = 0;
        foreach (var t in types)
        {
            try
            {
                var (entry, count, withName) = Describe(t, propNames, refNames);
                result.Add(entry); props += count; named += withName;
            }
            catch (Exception e) { failed++; result.Add(new { type = t.FullName, error = $"{e.GetType().Name}: {e.InnerException?.Message ?? e.Message}" }); }
        }

        File.WriteAllText(outPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        return new { path = outPath, types = types.Count, failed, properties = props, named_properties = named, registered_property_names = propNames.Count, registered_reference_names = refNames.Count };
    }

    private static (object, int, int) Describe(Type t, Dictionary<uint, string> propNames, Dictionary<uint, string> refNames)
    {
        uint? refId = null;
        if (t.GetProperty("Identifier", Static)?.GetValue(null) is ReferenceID rid) refId = rid.ID;

        var ids = new PropertyIdList();
        t.GetMethod("GetPropertiesInternal", Static)!.Invoke(null, new object[] { ids });
        var kindM = t.GetMethod("GetPropertyTypeInternal", Static);

        var props = new List<object>();
        var named = 0;
        for (var i = 0; i < ids.Count; i++)
        {
            var id = ids[i].ID;
            string kind = null, valueType = null; bool? isList = null; uint? target = null;
            try
            {
                if (kindM?.Invoke(null, new object[] { id }) is BindingKind k)
                {
                    kind = k.Kind.ToString();
                    valueType = k.Type?.FullName;
                    isList = k.IsList;
                    if (k.Reference.ID != ReferenceID.InvalidID) target = k.Reference.ID;
                }
            }
            catch { kind = "<error>"; }
            propNames.TryGetValue(id, out var name);
            if (name != null) named++;
            props.Add(new
            {
                id, name, kind, value_type = valueType, is_list = isList,
                ref_id = target, ref_name = target is uint r && refNames.TryGetValue(r, out var rn) ? rn : null,
            });
        }
        var typeName = refId is uint own && refNames.TryGetValue(own, out var n) ? n : null;
        return (new { type = t.FullName, ref_id = refId, ref_name = typeName, properties = props }, ids.Count, named);
    }

    private static Dictionary<uint, string> Names<TInfo>(Il2CppSystem.Collections.Generic.Dictionary<uint, TInfo> map) where TInfo : IdentifierInfo
    {
        var names = new Dictionary<uint, string>();
        if (map == null) return names;
        foreach (var kv in map) names[kv.Key] = kv.Value?.Name;
        return names;
    }

    private static IEnumerable<Type> SafeTypes(Assembly a)
    {
        try { return a.GetTypes(); }
        catch (ReflectionTypeLoadException e) { return e.Types.Where(x => x != null); }
    }
}
