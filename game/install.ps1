# Build Fm27Bridge and copy it into BepInEx/plugins (Windows). Refuses while FM27 runs (never kill the game).
# Usage: powershell -ExecutionPolicy Bypass -File game/install.ps1 [-GameDir "<FM27 folder>"]
param([string]$GameDir)
$ErrorActionPreference = 'Stop'

if (-not $GameDir) {
    # Find the FM27 folder in any Steam library listed in libraryfolders.vdf.
    $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -Name SteamPath).SteamPath
    $libs = Select-String -Path "$steam/steamapps/libraryfolders.vdf" -Pattern '"path"\s+"([^"]+)"' |
        ForEach-Object { $_.Matches[0].Groups[1].Value -replace '\\\\', '\' }
    $GameDir = $libs | ForEach-Object { Join-Path $_ 'steamapps\common\Football Manager 27' } |
        Where-Object { Test-Path (Join-Path $_ 'fm.exe') } | Select-Object -First 1
    if (-not $GameDir) { throw 'FM27 not found in any Steam library; pass -GameDir.' }
}
$bepinex = Join-Path $GameDir 'BepInEx'
if (-not (Test-Path (Join-Path $bepinex 'interop'))) { throw "No $bepinex\interop: install BepInEx and launch FM27 once from Steam first." }
if (Get-Process fm -ErrorAction SilentlyContinue) { throw 'Quit FM27 from the game menu first.' }

dotnet build "$PSScriptRoot/Fm27Bridge.csproj" -c Release "-p:BepInExDir=$bepinex"
if ($LASTEXITCODE -ne 0) { throw 'build failed' }
Copy-Item "$PSScriptRoot/bin/Release/net6.0/Fm27Bridge.dll" (Join-Path $bepinex 'plugins') -Force
Write-Host "installed: $bepinex\plugins\Fm27Bridge.dll. Launch FM27 from Steam."
