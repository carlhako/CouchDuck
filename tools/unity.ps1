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

# Builds the game for Windows into Builds/<Name>, replacing what was there. Needs the editor open and the game stopped.
function Build-Game($Name) {
    if (-not (Test-EditorOpen)) { throw "open the project first with: unity open `"$Project`"" }
    if ((Invoke-Editor editor status).playMode -ne 'stopped') { throw 'the game is running, stop it first' }
    $folder = Join-Path $Project "Builds\$Name"
    if (Get-Process CouchDuck -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$folder\*" }) { throw 'the built game is running, close it first' }
    if (Test-Path $folder) { Remove-Item $folder -Recurse -Force -ErrorAction Stop }

    # Building makes Unity rewrite some project settings. Those that had no changes before are put back afterwards.
    # Never do that with Assets/CouchDuck/Settings: a build made with the old files there shows a black picture.
    $settings = 'ProjectSettings'
    $changed = @(git -C $Project diff HEAD --name-only -- $settings)
    try { Start-Build $Name $folder }
    finally {
        $byBuild = @(git -C $Project diff HEAD --name-only -- $settings | Where-Object { $_ -notin $changed })
        if ($byBuild) { git -C $Project restore -- $byBuild }
    }

    # Unity says itself that these are not for players.
    Get-ChildItem $folder -Directory | Where-Object { $_.Name -match 'DoNotShip|BackUpThisFolder' } | Remove-Item -Recurse -Force
    Test-Build "$folder\CouchDuck.exe" 'dawn-5' 2 'blimp'
    Test-Build "$folder\CouchDuck.exe" 'sunset-5' 2 'flock'
    Test-Build "$folder\CouchDuck.exe" 'storm-5' 2 'goose'
}

# Only for Build-Game: plays the built game with the mouse for a few seconds, starting at a boss. Some mistakes only show outside the editor.
function Test-Build($Exe, $Level, $Wave, $Boss) {
    $log = Join-Path $OutDir "build_$Boss.log"
    $tv = Join-Path $OutDir "tv_$Boss.png"
    Set-Content $log ''
    Remove-Item $tv -ErrorAction SilentlyContinue
    $game = Start-Process $Exe -ArgumentList "-mouse -level $Level -wave $Wave -tvPicture `"$tv`" -logFile `"$log`"" -PassThru
    try {
        $end = (Get-Date).AddSeconds(30)
        do {
            Start-Sleep -Milliseconds 500
            $started = Select-String $log -Pattern "^CouchDuck: boss $Boss is up" -Quiet
        } until ($started -or $game.HasExited -or (Get-Date) -gt $end)
        # Time to draw some pictures.
        Start-Sleep -Seconds 4
        if ($game.HasExited) { throw "the built game closed by itself, see $log" }
        if (-not $started) { throw "the boss did not come up in the built game, see $log" }
    }
    finally {
        if (-not $game.HasExited) {
            [void]$game.CloseMainWindow()
            if (-not $game.WaitForExit(8000)) { Stop-Process -Id $game.Id -Force }
        }
    }
    # OpenXR reports a missing headset as an exception too, on lines that start with [XR].
    $errors = @(Select-String $log -Pattern '^\w*(Exception|Error): ')
    if ($errors) { throw "the built game has $($errors.Count) errors, see $log. The first: $($errors[0].Line)" }
    Test-Tv $tv (Join-Path $PSScriptRoot "tv\$Boss.png")
}

# Only for Test-Build: compares what was on the TV with a picture where all letters are right. Once every second letter was missing, and the log knew nothing.
# After changing the looks of the TV or the name of a boss level: look at the new picture, and if it is right copy it over the old one.
function Test-Tv($Picture, $Good) {
    if (-not (Test-Path $Picture)) { throw 'the built game saved no picture of its TV' }
    if (-not (Test-Path $Good)) { throw "there is no $Good to compare with $Picture" }
    if (-not ('TvCompare' -as [type])) {
        Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System; using System.Drawing;
public static class TvCompare {
    // The red dot shows where the mouse points, so it can be anywhere.
    const int DotSize = 40;
    public static int DifferentPixels(string one, string other) {
        using (var a = new Bitmap(one)) using (var b = new Bitmap(other)) {
            if (a.Size != b.Size) return int.MaxValue;
            Point dotA = Dot(a), dotB = Dot(b);
            var count = 0;
            for (var y = 0; y < a.Height; y++) for (var x = 0; x < a.Width; x++)
                if (Math.Abs(a.GetPixel(x, y).G - b.GetPixel(x, y).G) > 80 && !Near(dotA, x, y) && !Near(dotB, x, y)) count++;
            return count;
        }
    }
    static bool Near(Point dot, int x, int y) { return Math.Abs(dot.X - x) < DotSize && Math.Abs(dot.Y - y) < DotSize; }
    static Point Dot(Bitmap picture) {
        for (var y = 0; y < picture.Height; y++) for (var x = 0; x < picture.Width; x++) {
            var c = picture.GetPixel(x, y);
            if (c.R > 200 && c.G < 70 && c.B < 70) return new Point(x, y);
        }
        return new Point(-1000, -1000);
    }
}
'@
    }
    # The smallest letter on these pages has more than 200.
    $different = [TvCompare]::DifferentPixels($Picture, $Good)
    if ($different -gt 100) { throw "the TV in the built game looks wrong ($different pixels), compare $Picture with $Good" }
}

# Only for Build-Game: starts the build and waits until it is done.
function Start-Build($Name, $folder) {
    # Naming the options makes this a normal build, not a development one, whatever the editor is set to.
    $id = (Invoke-Editor build run --target StandaloneWindows64 --output-path "Builds/$Name/CouchDuck.exe" --options '[\"DetailedBuildReport\"]' --confirm true).buildId
    if (-not $id) { throw 'Unity did not start the build' }
    $end = (Get-Date).AddMinutes(30)
    do {
        if ((Get-Date) -gt $end) { throw 'the build took longer than 30 minutes' }
        Start-Sleep -Seconds 2
        # Unity does not answer while it is busy building.
        try { $build = Invoke-Editor build status --id $id } catch { $build = $null }
    } until ($build.status -in 'completed', 'refused', 'superseded')
    if ($build.status -ne 'completed' -or $build.failed -or -not (Test-Path "$folder\CouchDuck.exe")) {
        throw (@("the build did not work ($($build.status), $($build.result))") + ($build.errors | Select-Object -First 5) -join "`n")
    }
}
