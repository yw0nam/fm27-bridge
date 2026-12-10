# Prematch analysis

Brief the next match from these reads, then answer in the order the steps give.

## Reads

**Matchup and club context** — `fm27_query` on `Human.Team`:

```json
{"path": "Human.Team", "fields": ["NextMatchOpponent.Name", "NextMatchOpponent.LeaguePosition", "NextMatchOpponent.MostUsedFormation", "NextMatchOpponent.Club.Reputation", "NextMatchCompetition.Name", "NextMatchCompetition.IsFriendly", "NextMatchCompetition.CurrentStage.IsCupStage", "NextMatchCompetition.CurrentStage.IsLeagueStage", "NextFixture.IsSecondLeg", "NextFixture.FixtureDateDistanceInDays", "BestXIOverview.BestXIGoalkeeperAbility.MaxValue", "BestXIOverview.BestXIDefenderAbility.MaxValue", "BestXIOverview.BestXIMidfieldAbility.MaxValue", "BestXIOverview.BestXIAttackersAbility.MaxValue", "MatchCohesionFeedback.CurrentDynamicSupportStringShort", "CurrentDressingRoomAtmosphere", "Club.Reputation", "LeaguePosition", "NextMatchLocationString"]}
```

The own-club values pair with the opponent's: `Club.Reputation` and `LeaguePosition` beside `NextMatchOpponent.Club.Reputation` and `NextMatchOpponent.LeaguePosition`. `NextMatchLocationString` says whether we are home or away: at home the `Home` odds and aggregate values are ours, away the `Away` values are ours. `LeaguePosition` is a table position only after the first league match.

Two conditional reads keep friendlies and single-leg ties clear of an unfilled-field wait:

- When `NextMatchCompetition.IsFriendly` is `False`, read `Human.Team` again:

  ```json
  {"path": "Human.Team", "fields": ["NextFixture.Odds.HomePercentage", "NextFixture.Odds.DrawPercentage", "NextFixture.Odds.AwayPercentage"]}
  ```

- When `NextFixture.IsSecondLeg` is `True`, read `Human.Team` again:

  ```json
  {"path": "Human.Team", "fields": ["NextFixture.AggregateHomeScore", "NextFixture.AggregateAwayScore"]}
  ```

Read `Human.Team.Next5FixturesData` with the `Fixture.*` fields from base paths to judge rotation against the fixtures that follow.

**Opponent squad** — `Human.Team.NextMatchOpponent.Players` with `max: 35`:

```json
{"path": "Human.Team.NextMatchOpponent.Players", "max": 35, "fields": ["Name", "Age", "PositionCombinedString", "AverageRating", "ClubAppearancesThisSeason", "Condition", "IsInjured", "CurrentAbilityStarRange.MaxValue"]}
```

This list names the opponent starters, threats and injured regulars; `NextMatchOpponent.BestXIOverview` reads `-1`, so this list is the source.

**14-zone scoring and conceding** — four calls with the same fields:

Where we score:

```json
{"path": "Human.Team.AnalysisScoringPositions", "fields": ["GoalKeeper", "DefenceLeft", "DefenceCentre", "DefenceRight", "WBLeft", "WBRight", "DefensiveMid", "MidfieldLeft", "MidfieldCentre", "MidfieldRight", "AttackingMidfieldLeft", "AttackingMidfieldCentre", "AttackingMidfieldRight", "Striker"]}
```

Where we concede:

```json
{"path": "Human.Team.AnalysisConcedingPositions", "fields": ["GoalKeeper", "DefenceLeft", "DefenceCentre", "DefenceRight", "WBLeft", "WBRight", "DefensiveMid", "MidfieldLeft", "MidfieldCentre", "MidfieldRight", "AttackingMidfieldLeft", "AttackingMidfieldCentre", "AttackingMidfieldRight", "Striker"]}
```

Where they score:

```json
{"path": "Human.Team.NextMatchOpponent.AnalysisScoringPositions", "fields": ["GoalKeeper", "DefenceLeft", "DefenceCentre", "DefenceRight", "WBLeft", "WBRight", "DefensiveMid", "MidfieldLeft", "MidfieldCentre", "MidfieldRight", "AttackingMidfieldLeft", "AttackingMidfieldCentre", "AttackingMidfieldRight", "Striker"]}
```

Where they concede:

```json
{"path": "Human.Team.NextMatchOpponent.AnalysisConcedingPositions", "fields": ["GoalKeeper", "DefenceLeft", "DefenceCentre", "DefenceRight", "WBLeft", "WBRight", "DefensiveMid", "MidfieldLeft", "MidfieldCentre", "MidfieldRight", "AttackingMidfieldLeft", "AttackingMidfieldCentre", "AttackingMidfieldRight", "Striker"]}
```

Each value is a goal count for that position zone, so compare zones as shares of each team's total.

**Active squad rotation and risk** — `Human.Team.Players` with `max: 100`:

```json
{"path": "Human.Team.Players", "max": 100, "fields": ["Name", "PositionCombinedString", "LoanClub", "Condition", "Sharpness", "Fatigue", "InjuryRiskLevel", "GamesPlayedInARow", "IsInjured", "YellowCards.PropertyValue", "SuspensionsCount", "PlayingTimeHappinessLevel"]}
```

Keep the rows where `LoanClub` is `null` and read `count` against `items.length` for truncation. A high `Condition` beside elevated `Fatigue` or `InjuryRiskLevel`, or a long `GamesPlayedInARow`, marks a starter to rest before the result forces it.

## Briefing

1. **Stakes**: place the match from the odds and aggregate when those reads ran, `Club.Reputation` and `LeaguePosition` against the opponent's, `IsCupStage`/`IsLeagueStage`, and the fixtures that follow. A friendly drops the stakes line and keeps the rest.
2. **Attack targets**: name the injured opponent regulars (`IsInjured == true` with high `ClubAppearancesThisSeason`) as absences that weaken them, then cross their weak conceding zones with our strongest `BestXIOverview` line and our scoring zones. Each target names the zone and the player who attacks it.
3. **Defence warnings**: cross their scoring zones and their highest-rated fit threats (`IsInjured == false`) with our conceding zones and our defenders carrying high `Fatigue`/`InjuryRiskLevel` or low `Sharpness`.
4. **Rotation calls**: for each fatigue, injury-risk or suspension call, name the replacement from the same position group. List `PlayingTimeHappinessLevel` unrest beside them as an advisory flag.

Done when the stakes are stated from the queried values, every attack target and defence warning cites a zone and a named player, each fatigue, injury-risk and suspension call carries a named replacement, and the unrest flags are listed as advisory.
