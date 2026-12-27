# Shared helpers for the other scripts. Dot-source this, do not run it.
$Project = Split-Path $PSScriptRoot -Parent
$OutDir = Join-Path $PSScriptRoot 'out'
New-Item -ItemType Directory -Force $OutDir | Out-Null

# Runs one command in the open editor and returns its result as an object.
function Invoke-Editor {
    $raw = & unity command @args --project-path $Project --no-banner --result-only 2>$null | Out-String
    if ($LASTEXITCODE -ne 0 -and -not $raw.Trim()) { throw "Unity command failed: $args" }
    try { $result = $raw | ConvertFrom-Json } catch { throw "Unity command failed: $args`n$($raw.Trim())" }
    # A failed command comes back as an envelope with an error list instead of its usual result.
    if ($result -isnot [array] -and $result.success -eq $false -and $result.errors) { throw $result.errors[0].message }
    $result
}

function Test-EditorOpen {
    try { (Invoke-Editor editor status).status -in 'ready', 'playing', 'paused' } catch { $false }
}

# Waits until the editor's play mode is 'playing' or 'stopped'.
function Wait-PlayMode($Wanted, $Seconds = 30) {
    $end = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $end) {
        try { if ((Invoke-Editor editor status).playMode -eq $Wanted) { return } } catch { }
        Start-Sleep -Milliseconds 500
    }
    throw "Unity did not reach play mode '$Wanted' within $Seconds seconds"
}
