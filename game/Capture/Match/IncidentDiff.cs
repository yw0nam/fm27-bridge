namespace Fm27Bridge.Capture;

/// One read's clock and score (null when the scoreboard was off screen) and the latest commentary line's time slice.
public sealed class Scoreboard
{
    public Scoreboard(string clock, int? timeSlice, int? homeScore, int? awayScore)
    {
        Clock = clock;
        TimeSlice = timeSlice;
        HomeScore = homeScore;
        AwayScore = awayScore;
    }
    public string Clock { get; }
    public int? TimeSlice { get; }
    public int? HomeScore { get; }
    public int? AwayScore { get; }
}

/// What the previous read left behind; opaque to callers, passed back into Apply.
public sealed class IncidentState
{
    internal sealed class Counters
    {
        public Counters(int? goals, int? assists, bool? yellow, bool? red, int? slot) { Goals = goals; Assists = assists; Yellow = yellow; Red = red; Slot = slot; }
        public int? Goals { get; }
        public int? Assists { get; }
        public bool? Yellow { get; }
        public bool? Red { get; }
        public int? Slot { get; }
    }

    internal sealed class SideState
    {
        public Dictionary<string, Counters> Players = new();
        // Scorers whose goal has not yet been given an assist, earliest first.
        public List<string> Unassisted = new();
        public int OwnGoals;
        // Whether OwnGoals already absorbs the scoreboard's gap at the time the baseline was read.
        public bool Settled;
        public int PendingGap;
    }

    internal SideState Home = new();
    internal SideState Away = new();
}

/// Turns reads of both sides' player counters into goal, assist, card and substitution events. No IL2CPP types.
public static class IncidentDiff
{
    public static readonly string[] Fields =
    {
        "Player.Name", "Goals", "Assists", "YellowCardedInMatch", "RedCardedInMatch", "PlayerTeamSelectionIndex",
    };

    public sealed class Outcome
    {
        public Outcome(IReadOnlyList<(string Kind, IReadOnlyDictionary<string, object> Data)> events, IncidentState state, IReadOnlyList<string> duplicateNames)
        {
            Events = events;
            State = state;
            DuplicateNames = duplicateNames;
        }
        public IReadOnlyList<(string Kind, IReadOnlyDictionary<string, object> Data)> Events { get; }
        public IncidentState State { get; }
        /// "side: name" per name that two rows on one side shared; those rows are skipped.
        public IReadOnlyList<string> DuplicateNames { get; }
    }

    private sealed class Row
    {
        public Row(string name, IncidentState.Counters now) { Name = name; Now = now; }
        public string Name { get; }
        public IncidentState.Counters Now { get; }
    }

    /// A null `previous` makes this read the baseline: it records the counters and emits nothing.
    public static Outcome Apply(IncidentState previous, IReadOnlyList<IReadOnlyDictionary<string, string>> home,
        IReadOnlyList<IReadOnlyDictionary<string, string>> away, Scoreboard board)
    {
        var events = new List<(string, IReadOnlyDictionary<string, object>)>();
        var duplicates = new List<string>();
        var state = new IncidentState();
        state.Home = Side("home", previous?.Home, home, board, board?.HomeScore, previous != null, events, duplicates);
        state.Away = Side("away", previous?.Away, away, board, board?.AwayScore, previous != null, events, duplicates);
        return new Outcome(events, state, duplicates);
    }

    private static IncidentState.SideState Side(string side, IncidentState.SideState before, IReadOnlyList<IReadOnlyDictionary<string, string>> source,
        Scoreboard board, int? score, bool emit, List<(string, IReadOnlyDictionary<string, object>)> events, List<string> duplicates)
    {
        var skipped = new List<string>();
        var rows = ReadRows(source, before, skipped);
        duplicates.AddRange(skipped.Select(n => $"{side}: {n}"));
        var after = new IncidentState.SideState();
        foreach (var r in rows) after.Players[r.Name] = r.Now;
        var checkable = board != null && score != null && skipped.Count == 0;
        var sum = rows.Sum(r => r.Now.Goals ?? 0);

        if (!emit)
        {
            after.Settled = checkable;
            after.OwnGoals = checkable ? Math.Max(0, score.Value - sum) : 0;
            return after;
        }

        after.Unassisted = new List<string>(before.Unassisted);
        after.OwnGoals = before.OwnGoals;
        after.Settled = before.Settled;
        after.PendingGap = before.PendingGap;

        void Add(string kind, params (string Key, object Value)[] fields)
        {
            var data = new Dictionary<string, object> { ["side"] = side };
            foreach (var (key, value) in fields) data[key] = value;
            data["clock"] = board?.Clock;
            data["time_slice"] = board?.TimeSlice;
            events.Add((kind, data));
        }

        var assists = new List<string>();
        var cards = new List<(string Name, string Card)>();
        var off = new List<(string Name, int Slot)>();
        var on = new List<(string Name, int Slot)>();
        foreach (var row in rows)
        {
            if (!before.Players.TryGetValue(row.Name, out var was)) continue;
            var now = row.Now;
            if (was.Goals != null && now.Goals > was.Goals)
                for (var i = was.Goals.Value; i < now.Goals.Value; i++)
                {
                    Add("match.goal", ("scorer", row.Name), ("own_goal", false));
                    after.Unassisted.Add(row.Name);
                }
            if (was.Assists != null && now.Assists > was.Assists)
                for (var i = was.Assists.Value; i < now.Assists.Value; i++) assists.Add(row.Name);
            if (was.Yellow == false && now.Yellow == true) cards.Add((row.Name, "yellow"));
            if (was.Red == false && now.Red == true) cards.Add((row.Name, "red"));
            if (was.Slot != null && now.Slot != null && now.Red != true)
            {
                if (was.Slot != -1 && now.Slot == -1) off.Add((row.Name, was.Slot.Value));
                else if (was.Slot == -1 && now.Slot != -1) on.Add((row.Name, now.Slot.Value));
            }
        }

        if (checkable)
        {
            if (!before.Settled)
            {
                after.OwnGoals = Math.Max(0, score.Value - sum);
                after.PendingGap = 0;
                after.Settled = true;
            }
            else
            {
                var gap = Math.Max(0, score.Value - sum - before.OwnGoals);
                var confirmed = Math.Min(gap, before.PendingGap);
                for (var i = 0; i < confirmed; i++) Add("match.goal", ("scorer", null), ("own_goal", true));
                after.OwnGoals += confirmed;
                after.PendingGap = gap - confirmed;
            }
        }

        foreach (var player in assists)
        {
            string scorer = null;
            if (after.Unassisted.Count > 0) { scorer = after.Unassisted[0]; after.Unassisted.RemoveAt(0); }
            Add("match.assist", ("player", player), ("scorer", scorer));
        }
        foreach (var (player, card) in cards) Add("match.card", ("player", player), ("card", card));
        foreach (var (onName, offName) in Pair(on, off)) Add("match.substitution", ("on", onName), ("off", offName));
        return after;
    }

    // One off and one on pair regardless of slot; several pair by equal slot, then in list order.
    private static List<(string On, string Off)> Pair(List<(string Name, int Slot)> on, List<(string Name, int Slot)> off)
    {
        if (on.Count == 1 && off.Count == 1) return new() { (on[0].Name, off[0].Name) };
        var pairs = new List<(string On, string Off)>();
        var freeOff = new List<(string Name, int Slot)>(off);
        var unmatched = new List<string>();
        foreach (var o in on)
        {
            var match = freeOff.FindIndex(f => f.Slot == o.Slot);
            if (match < 0) { unmatched.Add(o.Name); continue; }
            pairs.Add((o.Name, freeOff[match].Name));
            freeOff.RemoveAt(match);
        }
        foreach (var name in unmatched)
        {
            if (freeOff.Count == 0) { pairs.Add((name, null)); continue; }
            pairs.Add((name, freeOff[0].Name));
            freeOff.RemoveAt(0);
        }
        pairs.AddRange(freeOff.Select(f => ((string)null, f.Name)));
        return pairs;
    }

    private static List<Row> ReadRows(IReadOnlyList<IReadOnlyDictionary<string, string>> source, IncidentState.SideState before, List<string> skipped)
    {
        var named = source.Select(r => (Name: Get(r, "Player.Name"), Row: r)).Where(p => !string.IsNullOrEmpty(p.Name)).ToList();
        var repeated = named.GroupBy(p => p.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        skipped.AddRange(repeated);
        var rows = new List<Row>();
        foreach (var (name, row) in named)
        {
            if (repeated.Contains(name)) continue;
            IncidentState.Counters was = null;
            before?.Players.TryGetValue(name, out was);
            rows.Add(new Row(name, new IncidentState.Counters(
                Int(row, "Goals") ?? was?.Goals,
                Int(row, "Assists") ?? was?.Assists,
                Flag(row, "YellowCardedInMatch") ?? was?.Yellow,
                Flag(row, "RedCardedInMatch") ?? was?.Red,
                Int(row, "PlayerTeamSelectionIndex") ?? was?.Slot)));
        }
        return rows;
    }

    private static string Get(IReadOnlyDictionary<string, string> row, string field) => row.TryGetValue(field, out var v) ? v : null;

    private static int? Int(IReadOnlyDictionary<string, string> row, string field) => int.TryParse(Get(row, field), out var n) ? n : null;

    private static bool? Flag(IReadOnlyDictionary<string, string> row, string field) => Get(row, field) switch { "True" => true, "False" => false, _ => null };
}
