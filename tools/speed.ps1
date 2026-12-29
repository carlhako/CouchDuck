# Measures how fast the game runs, in mouse mode but with the pixels of a headset: 60 ducks in every look, and then fast shooting
# into big flocks. Takes about a minute. -Shooting skips the looks and takes half of that. Needs the editor open.
# It is an estimate. The editor adds time, and Quest Link needs some of the graphics card too.
param([switch]$Shooting)
. "$PSScriptRoot\unity.ps1"
$Budget = 1000 / 90

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is already running in the editor'; exit 1 }

$file = Join-Path $OutDir 'speed.json'
Remove-Item $file -ErrorAction SilentlyContinue
$code = Get-Content (Join-Path $PSScriptRoot 'speed.cs') -Raw
if ($Shooting) { $code = $code.Replace('const bool EveryLook = true;', 'const bool EveryLook = false;') }
$script = Join-Path $OutDir 'speed_run.cs'
[IO.File]::WriteAllText($script, $code)

# The test needs finished guns, so it borrows the save of the mouse. The real one, save.json, is never touched.
# If an earlier run was cut off, the copy it left is the good one.
$saves = Join-Path $env:USERPROFILE 'AppData\LocalLow\CouchDuck\CouchDuck'
$kept = Join-Path $OutDir 'speed_save'
$names = 'save-mouse.json', 'save-mouse.json.backup'
function Restore-Save {
    foreach ($name in $names) {
        Remove-Item (Join-Path $saves $name) -ErrorAction SilentlyContinue
        if (Test-Path (Join-Path $kept $name)) { Copy-Item (Join-Path $kept $name) $saves -ErrorAction Stop }
    }
    Remove-Item $kept -Recurse
}
if (Test-Path $kept) { Restore-Save }
New-Item -ItemType Directory -Force $saves, $kept | Out-Null
foreach ($name in $names) { if (Test-Path (Join-Path $saves $name)) { Copy-Item (Join-Path $saves $name) $kept -ErrorAction Stop } }

try {
    $steps = foreach ($gun in 'shotgun', 'rifle') { foreach ($track in 'damage', 'magazine', 'ammo', 'handling') { @{ weapon = $gun; track = $track; steps = 3 } } }
    @{ version = 1; points = 0; passedLevels = @(); ownedItems = @('shotgun', 'rifle'); couch = @('', 'pistol', 'shotgun', 'rifle', '', '', '', '')
        upgrades = @($steps); specials = @('shotgun', 'rifle') } | ConvertTo-Json -Depth 4 | Set-Content (Join-Path $saves 'save-mouse.json') -Encoding ascii

    $since = (Invoke-Editor console get --tail 1).cursor
    Invoke-Editor editor invoke_menu --path 'CouchDuck/Play with mouse' | Out-Null
    Wait-PlayMode 'playing'
    Invoke-Editor editor set_auto_tick --enabled true --persist false | Out-Null
    Start-Sleep -Seconds 2
    $started = Invoke-Editor script eval --file $script
    if ("$($started | ConvertTo-Json -Depth 5)" -notmatch 'STARTED') { throw "the test did not start: $($started | ConvertTo-Json -Depth 5)" }
    $end = (Get-Date).AddSeconds(100)
    while (-not (Test-Path $file) -and (Get-Date) -lt $end) { Start-Sleep -Milliseconds 500 }
    $console = Invoke-Editor console get --level error --tail 5 --since $since
}
catch { "FAIL: $_"; $failed = $true }
finally {
    try { Invoke-Editor editor set_auto_tick --enabled false | Out-Null; Invoke-Editor editor.playmode stop | Out-Null; Wait-PlayMode 'stopped' } catch { "FAIL: could not stop the game: $_"; $failed = $true }
    # Only now, because the game saves until it has stopped.
    try { Restore-Save } catch { "FAIL: could not put the save of the mouse back, it is in ${kept}: $_"; $failed = $true }
}
$console.entries | ForEach-Object { "ERROR in game: $(("$($_.message)" -split "`n")[0])" }
if ($failed) { exit 1 }
if (-not (Test-Path $file)) { 'FAIL: the test never finished'; exit 1 }

"Milliseconds per frame, 90 fps allows $($Budget.ToString('0.0')). Average / 95% stay under / worst. Garbage is in KB per frame"
foreach ($run in (Get-Content $file -Raw | ConvertFrom-Json)) {
    "$($run.name) (at least $($run.fewestFlying) flying, $($run.averageInView) in view, $($run.frames) frames, $($run.shots) shots, $($run.kills) kills)"
    foreach ($part in 'frame', 'main', 'render', 'gpu', 'garbage') {
        $t = $run.$part
        if ($t) { "  {0,-14} {1,7} / {2,7} / {3,7}" -f $part, $t.average, $t.p95, $t.worst } else { "  {0,-14} not measured" -f $part }
    }
    foreach ($part in 'shot', 'animal shot', 'animal appears') {
        $t = $run.$part
        if ($t) { "  {0,-14} {1,7} / {2,7} / {3,7}  only the {4} frames with one" -f $part, $t.average, $t.p95, $t.worst, $t.count }
    }
    $run.slow | Select-Object -First 8 | ForEach-Object { "  slow at $_" }
    if (@($run.slow).Count -gt 8) { "  ...and $(@($run.slow).Count - 8) more slow frames" }
}
if ($console.entries) { exit 1 }
