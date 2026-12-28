# Builds models from art/models with Blender: tools/model.ps1 mallard, or -All. Then run rebuild.ps1 to see it in the game.
param([string[]]$Name, [switch]$All)

$art = Join-Path (Split-Path $PSScriptRoot -Parent) 'art'
New-Item -ItemType Directory -Force (Join-Path $PSScriptRoot 'out') | Out-Null
$known = @(Get-ChildItem (Join-Path $art 'models') -Filter *.py | ForEach-Object BaseName)
if ($All) { $Name = $known }
if (-not $Name) { "FAIL: say which model, or -All. There are: $($known -join ', ')"; exit 1 }

# The newest one, whatever its version.
$blender = Get-ChildItem "$env:ProgramFiles\Blender Foundation\Blender *\blender.exe" -ErrorAction SilentlyContinue |
    Sort-Object { [version]($_.Directory.Name -replace '[^\d.]') } | Select-Object -Last 1
if (-not $blender) { 'FAIL: Blender is missing. Install it with: winget install BlenderFoundation.Blender'; exit 1 }

$failed = $false
foreach ($model in $Name) {
    if ($model -notin $known) { "FAIL: there is no art/models/$model.py. There are: $($known -join ', ')"; $failed = $true; continue }
    # Blender's warnings arrive as error objects in PowerShell 5.1. As text they are harmless.
    $log = & $blender.FullName --background --factory-startup --python-exit-code 1 --python "$art\make_model.py" -- $model 2>&1 | ForEach-Object { "$_" }
    $code = $LASTEXITCODE
    $made = @($log | Where-Object { $_ -match '^(MADE|PICTURE) ' })
    if ($code -eq 0 -and $made.Count -eq 2) { $made; continue }
    $failed = $true
    "FAIL: $model"
    # The last lines of a Python error say where and what.
    $log | Where-Object { $_.Trim() -and $_ -notmatch '^Blender ' } | Select-Object -Last 5
}
if ($failed) { exit 1 }
