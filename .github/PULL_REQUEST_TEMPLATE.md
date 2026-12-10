<!-- Title in English, conventional-commit format (becomes the squash-merge subject), with `!` for a breaking change. e.g. "feat: GET /match/state reads the scoreboard" -->

## Summary
<!-- What and why. Lead with the smallest picture that shows the change: a call tree, a file tree, or a diff sketch. For every new constant, threshold, or special-cased status, add a line: why this value / branch and not the alternative. For a breaking change, name what was removed and what replaces it. -->

## Related issues
<!-- `Closes #N` or `Part of #N`, on its own line -->

## Related decisions
<!-- The decision issues this change implements or relies on: #N -->

## Runtime evidence
<!-- Unit tests are not runtime verification. For any behavioral change, paste
     the `curl` output from the bridge routes and the BepInEx `LogOutput.log`, naming the platform (macOS arm64 / Windows x64),
     proving the behavior, before and after. Write "N/A: no runtime behavior
     change" only when the diff is non-runtime (docs, config, tooling). -->

## Merge danger
<!-- Door: one-way (hard to undo: a route, a JSON field, an event name, a config key or the port is renamed or removed) or two-way (a revert undoes it).
     Blast radius: what a defect breaks, in one line. -->

## Checklist
- [ ] New or changed behavior ships a test in this PR, committed failing first as its own `test:` commit (game-only code: Runtime evidence instead)
- [ ] Runtime evidence attached above, or N/A justified
- [ ] No unverified assumptions: upstream docs and the running behavior checked first
- [ ] A breaking change carries `!` in the title and the `breaking` label
- [ ] Every new or changed Harmony patch target prints `1` in `tools/addrdump`
- [ ] No patched method takes or returns a by-value struct, and no class is injected (arm64 macOS)
- [ ] Ran on macOS arm64 and Windows x64, or the platform not run is named
