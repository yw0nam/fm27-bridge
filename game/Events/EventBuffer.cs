namespace Fm27Bridge.Events;

/// Bounded, thread-safe event log. Capture code appends from the Unity main thread
/// and from a worker thread; the HTTP server reads from its own thread.
public sealed class EventBuffer
{
    private readonly object _lock = new();
    private readonly Queue<GameEvent> _events = new();
    private readonly int _capacity;
    private long _seq;

    public EventBuffer(int capacity) => _capacity = capacity;

    public string BootId { get; } = Guid.NewGuid().ToString("N");

    public long LastSeq { get { lock (_lock) return _seq; } }

    public void Add(string kind, IReadOnlyDictionary<string, object> data)
    {
        lock (_lock)
        {
            _events.Enqueue(new GameEvent(++_seq, DateTimeOffset.UtcNow, kind, data));
            while (_events.Count > _capacity) _events.Dequeue();
        }
    }

    public EventsSnapshot Snapshot(long seq, int max)
    {
        lock (_lock)
        {
            IReadOnlyList<GameEvent> events = max <= 0
                ? Array.Empty<GameEvent>()
                : _events.Where(e => e.Seq > seq).Take(max).ToList();
            return new EventsSnapshot(events, _events.Count > 0 ? _events.Peek().Seq : null, _seq);
        }
    }
}

public sealed class EventsSnapshot
{
    public EventsSnapshot(IReadOnlyList<GameEvent> events, long? firstSeq, long lastSeq)
    {
        Events = events;
        FirstSeq = firstSeq;
        LastSeq = lastSeq;
    }
    public IReadOnlyList<GameEvent> Events { get; }
    public long? FirstSeq { get; }
    public long LastSeq { get; }
}
