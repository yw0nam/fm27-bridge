//! The YUI signals contract: the capability check, the allowlist and the group payloads.

use chrono::DateTime;
use rmcp::model::InitializeRequestParams;
use serde_json::{json, Value};

/// The notification method a YUI host listens on.
pub const SIGNALS_METHOD: &str = "notifications/io.github.yw0nam.yui/signals";
/// The client capability that turns the watcher on.
pub const SIGNALS_EXTENSION_ID: &str = "io.github.yw0nam.yui/signals";
/// The capability version this build speaks.
pub const SIGNALS_EXTENSION_VERSION: u64 = 1;
/// YUI's per-item ceiling; a larger item is dropped so its siblings still arrive.
pub const MAX_SIGNAL_ITEM_BYTES: usize = 16_384;

/// One event as `/events` returns it.
#[derive(Debug, Clone, PartialEq)]
pub struct RawEvent {
    pub seq: u64,
    pub ts: String,
    pub kind: String,
    pub data: Value,
}

/// True when the host declares the signals extension at the version this build speaks.
pub fn host_supports_signals(peer: Option<&InitializeRequestParams>) -> bool {
    peer.and_then(|peer| peer.capabilities.extensions.as_ref())
        .and_then(|extensions| extensions.get(SIGNALS_EXTENSION_ID))
        .and_then(|settings| settings.get("version"))
        .and_then(Value::as_u64)
        == Some(SIGNALS_EXTENSION_VERSION)
}

/// At most one payload per delivery class, `urgent` before `batched`.
pub fn build_groups(boot_id: &str, events: &[RawEvent]) -> Vec<Value> {
    let mut urgent = Vec::new();
    let mut batched = Vec::new();
    for event in events {
        let Some(delivery) = delivery(event) else {
            continue;
        };
        let Ok(occurred_at) = DateTime::parse_from_rfc3339(&event.ts) else {
            continue;
        };
        let value = item(event);
        let bytes = serde_json::to_vec(&value).expect("a JSON value serializes");
        if bytes.len() > MAX_SIGNAL_ITEM_BYTES {
            eprintln!("fm27_signal_item_too_large seq={}", event.seq);
            continue;
        }
        let group = match delivery {
            Delivery::Urgent => &mut urgent,
            Delivery::Batched => &mut batched,
        };
        group.push(Item {
            seq: event.seq,
            kind: &event.kind,
            occurred_at: occurred_at.timestamp_millis(),
            value,
        });
    }
    let mut groups = Vec::new();
    for (name, items) in [("urgent", urgent), ("batched", batched)] {
        let Some(first) = items.first() else {
            continue;
        };
        groups.push(json!({
            "signals": items.iter().map(|item| item.value.clone()).collect::<Vec<_>>(),
            "envelope": {
                "source": "fm27",
                "event_type": first.kind,
                "delivery": name,
                "event_id": format!("fm27:{boot_id}:{name}:{}", first.seq),
                "occurred_at": first.occurred_at,
                "label": format!(
                    "{} · {} {}",
                    first.kind,
                    items.len(),
                    if items.len() == 1 { "event" } else { "events" }
                ),
            }
        }));
    }
    groups
}

#[derive(Clone, Copy)]
enum Delivery {
    Urgent,
    Batched,
}

struct Item<'a> {
    seq: u64,
    kind: &'a str,
    occurred_at: i64,
    value: Value,
}

fn delivery(event: &RawEvent) -> Option<Delivery> {
    match event.kind.as_str() {
        "match.goal" => Some(Delivery::Urgent),
        "match.card" => (text(&event.data, "card") == Some("red")).then_some(Delivery::Urgent),
        "inbox.message" => {
            (flag(&event.data, "important") == Some(true)).then_some(Delivery::Batched)
        }
        "game.date" => matches!(
            event.data.get("days_to_match").and_then(Value::as_i64),
            Some(0 | 1)
        )
        .then_some(Delivery::Batched),
        "match.state" if text(&event.data, "kind") == Some("PeriodEnded") => {
            match (flag(&event.data, "finished"), text(&event.data, "period")) {
                (Some(true), _) => Some(Delivery::Urgent),
                (Some(false), Some("FirstHalf")) => Some(Delivery::Batched),
                _ => None,
            }
        }
        _ => None,
    }
}

/// The item YUI receives: the whole match event, the bounded fields of an inbox message.
fn item(event: &RawEvent) -> Value {
    if event.kind == "inbox.message" {
        return json!({
            "seq": event.seq,
            "kind": "inbox.message",
            "unique_id": field(&event.data, "unique_id"),
            "message_kind": field(&event.data, "kind"),
            "title": field(&event.data, "title"),
            "sender": field(&event.data, "sender"),
            "important": field(&event.data, "important"),
        });
    }
    json!({"seq": event.seq, "kind": &event.kind, "data": &event.data})
}

fn field(data: &Value, name: &str) -> Value {
    data.get(name).cloned().unwrap_or(Value::Null)
}

fn text<'a>(data: &'a Value, name: &str) -> Option<&'a str> {
    data.get(name).and_then(Value::as_str)
}

fn flag(data: &Value, name: &str) -> Option<bool> {
    data.get(name).and_then(Value::as_bool)
}
