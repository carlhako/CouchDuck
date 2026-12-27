# Imports changed files and regenerates the game scene from the editor scripts. Needs the editor open.
. "$PSScriptRoot\unity.ps1"

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is running, stop it first'; exit 1 }
$build = & unity recompile --project-path $Project --timeout 100 --no-banner --format json 2>$null | Out-String | ConvertFrom-Json
if (-not $build.success) {
    if ($build.data.errors) { 'FAIL: does not compile'; $build.data.errors | Select-Object -First 5 | ForEach-Object { "$($_.file):$($_.line) $($_.message)" } }
    else { 'FAIL: Unity did not answer, it may be waiting on a pop-up'; $build.errors | Select-Object -First 1 | ForEach-Object { $_.message } }
    exit 1
}
try { Invoke-Editor editor invoke_menu --path 'CouchDuck/Rebuild scene' | Out-Null } catch { "FAIL: $_"; exit 1 }
'REBUILT'
