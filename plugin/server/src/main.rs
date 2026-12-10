mod bridge;
mod server;
mod tools;
mod watch;

use rmcp::ServiceExt;
#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let service = server::Fm27Server::new(
        bridge::base_url(std::env::var("FM27_BRIDGE_PORT").ok().as_deref()),
        tools::DEADLINE,
    )
    .serve(rmcp::transport::stdio())
    .await?;
    service.waiting().await?;
    Ok(())
}
