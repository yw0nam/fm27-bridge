# FM27 Bridge

Read-only bridge from Football Manager 27 (macOS Apple Silicon and Windows x64). A BepInEx plugin inside the game captures game state and serves it on `http://127.0.0.1:8790`. The `fm27` plugin — an MCP server plus a skill, Rust, stdio — reads it on each tool call for YUI, Claude Code and Hermes Agent.

Status and next steps live in the memory-base handoff on scope `repo:github.com/yw0nam/fm27-bridge`. Read it first. The bridge must work the same on macOS arm64 and on Windows x64.

## Layout

| Path | Content |
|---|---|
| `game/` | The BepInEx plugin `Fm27Bridge` (C#, net6.0). `Plugin.cs` only wires modules. Each feature installs on its own Harmony instance, and a failed install disables that feature (and the features that need it) with a log line while the rest and the HTTP server keep running. `install.sh` (macOS) and `install.ps1` (Windows) build and install it. |
| `tools/metadump/` | Dumps types, fields, properties and methods of interop DLLs as `asm\|type\|kind\|member` lines. |
| `tools/addrdump/` | Prints how many methods share each named method's native address, read from the game binary with LibCpp2IL; on macOS it reads the arm64 slice of the universal `GameAssembly.dylib`. Usage: `dotnet run -c Release -p:BepInExDir="<game dir>/BepInEx" -- "<game dir>" <Type.Full.Name::Method>...`; exit code 2 when any target is shared. |
| `tools/sigdump/` | Prints full member signatures of named types (MetadataLoadContext). Usage: `dotnet run -- <interop dir> <BepInEx core dir> <Type.Full.Name>...` |
| `tools/recipecheck/` | Runs every `fm27_query` recipe in `plugin/skills/fm27/*.md` against the running bridge (`dotnet run -c Release --project tools/recipecheck`), prints one line per recipe, exits 2 when the bridge stops answering, and reads a `FAIL` against the save's state (odds need a non-friendly, aggregate a second leg). |
| `plugin/` | The `fm27` plugin: `.claude-plugin/plugin.json`, `.mcp.json`, `skills/fm27/` (the `fm27` skill and its audit, prematch and matchday guides), `bin/` (the built server, not committed), and `server/` — the Rust crate `fm27-mcp`, a stdio MCP server with the `fm27_state`, `fm27_events` and `fm27_query` tools. |
| `docs/research/` | Web research: FM27 game systems, and an advice playbook with a moment / advice / data-needed table, and the FM understanding report (`fm-understanding.md`) built from six research sources (`fm-a-tactics.md` … `fm-f-systems.md`). |
| `setup/` | Install state: `launch.sh` (the Steam launch option: re-signs after an update, then starts the game), `resign.sh` and its entitlements plist, the list of files BepInEx added, the original signature and entitlements, the Cpp2IL patch, and the built `patched/LibCpp2IL.dll`. Backups and downloaded zips are not committed. |

## Game setup on macOS (done once; the launch re-signs after an update)

1. Download the BepInEx 6 IL2CPP macOS build (<https://sortitoutsi.net/content/77878/bepinex-6-be-unity-il2cpp-macos-intel-apple-silicon>) and unzip it into the folder that holds `fm.app`. Remove quarantine: `xattr -dr com.apple.quarantine` on the added files.
2. Replace the doorstop library and `.doorstop_version` with the ones from UnityDoorstop 4.6.0 (<https://github.com/NeighTools/UnityDoorstop/releases/tag/v4.6.0>; macOS: `doorstop_macos_debug_4.6.0.zip`, `universal/`). Doorstop 4.5.0 cannot hook Unity 6.3.
3. Replace `BepInEx/core/LibCpp2IL.dll` with `setup/patched/LibCpp2IL.dll` (a managed DLL, so it works on any platform). It is a build of Cpp2IL commit 558ddd9 plus `setup/cpp2il-558ddd9-machO-writable.patch` (`dotnet build LibCpp2IL/LibCpp2IL.csproj -c Release -f net6.0`).
4. Steam needs App Management to re-sign `fm.app` on launch. If the launch shows the re-sign alert, enable Steam in System Settings > Privacy & Security > App Management, or run `setup/resign.sh` once from Terminal (Terminal needs the same permission; pass a bundle path to re-sign another copy).
5. Steam launch option: `"<repo>/setup/launch.sh" %command%`. When the bundle's entitlements differ from `setup/fm27-new-entitlements.plist` (after an FM27 update or Steam > Verify integrity of game files), the launch re-signs `fm.app` before starting BepInEx.
6. In `BepInEx/config/BepInEx.cfg`: `ScanMethodRefs = false`, `UnityLogListening = false`.
7. `defaults write com.SportsInteractive.FootballManager27 ApplePersistenceIgnoreState -bool YES`.

To undo everything: remove the Steam launch option, then Steam > Verify integrity of game files.

## Game setup on Windows (done once)

1. Download `BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793+dbc82f0.zip` (or a newer build) from <https://builds.bepinex.dev/projects/bepinex_be> and unzip it into the folder that holds `fm.exe`. It already ships doorstop 4.6.0. No game file is replaced and no Steam launch option is needed: the game loads `winhttp.dll` itself.
2. Launch FM27 from Steam once and quit from the menu. BepInEx downloads the Unity 6000.3.18 base libraries and generates `BepInEx/interop` (about 20 s). The stock `LibCpp2IL.dll` reads metadata v39 from the PE binary; the Cpp2IL patch above is Mach-O only and is not needed.
3. `powershell -ExecutionPolicy Bypass -File game/install.ps1` (finds the game through Steam's `libraryfolders.vdf`, or pass `-GameDir`), then launch from Steam.

`BepInEx.cfg` stays at its defaults on Windows. To undo: delete what BepInEx added (`BepInEx/`, `dotnet/`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt`).

## Rule on every platform

Patch only a method whose native body is its own: run `tools/addrdump` on every patch target and keep only those it prints with `1`. The linker folds identical bodies (empty virtuals, trivial constructors) into one address (MSVC `/OPT:ICF` is on by default), and Il2CppInterop detours the address without checking. On Windows, `MatchComponent.OnMatchEvent` shares its address with 5,643 methods; a postfix on it ran for all of them with foreign arguments and crashed FM27 before the main menu (2026-11-12).

## Rules on arm64 macOS

- Patch only methods whose parameters and return are reference types, enums or primitives. A by-value struct (`Span<T>`, `Bindings+Key`, `ref MatchSetup`) crashes the game (Il2CppInterop PR #294, unmerged).
- Do not inject classes (`AddComponent<T>`, `ClassInjector`): they fail on arm64. Main-thread work runs in a postfix on `GameInputManager.Update()`.
- Never kill FM27 and never start `run_bepinex.sh` directly. Ask the user to quit from the game menu and to launch from Steam, whose launch option runs it through `setup/launch.sh`.

## HTTP API

| Route | Answer |
|---|---|
| `GET /health` | `{ok, game, game_version, verified_game_version, features, boot_id, last_seq}`: `game_version` is the running FM27 build (`null` when unreadable), `verified_game_version` the build this bridge was verified on, and `features` gives each feature installed or skipped this run as `{state: "on"}` or `{state: "off", reason}`, so a probe whose config option is off is absent; `boot_id` identifies the running game process's event buffer. |
| `GET /events?since=N&max=M` | `{events, boot_id, first_seq, last_seq}`: events after sequence N, plus the buffer's `boot_id` (the running game process's ID), `first_seq` (the oldest retained `seq`, null when the buffer is empty) and `last_seq`. Events: `match.commentary`, `match.state`, `match.tactics_changed`, `match.goal`, `match.assist`, `match.card`, `match.substitution`, `inbox.message`, `game.date`. A `match.state` with `kind: PeriodEnded` also carries the engine's `period` (the period that just ended) and `finished`: half time is `FirstHalf, false`, full time `SecondHalf, true`. Replays repeat a goal's commentary lines with the same `time_slice`. A `match.goal` is `{side, scorer, own_goal, clock, time_slice}` (`side` is the side whose score rose; an own goal has `own_goal: true` and `scorer: null`), a `match.assist` is `{side, player, scorer, clock, time_slice}` (`scorer` is that side's earliest goal not yet given an assist, null when none; a goal may never get one), a `match.card` is `{side, player, card, clock, time_slice}` (`card` is `yellow` or `red`; a second yellow shows as `red`) and a `match.substitution` is `{side, on, off, clock, time_slice}` (a name is null when only one half of the swap was seen). `side` is `home` or `away` and names are the game's display strings. The bridge reads both sides' player counters when a commentary line names a goal, card or substitution, every 15 s while a match baseline exists and when a period ends, and diffs them; the first read of a match (at kick-off, or on the first trigger line when the bridge joins mid-match) is the baseline and emits nothing. `clock` (`mm:ss`) is the scoreboard's at the read that saw the change (null when the scoreboard is off screen) and `time_slice` is the latest `match.commentary` line's at that read (null before the first line), so both can differ from the incident's own time by about 2 game minutes. An incident event can land after later commentary in `seq` order: order by `time_slice` when it is not null. A goal the VAR disallows emits no `match.goal`. An `inbox.message` is one new Portal message: `unique_id`, `kind` (the game's message code as a string), `title`, `sender` (null when none), `important`, `priority`, `can_respond` (booleans, null when unreadable) and `body` (the forwarded article when there is one, else the message text). The bridge reads the new-message list after a date change, after `FmxBreakIntoProcessing`, when a message opens, when the game world screen returns (after a match) and when a save finishes loading, and diffs it by `unique_id`; messages already in the inbox at load are not announced, and reading does not mark a message read. A `game.date` is `{date, days_to_match, next_opponent, next_competition}`: `date` is `YYYY-MM-DD`, `days_to_match` is a non-negative integer or null, and the opponent and competition are the game's display strings or null. The bridge emits it once a date change settles (2.5 s after the last change), so a multi-day Continue burst emits only its final date, and a save load records the date without emitting. |
| `GET /match/state` | The scoreboard: `{in_match, clock "mm:ss", period, home_score, away_score, added_minutes, time_slice, live, extra_time}`, or `{in_match: false}` when neither the scoreboard nor a penalty shootout is on screen. About 4 `time_slice` per match second. During a penalty shootout `in_match` stays true and the answer adds `penalties: {home, away, home_round, away_round}`, each an integer or null; when the scoreboard is not on screen its fields are null, `live` and `extra_time` included. When `in_match` is true and the game's root `Match` node exists, the answer also carries `stats: {home: {...}, away: {...}}` with the team stats the match screen shows (`TotalShots`, `ShotsOnTarget`, `ExpectedGoals`, `TotalPossession`, `PassCompleted`, `PassCompletionPercentage`, `CrossesCompleted`, `CrossCompletionPercentage`, `ProgressivePasses`, `ChancesCreated`, `Corners`, `FoulsMade`, `YellowCards`, `RedCards`, `DistanceRan`, `AverageRatingFloat`, `OppositionPassesPerDefensiveAction`), `home_team` and `away_team` (team names); each stats field and team name is a display string, or null when it did not fill. `human_side` is `home` when the home team is human (also when both are), `away` when only the away team is, and null when neither is or `IsHuman` did not fill. These four keys are omitted when the stats read fails or does not finish within 5 s. The stats are bound under scratch nodes `fm27ctx{n}_{i}` at the root, which are removed after the read. It reads `{in_match: false}` for a few seconds while the scoreboard is rebuilt (after a goal, at half time), so a consumer must not treat one `false` as the end of the match. |
| `GET /query?path=a.b[&fields=f1,f2.g&max=N]` | Binds a binding path no screen needs to show, waits up to 3 s for the engine to fill it, and reads it; with `fields` a second wait of up to 3 s follows for the fields. Without `fields`: `{path, type, value, filled}`. With `fields` on a reference: `{path, type, fields: {name: text}, unfilled: [names]}`. With `fields` on a list of references: `{path, type, count, items: [{name: text}], unfilled: N}`, where `count` is the full list length and `items` holds at most `max` rows (default 50, at most 100); each item is copied into a scratch node `fm27q{n}_{i}` (`n` counts the calls) under the list's parent path (`Human.Team.Players` → `Human.Team.fm27q{n}_{i}`) and its fields bound there. This request's bindings are unbound and its scratch nodes removed after the read; game nodes are never removed. A field may be a chain (`CurrentInjury.Name`). Values are the strings the game displays, link markup reduced to its text; `GameDate` values are `YYYY-MM-DD`. Paths start from stable roots (`Human`, `game`, ...) with names from `GET /schema`; screen nodes with counter or hash suffixes change per launch and must not be used. |
| `GET /schema` | Exploration. Writes `BepInEx/fm27-schema.json` with property names, returns a summary. |

## Plugin

The `fm27` plugin (`plugin/`) is the stdio MCP server `fm27-mcp` plus the skill in `plugin/skills/fm27/` and its guides.

From a release, take the latest at <https://github.com/yw0nam/fm27-bridge/releases/latest>: `fm27-<version>-darwin-arm64.zip`, `fm27-<version>-windows-x64.zip` and `checksums.txt`. Download the zip for your platform and unzip it into a new folder (`unzip fm27-<version>-darwin-arm64.zip -d fm27`); the zip has no top-level folder. `checksums.txt` lists both zips, so check only the one you downloaded: on macOS `grep darwin-arm64 checksums.txt | shasum -a 256 -c`, on Windows compare `(Get-FileHash fm27-<version>-windows-x64.zip).Hash`, which is upper case, with the windows-x64 line of `checksums.txt`. On macOS a zip downloaded in a browser carries quarantine and the binary is ad-hoc signed, so run `xattr -dr com.apple.quarantine <folder>` on the unzipped folder.

- YUI: Plugins → Add from folder → the unzipped folder.
- Claude Code: `claude --plugin-dir <folder>`.
- Hermes Agent: `hermes mcp add fm27 --command <folder>/bin/fm27-mcp` (`fm27-mcp.exe` on Windows; add `--env FM27_BRIDGE_PORT=<port>` when `Server.Port` is changed) and answer `Y` to enable the three tools. Copy `<folder>/skills/fm27/` to `~/.hermes/skills/gaming/fm27/`. Start a new session.

From source, build the server, copy it to `plugin/bin/`, and use `plugin/` as the folder:

```bash
cargo build --release --locked --manifest-path plugin/server/Cargo.toml
mkdir -p plugin/bin && cp plugin/server/target/release/fm27-mcp plugin/bin/
```

On Windows the built file is `fm27-mcp.exe`, copied the same way.

The server reads `FM27_BRIDGE_PORT` when `Server.Port` was changed from the default 8790; missing or invalid, it uses 8790. To change the port for YUI or Claude Code, add `"env": {"FM27_BRIDGE_PORT": "<port>"}` under `mcpServers.fm27` in `<folder>/.mcp.json`.

A host that advertises the client capability `io.github.yw0nam.yui/signals` at version 1 also gets push signals. The server polls `GET /events` every 2 s from the newest event at attach, backs off 5–60 s after a failed or malformed page, and sends `notifications/io.github.yw0nam.yui/signals` with at most one `urgent` group (goals, red cards, the final whistle) and one `batched` group (half time, important inbox messages, and `game.date` when `days_to_match` is 0 or 1) per page; every other event stays pull-only.

## License

MIT, see [LICENSE](LICENSE). `setup/patched/LibCpp2IL.dll` is a modified build of Cpp2IL (MIT); its notice is in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). Football Manager is a trademark of Sports Interactive and SEGA; this project is not affiliated with or endorsed by them.
