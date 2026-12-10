using System.Reflection;
// usage: sigdump <dir-of-dlls> <coreDir> <TypeFullName>...
var dir = args[0]; var core = args[1];
var paths = Directory.GetFiles(dir, "*.dll").Concat(Directory.GetFiles(core, "*.dll")).Concat(Directory.GetFiles(Path.GetDirectoryName(typeof(object).Assembly.Location), "*.dll"))
    .GroupBy(Path.GetFileName).Select(g => g.First());
using var mlc = new MetadataLoadContext(new PathAssemblyResolver(paths), "System.Private.CoreLib");
var asms = Directory.GetFiles(dir, "*.dll").Select(p => { try { return mlc.LoadFromAssemblyPath(p); } catch { return null; } }).Where(a => a != null).ToList();
const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
foreach (var tn in args.Skip(2))
{
    var t = asms.Select(a => { try { return a.GetType(tn); } catch { return null; } }).FirstOrDefault(x => x != null);
    if (t == null) { Console.WriteLine($"## {tn}: not found"); continue; }
    string N(Type x) { try { return x.ToString().Replace("Il2CppSystem.", "I.").Replace("System.", ""); } catch { return "?"; } }
    Console.WriteLine($"## {t.FullName} : {N(t.BaseType)} {(t.IsValueType ? "[struct]" : "")}");
    foreach (var p in t.GetProperties(F)) { try { Console.WriteLine($"  prop {N(p.PropertyType)} {p.Name}{(p.GetMethod?.IsStatic == true ? " [static]" : "")}"); } catch {} }
    foreach (var m in t.GetMethods(F)) { try { if (m.Name.StartsWith("get_") || m.Name.StartsWith("set_")) continue; Console.WriteLine($"  {(m.IsStatic ? "static " : "")}{N(m.ReturnType)} {m.Name}({string.Join(", ", m.GetParameters().Select(p => N(p.ParameterType) + " " + p.Name))})"); } catch (Exception e) { Console.WriteLine($"  {m.Name} <{e.GetType().Name}>"); } }
    foreach (var c in t.GetConstructors(F)) { try { Console.WriteLine($"  ctor({string.Join(", ", c.GetParameters().Select(p => N(p.ParameterType) + " " + p.Name))})"); } catch {} }
}
