using Fm27Bridge.Events;
using Fm27Bridge.Explore;
using Fm27Bridge.Query;
using Fm27Bridge.Runtime;
using Fm27Bridge.State;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Fm27Bridge.Server;

/// Loopback-only HTTP API over the event buffer. Runs on its own thread and never
/// touches IL2CPP objects.
///   GET /health                -> { ok, game, game_version, verified_game_version, features, boot_id, last_seq }
///   GET /events?since=N&max=M  -> { events: [...], boot_id, first_seq, last_seq }
///   GET /match/state           -> { in_match, clock, period, home_score, away_score, ..., penalties, stats, home_team, away_team, human_side }
///   GET /schema                -> dumps the engine data schema to a file (exploration), returns a summary
///   GET /bindings?path=a/b&depth=N -> the UI binding tree under a path (exploration)
///   GET /query?path=a.b[&fields=f1,f2.g&max=N] -> a binding path's value, or the fields of its reference or list items
///   GET /probe/events?since=N  -> engine/user event counts and timeline (exploration, Explore.EventProbe)
public sealed class BridgeServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly EventBuffer _events;
    private readonly IReadOnlyDictionary<string, FeatureState> _features;
    private readonly string _gameVersion;
    private readonly string _verifiedGameVersion;
    private readonly string _schemaPath;
    private readonly BepInEx.Logging.ManualLogSource _log;
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public BridgeServer(int port, EventBuffer events, IReadOnlyDictionary<string, FeatureState> features, string gameVersion, string verifiedGameVersion, string schemaPath, BepInEx.Logging.ManualLogSource log)
    {
        _events = events;
        _features = features;
        _gameVersion = gameVersion;
        _verifiedGameVersion = verifiedGameVersion;
        _schemaPath = schemaPath;
        _log = log;
        _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
    }

    public void Start()
    {
        _listener.Start();
        new Thread(Loop) { IsBackground = true, Name = "Fm27Bridge.Http" }.Start();
    }

    private void Loop()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext ctx;
            try { ctx = _listener.GetContext(); } catch { return; }
            try { Handle(ctx); }
            catch (Exception e) { _log.LogWarning($"http: {e.Message}"); Write(ctx, 500, new { error = e.Message }); }
        }
    }

    private void Handle(HttpListenerContext ctx)
    {
        var path = ctx.Request.Url?.AbsolutePath ?? "/";
        if (ctx.Request.HttpMethod != "GET") { Write(ctx, 405, new { error = "GET only" }); return; }
        switch (path)
        {
            case "/health":
                Write(ctx, 200, new
                {
                    ok = true,
                    game = "fm27",
                    game_version = _gameVersion,
                    verified_game_version = _verifiedGameVersion,
                    features = FeatureEntries(),
                    boot_id = _events.BootId,
                    last_seq = _events.LastSeq,
                });
                break;
            case "/events":
                long.TryParse(ctx.Request.QueryString["since"], out var since);
                if (!int.TryParse(ctx.Request.QueryString["max"], out var max) || max <= 0) max = 200;
                var page = _events.Snapshot(since, Math.Min(max, 1000));
                Write(ctx, 200, new { events = page.Events, boot_id = _events.BootId, first_seq = page.FirstSeq, last_seq = page.LastSeq });
                break;
            case "/match/state":
                var state = MatchState.Read(_log);
                if (state == null) { Write(ctx, 504, new { error = "main thread did not run the job within 10 s" }); break; }
                Write(ctx, 200, state);
                break;
            case "/schema":
                var job = MainThread.Run(() => SchemaDump.Write(_schemaPath));
                if (!job.Wait(TimeSpan.FromSeconds(30))) { Write(ctx, 504, new { error = "main thread did not run the job within 30 s" }); break; }
                Write(ctx, 200, job.Result);
                break;
            case "/probe/events":
                long.TryParse(ctx.Request.QueryString["since"], out var probeSince);
                if (!int.TryParse(ctx.Request.QueryString["max"], out var probeMax) || probeMax <= 0) probeMax = 500;
                Write(ctx, 200, EventProbe.Snapshot(probeSince, Math.Min(probeMax, 3000)));
                break;
            case "/query":
                var fields = (ctx.Request.QueryString["fields"] ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (!int.TryParse(ctx.Request.QueryString["max"], out var queryMax) || queryMax <= 0) queryMax = 50;
                Write(ctx, 200, BindingQuery.Run(ctx.Request.QueryString["path"], fields, Math.Min(queryMax, 100), _log).ToJson());
                break;
            case "/bindings":
                if (!int.TryParse(ctx.Request.QueryString["depth"], out var depth) || depth < 0) depth = 1;
                var tree = MainThread.Run(() => BindingTree.Dump(ctx.Request.QueryString["path"], Math.Min(depth, 8)));
                if (!tree.Wait(TimeSpan.FromSeconds(10))) { Write(ctx, 504, new { error = "main thread did not run the job within 10 s" }); break; }
                Write(ctx, 200, tree.Result);
                break;
            default:
                Write(ctx, 404, new { error = "not found" });
                break;
        }
    }

    /// The `/health` features: `on`, or `off` with its reason and no null-valued key.
    private Dictionary<string, object> FeatureEntries()
    {
        var entries = new Dictionary<string, object>();
        foreach (var (name, state) in _features)
            entries[name] = state.On ? new { state = "on" } : new { state = "off", reason = state.Reason };
        return entries;
    }

    private static void Write(HttpListenerContext ctx, int status, object body)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(body, Json));
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/json; charset=utf-8";
        ctx.Response.OutputStream.Write(bytes);
        ctx.Response.Close();
    }

    public void Dispose() => _listener.Close();
}
