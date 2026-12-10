using AssetRipper.Primitives;
using LibCpp2IL;

// Before patching a method, check that its native body is its own. The linker folds identical
// bodies (empty virtuals, trivial ctors) into one address; a detour there fires for every
// folded method with foreign arguments and crashes the game.
// usage: addrdump <game dir> <Type.Full.Name::Method>...   (prints "<sharers> <method>")
var game = args[0];
var binary = File.Exists(Path.Combine(game, "GameAssembly.dll"))
    ? Path.Combine(game, "GameAssembly.dll")
    : Path.Combine(game, "fm.app/Contents/Frameworks/GameAssembly.dylib");
var metadata = Directory.GetFiles(game, "global-metadata.dat", SearchOption.AllDirectories).First();
// The dylib is universal with x86_64 first, and LibCpp2IL takes the first architecture it supports.
byte[] slice;
try { slice = MachOFat.Arm64Slice(File.ReadAllBytes(binary)); }
catch (InvalidDataException e) { Console.Error.WriteLine(e.Message); return 1; }
if (!LibCpp2IlMain.Initialize(slice, File.ReadAllBytes(metadata), UnityVersion.Parse("6000.3.18f1"))) { Console.Error.WriteLine("load failed"); return 1; }

var defs = LibCpp2IlMain.TheMetadata.methodDefs;
var sharers = defs.Where(m => m.MethodPointer != 0).GroupBy(m => m.MethodPointer).ToDictionary(g => g.Key, g => g.Count());
var unsafeCount = 0;
foreach (var target in args.Skip(1))
{
    var (type, name) = (target[..target.IndexOf("::")], target[(target.IndexOf("::") + 2)..]);
    var hits = defs.Where(m => m.Name == name && m.DeclaringType?.FullName == type).ToList();
    if (hits.Count == 0) { Console.WriteLine($"    ? {target} (not found)"); unsafeCount++; continue; }
    foreach (var m in hits)
    {
        var n = m.MethodPointer == 0 ? 0 : sharers[m.MethodPointer];
        if (n != 1) unsafeCount++;
        Console.WriteLine($"{n,5} {target} @0x{m.MethodPointer:X}{(n == 1 ? "" : "  <- do not patch")}");
    }
}
return unsafeCount == 0 ? 0 : 2;
