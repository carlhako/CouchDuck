# Measures how fast the game runs with 60 ducks in the air, in every look, in mouse mode but with the pixels of a headset. Needs the editor open.
# It is an estimate. The editor adds time, and Quest Link needs some of the graphics card too.
. "$PSScriptRoot\unity.ps1"
$Budget = 1000 / 90

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is already running in the editor'; exit 1 }

$file = Join-Path $OutDir 'speed.json'
Remove-Item $file -ErrorAction SilentlyContinue
try {
    $since = (Invoke-Editor console get --tail 1).cursor
    Invoke-Editor editor invoke_menu --path 'CouchDuck/Play with mouse' | Out-Null
    Wait-PlayMode 'playing'
    Invoke-Editor editor set_auto_tick --enabled true --persist false | Out-Null
    Start-Sleep -Seconds 2
    $started = Invoke-Editor script eval --file (Join-Path $PSScriptRoot 'speed.cs')
    if ("$($started | ConvertTo-Json -Depth 5)" -notmatch 'STARTED') { throw "the test did not start: $($started | ConvertTo-Json -Depth 5)" }
    $end = (Get-Date).AddSeconds(100)
    while (-not (Test-Path $file) -and (Get-Date) -lt $end) { Start-Sleep -Milliseconds 500 }
    $console = Invoke-Editor console get --level error --tail 5 --since $since
}
catch { "FAIL: $_"; $failed = $true }
finally {
    try { Invoke-Editor editor set_auto_tick --enabled false | Out-Null; Invoke-Editor editor.playmode stop | Out-Null; Wait-PlayMode 'stopped' } catch { "FAIL: could not stop the game: $_"; $failed = $true }
}
$console.entries | ForEach-Object { "ERROR in game: $(("$($_.message)" -split "`n")[0])" }
if ($failed) { exit 1 }
if (-not (Test-Path $file)) { 'FAIL: the test never finished'; exit 1 }

"Milliseconds per frame, 90 fps allows $($Budget.ToString('0.0')). Average / 95% stay under / worst"
foreach ($run in (Get-Content $file -Raw | ConvertFrom-Json)) {
    "$($run.look), $($run.ducks) ducks ($($run.fewestFlying) flying, $($run.averageInView) in view, $($run.frames) frames)"
    foreach ($part in 'frame', 'main', 'render', 'gpu') {
        $t = $run.$part
        if ($t) { "  {0,-7} {1,6} / {2,6} / {3,6}" -f $part, $t.average, $t.p95, $t.worst } else { "  {0,-7} not measured" -f $part }
    }
    $run.slow | ForEach-Object { "  slow at $_" }
}
if ($console.entries) { exit 1 }
