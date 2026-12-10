//! The three tool definitions: name, description, input schema, annotations, and `_meta`.

use rmcp::model::Tool;
use serde_json::json;
use std::time::Duration;

/// The server's own per-call deadline; the wait adds host headroom on top.
pub const DEADLINE: Duration = Duration::from_secs(15);
/// The YUI wait: the deadline plus 5 s of host headroom.
pub const WAIT_MS: u64 = DEADLINE.as_secs() * 1000 + 5_000;
/// The bridge caps `/events` at 1000 events per page.
pub const EVENTS_MAX: u64 = 1000;
/// The bridge caps `/query` at 100 list items.
pub const QUERY_MAX: u64 = 100;

pub const STATE: &str = "fm27_state";
pub const EVENTS: &str = "fm27_events";
pub const QUERY: &str = "fm27_query";

const STATE_DESCRIPTION: &str = "Football Manager 27 (FM27): the bridge health and the live match state in one call. health carries game_version, verified_game_version and features: a feature off names why its events or reads are unavailable on the running build. In a match, match also carries stats.home and stats.away (the match screen's team stats as display strings), home_team, away_team and human_side (the user's side: home, away or null); during a penalty shootout in_match stays true and penalties holds the shootout score. The reply's match.in_match:false can last a few seconds after a goal or at half time, so one false is not the end of the match.";

const EVENTS_DESCRIPTION: &str = "Football Manager 27 (FM27) events newer than the since cursor: match commentary, match.state, tactics changes, goals, assists, cards and substitutions (match.goal, match.assist, match.card, match.substitution), new inbox messages (inbox.message) and settled game date changes (game.date). Start since at 0 or the last seen seq; after each page advance since to the last returned event's seq.";

const QUERY_DESCRIPTION: &str = "Read one Football Manager 27 (FM27) game binding path. The values are the game's localized display strings, except GameDate values, which are formatted as YYYY-MM-DD. Give fields to read a reference's or a list's fields instead of the path's own value. Valid paths are listed in the fm27 skill's guides (in YUI: help(\"plugin:fm27\")); a guessed path never fills: it reads filled:false, or with fields fails with path never filled.";

/// `fm27_state`: `/health` and `/match/state` in one answer.
pub fn state() -> Tool {
    serde_json::from_value(json!({
        "name": STATE,
        "description": STATE_DESCRIPTION,
        "inputSchema": {
            "type": "object",
            "properties": {},
            "additionalProperties": false
        },
        "annotations": {"readOnlyHint": true, "openWorldHint": false},
        "_meta": {
            "io.github.yw0nam.yui/wait_ms": WAIT_MS,
            "io.github.yw0nam.yui/summary": "Football Manager 27 (FM27): bridge health and the live match scoreboard in one call."
        }
    }))
    .expect("the literal is a valid tool")
}

/// `fm27_events`: one page of the bridge's event buffer.
pub fn events() -> Tool {
    serde_json::from_value(json!({
        "name": EVENTS,
        "description": EVENTS_DESCRIPTION,
        "inputSchema": {
            "type": "object",
            "properties": {
                "since": {
                    "type": "integer",
                    "description": "sequence cursor to read after: 0 or the last seen seq",
                    "default": 0,
                    "minimum": 0
                },
                "max": {
                    "type": "integer",
                    "description": "most events to return, at most 1000; the bridge's default is 200",
                    "minimum": 1,
                    "maximum": EVENTS_MAX
                }
            },
            "additionalProperties": false
        },
        "annotations": {"readOnlyHint": true, "openWorldHint": false},
        "_meta": {
            "io.github.yw0nam.yui/wait_ms": WAIT_MS,
            "io.github.yw0nam.yui/summary": "Football Manager 27 (FM27) match, inbox and game-date events after a sequence cursor."
        }
    }))
    .expect("the literal is a valid tool")
}

/// `fm27_query`: one binding path's value or fields, read live off the screen's bindings.
pub fn query() -> Tool {
    serde_json::from_value(json!({
        "name": QUERY,
        "description": QUERY_DESCRIPTION,
        "inputSchema": {
            "type": "object",
            "properties": {
                "path": {
                    "type": "string",
                    "description": "the game binding path to read",
                    "minLength": 1
                },
                "fields": {
                    "type": "array",
                    "description": "fields to read of the reference or of each list item",
                    "items": {"type": "string", "minLength": 1}
                },
                "max": {
                    "type": "integer",
                    "description": "most list items to read, at most 100; the bridge's default is 50",
                    "minimum": 1,
                    "maximum": QUERY_MAX
                }
            },
            "required": ["path"],
            "additionalProperties": false
        },
        "annotations": {"readOnlyHint": true, "openWorldHint": false},
        "_meta": {
            "io.github.yw0nam.yui/wait_ms": WAIT_MS,
            "io.github.yw0nam.yui/summary": "Read one Football Manager 27 (FM27) game binding path; valid paths are in the fm27 skill."
        }
    }))
    .expect("the literal is a valid tool")
}
