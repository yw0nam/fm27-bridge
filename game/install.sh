#!/bin/bash
# Build Fm27Bridge and copy it into BepInEx/plugins. Refuses while FM27 runs (never kill the game).
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
plugins="$HOME/Library/Application Support/Steam/steamapps/common/Football Manager 27/BepInEx/plugins"
if pgrep -f "fm.app/Contents/MacOS" >/dev/null; then echo "Quit FM27 from the game menu first." >&2; exit 1; fi
dotnet build "$here/Fm27Bridge.csproj" -c Release
cp "$here/bin/Release/net6.0/Fm27Bridge.dll" "$plugins/"
echo "installed: $plugins/Fm27Bridge.dll. Launch FM27 from Steam."
