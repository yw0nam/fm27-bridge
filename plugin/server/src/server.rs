//! The MCP server: three tools over the bridge, argument checks before any HTTP.

use crate::bridge::Bridge;
use crate::tools;
use crate::watch;
use rmcp::model::{
    CallToolRequestParams, CallToolResponse, CallToolResult, ContentBlock, Implementation,
    JsonObject, ListToolsResult, PaginatedRequestParams, ServerCapabilities, ServerConfig,
};
use rmcp::service::{NotificationContext, RequestContext};
use rmcp::{ErrorData, RoleServer, ServerHandler};
use serde_json::{json, Value};
use std::future::Future;
use std::sync::OnceLock;
use std::time::Duration;

pub struct Fm27Server {
    /// One HTTP client and base URL for every tool call and the watcher.
    bridge: Bridge,
    /// The whole tool call, both `fm27_state` requests included, answers within this time.
    deadline: Duration,
    /// Starts at most once per handler, however many `notifications/initialized` arrive.
    watcher: OnceLock<tokio::task::AbortHandle>,
}

impl Fm27Server {
    pub fn new(base_url: String, deadline: Duration) -> Self {
        Self {
            bridge: Bridge::new(base_url),
            deadline,
            watcher: OnceLock::new(),
        }
    }

    /// `/health` then `/match/state`, both bodies into one JSON text.
    async fn state(&self) -> CallToolResult {
        self.timed(async {
            let health = self.bridge.get("/health", &[]).await?;
            // A failed match read keeps the health body: its features say why the read is off.
            let match_state = match self.bridge.get("/match/state", &[]).await {
                Ok(body) => body,
                Err(text) => json!({ "error": text }).to_string(),
            };
            Ok(format!(
                "{{\"health\": {health}, \"match\": {match_state}}}"
            ))
        })
        .await
    }

    /// `/events` after the `since` and `max` argument checks.
    async fn events(&self, args: &JsonObject) -> CallToolResult {
        let (since, max) = match events_args(args) {
            Ok(parsed) => parsed,
            Err(text) => return failed(text),
        };
        let mut params = vec![("since", since.to_string())];
        if let Some(max) = max {
            params.push(("max", max.to_string()));
        }
        self.timed(self.bridge.get("/events", &params)).await
    }

    /// `/query` after the `path`, `fields` and `max` argument checks.
    async fn query(&self, args: &JsonObject) -> CallToolResult {
        let params = match query_args(args) {
            Ok(parsed) => parsed,
            Err(text) => return failed(text),
        };
        self.timed(self.bridge.get("/query", &params)).await
    }

    /// One bridge exchange under the whole call's deadline.
    async fn timed(&self, call: impl Future<Output = Result<String, String>>) -> CallToolResult {
        match tokio::time::timeout(self.deadline, call).await {
            Ok(Ok(body)) => CallToolResult::success(vec![ContentBlock::text(body)]),
            Ok(Err(text)) => failed(text),
            Err(_) => failed(format!(
                "FM27 bridge did not answer within {} s",
                self.deadline.as_secs()
            )),
        }
    }
}

fn failed(text: String) -> CallToolResult {
    CallToolResult::error(vec![ContentBlock::text(text)])
}

/// One optional integer argument in `low..=high`, defaulted when absent; the bridge reads `since`
/// into a C# long, so the upper bound is `i64::MAX` there.
fn int_arg(
    args: &JsonObject,
    name: &str,
    default: u64,
    low: i64,
    high: u64,
) -> Result<u64, String> {
    match args.get(name) {
        None => Ok(default),
        Some(Value::Number(n)) => {
            let value = n
                .as_i64()
                .map(i128::from)
                .or_else(|| n.as_u64().map(i128::from))
                .ok_or_else(|| format!("invalid argument {name}: must be an integer"))?;
            if value < i128::from(low) {
                return Err(format!("invalid argument {name}: must be at least {low}"));
            }
            if value > i128::from(high) {
                return Err(format!("invalid argument {name}: must be at most {high}"));
            }
            Ok(value as u64)
        }
        Some(_) => Err(format!("invalid argument {name}: must be an integer")),
    }
}

/// One optional integer argument bounded to `low..=high`; absent means it is not sent.
fn opt_int_arg(args: &JsonObject, name: &str, low: i64, high: u64) -> Result<Option<u64>, String> {
    if args.get(name).is_none() {
        return Ok(None);
    }
    Ok(Some(int_arg(args, name, 0, low, high)?))
}

/// The checked `since` and `max` of `fm27_events`.
fn events_args(args: &JsonObject) -> Result<(u64, Option<u64>), String> {
    Ok((
        int_arg(args, "since", 0, 0, i64::MAX as u64)?,
        opt_int_arg(args, "max", 1, tools::EVENTS_MAX)?,
    ))
}

/// The checked `path`, `fields` and `max` of `fm27_query`, as the request's query parameters.
fn query_args(args: &JsonObject) -> Result<Vec<(&'static str, String)>, String> {
    let path = match args.get("path") {
        None => return Err("invalid argument path: required".into()),
        Some(Value::String(s)) if !s.is_empty() => s.clone(),
        Some(Value::String(_)) => return Err("invalid argument path: must not be empty".into()),
        Some(_) => return Err("invalid argument path: must be a string".into()),
    };
    let fields = match args.get("fields") {
        None => Vec::new(),
        Some(Value::Array(items)) => {
            let mut fields = Vec::with_capacity(items.len());
            for item in items {
                match item {
                    // The fields travel joined by a comma, so one field cannot hold one.
                    Value::String(s) if s.contains(',') => {
                        return Err("invalid argument fields: must not contain a comma".into());
                    }
                    Value::String(s) if !s.is_empty() => fields.push(s.clone()),
                    Value::String(_) => {
                        return Err(
                            "invalid argument fields: must not contain an empty string".into()
                        );
                    }
                    _ => return Err("invalid argument fields: must be an array of strings".into()),
                }
            }
            fields
        }
        Some(_) => return Err("invalid argument fields: must be an array of strings".into()),
    };
    let max = opt_int_arg(args, "max", 1, tools::QUERY_MAX)?;
    let mut params = vec![("path", path)];
    if !fields.is_empty() {
        params.push(("fields", fields.join(",")));
    }
    if let Some(max) = max {
        params.push(("max", max.to_string()));
    }
    Ok(params)
}

impl Drop for Fm27Server {
    fn drop(&mut self) {
        if let Some(watcher) = self.watcher.get() {
            watcher.abort();
        }
    }
}

impl ServerHandler for Fm27Server {
    fn get_info(&self) -> ServerConfig {
        ServerConfig::new(ServerCapabilities::builder().enable_tools().build()).with_server_info(
            Implementation::new(env!("CARGO_PKG_NAME"), env!("CARGO_PKG_VERSION")),
        )
    }

    async fn on_initialized(&self, context: NotificationContext<RoleServer>) {
        if !watch::signal::host_supports_signals(context.peer.peer_info().as_deref()) {
            return;
        }
        self.watcher
            .get_or_init(|| watch::spawn(self.bridge.clone(), context.peer.clone()));
    }

    async fn list_tools(
        &self,
        _request: Option<PaginatedRequestParams>,
        _context: RequestContext<RoleServer>,
    ) -> Result<ListToolsResult, ErrorData> {
        Ok(ListToolsResult::with_all_items(vec![
            tools::state(),
            tools::events(),
            tools::query(),
        ]))
    }

    async fn call_tool(
        &self,
        request: CallToolRequestParams,
        _context: RequestContext<RoleServer>,
    ) -> Result<CallToolResponse, ErrorData> {
        let args = request.arguments.unwrap_or_default();
        let result = match request.name.as_ref() {
            tools::STATE => self.state().await,
            tools::EVENTS => self.events(&args).await,
            tools::QUERY => self.query(&args).await,
            _ => return Err(ErrorData::invalid_params("tool not found", None)),
        };
        Ok(result.into())
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use rmcp::model::{ClientCapabilities, ClientConfig, CustomNotification, Implementation};
    use rmcp::service::{NotificationContext, RunningService, ServiceError};
    use rmcp::{ClientHandler, RoleClient, ServiceExt};
    use serde_json::{json, Value};
    use std::sync::Arc;
    use std::time::Instant;
    use tokio::io::{AsyncReadExt, AsyncWriteExt};
    use tokio::net::{TcpListener, TcpStream};
    use tokio::sync::Mutex;

    const HEALTH_BODY: &str = r#"{"ok":true,"game":"fm27","last_seq":7}"#;
    const MATCH_BODY: &str =
        r#"{"in_match":true,"clock":"43:12","period":"FirstHalf","home_score":1,"away_score":0}"#;
    const ANY_BODY: &str = r#"{"ok":true}"#;

    /// One canned bridge answer: request path, status line, body.
    type Route = (&'static str, &'static str, &'static str);

    /// A client connected in-process to a server whose bridge sits at `base_url`.
    async fn connect(base_url: String, deadline: Duration) -> RunningService<RoleClient, ()> {
        let (server_io, client_io) = tokio::io::duplex(1 << 16);
        tokio::spawn(async move {
            let server = Fm27Server::new(base_url, deadline)
                .serve(server_io)
                .await
                .unwrap();
            server.waiting().await
        });
        ().serve(client_io).await.unwrap()
    }

    async fn call<H: ClientHandler>(
        client: &RunningService<RoleClient, H>,
        tool: &'static str,
        args: Value,
    ) -> CallToolResult {
        let params =
            CallToolRequestParams::new(tool).with_arguments(args.as_object().unwrap().clone());
        client.call_tool(params).await.unwrap()
    }

    /// The first text block and `isError` of a result.
    fn answer(result: &CallToolResult) -> (Option<&str>, Option<bool>) {
        assert_eq!(result.content.len(), 1, "exactly one content block");
        let text = result.content.first().and_then(|c| c.as_text());
        (text.map(|t| t.text.as_str()), result.is_error)
    }

    /// A fake bridge on 127.0.0.1:0 that records request targets and answers each with the
    /// first route matching its path.
    async fn fake_bridge(routes: Vec<Route>) -> (String, Arc<Mutex<Vec<String>>>) {
        let listener = TcpListener::bind("127.0.0.1:0").await.unwrap();
        let url = format!("http://{}", listener.local_addr().unwrap());
        let targets = Arc::new(Mutex::new(Vec::new()));
        let recorded = targets.clone();
        tokio::spawn(async move {
            loop {
                let (stream, _) = match listener.accept().await {
                    Ok(accepted) => accepted,
                    Err(_) => return,
                };
                let recorded = recorded.clone();
                let routes = routes.clone();
                tokio::spawn(answer_request(stream, routes, recorded));
            }
        });
        (url, targets)
    }

    /// Answers one connection with the first route whose path matches the request target.
    async fn answer_request(
        mut stream: TcpStream,
        routes: Vec<Route>,
        targets: Arc<Mutex<Vec<String>>>,
    ) {
        let target = read_target(&mut stream).await;
        let path = target.split('?').next().unwrap_or("").to_string();
        let (status, body) = match routes.iter().find(|(route_path, _, _)| *route_path == path) {
            Some((_, status, body)) => (*status, *body),
            None => ("404 Not Found", r#"{"error":"not found"}"#),
        };
        targets.lock().await.push(target);
        let code = status.split_whitespace().next().unwrap().parse().unwrap();
        write_answer(&mut stream, code, body).await;
    }

    /// Reads one request's target: its path and query.
    async fn read_target(stream: &mut TcpStream) -> String {
        let mut buf = Vec::new();
        let mut chunk = [0u8; 1024];
        while !buf.windows(4).any(|w| w == b"\r\n\r\n") {
            let read = stream.read(&mut chunk).await.unwrap();
            if read == 0 {
                break;
            }
            buf.extend_from_slice(&chunk[..read]);
        }
        let request = String::from_utf8_lossy(&buf);
        request.split_whitespace().nth(1).unwrap_or("").to_string()
    }

    /// Writes one JSON answer and closes the connection.
    async fn write_answer(stream: &mut TcpStream, status: u16, body: &str) {
        let response = format!(
            "HTTP/1.1 {status}\r\nContent-Type: application/json\r\nContent-Length: {}\r\nConnection: close\r\n\r\n{body}",
            body.len()
        );
        stream.write_all(response.as_bytes()).await.unwrap();
        let _ = stream.shutdown().await;
    }

    /// A fake bridge that accepts and never answers.
    async fn silent_bridge() -> String {
        let listener = TcpListener::bind("127.0.0.1:0").await.unwrap();
        let url = format!("http://{}", listener.local_addr().unwrap());
        tokio::spawn(async move {
            let (mut stream, _) = listener.accept().await.unwrap();
            let mut buf = [0u8; 1024];
            while stream.read(&mut buf).await.unwrap_or(0) > 0 {}
        });
        url
    }

    #[tokio::test]
    async fn tools_list_offers_exactly_the_three_fm27_tools() {
        let client = connect("http://127.0.0.1:9".into(), Duration::from_secs(15)).await;
        let tools = client.list_all_tools().await.unwrap();
        assert_eq!(
            serde_json::to_value(&tools).unwrap(),
            json!([
                {
                    "name": "fm27_state",
                    "description": "Football Manager 27 (FM27): the bridge health and the live match state in one call. health carries game_version, verified_game_version and features: a feature off names why its events or reads are unavailable on the running build. In a match, match also carries stats.home and stats.away (the match screen's team stats as display strings), home_team, away_team and human_side (the user's side: home, away or null); during a penalty shootout in_match stays true and penalties holds the shootout score. The reply's match.in_match:false can last a few seconds after a goal or at half time, so one false is not the end of the match.",
                    "inputSchema": {
                        "type": "object",
                        "properties": {},
                        "additionalProperties": false
                    },
                    "annotations": {
                        "readOnlyHint": true,
                        "openWorldHint": false
                    },
                    "_meta": {
                        "io.github.yw0nam.yui/wait_ms": 20000,
                        "io.github.yw0nam.yui/summary": "Football Manager 27 (FM27): bridge health and the live match scoreboard in one call."
                    }
                },
                {
                    "name": "fm27_events",
                    "description": "Football Manager 27 (FM27) events newer than the since cursor: match commentary, match.state, tactics changes, goals, assists, cards and substitutions (match.goal, match.assist, match.card, match.substitution), new inbox messages (inbox.message) and settled game date changes (game.date). Start since at 0 or the last seen seq; after each page advance since to the last returned event's seq.",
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
                                "maximum": 1000
                            }
                        },
                        "additionalProperties": false
                    },
                    "annotations": {
                        "readOnlyHint": true,
                        "openWorldHint": false
                    },
                    "_meta": {
                        "io.github.yw0nam.yui/wait_ms": 20000,
                        "io.github.yw0nam.yui/summary": "Football Manager 27 (FM27) match, inbox and game-date events after a sequence cursor."
                    }
                },
                {
                    "name": "fm27_query",
                    "description": "Read one Football Manager 27 (FM27) game binding path. The values are the game's localized display strings, except GameDate values, which are formatted as YYYY-MM-DD. Give fields to read a reference's or a list's fields instead of the path's own value. Valid paths are listed in the fm27 skill's guides (in YUI: help(\"plugin:fm27\")); a guessed path never fills: it reads filled:false, or with fields fails with path never filled.",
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
                                "maximum": 100
                            }
                        },
                        "required": ["path"],
                        "additionalProperties": false
                    },
                    "annotations": {
                        "readOnlyHint": true,
                        "openWorldHint": false
                    },
                    "_meta": {
                        "io.github.yw0nam.yui/wait_ms": 20000,
                        "io.github.yw0nam.yui/summary": "Read one Football Manager 27 (FM27) game binding path; valid paths are in the fm27 skill."
                    }
                }
            ])
        );
    }

    #[tokio::test]
    async fn tool_calls_request_the_encoded_targets() {
        let cases = [
            ("fm27_events", json!({}), "/events?since=0"),
            (
                "fm27_events",
                json!({"since": 5, "max": 10}),
                "/events?since=5&max=10",
            ),
            (
                "fm27_query",
                json!({"path": "Human.Team.Players", "fields": ["Name", "MoraleString"], "max": 40}),
                "/query?path=Human.Team.Players&fields=Name%2CMoraleString&max=40",
            ),
            ("fm27_query", json!({"path": "a&b"}), "/query?path=a%26b"),
        ];
        for (tool, args, target) in cases {
            let (url, targets) = fake_bridge(vec![
                ("/events", "200 OK", ANY_BODY),
                ("/query", "200 OK", ANY_BODY),
            ])
            .await;
            let client = connect(url, Duration::from_secs(15)).await;
            let result = call(&client, tool, args).await;
            assert_eq!(answer(&result), (Some(r#"{"ok":true}"#), Some(false)));
            let recorded = targets.lock().await;
            assert_eq!(recorded.len(), 1);
            assert_eq!(recorded[0], target);
        }
    }

    #[tokio::test]
    async fn state_combines_the_health_and_match_bodies() {
        let (url, _targets) = fake_bridge(vec![
            ("/health", "200 OK", HEALTH_BODY),
            ("/match/state", "200 OK", MATCH_BODY),
        ])
        .await;
        let client = connect(url, Duration::from_secs(15)).await;
        let result = call(&client, "fm27_state", json!({})).await;
        assert_eq!(
            answer(&result),
            (
                Some(
                    r#"{"health": {"ok":true,"game":"fm27","last_seq":7}, "match": {"in_match":true,"clock":"43:12","period":"FirstHalf","home_score":1,"away_score":0}}"#
                ),
                Some(false)
            )
        );
    }

    #[tokio::test]
    async fn state_keeps_the_health_body_when_the_match_state_read_fails() {
        let (url, _targets) = fake_bridge(vec![
            ("/health", "200 OK", HEALTH_BODY),
            (
                "/match/state",
                "504 Gateway Timeout",
                r#"{"error":"main thread did not run the job within 10 s"}"#,
            ),
        ])
        .await;
        let client = connect(url, Duration::from_secs(15)).await;
        let result = call(&client, "fm27_state", json!({})).await;
        assert_eq!(
            answer(&result),
            (
                Some(
                    r#"{"health": {"ok":true,"game":"fm27","last_seq":7}, "match": {"error":"bridge returned 504: {\"error\":\"main thread did not run the job within 10 s\"}"}}"#
                ),
                Some(false)
            )
        );
    }

    #[tokio::test]
    async fn bad_arguments_answer_with_a_tool_error_without_touching_the_bridge() {
        let (url, targets) = fake_bridge(vec![
            ("/events", "200 OK", ANY_BODY),
            ("/query", "200 OK", ANY_BODY),
        ])
        .await;
        let client = connect(url, Duration::from_secs(15)).await;
        let cases = [
            ("fm27_query", json!({}), "invalid argument path: required"),
            (
                "fm27_query",
                json!({"path": ""}),
                "invalid argument path: must not be empty",
            ),
            (
                "fm27_query",
                json!({"path": "x", "max": 0}),
                "invalid argument max: must be at least 1",
            ),
            (
                "fm27_query",
                json!({"path": "x", "max": 101}),
                "invalid argument max: must be at most 100",
            ),
            (
                "fm27_query",
                json!({"path": "x", "max": -3}),
                "invalid argument max: must be at least 1",
            ),
            (
                "fm27_query",
                json!({"path": "x", "fields": [""]}),
                "invalid argument fields: must not contain an empty string",
            ),
            (
                "fm27_query",
                json!({"path": "x", "fields": ["a,b"]}),
                "invalid argument fields: must not contain a comma",
            ),
            (
                "fm27_events",
                json!({"since": -1}),
                "invalid argument since: must be at least 0",
            ),
            (
                "fm27_events",
                json!({"since": 1.5}),
                "invalid argument since: must be an integer",
            ),
            (
                "fm27_events",
                json!({"since": 9223372036854775808u64}),
                "invalid argument since: must be at most 9223372036854775807",
            ),
            (
                "fm27_events",
                json!({"max": -5}),
                "invalid argument max: must be at least 1",
            ),
            (
                "fm27_events",
                json!({"max": 1001}),
                "invalid argument max: must be at most 1000",
            ),
        ];
        for (tool, args, text) in cases {
            let result = call(&client, tool, args).await;
            assert_eq!(answer(&result), (Some(text), Some(true)));
        }
        assert!(targets.lock().await.is_empty());
    }

    #[tokio::test]
    async fn bridge_failures_map_to_tool_errors() {
        let cases: Vec<(&str, Value, Vec<Route>, &str)> = vec![
            (
                "fm27_events",
                json!({}),
                vec![(
                    "/events",
                    "500 Internal Server Error",
                    r#"{"error":"boom"}"#,
                )],
                r#"bridge returned 500: {"error":"boom"}"#,
            ),
            (
                "fm27_events",
                json!({}),
                vec![("/events", "200 OK", "not json")],
                "bridge returned invalid JSON: not json",
            ),
            (
                "fm27_query",
                json!({"path": "x"}),
                vec![("/query", "200 OK", r#"{"error":"path never filled"}"#)],
                "bridge error: path never filled",
            ),
            (
                "fm27_state",
                json!({}),
                vec![(
                    "/health",
                    "500 Internal Server Error",
                    r#"{"error":"health broke"}"#,
                )],
                r#"bridge returned 500: {"error":"health broke"}"#,
            ),
        ];
        for (tool, args, routes, text) in cases {
            let (url, _targets) = fake_bridge(routes).await;
            let client = connect(url, Duration::from_secs(15)).await;
            let result = call(&client, tool, args).await;
            assert_eq!(answer(&result), (Some(text), Some(true)));
        }
    }

    #[tokio::test]
    async fn a_dead_bridge_answers_that_it_is_not_reachable() {
        let client = connect("http://127.0.0.1:1".into(), Duration::from_secs(15)).await;
        let result = call(&client, "fm27_events", json!({})).await;
        assert_eq!(
            answer(&result),
            (
                Some(
                    "FM27 bridge not reachable at http://127.0.0.1:1: is FM27 running with the Fm27Bridge BepInEx plugin?"
                ),
                Some(true)
            )
        );
    }

    #[tokio::test]
    async fn a_silent_bridge_answers_that_the_deadline_passed() {
        let url = silent_bridge().await;
        let client = connect(url, Duration::from_secs(1)).await;
        let result = call(&client, "fm27_events", json!({})).await;
        assert_eq!(
            answer(&result),
            (Some("FM27 bridge did not answer within 1 s"), Some(true))
        );
    }

    #[tokio::test]
    async fn an_unknown_tool_is_a_protocol_error() {
        let client = connect("http://127.0.0.1:9".into(), Duration::from_secs(15)).await;
        let error = client
            .call_tool(CallToolRequestParams::new("nope"))
            .await
            .unwrap_err();
        let ServiceError::McpError(error) = error else {
            panic!("expected an MCP error, got another ServiceError");
        };
        assert_eq!(error.code.0, -32602);
        assert_eq!(error.message, "tool not found");
    }

    const SIGNALS_METHOD: &str = "notifications/io.github.yw0nam.yui/signals";
    const WATCH_TIMEOUT: Duration = Duration::from_secs(15);

    /// One bridge request: its target and when it reached the fake bridge.
    #[derive(Clone)]
    struct Hit {
        target: String,
        at: Instant,
    }

    /// The nth `/events` request, its `since`, and the answer.
    type Answers = Arc<dyn Fn(usize, u64) -> (u16, String) + Send + Sync>;

    /// A client advertising `extensions` and recording every signal notification.
    struct SignalClient {
        extensions: Value,
        notifications: Arc<Mutex<Vec<CustomNotification>>>,
    }

    impl ClientHandler for SignalClient {
        fn get_info(&self) -> ClientConfig {
            let mut capabilities = ClientCapabilities::default();
            capabilities.extensions =
                Some(serde_json::from_value(self.extensions.clone()).unwrap());
            ClientConfig::new(capabilities, Implementation::new("test-client", "0"))
        }

        async fn on_custom_notification(
            &self,
            notification: CustomNotification,
            _context: NotificationContext<RoleClient>,
        ) {
            self.notifications.lock().await.push(notification);
        }
    }

    /// A bridge answering each `/events` request from `answers`.
    async fn scripted_bridge(answers: Answers) -> (String, Arc<Mutex<Vec<Hit>>>) {
        let listener = TcpListener::bind("127.0.0.1:0").await.unwrap();
        let url = format!("http://{}", listener.local_addr().unwrap());
        let hits = Arc::new(Mutex::new(Vec::new()));
        let recorded = hits.clone();
        tokio::spawn(async move {
            loop {
                let (mut stream, _) = match listener.accept().await {
                    Ok(accepted) => accepted,
                    Err(_) => return,
                };
                let recorded = recorded.clone();
                let answers = answers.clone();
                tokio::spawn(async move {
                    let target = read_target(&mut stream).await;
                    let since = query_value(&target, "since").parse().unwrap_or(0);
                    let index = {
                        let mut hits = recorded.lock().await;
                        hits.push(Hit {
                            target: target.clone(),
                            at: Instant::now(),
                        });
                        hits.len() - 1
                    };
                    let (status, body) = answers(index, since);
                    write_answer(&mut stream, status, &body).await;
                });
            }
        });
        (url, hits)
    }

    /// One query parameter of a request target, empty when absent.
    fn query_value(target: &str, name: &str) -> String {
        target
            .split_once('?')
            .map(|(_, query)| query)
            .unwrap_or("")
            .split('&')
            .find_map(|pair| {
                let (key, value) = pair.split_once('=')?;
                (key == name).then(|| value.to_string())
            })
            .unwrap_or_default()
    }

    /// An `/events` answer; `boot_id` and `first_seq` are omitted when None.
    fn page(boot_id: Option<&str>, first_seq: Option<u64>, last_seq: u64, events: Value) -> String {
        let mut body = json!({"events": events, "first_seq": first_seq, "last_seq": last_seq});
        if let Some(boot_id) = boot_id {
            body["boot_id"] = json!(boot_id);
        }
        body.to_string()
    }

    fn event(seq: u64, ts: &str, kind: &str, data: Value) -> Value {
        json!({"seq": seq, "ts": ts, "kind": kind, "data": data})
    }

    fn commentary(seq: u64) -> Value {
        event(
            seq,
            "2026-12-07T12:00:00Z",
            "match.commentary",
            json!({"text": "out for a throw"}),
        )
    }

    fn seed_events() -> Value {
        json!([
            commentary(1),
            commentary(2),
            commentary(3),
            commentary(4),
            commentary(5)
        ])
    }

    fn goal(seq: u64, ts: &str, scorer: &str) -> Value {
        event(
            seq,
            ts,
            "match.goal",
            json!({
                "side": "home",
                "scorer": scorer,
                "own_goal": false,
                "clock": "31:00",
                "time_slice": "2026-12-07T12:30:00"
            }),
        )
    }

    fn red_card(seq: u64, ts: &str) -> Value {
        event(
            seq,
            ts,
            "match.card",
            json!({
                "side": "away",
                "player": "B Player",
                "card": "red",
                "clock": "32:00",
                "time_slice": "2026-12-07T12:31:00"
            }),
        )
    }

    fn period_ended(seq: u64, ts: &str, period: &str, finished: bool) -> Value {
        event(
            seq,
            ts,
            "match.state",
            json!({"kind": "PeriodEnded", "period": period, "finished": finished}),
        )
    }

    fn game_date(seq: u64, ts: &str, days_to_match: Value) -> Value {
        event(
            seq,
            ts,
            "game.date",
            json!({
                "date": format!("2026-08-{seq:02}"),
                "days_to_match": days_to_match,
                "next_opponent": "A Club",
                "next_competition": "League"
            }),
        )
    }

    /// The signals extension settings a YUI host advertises.
    fn signals_extension(version: u64) -> Value {
        json!({"io.github.yw0nam.yui/signals": {"version": version}})
    }

    /// A client of `Fm27Server::new` that advertises `extensions`, plus its notifications.
    async fn connect_signal_client(
        base_url: String,
        extensions: Value,
    ) -> (
        RunningService<RoleClient, SignalClient>,
        Arc<Mutex<Vec<CustomNotification>>>,
    ) {
        let notifications = Arc::new(Mutex::new(Vec::new()));
        let handler = SignalClient {
            extensions,
            notifications: notifications.clone(),
        };
        let (server_io, client_io) = tokio::io::duplex(1 << 16);
        tokio::spawn(async move {
            let server = Fm27Server::new(base_url, Duration::from_secs(15))
                .serve(server_io)
                .await
                .unwrap();
            server.waiting().await
        });
        let client = handler.serve(client_io).await.unwrap();
        (client, notifications)
    }

    /// Waits for the bridge to have taken `len` requests.
    async fn wait_for_hits(hits: &Arc<Mutex<Vec<Hit>>>, len: usize) -> bool {
        let start = Instant::now();
        loop {
            if hits.lock().await.len() >= len {
                return true;
            }
            if start.elapsed() >= WATCH_TIMEOUT {
                return false;
            }
            tokio::time::sleep(Duration::from_millis(20)).await;
        }
    }

    /// Waits for `len` signal notifications.
    async fn wait_for_signals(
        notifications: &Arc<Mutex<Vec<CustomNotification>>>,
        len: usize,
    ) -> bool {
        let start = Instant::now();
        loop {
            if notifications.lock().await.len() >= len {
                return true;
            }
            if start.elapsed() >= WATCH_TIMEOUT {
                return false;
            }
            tokio::time::sleep(Duration::from_millis(20)).await;
        }
    }

    async fn request_targets(hits: &Arc<Mutex<Vec<Hit>>>) -> Vec<String> {
        hits.lock()
            .await
            .iter()
            .map(|hit| hit.target.clone())
            .collect()
    }

    /// Every notification's params; each carries the signals method.
    async fn signal_params(notifications: &Arc<Mutex<Vec<CustomNotification>>>) -> Vec<Value> {
        notifications
            .lock()
            .await
            .iter()
            .map(|notification| {
                assert_eq!(notification.method, SIGNALS_METHOD);
                notification.params.clone().unwrap()
            })
            .collect()
    }

    #[tokio::test]
    async fn a_client_without_the_signals_extension_gets_no_watcher() {
        let (url, hits) = scripted_bridge(Arc::new(|_, _| {
            (200, page(Some("b1"), Some(1), 0, json!([])))
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, json!({})).await;
        let result = call(&client, "fm27_events", json!({})).await;
        let (text, is_error) = answer(&result);
        assert_eq!(is_error, Some(false));
        assert_eq!(
            serde_json::from_str::<Value>(text.unwrap()).unwrap(),
            json!({"events": [], "boot_id": "b1", "first_seq": 1, "last_seq": 0})
        );
        tokio::time::sleep(Duration::from_millis(500)).await;
        assert_eq!(request_targets(&hits).await, vec!["/events?since=0"]);
        assert!(notifications.lock().await.is_empty());
    }

    #[tokio::test]
    async fn an_unsupported_signals_version_gets_no_watcher() {
        let (url, hits) = scripted_bridge(Arc::new(|_, _| {
            (200, page(Some("b1"), Some(1), 0, json!([])))
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(2)).await;
        let result = call(&client, "fm27_events", json!({})).await;
        assert_eq!(answer(&result).1, Some(false));
        tokio::time::sleep(Duration::from_millis(500)).await;
        assert_eq!(request_targets(&hits).await, vec!["/events?since=0"]);
        assert!(notifications.lock().await.is_empty());
    }

    #[tokio::test]
    async fn the_first_attach_seeds_the_cursor_and_stays_silent() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| {
            if index == 0 {
                (200, page(Some("b1"), Some(1), 5, seed_events()))
            } else {
                (200, page(Some("b1"), Some(1), 5, json!([])))
            }
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_hits(&hits, 2).await,
            "a second poll after the attach"
        );
        assert!(
            notifications.lock().await.is_empty(),
            "the attach emits nothing"
        );
        assert_eq!(
            request_targets(&hits).await,
            vec!["/events?since=0&max=200", "/events?since=5&max=200"]
        );
        drop(client);
    }

    #[tokio::test]
    async fn a_watched_page_groups_the_allowlisted_events_and_advances_the_cursor() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(1), 5, seed_events())),
            1 => (
                200,
                page(
                    Some("b1"),
                    Some(1),
                    16,
                    json!([
                        commentary(6),
                        event(
                            7,
                            "2026-12-07T12:00:07Z",
                            "match.card",
                            json!({
                                "side": "away",
                                "player": "B Player",
                                "card": "yellow",
                                "clock": "30:00",
                                "time_slice": "2026-12-07T12:29:00"
                            })
                        ),
                        goal(8, "2026-12-07T12:00:08Z", "A Player"),
                        red_card(9, "2026-12-07T12:00:09Z"),
                        period_ended(10, "2026-12-07T12:00:10Z", "FirstHalf", false),
                        period_ended(11, "2026-12-07T12:00:11Z", "SecondHalf", true),
                        event(
                            12,
                            "2026-12-07T12:00:12Z",
                            "inbox.message",
                            json!({
                                "unique_id": "m-0",
                                "kind": "NEWS",
                                "title": "Squad news",
                                "sender": null,
                                "important": false,
                                "body": "read in the inbox"
                            })
                        ),
                        event(
                            13,
                            "2026-12-07T12:00:13Z",
                            "inbox.message",
                            json!({
                                "unique_id": "m-1",
                                "kind": "TRANSFER",
                                "title": "Bid accepted",
                                "sender": "A Club",
                                "important": true,
                                "body": "The board accepted."
                            })
                        ),
                        event(
                            14,
                            "2026-12-07T12:00:14Z",
                            "inbox.message",
                            json!({
                                "unique_id": "m-2",
                                "kind": "NEWS",
                                "title": "x".repeat(20_000),
                                "sender": "A Club",
                                "important": true,
                                "body": ""
                            })
                        ),
                        goal(15, "yesterday", "C Player"),
                        commentary(16)
                    ]),
                ),
            ),
            _ => (200, page(Some("b1"), Some(1), 16, json!([]))),
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_signals(&notifications, 2).await,
            "one group per class"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(
            params,
            vec![
                json!({
                    "signals": [
                        {
                            "seq": 8,
                            "kind": "match.goal",
                            "data": {
                                "side": "home",
                                "scorer": "A Player",
                                "own_goal": false,
                                "clock": "31:00",
                                "time_slice": "2026-12-07T12:30:00"
                            }
                        },
                        {
                            "seq": 9,
                            "kind": "match.card",
                            "data": {
                                "side": "away",
                                "player": "B Player",
                                "card": "red",
                                "clock": "32:00",
                                "time_slice": "2026-12-07T12:31:00"
                            }
                        },
                        {
                            "seq": 11,
                            "kind": "match.state",
                            "data": {
                                "kind": "PeriodEnded",
                                "period": "SecondHalf",
                                "finished": true
                            }
                        }
                    ],
                    "envelope": {
                        "source": "fm27",
                        "event_type": "match.goal",
                        "delivery": "urgent",
                        "event_id": "fm27:b1:urgent:8",
                        "occurred_at": 1796644808000i64,
                        "label": "match.goal · 3 events"
                    }
                }),
                json!({
                    "signals": [
                        {
                            "seq": 10,
                            "kind": "match.state",
                            "data": {
                                "kind": "PeriodEnded",
                                "period": "FirstHalf",
                                "finished": false
                            }
                        },
                        {
                            "seq": 13,
                            "kind": "inbox.message",
                            "unique_id": "m-1",
                            "message_kind": "TRANSFER",
                            "title": "Bid accepted",
                            "sender": "A Club",
                            "important": true
                        }
                    ],
                    "envelope": {
                        "source": "fm27",
                        "event_type": "match.state",
                        "delivery": "batched",
                        "event_id": "fm27:b1:batched:10",
                        "occurred_at": 1796644810000i64,
                        "label": "match.state · 2 events"
                    }
                })
            ]
        );
        assert!(wait_for_hits(&hits, 3).await, "the poll after the page");
        assert_eq!(
            request_targets(&hits).await.last().unwrap(),
            "/events?since=16&max=200",
            "the cursor covers the trailing ignored event"
        );
        drop(client);
    }

    #[tokio::test]
    async fn a_watched_page_pushes_only_the_game_dates_zero_and_one_day_from_a_match() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(1), 5, seed_events())),
            1 => (
                200,
                page(
                    Some("b1"),
                    Some(6),
                    11,
                    json!([
                        game_date(6, "2026-12-07T12:00:06Z", json!(0)),
                        game_date(7, "2026-12-07T12:00:07Z", json!(1)),
                        game_date(8, "2026-12-07T12:00:08Z", json!(2)),
                        game_date(9, "2026-12-07T12:00:09Z", json!(-1)),
                        game_date(10, "2026-12-07T12:00:10Z", Value::Null),
                        game_date(11, "2026-12-07T12:00:11Z", json!("0")),
                    ]),
                ),
            ),
            _ => (200, page(Some("b1"), Some(6), 11, json!([]))),
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_signals(&notifications, 1).await,
            "the batched date group"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(
            params,
            vec![json!({
                "signals": [
                    {
                        "seq": 6,
                        "kind": "game.date",
                        "data": {
                            "date": "2026-08-06",
                            "days_to_match": 0,
                            "next_opponent": "A Club",
                            "next_competition": "League"
                        }
                    },
                    {
                        "seq": 7,
                        "kind": "game.date",
                        "data": {
                            "date": "2026-08-07",
                            "days_to_match": 1,
                            "next_opponent": "A Club",
                            "next_competition": "League"
                        }
                    }
                ],
                "envelope": {
                    "source": "fm27",
                    "event_type": "game.date",
                    "delivery": "batched",
                    "event_id": "fm27:b1:batched:6",
                    "occurred_at": 1796644806000i64,
                    "label": "game.date · 2 events"
                }
            })]
        );
        assert!(wait_for_hits(&hits, 3).await, "the poll after the page");
        assert_eq!(
            request_targets(&hits).await.last().unwrap(),
            "/events?since=11&max=200",
            "the cursor covers the dropped dates"
        );
        drop(client);
    }

    #[tokio::test]
    async fn a_full_page_fetches_the_next_page_without_waiting() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(0), 0, json!([]))),
            1 => {
                let events: Vec<Value> = (1..=200).map(commentary).collect();
                (200, page(Some("b1"), Some(1), 200, json!(events)))
            }
            _ => (
                200,
                page(
                    Some("b1"),
                    Some(1),
                    201,
                    json!([goal(201, "2026-12-07T12:00:08Z", "A Player")]),
                ),
            ),
        }))
        .await;
        let (_client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_signals(&notifications, 1).await,
            "the goal on page two"
        );
        let recorded = hits.lock().await.clone();
        assert!(recorded.len() >= 3, "three requests");
        assert_eq!(recorded[1].target, "/events?since=0&max=200");
        assert_eq!(recorded[2].target, "/events?since=200&max=200");
        assert!(
            recorded[2].at.duration_since(recorded[1].at) < Duration::from_millis(1800),
            "page two follows page one without the poll interval"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(params.len(), 1);
        assert_eq!(params[0]["envelope"]["event_id"], "fm27:b1:urgent:201");
    }

    #[tokio::test]
    async fn a_restart_reseeds_the_cursor_and_stays_silent() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(1), 5, seed_events())),
            1 => (200, page(Some("b2"), None, 99, json!([]))),
            _ => (
                200,
                page(
                    Some("b2"),
                    None,
                    100,
                    json!([goal(100, "2026-12-07T12:00:08Z", "A Player")]),
                ),
            ),
        }))
        .await;
        let (_client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_signals(&notifications, 1).await,
            "the event after restart"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(params.len(), 1);
        assert_eq!(params[0]["envelope"]["event_id"], "fm27:b2:urgent:100");
        assert_eq!(
            request_targets(&hits).await,
            vec![
                "/events?since=0&max=200",
                "/events?since=5&max=200",
                "/events?since=99&max=200"
            ]
        );
    }

    #[tokio::test]
    async fn a_failed_fetch_keeps_the_cursor_and_a_stale_page_does_not_loop() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(0), 0, json!([]))),
            1 => (500, r#"{"error":"boom"}"#.to_string()),
            2 => (
                200,
                page(
                    Some("b1"),
                    Some(6),
                    8,
                    json!([
                        commentary(6),
                        red_card(7, "2026-12-07T12:00:07Z"),
                        commentary(8)
                    ]),
                ),
            ),
            _ => (
                200,
                page(
                    Some("b1"),
                    Some(2),
                    8,
                    json!([red_card(2, "2026-12-07T12:00:02Z"), commentary(3)]),
                ),
            ),
        }))
        .await;
        let (_client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(wait_for_hits(&hits, 2).await, "the failing poll");
        assert!(wait_for_hits(&hits, 3).await, "the retry");
        let recorded = hits.lock().await.clone();
        assert_eq!(recorded[1].target, "/events?since=0&max=200");
        assert_eq!(recorded[2].target, "/events?since=0&max=200");
        assert!(
            recorded[2].at.duration_since(recorded[1].at) >= Duration::from_secs(5),
            "the retry waits out the backoff"
        );
        assert!(
            wait_for_signals(&notifications, 1).await,
            "the retained card"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(params.len(), 1);
        assert_eq!(params[0]["envelope"]["event_id"], "fm27:b1:urgent:7");
        assert!(wait_for_hits(&hits, 4).await, "the poll after the gap page");
        assert_eq!(request_targets(&hits).await[3], "/events?since=8&max=200");
        tokio::time::sleep(Duration::from_millis(1000)).await;
        assert_eq!(
            hits.lock().await.len(),
            4,
            "stale page should not trigger an immediate retry loop"
        );
        assert_eq!(
            notifications.lock().await.len(),
            1,
            "the stale red card is dropped"
        );
    }

    #[tokio::test]
    async fn a_malformed_event_is_skipped_and_the_next_event_still_signals() {
        let (url, hits) = scripted_bridge(Arc::new(|index, _| match index {
            0 => (200, page(Some("b1"), Some(1), 5, seed_events())),
            1 => (
                200,
                page(
                    Some("b1"),
                    Some(6),
                    7,
                    json!([
                        json!({"seq": 6}),
                        goal(7, "2026-12-07T12:00:07Z", "A Player")
                    ]),
                ),
            ),
            _ => (200, page(Some("b1"), Some(6), 7, json!([]))),
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(
            wait_for_signals(&notifications, 1).await,
            "the goal after the malformed event"
        );
        let params = signal_params(&notifications).await;
        assert_eq!(params.len(), 1);
        assert_eq!(params[0]["envelope"]["event_id"], "fm27:b1:urgent:7");
        assert!(wait_for_hits(&hits, 3).await, "the poll after the page");
        assert_eq!(
            request_targets(&hits).await.last().unwrap(),
            "/events?since=7&max=200",
            "the cursor advanced past the skipped event"
        );
        drop(client);
    }

    #[tokio::test]
    async fn a_bridge_without_boot_id_stops_the_watcher_and_keeps_the_tools() {
        let (url, hits) =
            scripted_bridge(Arc::new(|_, _| (200, page(None, Some(1), 0, json!([]))))).await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(wait_for_hits(&hits, 1).await, "the first poll");
        tokio::time::sleep(Duration::from_millis(2500)).await;
        assert_eq!(
            request_targets(&hits).await,
            vec!["/events?since=0&max=200"]
        );
        let result = call(&client, "fm27_events", json!({})).await;
        assert_eq!(answer(&result).1, Some(false));
        assert!(notifications.lock().await.is_empty());
    }

    #[tokio::test]
    async fn a_duplicate_initialized_keeps_one_watcher_that_stops_with_the_client() {
        let (url, hits) = scripted_bridge(Arc::new(|_, _| {
            (200, page(Some("b1"), Some(0), 1, json!([])))
        }))
        .await;
        let (client, notifications) = connect_signal_client(url, signals_extension(1)).await;
        assert!(wait_for_hits(&hits, 1).await, "the attach poll");
        client.notify_initialized().await.unwrap();
        assert!(wait_for_hits(&hits, 2).await, "the next poll");
        tokio::time::sleep(Duration::from_millis(100)).await;
        assert_eq!(hits.lock().await.len(), 2, "one watcher, not two");
        drop(client);
        tokio::time::sleep(Duration::from_millis(2500)).await;
        assert_eq!(hits.lock().await.len(), 2, "no poll after the client left");
        assert!(notifications.lock().await.is_empty());
    }
}
