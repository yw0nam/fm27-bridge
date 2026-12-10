using System.Collections.Concurrent;
using FM.Input;
using HarmonyLib;

namespace Fm27Bridge.Runtime;

/// Runs work on Unity's main thread. Game objects are only safe to touch there, so
/// other threads (the HTTP server) hand work in through Run and await the result.
/// The queue drains after GameInputManager.Update, a MonoBehaviour Update the game runs on the main thread every frame.
/// (A custom MonoBehaviour needs ClassInjector, which does not work on arm64 macOS.)
public static class MainThread
{
    private static readonly ConcurrentQueue<Action> Work = new();

    public static void Install(Harmony harmony) => harmony.PatchAll(typeof(MainThread));

    public static Task<T> Run<T>(Func<T> body)
    {
        var done = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Work.Enqueue(() =>
        {
            try { done.SetResult(body()); }
            catch (Exception e) { done.SetException(e); }
        });
        return done.Task;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameInputManager), nameof(GameInputManager.Update))]
    private static void AfterUpdate()
    {
        while (Work.TryDequeue(out var job)) job();
    }
}
