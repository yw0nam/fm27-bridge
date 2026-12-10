using BepInEx.Logging;

namespace Fm27Bridge.Runtime;

/// The FM27 build this run reports, and the build the bridge was verified on.
public static class GameBuild
{
    /// A release sets this to the build its runtime evidence ran on.
    public const string Verified = "27.2.0.2531741";

    /// UnityEngine.Application.version, read once; null when the read throws.
    public static string Current { get; } = Read();

    private static string Read()
    {
        try { return UnityEngine.Application.version; }
        catch { return null; }
    }

    /// Logs whether the running build is the verified one.
    public static void Log(ManualLogSource log)
    {
        if (Current is null)
            log.LogWarning($"FM27 build is unknown; the verified build is {Verified}; features may be off or fields unfilled");
        else if (Current == Verified)
            log.LogInfo($"FM27 {Current} is the verified build");
        else
            log.LogWarning($"FM27 {Current} is not the verified build {Verified}; features may be off or fields unfilled");
    }
}
