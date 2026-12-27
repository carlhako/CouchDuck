# Starts the game in the headset. Connect Quest Link first. Use -Stop to end it.
param([switch]$Stop)
. "$PSScriptRoot\unity.ps1"

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ($Stop) { Invoke-Editor editor.playmode stop | Out-Null; Wait-PlayMode 'stopped'; 'STOPPED'; exit 0 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is already running. Stop it with -Stop'; exit 1 }

$since = (Invoke-Editor console get --tail 1).cursor
Invoke-Editor editor invoke_menu --path 'CouchDuck/Play in VR' | Out-Null
Wait-PlayMode 'playing'

# GameBoot logs which rig it picked once the headset has answered or not.
$end = (Get-Date).AddSeconds(30)
while ((Get-Date) -lt $end) {
    $rig = (Invoke-Editor console get --tail 50 --since $since).entries | Where-Object { $_.message -match '^CouchDuck: (VR|mouse) rig' }
    if ($rig) { break }
    Start-Sleep -Milliseconds 500
}
if ("$($rig.message)" -like '*VR rig*') { 'PLAYING in the headset'; exit 0 }
if ($rig) { 'PLAYING with the mouse: no headset answered. Start Quest Link, then stop and play again'; exit 1 }
'FAIL: the game started but never picked a rig'; exit 1
