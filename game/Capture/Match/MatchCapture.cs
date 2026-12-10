using FM.Match;
using Fm27Bridge.Events;
using HarmonyLib;
using SI.MatchTypes;

namespace Fm27Bridge.Capture;

/// Live match feed: commentary lines as shown on screen, match state changes,
/// and in-match tactic changes. Read only: every patch is a postfix that copies values out.
public static class MatchCapture
{
    private static EventBuffer _sink;
    private static BepInEx.Logging.ManualLogSource _log;

    // Commentary lines that name a goal, a card or a substitution; the reaction lines to a substitution are not triggers.
    private static readonly HashSet<CommentaryEventDefinitions> IncidentLines = new()
    {
        CommentaryEventDefinitions.EventGoalScored,
        CommentaryEventDefinitions.EventOwnGoal,
        CommentaryEventDefinitions.EventGoalieOwnGoal,
        CommentaryEventDefinitions.EventScoredPenalty,
        CommentaryEventDefinitions.EventScoredPenaltyBlasted,
        CommentaryEventDefinitions.EventScoredPenaltyChipped,
        CommentaryEventDefinitions.EventScoredPenaltyPlaced,
        CommentaryEventDefinitions.EventScoredPenaltySentKeeperWrongWay,
        CommentaryEventDefinitions.EventYellowCard,
        CommentaryEventDefinitions.EventBookedForPersistentFouling,
        CommentaryEventDefinitions.EventBookedForAbusingOfficial,
        CommentaryEventDefinitions.EventSecondYellowCard,
        CommentaryEventDefinitions.EventSecondYellowCardForAbusingOfficial,
        CommentaryEventDefinitions.EventSentOff,
        CommentaryEventDefinitions.EventSentOffForAbusingOfficial,
        CommentaryEventDefinitions.EventSentOffForDeliberateHandball,
        CommentaryEventDefinitions.EventSentOffForElbowingOpponent,
        CommentaryEventDefinitions.EventSentOffForProfessionalFoul,
        CommentaryEventDefinitions.EventSentOffForProfessionalFoulLastMan,
        CommentaryEventDefinitions.EventSentOffForTwoFootedTackle,
        CommentaryEventDefinitions.EventSubstitution,
        CommentaryEventDefinitions.EventSubstitutionAtHalfTime,
        CommentaryEventDefinitions.EventDoubleSubstitution,
        CommentaryEventDefinitions.EventDoubleSubstitutionAtHalfTime,
        CommentaryEventDefinitions.EventTripleSubstitution,
        CommentaryEventDefinitions.EventTripleSubstitutionAtHalfTime,
        CommentaryEventDefinitions.EventReplacingInjuredPlayer,
        CommentaryEventDefinitions.EventPlayerInjuredForcedOff,
    };

    public static void Install(Harmony harmony, EventBuffer sink, BepInEx.Logging.ManualLogSource log)
    {
        _sink = sink;
        _log = log;
        harmony.PatchAll(typeof(MatchCapture));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MatchCommentaryComponent), nameof(MatchCommentaryComponent.SendLineHandled))]
    private static void OnLineHandled(MatchCommentaryComponent.CommentaryInfo commentaryInfo)
    {
        Guard("commentary", () => _sink.Add("match.commentary", new Dictionary<string, object>
        {
            ["text"] = commentaryInfo.Text,
            ["event_id"] = commentaryInfo.ID.ToString(),
            ["time_slice"] = commentaryInfo.TimeSlice,
            ["flashing"] = commentaryInfo.IsFlashing,
        }));
        Guard("incident trigger", () => MatchIncidents.OnLine(commentaryInfo.TimeSlice, IncidentLines.Contains(commentaryInfo.ID)));
    }

    // Not MatchComponent.OnMatchEvent: on Windows its empty body shares one native address with
    // 5,643 other methods (tools/addrdump), so a detour there fires for all of them with foreign
    // arguments and crashed FM27 before the main menu. SendMatchEvent has its own address.
    [HarmonyPostfix]
    [HarmonyPatch(typeof(MatchPlaybackController), nameof(MatchPlaybackController.SendMatchEvent))]
    private static void OnMatchEvent(MatchPlaybackController __instance, MatchEventKind evt)
    {
        Guard("match_event", () =>
        {
            var data = new Dictionary<string, object> { ["kind"] = evt.ToString() };
            // The engine's own period and finished flag tell half time from full time
            // (and extra-time breaks) without counting PeriodEnded events.
            if (evt == MatchEventKind.PeriodEnded)
            {
                data["period"] = __instance.Match?.MatchPeriod.ToString();
                data["finished"] = __instance.IsFinished;
            }
            _sink.Add("match.state", data);
            MatchIncidents.OnMatchState(evt.ToString(), evt == MatchEventKind.PeriodEnded && __instance.IsFinished);
        });
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MatchCommentaryComponent), nameof(MatchCommentaryComponent.OnMatchTacticsChangedEvent))]
    private static void OnTacticsChanged()
    {
        Guard("tactics", () => _sink.Add("match.tactics_changed", new Dictionary<string, object>()));
    }

    private static void Guard(string what, Action body)
    {
        try { body(); }
        catch (Exception e) { _log.LogWarning($"{what} capture failed: {e.GetType().Name}: {e.Message}"); }
    }
}
