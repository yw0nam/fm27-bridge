using System.Text.Json.Serialization;

namespace Fm27Bridge.Events;

/// One thing that happened in the game, as plain managed data (no IL2CPP objects).
public sealed class GameEvent
{
    public GameEvent(long seq, DateTimeOffset ts, string kind, IReadOnlyDictionary<string, object> data)
    {
        Seq = seq; Ts = ts; Kind = kind; Data = data;
    }

    [JsonPropertyName("seq")] public long Seq { get; }
    [JsonPropertyName("ts")] public DateTimeOffset Ts { get; }
    [JsonPropertyName("kind")] public string Kind { get; }
    [JsonPropertyName("data")] public IReadOnlyDictionary<string, object> Data { get; }
}
