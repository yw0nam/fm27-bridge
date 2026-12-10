using Fm27Bridge.Events;
using Xunit;

namespace Fm27Bridge.Tests;

public class EventBufferTests
{
    private static void Add(EventBuffer buffer, int count)
    {
        for (var i = 0; i < count; i++) buffer.Add("match.commentary", new Dictionary<string, object>());
    }

    private static IEnumerable<long> Seqs(IReadOnlyList<GameEvent> events) => events.Select(e => e.Seq);

    [Fact]
    public void EmptyBufferHasNoFirstSeqAndABootIdInTheWireFormat()
    {
        var buffer = new EventBuffer(100);

        var page = buffer.Snapshot(0, 10);

        Assert.Empty(page.Events);
        Assert.Null(page.FirstSeq);
        Assert.Equal(0L, page.LastSeq);
        Assert.Matches("^[0-9a-f]{32}$", buffer.BootId);
    }

    [Fact]
    public void PageReportsTheBufferWindowNotThePage()
    {
        var buffer = new EventBuffer(100);
        Add(buffer, 5);

        var first = buffer.Snapshot(0, 2);
        var second = buffer.Snapshot(2, 2);

        Assert.Equal(new long[] { 1, 2 }, Seqs(first.Events));
        Assert.Equal(1L, first.FirstSeq.Value);
        Assert.Equal(5L, first.LastSeq);
        Assert.Equal(new long[] { 3, 4 }, Seqs(second.Events));
        Assert.Equal(1L, second.FirstSeq.Value);
        Assert.Equal(5L, second.LastSeq);
    }

    [Fact]
    public void OverflowMovesFirstSeqToTheOldestRetainedEvent()
    {
        var buffer = new EventBuffer(3);
        Add(buffer, 5);

        var page = buffer.Snapshot(0, 10);

        Assert.Equal(new long[] { 3, 4, 5 }, Seqs(page.Events));
        Assert.Equal(3L, page.FirstSeq.Value);
        Assert.Equal(5L, page.LastSeq);
    }

    [Fact]
    public void RestartedProcessReportsAnotherBootId()
    {
        var before = new EventBuffer(100);
        Add(before, 5);
        var after = new EventBuffer(100);
        Add(after, 10);

        Assert.NotEqual(before.BootId, after.BootId);
    }

    [Fact]
    public void ZeroMaxReturnsNoEventsButKeepsTheWindow()
    {
        var buffer = new EventBuffer(100);
        Add(buffer, 5);

        var page = buffer.Snapshot(0, 0);

        Assert.Empty(page.Events);
        Assert.Equal(1L, page.FirstSeq.Value);
        Assert.Equal(5L, page.LastSeq);
    }
}