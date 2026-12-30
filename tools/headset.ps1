# Puts the newest game in Builds/Headset, so it can be started from the menu of Quest Link without Unity. Needs the editor open.
# Link lists a game by where its exe is, so that folder must never move. Link adds it the first time it runs in the headset.
. "$PSScriptRoot\unity.ps1"

try { Build-Game 'Headset' } catch { "FAIL: $_"; exit 1 }

$exe = Join-Path $Project 'Builds\Headset\CouchDuck.exe'
$link = (Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\Oculus VR, LLC\Oculus' -ErrorAction SilentlyContinue).Base
$listed = $link -and (Get-ChildItem "$link\CoreData\Manifests\*CouchDuck.json" -ErrorAction SilentlyContinue |
    Where-Object { (Get-Content $_ -Raw | ConvertFrom-Json).launchFile -eq $exe })
if ($listed) { 'READY: start CouchDuck from the menu of Quest Link' }
else { "READY, but Quest Link does not know the game yet. Once: start Quest Link, then open $exe" }
