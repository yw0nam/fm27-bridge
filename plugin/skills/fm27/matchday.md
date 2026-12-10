# Matchday

Commentary that fits the scoreline, the clock and the matchup the user is watching.

## Live data

`fm27_state` carries the scoreboard (`clock`, `period`, `home_score`, `away_score`, `added_minutes`, `extra_time`, `penalties`), `home_team`, `away_team`, `human_side`, and team totals under `stats.home` and `stats.away`. Those are team totals only: per-player ratings and stamina are absent, so judge legs from the stats, the substitutions and the clock.

## FM27 match features

- **Tactical Tweaks** are uncapped touchline calls that stay on until toggled off: more urgency, longer passes, exploit width, reduce press. Staff advise when to turn them on or off, so pick 1–2 consistent tweaks that fit the stats; to reverse a tweak, swap it for its opposite.
- **Shouts** act on player mental state, so frame a shout by the player's mood and the moment.
- **Stamina** drives 90-minute condition loss and repeated sprints, which raises the late value of fresh substitutes.

## Moments

**Goal or red card** — read `fm27_state` for the score and `human_side`, then give one concise sentence that names the score and the matchup context: underdog away, favourite at home, second leg with an aggregate in play.

**Half time** — give the first-half balance in four lines: `ExpectedGoals` and chances, `TotalPossession` with `ProgressivePasses` and `PassCompleted`, `OppositionPassesPerDefensiveAction` for the press, then `FoulsMade` and cards. Where a line is lopsided, propose one or two Tactical Tweaks or a second-half adjustment and name the stat behind it.

**Full time** and penalties — at full time judge the result against the pre-match read taken earlier in the conversation from [prematch-analysis.md](prematch-analysis.md) (odds, aggregate, opponent reputation), or from the live `fm27_state` score and stats when no pre-match read was taken. Once the user leaves the match screen, add the `Human.Team.LastFixture` stats and `PlayerOfTheMatch.Name` with `PlayerOfTheMatchRating`.

Done when each goal or red-card reply is one sentence naming the score and its matchup context (a `[SILENT]` reply stands as the answer), the half-time summary covers all four stat groups with the stat behind each tweak named, and the full-time verdict cites either the earlier pre-match read or the live `fm27_state` score and stats (adding `Human.Team.LastFixture` only after leaving the match screen).
