#!/bin/bash
# Steam launch option: "<repo>/setup/launch.sh" %command%, which re-signs fm.app after an update, then starts the game.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"

fail() {
  osascript -e 'on run argv' -e 'display alert "FM27 Bridge" message (item 1 of argv)' -e 'end run' "$1" >/dev/null 2>&1 || true
  exit 1
}

# Steam passes the bundle or the executable inside it, relative or absolute.
case "${1:-}" in
  *.app/Contents/MacOS/*) app="${1%%/Contents/MacOS/*}" ;;
  *.app|*.app/) app="${1%/}" ;;
  *) fail "The launch option must pass the game inside fm.app; see README macOS setup" ;;
esac
case "$app" in
  /*) ;;
  *) app="$PWD/$app" ;;
esac
game="$(dirname "$app")"

if ! want="$(plutil -convert xml1 -o - "$here/fm27-new-entitlements.plist")"; then
  fail "Cannot read setup/fm27-new-entitlements.plist; see README macOS setup"
fi
have="$(/usr/bin/codesign -d --entitlements - --xml "$app" 2>/dev/null | plutil -convert xml1 -o - - 2>/dev/null || true)"
if [ "$want" != "$have" ]; then
  if ! out="$("$here/resign.sh" "$app" 2>&1)"; then
    fail "${out:-FM27 re-sign failed}; see README macOS setup"
  fi
fi

exec "$game/run_bepinex.sh" "$@"
