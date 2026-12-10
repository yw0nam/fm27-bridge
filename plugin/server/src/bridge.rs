//! The HTTP GET to the bridge: one client, query building, error mapping.

use serde_json::Value;

#[derive(Clone)]
pub struct Bridge {
    /// The one client of the process: no proxy, no redirects.
    http: reqwest::Client,
    /// `http://127.0.0.1:<port>`.
    base_url: String,
}

impl Bridge {
    pub fn new(base_url: String) -> Self {
        let http = reqwest::Client::builder()
            .redirect(reqwest::redirect::Policy::none())
            .no_proxy()
            .build()
            .expect("the client options are constants");
        Self { http, base_url }
    }

    /// GETs one bridge route and maps every failure to the tool's error text.
    pub async fn get(&self, route: &str, params: &[(&str, String)]) -> Result<String, String> {
        let request = self
            .http
            .get(format!("{}{}", self.base_url, route))
            .query(params)
            .build()
            .map_err(|e| format!("bridge request failed: {e}"))?;
        let response = match self.http.execute(request).await {
            Ok(response) => response,
            Err(e) if e.is_connect() => {
                return Err(format!(
                    "FM27 bridge not reachable at {}: is FM27 running with the Fm27Bridge BepInEx plugin?",
                    self.base_url
                ));
            }
            Err(e) => return Err(format!("bridge request failed: {e}")),
        };
        let status = response.status().as_u16();
        let body = response
            .text()
            .await
            .map_err(|e| format!("bridge request failed: {e}"))?;
        if !(200..300).contains(&status) {
            return Err(format!("bridge returned {status}: {body}"));
        }
        let value: Value = serde_json::from_str(&body).map_err(|_| {
            let head: String = body.chars().take(200).collect();
            format!("bridge returned invalid JSON: {head}")
        })?;
        if let Some(error) = value.get("error").and_then(Value::as_str) {
            return Err(format!("bridge error: {error}"));
        }
        Ok(body)
    }
}

/// The bridge's base URL: `port` when it names a port in 1..=65535, else the 8790 default.
pub fn base_url(port: Option<&str>) -> String {
    let port = port
        .and_then(|p| p.parse::<u16>().ok())
        .filter(|p| *p > 0)
        .unwrap_or(8790);
    format!("http://127.0.0.1:{port}")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn base_url_maps_the_port_or_falls_back_to_the_default() {
        let cases = [
            (None, "http://127.0.0.1:8790"),
            (Some("8791"), "http://127.0.0.1:8791"),
            (Some("0"), "http://127.0.0.1:8790"),
            (Some("abc"), "http://127.0.0.1:8790"),
            (Some("70000"), "http://127.0.0.1:8790"),
        ];
        for (port, url) in cases {
            assert_eq!(base_url(port), url);
        }
    }
}
