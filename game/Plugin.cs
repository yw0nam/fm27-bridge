using BepInEx;
using BepInEx.Unity.IL2CPP;
using Fm27Bridge.Capture;
using Fm27Bridge.Capture.Date;
using Fm27Bridge.Capture.Inbox;
using Fm27Bridge.Events;
using Fm27Bridge.Explore;
using Fm27Bridge.Runtime;
using Fm27Bridge.Server;

namespace Fm27Bridge;

[BepInPlugin("yui.fm27.bridge", "FM27 Bridge", "0.1.0")]
public sealed class Plugin : BasePlugin
{
    private readonly CancellationTokenSource _stop = new();
    private BridgeServer _server;

    public override void Load()
    {
        GameBuild.Log(Log);
        var port = Config.Bind("Server", "Port", 8790, "Loopback HTTP port").Value;
        var probe = Config.Bind("Explore", "ChannelProbe", false, "Write channel value samples to BepInEx/fm27-channel-probe.json").Value;

        var events = new EventBuffer(capacity: 2000);
        var features = new Features(Log);
        features.Install("main-thread", MainThread.Install);
        features.Install("match", harmony => MatchCapture.Install(harmony, events, Log));
        features.Install("inbox", harmony => InboxCapture.Install(harmony, events, Log, _stop.Token), "main-thread");
        features.Install("date", harmony => DateCapture.Install(harmony, events, Log, _stop.Token), "main-thread");
        features.Install("incidents", _ => MatchIncidents.Install(events, Log, _stop.Token), "main-thread", "match");
        if (probe) features.Install("channel-probe", harmony => ChannelProbe.Install(harmony, Path.Combine(Paths.BepInExRootPath, "fm27-channel-probe.json"), Log));
        if (Config.Bind("Explore", "EventProbe", false, "Record engine and user events for GET /probe/events").Value) features.Install("event-probe", harmony => EventProbe.Install(harmony, Log));

        _server = new BridgeServer(port, events, features.Snapshot, GameBuild.Current, GameBuild.Verified, Path.Combine(Paths.BepInExRootPath, "fm27-schema.json"), Log);
        _server.Start();
        Log.LogInfo($"FM27 Bridge listening on http://127.0.0.1:{port}");
    }

    public override bool Unload()
    {
        _stop.Cancel();
        _server?.Dispose();
        return true;
    }
}
