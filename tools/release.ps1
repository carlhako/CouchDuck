# Builds the game for people without Unity and zips it with the instructions in docs/BETA.txt. Needs the editor open.
# The zip lands in Builds/, which is not in git. The version comes from ProjectSetup. Run check.ps1 first.
. "$PSScriptRoot\unity.ps1"

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is running, stop it first'; exit 1 }

$version = (Invoke-Editor settings.player get).values.'bundle-version'
$name = "CouchDuck-$version"
$folder = Join-Path $Project "Builds\$name"
$zip = "$folder.zip"
# Only ever this version's own output, so no file of an older build ends up in the zip.
Remove-Item $folder, $zip -Recurse -Force -ErrorAction SilentlyContinue

try {
    # Naming the options makes this a normal build, not a development one, whatever the editor is set to.
    $id = (Invoke-Editor build run --target StandaloneWindows64 --output-path "Builds/$name/CouchDuck.exe" --options '[\"DetailedBuildReport\"]' --confirm true).buildId
    if (-not $id) { throw 'Unity did not start the build' }
    $end = (Get-Date).AddMinutes(30)
    do {
        if ((Get-Date) -gt $end) { throw 'the build took longer than 30 minutes' }
        Start-Sleep -Seconds 2
        # Unity does not answer while it is busy building.
        try { $build = Invoke-Editor build status --id $id } catch { $build = $null }
    } until ($build.status -in 'completed', 'refused', 'superseded')
}
catch { "FAIL: $_"; exit 1 }
if ($build.status -ne 'completed' -or $build.failed -or -not (Test-Path "$folder\CouchDuck.exe")) {
    "FAIL: the build did not work ($($build.status), $($build.result))"
    $build.errors | Select-Object -First 5
    exit 1
}

# Unity says itself that these are not for players.
Get-ChildItem $folder -Directory | Where-Object { $_.Name -match 'DoNotShip|BackUpThisFolder' } | Remove-Item -Recurse -Force
Copy-Item (Join-Path $Project 'LICENSE') "$folder\LICENSE.txt"
Copy-Item (Join-Path $Project 'CREDITS.md') "$folder\CREDITS.txt"
(Get-Content (Join-Path $Project 'docs\BETA.txt')) -replace '\{version\}', $version | Set-Content "$folder\READ ME FIRST.txt" -Encoding utf8

Compress-Archive -Path $folder -DestinationPath $zip
"BUILT $zip ($([math]::Round((Get-Item $zip).Length / 1MB)) MB)"
