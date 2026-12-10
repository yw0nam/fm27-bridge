//! The capability-gated poll of `/events` that pushes YUI signals while the host listens.

pub mod signal;

use crate::bridge::Bridge;
use rmcp::model::{CustomNotification, ServerNotification};
use rmcp::{Peer, RoleServer};
use std::time::Duration;

/// The wait after a successful poll.
const POLL_INTERVAL: Duration = Duration::from_secs(2);
/// The first retry wait; each further failure doubles it.
const BACKOFF_MIN: Duration = Duration::from_secs(5);
/// The longest retry wait.
const BACKOFF_MAX: Duration = Duration::from_secs(60);
/// A hung bridge counts as a failed poll.
const REQUEST_TIMEOUT: Duration = Duration::from_secs(10);
/// The bridge's page size.
const PAGE_MAX: usize = 200;

/// Starts the watcher and returns the handle that stops it.
pub fn spawn(bridge: Bridge, peer: Peer<RoleServer>) -> tokio::task::AbortHandle {
    tokio::spawn(run(bridge, peer)).abort_handle()
}

#[derive(Default)]
struct State {
    boot_id: Option<String>,
    cursor: u64,
    attempt: u32,
    gap_logged: bool,
}

async fn run(bridge: Bridge, peer: Peer<RoleServer>) {
    let mut state = State::default();
    loop {
        if peer.is_transport_closed() {
            return;
        }
        let Some(page) = fetch(&bridge, state.cursor).await else {
            let attempt = state.attempt;
            state.attempt += 1;
            tokio::time::sleep(backoff(attempt)).await;
            continue;
        };
        let Some(boot_id) = page.boot_id.filter(|boot_id| !boot_id.is_empty()) else {
            eprintln!("fm27_watch_stopped reason=missing_boot_id");
            return;
        };
        if state.boot_id.as_deref() != Some(boot_id.as_str()) {
            state.boot_id = Some(boot_id);
            state.cursor = page.last_seq;
            state.attempt = 0;
            state.gap_logged = false;
            tokio::time::sleep(POLL_INTERVAL).await;
            continue;
        }
        if !ascending(state.cursor, &page.events) {
            let attempt = state.attempt;
            state.attempt += 1;
            tokio::time::sleep(backoff(attempt)).await;
            continue;
        }
        state.attempt = 0;
        if let Some(first) = page.first_seq {
            if state.cursor.saturating_add(1) < first && !state.gap_logged {
                eprintln!(
                    "fm27_events_gap cursor={} first_seq={}",
                    state.cursor, first
                );
                state.gap_logged = true;
            }
        }
        let boot_id = state.boot_id.as_deref().unwrap_or_default();
        for params in signal::build_groups(boot_id, &page.events) {
            let notification = ServerNotification::CustomNotification(CustomNotification::new(
                signal::SIGNALS_METHOD,
                Some(params),
            ));
            if let Err(e) = peer.send_notification(notification).await {
                eprintln!("fm27_signal_failed error={}", one_line(&e.to_string()));
                return;
            }
        }
        if let Some(last) = page.events.last() {
            state.cursor = last.seq;
        }
        if page.events.len() < PAGE_MAX {
            tokio::time::sleep(POLL_INTERVAL).await;
        } else {
            tokio::task::yield_now().await;
        }
    }
}

struct Page {
    boot_id: Option<String>,
    first_seq: Option<u64>,
    last_seq: u64,
    events: Vec<signal::RawEvent>,
}

/// One `/events` answer, or None for a failed request or a page that does not parse.
async fn fetch(bridge: &Bridge, since: u64) -> Option<Page> {
    let params = [("since", since.to_string()), ("max", PAGE_MAX.to_string())];
    let body = tokio::time::timeout(REQUEST_TIMEOUT, bridge.get("/events", &params))
        .await
        .ok()?
        .ok()?;
    parse_page(&body)
}

fn parse_page(body: &str) -> Option<Page> {
    let value: serde_json::Value = serde_json::from_str(body).ok()?;
    let events = value
        .get("events")?
        .as_array()?
        .iter()
        .map(raw_event)
        .collect::<Option<Vec<_>>>()?;
    Some(Page {
        boot_id: value
            .get("boot_id")
            .and_then(serde_json::Value::as_str)
            .map(str::to_string),
        first_seq: value.get("first_seq").and_then(serde_json::Value::as_u64),
        last_seq: value.get("last_seq")?.as_u64()?,
        events,
    })
}

/// One event; a valid `seq` with a missing or mistyped field yields a row that builds no signal.
fn raw_event(value: &serde_json::Value) -> Option<signal::RawEvent> {
    let seq = value.get("seq")?.as_u64()?;
    let ts = value.get("ts").and_then(serde_json::Value::as_str);
    let kind = value.get("kind").and_then(serde_json::Value::as_str);
    let data = value.get("data").filter(|data| data.is_object());
    Some(match (ts, kind, data) {
        (Some(ts), Some(kind), Some(data)) => signal::RawEvent {
            seq,
            ts: ts.to_string(),
            kind: kind.to_string(),
            data: data.clone(),
        },
        // The empty kind and timestamp match no allowlisted signal.
        _ => signal::RawEvent {
            seq,
            ts: String::new(),
            kind: String::new(),
            data: serde_json::Value::Null,
        },
    })
}

/// Every `seq` above the previous one, starting at the committed cursor.
fn ascending(cursor: u64, events: &[signal::RawEvent]) -> bool {
    let mut previous = cursor;
    for event in events {
        if event.seq <= previous {
            return false;
        }
        previous = event.seq;
    }
    true
}

/// The bounded, jittered wait for `attempt`: `[5 s, min(60 s, 5 s * 2^attempt)]`.
fn backoff(attempt: u32) -> Duration {
    let base = BACKOFF_MAX.min(BACKOFF_MIN * (1 << attempt.min(4)));
    let span = base.saturating_sub(BACKOFF_MIN);
    BACKOFF_MIN + Duration::from_millis(jitter(span.as_millis() as u64))
}

fn jitter(span: u64) -> u64 {
    let nanos = std::time::SystemTime::now()
        .duration_since(std::time::UNIX_EPOCH)
        .map_or(0, |since| u64::from(since.subsec_nanos()));
    (nanos ^ u64::from(std::process::id()) ^ (span << 1)) % (span + 1)
}

/// One stderr line per failure, so a message's newlines never split it.
fn one_line(text: &str) -> String {
    text.replace(['\n', '\r'], " ")
}
