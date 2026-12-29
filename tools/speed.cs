// Run by speed.ps1 inside the running game. Not part of the game.
// Measures an empty sky first, and then the same sky full of ducks in every look. It writes the result to tools/out/speed.json.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CouchDuck.Core.Waves;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

const int Ducks = 60;
// Both eyes of a Quest 3 next to each other. The game window has far fewer pixels and would look too good.
const int Width = 2 * 2064, Height = 2208;
// Long enough for one look to change into the next.
const float Settle = 4f, Measure = 7f;

var output = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "tools/out/speed.json");
var runner = UnityEngine.Object.FindAnyObjectByType<HuntRunner>();
var flock = UnityEngine.Object.FindAnyObjectByType<DuckFlock>();
var view = Camera.main;
var weather = UnityEngine.Object.FindAnyObjectByType<Weather>();
if (runner == null || flock == null || view == null || weather == null) return "FAIL: the game is not running";
if (runner.Hunt.InLevel) return "FAIL: a level is already going";

var eyes = new RenderTexture(Width, Height, 32) { antiAliasing = 4 };
view.targetTexture = eyes;
var oldSync = QualitySettings.vSyncCount;
var oldRate = Application.targetFrameRate;
QualitySettings.vSyncCount = 0;
Application.targetFrameRate = -1;

var lines = new List<string>();
var frame = new List<double>();
var main = new List<double>();
var render = new List<double>();
var gpu = new List<double>();
var fewestFlying = int.MaxValue;
double seen = 0;
var timing = new FrameTiming[1];
var phase = 0;
var looks = runner.Content.Looks.Select(l => l.id).ToArray();
string Look() => looks[Math.Max(0, phase - 1)];
var phaseStart = Time.realtimeSinceStartup;
var lastFrame = -1;
// Every frame that would miss 90 fps: when, how long, and whether C# was cleaning up its memory.
var slow = new List<string>();
var cleanups = GC.CollectionCount(0);

string Number(double value) => value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

string Stats(string name, List<double> values)
{
    if (values.Count == 0) return $"\"{name}\": null";
    var sorted = values.OrderBy(v => v).ToList();
    return $"\"{name}\": {{ \"average\": {Number(sorted.Average())}, \"p95\": {Number(sorted[(int)(0.95 * (sorted.Count - 1))])}, \"worst\": {Number(sorted[sorted.Count - 1])} }}";
}

Action<ScriptableRenderContext, List<Camera>> onFrame = null;

// Proof that the ducks were really drawn, in full size.
void SavePicture()
{
    var active = RenderTexture.active;
    RenderTexture.active = eyes;
    var picture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
    picture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
    RenderTexture.active = active;
    File.WriteAllBytes(Path.ChangeExtension(output, null) + "_" + Look() + ".jpg", picture.EncodeToJPG(80));
    UnityEngine.Object.Destroy(picture);
}

void Finish()
{
    RenderPipelineManager.endContextRendering -= onFrame;
    QualitySettings.vSyncCount = oldSync;
    Application.targetFrameRate = oldRate;
    if (view != null) view.targetTexture = null;
    File.WriteAllText(output, "[" + string.Join(",\n", lines) + "]");
}

onFrame = (_, cameras) =>
{
    // The scene view and previews draw too, and the scope is a second camera.
    if (!cameras.Contains(view) || Time.frameCount == lastFrame) return;
    lastFrame = Time.frameCount;
    try
    {
        FrameTimingManager.CaptureFrameTimings();
        var time = Time.realtimeSinceStartup - phaseStart;
        if (time < Settle) return;
        if (time < Settle + Measure)
        {
            frame.Add(Time.unscaledDeltaTime * 1000.0);
            var cleaned = GC.CollectionCount(0) - cleanups;
            if (Time.unscaledDeltaTime > 1f / 90f) slow.Add($"\"{Number(time - Settle)} s: {Number(Time.unscaledDeltaTime * 1000.0)} ms, memory cleanups {cleaned}\"");
            cleanups = GC.CollectionCount(0);
            if (FrameTimingManager.GetLatestTimings(1, timing) > 0)
            {
                main.Add(timing[0].cpuMainThreadFrameTime);
                render.Add(timing[0].cpuRenderThreadFrameTime);
                if (timing[0].gpuFrameTime > 0) gpu.Add(timing[0].gpuFrameTime);
            }

            fewestFlying = Math.Min(fewestFlying, flock.Flying.Count);
            var planes = GeometryUtility.CalculateFrustumPlanes(view);
            seen += flock.Flying.Count(d => GeometryUtility.TestPlanesAABB(planes, new Bounds(d.transform.position, Vector3.one * 0.5f)));
            return;
        }

        lines.Add($"{{ \"look\": \"{Look()}\", \"ducks\": {(phase == 0 ? 0 : Ducks)}, \"fewestFlying\": {fewestFlying}, \"averageInView\": {Number(seen / Math.Max(1, frame.Count))}, \"frames\": {frame.Count}, "
            + string.Join(", ", Stats("frame", frame), Stats("main", main), Stats("render", render), Stats("gpu", gpu)) + ", \"slow\": [" + string.Join(", ", slow) + "] }");
        slow.Clear(); frame.Clear(); main.Clear(); render.Clear(); gpu.Clear();
        fewestFlying = int.MaxValue;
        seen = 0;
        if (phase > 0) SavePicture();
        if (phase == looks.Length)
        {
            Finish();
            return;
        }

        phase++;
        weather.Switch(Look());

        // All at once and slow, so they are all still there at the end. Nobody shoots, so nothing is won or saved.
        // The TV looks the level up, so it borrows the name of a real one.
        phaseStart = Time.realtimeSinceStartup;
        if (phase > 1) return;
        var wave = new WaveDef { duck = "mallard", count = Ducks, passMark = Ducks, groupSize = Ducks, secondsBetweenGroups = 1f, duckSpeed = 0.15f };
        runner.Hunt.StartLevel(new LevelDef { id = runner.Content.Levels[0].id, name = "Speed test", restSeconds = 1f, waves = new[] { wave } }, 1);
    }
    catch (Exception e)
    {
        Debug.LogException(e);
        Finish();
    }
};
RenderPipelineManager.endContextRendering += onFrame;
return "STARTED, frame timing " + (FrameTimingManager.IsFeatureEnabled() ? "on" : "off") + ", " + SystemInfo.graphicsDeviceName;
