# Runs the game in mouse mode, saves one screenshot, stops the game. Needs the editor open.
param([string]$Out = 'shot.png', [double]$After = 1.5, [int]$Width = 1280, [int]$Height = 720)
. "$PSScriptRoot\unity.ps1"

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is already running in the editor'; exit 1 }

$file = Join-Path $OutDir $Out
Remove-Item $file -ErrorAction SilentlyContinue
try {
    $since = (Invoke-Editor console get --tail 1).cursor
    Invoke-Editor editor invoke_menu --path 'CouchDuck/Play with mouse' | Out-Null
    Wait-PlayMode 'playing'
    Invoke-Editor editor set_auto_tick --enabled true --persist false | Out-Null
    Start-Sleep -Milliseconds ([int]($After * 1000))
    Invoke-Editor capture game_view --width $Width --height $Height --output-path $file | Out-Null
    $console = Invoke-Editor console get --level error --tail 5 --since $since
}
catch { "FAIL: $_"; $failed = $true }
finally {
    try { Invoke-Editor editor set_auto_tick --enabled false | Out-Null; Invoke-Editor editor.playmode stop | Out-Null; Wait-PlayMode 'stopped' } catch { "FAIL: could not stop the game: $_"; $failed = $true }
}
if ($failed) { exit 1 }
if (-not (Test-Path $file)) { 'FAIL: no screenshot was saved'; exit 1 }
$console.entries | ForEach-Object { "ERROR in game: $(("$($_.message)" -split "`n")[0])" }
"SAVED $file"
if ($console.entries) { exit 1 }
