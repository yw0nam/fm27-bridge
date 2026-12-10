#!/bin/bash
# Re-sign fm.app ad hoc with the entitlements BepInEx needs (JIT for CoreCLR, code patching for Dobby).
# The process that runs it needs System Settings > Privacy & Security > App Management.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
app="${1:-$HOME/Library/Application Support/Steam/steamapps/common/Football Manager 27/fm.app}"
app="${app%/}"
app="$(cd "$(dirname "$app")" && pwd)/$(basename "$app")"
# comm= holds the executable path, not the launch arguments.
# shellcheck disable=SC2009
if ps -axo comm= | grep -F -- "$app/Contents/MacOS/" >/dev/null; then echo "Quit FM27 from the game menu first." >&2; exit 1; fi
codesign --force --options runtime --sign - --entitlements "$here/fm27-new-entitlements.plist" "$app"
codesign -d --entitlements - "$app" 2>/dev/null | grep -c "\[Key\]" | xargs echo "entitlement keys:"
