# Squad and staff audit

Two audits. Run the one the user asked for, and both when the user asks for a club audit.

## Squad

`fm27_query` on `Human.Team.Players` with `max: 100`:

```json
{"path": "Human.Team.Players", "max": 100, "fields": ["Name", "Age", "PositionCombinedString", "SecondaryPositionString", "BestOOPPositionShortString", "LoanClub", "FullContract.Wage.DisplayValue", "FullContract.Wage.SortValue", "FullContract.ContractTimeRemainingDecription", "FullContract.IsContractExpiringSoon", "FullContract.AgreedPlayingTime.DisplayValue", "FullContract.ActualPlayingTime.DisplayValue", "CurrentAbilityStarRange.MaxValue", "PotentialAbilityStarRange.MaxValue", "AverageRating", "ClubAppearancesThisSeason"]}
```

Read `count` against `items.length` to spot a squad truncated at 100. `CurrentAbilityStarRange.MaxValue` and `PotentialAbilityStarRange.MaxValue` run 0–20 on a club-relative scale: 4 is 1★, 20 is 5★. `FullContract.Wage.SortValue` is the number to sort and sum; `DisplayValue` is the localized text to quote. When `ClubAppearancesThisSeason` and `AverageRating` are `0` (such as preseason), judge those players on ability stars, wage, age and role fit.

1. Split the active squad (`LoanClub` is `null`) from players out on loan (`LoanClub` is non-null) before computing any depth.
2. Rank release candidates in two groups: high `FullContract.Wage.SortValue` against what `CurrentAbilityStarRange.MaxValue` and the appearances buy; veterans past peak, prioritizing those with `FullContract.IsContractExpiringSoon` or a short `FullContract.ContractTimeRemainingDecription` so the club can sell before a Bosman expiry.
3. Map depth across positions from `PositionCombinedString` and `SecondaryPositionString`, with `BestOOPPositionShortString` for out-of-possession fit, against the formation the user runs (ask when unknown) and the competition load in `Human.Team.Next5FixturesData`. Label each slot natural cover or secondary cover, then turn the slots with no natural cover into named recruitment targets.
4. Flag a large gap between `FullContract.AgreedPlayingTime.DisplayValue` and `FullContract.ActualPlayingTime.DisplayValue` as a playing-time mismatch beside the release and loan candidates.

Done when the active and loaned lists are separate, every release candidate carries wage, age and contract context, every active player is accounted for in the depth map, each recruitment target names the slot it fills, and the playing-time mismatches are flagged.

## Staff

`fm27_query` on `Human.Team.AllStaffFilteredByTeam` with `max: 100`:

```json
{"path": "Human.Team.AllStaffFilteredByTeam", "max": 100, "fields": ["Name", "Age", "JobString", "BestTrainingCoachingCategoryName", "AttackingAttribute.PropertyValue", "DefendingAttribute.PropertyValue", "TacticalAttribute.PropertyValue", "TechnicalAttribute.PropertyValue", "CoachingFitnessAttribute.PropertyValue", "GoalkeepingCoachingAttribute.PropertyValue", "PhysiotherapyAttribute.PropertyValue", "SportsScienceAttribute.PropertyValue", "DeterminationAttribute.PropertyValue", "MotivatingAttribute.PropertyValue", "FullContract.Wage.SortValue", "FullContract.ContractTimeRemainingDecription"]}
```

Read `count` against `items.length` to spot a staff list truncated at 100. Run a second query only for a scouts-and-analysts audit:

```json
{"path": "Human.Team.AllStaffFilteredByTeam", "fields": ["Name", "JobString", "PeopleManagementAttribute.PropertyValue", "WorkingWithYoungsterAttribute.PropertyValue", "JudgingPlayerAbilityAttribute.PropertyValue", "JudgingPlayerPotentialAttribute.PropertyValue", "AnalysingDataAttribute.PropertyValue", "TacticalKnowledgeAttribute.PropertyValue", "FullContract.Wage.DisplayValue"]}
```

Each rating is the 1–20 integer in `<Rating>Attribute.PropertyValue`; FM27's UI shows it as a word, so rank on the integer and let the user read the word in-game. Below, a rating in backticks (`Attacking`) is the row key `AttackingAttribute.PropertyValue`.

1. Group staff by `JobString` — coaches, goalkeeping coaches, fitness coaches, physios, sports scientists — and flag the low-value or overpaid generalist: a high `FullContract.Wage.SortValue` against flat specialist attributes and weak `Determination`/`Motivating`. Report `FullContract.ContractTimeRemainingDecription` beside each so the user can weigh termination compensation against keeping a long contract.
2. Map training coverage from `BestTrainingCoachingCategoryName`, which is each coach's strongest category rather than their in-game assignment: report the categories many coaches share and the categories no coach has as their best. Prefer a dedicated single-category specialist over a generalist spread thin across categories.
3. Report each missing category with the specialist ratings that cover it — `Attacking`, `Defending`, `Tactical`, `Technical`, `CoachingFitness`, `GoalkeepingCoaching`, `Physiotherapy`, `SportsScience` — alongside `Determination` and `Motivating`. The bridge is read-only and holds no staff market, so the user then filters the in-game Staff Search and sets the thresholds their club's level supports.

Done when release candidates carry contract length and wage, the categories many coaches share and the categories no coach has as their best are both named, the missing categories appear with the specialist columns that cover them, and the medical staff — `Physiotherapy` against `SportsScience` — are compared side by side.
