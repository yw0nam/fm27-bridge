# Contributing to FM27 Bridge

This is the single contributor guide. [`AGENTS.md`](AGENTS.md) carries the project orientation, the engineering principles and the on-demand docs index.

## Workflow

- All work lands through a PR from a worktree. `main` takes no direct commits. From the main checkout:

  ```bash
  git worktree add ../fm27-bridge-wt/<name> -b <branch> main
  ```

- New or changed behaviour ships its test in the same PR. Commit the failing test first as its own `test:` commit, then the implementation (`feat:` or `fix:`), then any `refactor:`. Code that runs only inside FM27 (a Harmony patch, a binding read) is verified by Runtime evidence in place of a test. [`docs/agent-guide/testing.md`](docs/agent-guide/testing.md) holds the test rules.
- Write issues, issue comments, PR titles and PR bodies in English. Chat in any language.
- Verify observable behaviour yourself (the `curl` output from the bridge routes and the BepInEx `LogOutput.log`, naming the platform it ran on) and paste the output in the PR's Runtime evidence section. Ask the user only for what requires them: quitting and launching FM27, and playing a match.

## Code rules

- Comments are one line, in the present tense, and state only what the code cannot say itself. A numeric constant's comment may name the measurement it came from. Decision history, spec citations and issue numbers belong in the issue and the PR body.
- Docs state the current system declaratively and match the code. Change narrative, PR or issue numbers as prose, dated changelogs and future or unbuilt work belong in the tracker.

## Breaking changes

The contracts are the HTTP routes and their JSON fields, the event names (`match.*`, `inbox.*`, `game.*`) and their fields, the BepInEx config keys (`Server.Port`, `Explore.*`), the MCP tool names and their arguments (`fm27_state`, `fm27_events`, `fm27_query`), `FM27_BRIDGE_PORT`, and the default port 8790. `main` moves; releases are the stable surface.

A PR that drops or replaces a contract deletes the old path outright: no compat layer, fallback, warning or migration. The PR:

- marks its title with `!` (`feat!:`, `fix!:`) and carries the `breaking` label;
- names in its body what was removed and what replaces it;
- updates every doc that describes the path, in the same PR.

Internal modules, names and file layout change freely.

## Review checklist

A review checks every diff against the rules in `AGENTS.md`, the rules above, and these traps:

- Value completeness. A diff that adds a field, a status, an event name or an enum value reaches every consumer of that value. A value one switch, allowlist or fallback leaves unhandled is a blocker.
- Outside input is untrusted. Input from users, the network or another process reaches the core only after a shape and vocabulary check. An unknown value takes a defined fallback.
- Races. Async, poll and teardown code is checked at the entry and the exit of every state: a poll that fires after shutdown, a waiter that never settles, a worker that writes after release.
- One source for the contract. Every consumer reads the one definition of a contract.
- No hardcoding. Endpoints, credentials, models and paths come from the BepInEx config (`Config.Bind` in `game/Plugin.cs`), the `BepInExDir` build property, or `FM27_BRIDGE_PORT` for the plugin.
- Patch targets. Every new or changed Harmony patch target prints `1` in `tools/addrdump`; a folded address runs the patch for every method that shares it.
- arm64 macOS. A patched method takes and returns only reference types, enums and primitives (no by-value struct), and the plugin injects no class; main-thread work runs in the `GameInputManager.Update()` postfix.
- Both platforms. A change works the same on macOS arm64 and Windows x64; the PR names any platform it did not run on.
- The game process. Nothing kills FM27 or starts `run_bepinex.sh` directly; the user quits from the game menu and launches from Steam, whose launch option runs it through `setup/launch.sh`.

## Finding your way

To learn why code is the way it is, start with `git blame <file>`. When blame lands on a move or refactor commit, find where the token first appeared:

```bash
git log -S'<token>' --reverse
```

## Reporting issues

Open an issue with the matching template in `.github/ISSUE_TEMPLATE/`: bug, feature / task, spike or decision.

## Commits and PRs

- The `pr-title` CI job checks the conventional type and an ASCII subject, and fails a PR body with a line starting with `Co-Authored-By:` or `Generated with`.
- Use conventional commits: `feat:`, `fix:`, `docs:`, `style:`, `refactor:`, `perf:`, `test:`, `build:`, `ci:`, `chore:`, `revert:`. The PR title is the squash-merge subject and uses the same format.
- Fill the [PR template](.github/PULL_REQUEST_TEMPLATE.md): Summary (with a why-this-value line for every new constant, threshold or special-cased status), related issues, related decisions, Runtime evidence, Merge danger and the checklist.

## Before you open a PR

CI cannot build the game plugin: the build needs the game's `BepInEx/interop` DLLs. Run the build locally, and the MCP server's tests and lints:

```bash
dotnet build game/Fm27Bridge.csproj -c Release                                       # macOS
dotnet build game/Fm27Bridge.csproj -c Release -p:BepInExDir="<game dir>\BepInEx"    # Windows
cargo test --locked --manifest-path plugin/server/Cargo.toml                          # CI runs this one
cargo clippy --locked --manifest-path plugin/server/Cargo.toml --all-targets -- -D warnings
```

The logic that runs without the game has xunit tests (CI runs them):

```bash
dotnet test tests/Fm27Bridge.Tests
```

## Release

A `v<version>` tag publishes the plugin as `fm27-<version>-darwin-arm64.zip`, `fm27-<version>-windows-x64.zip` and `checksums.txt` ([`.github/workflows/release.yml`](.github/workflows/release.yml)). Bump `plugin/.claude-plugin/plugin.json` `.version` and `plugin/server/Cargo.toml` (`Cargo.lock` with it) in one PR, push the tag on that PR's head commit, and wait for the release before merging: YUI reads the version from the default branch and then fetches that release.
