# Starts the game in the headset, opening Unity first if needed. Connect Quest Link first. Use -Stop to end it.
param([switch]$Stop)
. "$PSScriptRoot\unity.ps1"

function Stop-Game { Invoke-Editor editor.playmode stop | Out-Null; Wait-PlayMode 'stopped' }

if (-not (Test-EditorOpen)) {
    if ($Stop) { 'STOPPED (Unity is not open)'; exit 0 }
    'Opening Unity, this can take a minute...'
    & unity open $Project --until-ready --no-banner | Out-Null
    if (-not (Test-EditorOpen)) { 'FAIL: Unity did not open. Check its window for a message, then try again'; exit 1 }
}
if ($Stop) { Stop-Game; 'STOPPED'; exit 0 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') {
    if (Invoke-Editor script eval --code 'return UnityEngine.XR.Management.XRGeneralSettings.Instance.Manager.activeLoader != null;') { 'ALREADY PLAYING in VR. Put the headset on.'; exit 0 }
    # Left over from a start without a headset. It can only pick up VR by starting again.
    'Restarting the game, it was running without the headset...'
    Stop-Game
}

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
if ("$($rig.message)" -like '*VR rig*') { 'PLAYING in VR. Put the headset on.'; exit 0 }
Stop-Game
if ($rig) { 'FAIL: no headset answered. In the headset, open Quest Link and wait until you see the Link home or your desktop, then run this again'; exit 1 }
'FAIL: the game started but never picked a rig'; exit 1
