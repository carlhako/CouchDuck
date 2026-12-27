# Compiles and runs every test. Prints PASS, or the first few errors only.
# Uses the open editor if there is one, otherwise starts Unity in the background.
param([int]$MaxErrors = 5)
. "$PSScriptRoot\unity.ps1"

function Stop-WithErrors($Title, $Lines) {
    "FAIL: $Title"
    $Lines | Select-Object -First $MaxErrors
    if (@($Lines).Count -gt $MaxErrors) { "...and $(@($Lines).Count - $MaxErrors) more" }
    exit 1
}
function Get-FirstLine($Text) { ("$Text".Trim() -split "`r?`n")[0] }

if (Test-EditorOpen) {
    if ((Invoke-Editor editor status).playMode -ne 'stopped') { Stop-WithErrors 'the game is running, stop it first' @() }
    $build = & unity recompile --project-path $Project --timeout 100 --no-banner --format json 2>$null | Out-String | ConvertFrom-Json
    if ($build.data.errors) {
        Stop-WithErrors 'does not compile' @($build.data.errors | ForEach-Object { "$($_.file):$($_.line) $($_.message)" })
    }
    if (-not $build.success) { Stop-WithErrors 'could not compile' @($build.errors | ForEach-Object { $_.message }) }

    try { $tests = @(Invoke-Editor test run --mode editor --filter CouchDuck.Tests --filter-type Assembly --timeout 100 | ForEach-Object { $_ }) }
    catch {
        if ("$_" -notmatch '(?s)Tests Failed: ([^\r\n:]+):[^\n]*\n(.*)') { Stop-WithErrors 'tests did not run' @("$_") }
        $title = $Matches[1]
        Stop-WithErrors $title @($Matches[2] -split "`r?`n" | Where-Object { $_.Trim() -and $_ -notmatch '^\s+at ' })
    }
    $bad = @($tests | Where-Object { $_.status -ne 'Passed' } | ForEach-Object { "$($_.fullName): $(Get-FirstLine $_.message)" })
    $count = $tests.Count
}
else {
    $report = Join-Path $OutDir 'tests.xml'
    Remove-Item $report -ErrorAction SilentlyContinue
    $log = & unity test $Project --mode EditMode --output $report --no-banner 2>$null
    if (-not (Test-Path $report)) {
        $errors = @($log | Select-String 'error CS\d+' | ForEach-Object { $_.Line.Trim() } | Select-Object -Unique)
        if (-not $errors) { $errors = @($log | Select-Object -Last $MaxErrors) }
        Stop-WithErrors 'Unity produced no test report' $errors
    }
    $cases = @(([xml](Get-Content $report -Raw)).SelectNodes('//test-case'))
    $bad = @($cases | Where-Object { $_.result -ne 'Passed' } | ForEach-Object { "$($_.fullname): $(Get-FirstLine $_.failure.message.InnerText)" })
    $count = $cases.Count
}

if ($bad) { Stop-WithErrors "$($bad.Count) of $count tests" $bad }
if ($count -eq 0) { Stop-WithErrors 'no tests were found' @() }
"PASS ($count tests)"
