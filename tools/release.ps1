# Builds the game for people without Unity and zips it with the instructions in docs/BETA.txt. Needs the editor open.
# The zip lands in Builds/, which is not in git. The version comes from ProjectSetup. Run check.ps1 first.
. "$PSScriptRoot\unity.ps1"

try {
    $version = (Invoke-Editor settings.player get).values.'bundle-version'
    $name = "CouchDuck-$version"
    $folder = Join-Path $Project "Builds\$name"
    $zip = "$folder.zip"
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
    Build-Game $name
}
catch { "FAIL: $_"; exit 1 }

Copy-Item (Join-Path $Project 'LICENSE') "$folder\LICENSE.txt"
Copy-Item (Join-Path $Project 'CREDITS.md') "$folder\CREDITS.txt"
(Get-Content (Join-Path $Project 'docs\BETA.txt')) -replace '\{version\}', $version | Set-Content "$folder\READ ME FIRST.txt" -Encoding utf8

Compress-Archive -Path $folder -DestinationPath $zip
"BUILT $zip ($([math]::Round((Get-Item $zip).Length / 1MB)) MB)"
