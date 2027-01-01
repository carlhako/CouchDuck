# A bot plays every level by the real rules, without the graphics, and this prints one line per level and how long the guns take to earn.
# -Level nightmare shows how hard the nightmares are with everything, and -Level nightmare-new what a new player earns in them.
# -Level storm-3 plays just that one and shows every wave. -Games is how often it plays. Needs the editor open and the game stopped.
# It aims about like the owner. After a lost try a new player takes another gun first, the others always start with their pistols.
# Trust it to compare levels, not to say how one feels. It is too good at bosses, because it never misses the right moment.
param([string]$Level = '', [int]$Games = 20)
. "$PSScriptRoot\unity.ps1"

if (-not (Test-EditorOpen)) { "FAIL: open the project first with: unity open `"$Project`""; exit 1 }
if ((Invoke-Editor editor status).playMode -ne 'stopped') { 'FAIL: the game is running, stop it first'; exit 1 }
# So it plays with the newest numbers and code.
$build = & unity recompile --project-path $Project --timeout 100 --no-banner --format json 2>$null | Out-String | ConvertFrom-Json
if (-not $build.success -or $build.data.errors) { 'FAIL: does not compile, run tools/check.ps1'; exit 1 }

$script = Join-Path $OutDir 'balance_run.cs'
[IO.File]::WriteAllText($script, (Get-Content (Join-Path $PSScriptRoot 'balance.cs') -Raw).Replace('LEVEL', $Level).Replace('GAMES', "$Games"))
$raw = & unity command script run --file $script --entry RunBalance.Run --timeout 240 --project-path $Project --no-banner --result-only 2>$null | Out-String
try { $report = ($raw | ConvertFrom-Json).result } catch { $report = $null }
if (-not $report) { "FAIL: the bot did not finish"; ($raw.Trim() -split "`r?`n") | Select-Object -First 8; exit 1 }
$report
