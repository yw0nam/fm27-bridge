using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
// usage: metadump <dll>... ; prints "Asm|Namespace.Type|kind|member"
foreach (var path in args)
{
    using var fs = File.OpenRead(path);
    using var pe = new PEReader(fs);
    var md = pe.GetMetadataReader();
    var asm = Path.GetFileNameWithoutExtension(path);
    foreach (var th in md.TypeDefinitions)
    {
        var t = md.GetTypeDefinition(th);
        var name = md.GetString(t.Name);
        var ns = md.GetString(t.Namespace);
        if (!t.GetDeclaringType().IsNil) { var d = md.GetTypeDefinition(t.GetDeclaringType()); ns = md.GetString(d.Namespace) + "." + md.GetString(d.Name); }
        var full = string.IsNullOrEmpty(ns) ? name : ns + "." + name;
        Console.WriteLine($"{asm}|{full}|type|");
        foreach (var fh in t.GetFields()) { var f = md.GetFieldDefinition(fh); var fn = md.GetString(f.Name); if (!fn.StartsWith("NativeFieldInfoPtr") && !fn.StartsWith("NativeMethodInfoPtr") && fn != "value__") Console.WriteLine($"{asm}|{full}|field|{fn}"); }
        foreach (var ph in t.GetProperties()) Console.WriteLine($"{asm}|{full}|prop|{md.GetString(md.GetPropertyDefinition(ph).Name)}");
        foreach (var mh in t.GetMethods()) { var n = md.GetString(md.GetMethodDefinition(mh).Name); if (!n.StartsWith("get_") && !n.StartsWith("set_") && !n.StartsWith("NativeMethodInfoPtr") && n != ".cctor") Console.WriteLine($"{asm}|{full}|method|{n}"); }
    }
}
