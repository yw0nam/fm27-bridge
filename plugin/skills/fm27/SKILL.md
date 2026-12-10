---
name: fm27
description: Read live Football Manager 27 (FM27) saves, matches, audits and prematch.
---

# FM27 live data

FM27 must be running with the Fm27Bridge BepInEx plugin, or every call fails.

- `fm27_state` for the scoreboard: whether a match is live, the clock, period and score; in a match also the team stats (`stats.home`, `stats.away`), the team names and `human_side`, the user's side; in a penalty shootout `penalties`.
- `fm27_events` for what happened: commentary, period ends, tactics changes, goals, assists, cards, substitutions, new inbox messages and settled date changes.
- `fm27_query` for one game value or list: unread messages, club finances, squad names and condition.

## Events cursor

Start `since` at 0 or the last seen `seq`. Compare `boot_id` with the one you kept before consuming a page: when it changes the game restarted, so reset the cursor and refetch. On the same `boot_id`, a non-null `first_seq` greater than `since + 1` means the buffer evicted earlier events and the stream has a gap. A `last_seq` lower than your cursor also means a restart (older bridges report no `boot_id`). After each page set `since` to the last returned event's `seq`, and keep it on an empty page. While `events.length == max` (max is 200 when omitted), fetch again. Event details are under `data`. When `match.state` has `data.kind == "PeriodEnded"`: `period FirstHalf, finished false` is half time, `period SecondHalf, finished true` is full time. Replays repeat a goal's commentary lines with the same `time_slice`. `match.goal`, `match.assist`, `match.card` and `match.substitution` come from counter reads, so they can land up to about 2 game minutes after the moment and after later commentary: order them by `time_slice`. `match.assist` `scorer` is a guess and can name the wrong goal. `inbox.message` is one new Portal message with `title`, `sender`, `kind`, `important` and `body`. Poll only while the task needs it.

## Signals

Pushed `fm27` signals reach YUI hosts (`io.github.yw0nam.yui/signals`); pull-only hosts (Claude Code, Hermes) poll `fm27_events` instead. The allowlist is `match.goal` (`scorer` or `own_goal`, `side`, `clock`), red `match.card` (`player`, `card`, `side`, `clock`), and half-time/full-time `match.state` (`PeriodEnded` with `period` and `finished`), none of which carry the score, team names or `human_side` — call `fm27_state` when the reply needs them. Important `inbox.message` signals carry `unique_id`, `message_kind`, `title`, `sender` and `important`, never `body`. A `game.date` signal is pushed as `batched` with `date`, `days_to_match`, `next_opponent` and `next_competition` only when `days_to_match` is `0` or `1`; `fm27_events` returns every settled date. Answer in football terms — player and club names, score, clock and ratings. On YUI, reply `[SILENT]` when the recent conversation already covered the event, or on a goal or card after the match is already decided (such as a late consolation goal in a blowout). Frame a match signal with [matchday.md](matchday.md) and a pre-match `game.date` signal with [prematch-analysis.md](prematch-analysis.md).

## Query rules

A scalar is `{path, type, value, filled}`. A reference is `{path, type, fields, unfilled}`. A list is `{path, type, count, items, unfilled}`. `filled:false` means never set; `filled:true` with `value:null` means set to null. `unfilled` names or counts fields that did not fill. `count > items.length` means the list was truncated to `max` (cap 100); there is no paging. `fields` is a JSON array of strings, e.g. `["LeaguePosition", "NextMatchOpponent.Name"]`. Request only verified paths: one field that never fills makes the whole read wait 3 s. Each fenced `json` block in this skill and its guides holds the arguments of one `fm27_query` call.

## After a game update

Every reply comes from one game build. Compare `health.game_version` with `health.verified_game_version` and read `health.features`: a feature `off` means its events or reads are unavailable on this build, and its `reason` says why. A `null` `game_version` means the build is unknown, which counts as not the verified one. On a build that is not the verified one, a field named in `unfilled`, or a scalar with `filled:false`, is unreadable on this build rather than absent from the save: say that the field is unreadable instead of saying the game has no data. Quote the tool's raw `text` (at least `unfilled`, `filled` and `in_match`) before concluding that something is missing.

## Base paths

- The unread message count:

  ```json
  {"path": "Human.NumberUnreadMessages"}
  ```

- The Portal inbox, unread and new, each with the message title, read flag and date:

  ```json
  {"path": "Human.HumanPortalUnreadMessages", "fields": ["NewsTitleString", "NewsItemHasBeenRead", "Date"]}
  ```

  ```json
  {"path": "Human.HumanPortalNewMessages", "fields": ["NewsTitleString", "NewsItemHasBeenRead", "Date"]}
  ```

- The club's money and reputation:

  ```json
  {"path": "Human.Club", "fields": ["OverallBalance", "TransferBudget", "WageBudget", "RemainingWageBudget", "CurrentWageSpending", "PlayerExpiringContractsCount", "Reputation"]}
  ```

- The board view and the next match:

  ```json
  {"path": "Human.Team", "fields": ["JobSecurityStatus", "TeamConfidence.BoardConfidenceOverallString", "NextMatchOpponent.Name", "NextMatchCompetition.Name", "NextMatchLocationString", "NextMatchDaysText", "LeaguePosition", "MediaExpectedPosition", "NextOppositionThreatLevelAssessment"]}
  ```

  `LeaguePosition` is a table position only after the first league match.

- The quick fitness pass:

  ```json
  {"path": "Human.Team.Players", "fields": ["Name", "PositionCombinedString", "ConditionString", "Sharpness", "MoraleString", "IsInjured", "PlayingTimeHappinessLevel"]}
  ```

- The next five matches and why each matters (`FixtureImportanceReason`: a derby, a high-reputation match, a direct competitor):

  ```json
  {"path": "Human.Team.Next5FixturesData", "fields": ["Fixture.Competition.Name", "Fixture.FixtureImportanceReason", "Fixture.HomeTeam.Name", "Fixture.AwayTeam.Name"]}
  ```

- The rest of the league season (38 rows at the start; the default `max` 50 covers it):

  ```json
  {"path": "Human.Team.RemainingLeagueFixtures", "fields": ["Fixture.Competition.Name", "Fixture.FixtureImportanceReason", "Fixture.HomeTeam.Name", "Fixture.AwayTeam.Name"]}
  ```

- The last finished match (stats after the post-match screen is left); null before the save's first match:

  ```json
  {"path": "Human.Team.LastFixture", "fields": ["HomeShots", "AwayShots", "HomeShotsOnTarget", "AwayShotsOnTarget", "HomePossession", "AwayPossession", "HomeExpectedGoals", "AwayExpectedGoals", "HomeCorners", "AwayCorners", "Result", "GoalscorersString", "PlayerOfTheMatch.Name", "PlayerOfTheMatchRating"]}
  ```

`Human.HumanIncomingMessages` and `AllNews` never fill.

## Guides

- [squad-staff-audit.md](squad-staff-audit.md) — squad release list, transfer-window overhaul, multi-position depth, recruitment gaps, staff coaching and medical audit.
- [prematch-analysis.md](prematch-analysis.md) — opponent injuries, 14-zone scoring and conceding zones, competition stakes, rotation and fatigue warnings.
- [matchday.md](matchday.md) — goals, red cards, half time, full time, FM27 Tactical Tweaks, Stamina and Shouts, matchup-aware commentary.
