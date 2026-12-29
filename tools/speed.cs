// Run by speed.ps1 inside the running game. Not part of the game.
// Measures an empty sky, then the same sky full of ducks in every look, and then the busiest moments: a finished gun that fires
// as fast as it can into big flocks. It writes the result to tools/out/speed.json.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Waves;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using CouchDuck.Game.World;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

// speed.ps1 -Shooting turns this off.
const bool EveryLook = true;
const int Ducks = 60;
// While shooting, this many more come up every 1.5 seconds. All of them are there before the time is over, or the level could not end.
const int FlockSize = 30, Flocks = 6;
// Both eyes of a Quest 3 next to each other. The game window has far fewer pixels and would look too good.
const int Width = 2 * 2064, Height = 2208;
// Long enough for one look to change into the next, and for the first flocks to fly into view. Then the shooting starts.
const float Settle = 3.5f, Measure = 5f, ShootSettle = 3f, ShootMeasure = 6f;
// One in so many shots is for a little animal, because those pay at once and that saves the game.
const int ShotsPerAnimal = 4;

var output = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "tools/out/speed.json");
var runner = UnityEngine.Object.FindAnyObjectByType<HuntRunner>();
var flock = UnityEngine.Object.FindAnyObjectByType<DuckFlock>();
var animals = UnityEngine.Object.FindAnyObjectByType<CritterPack>();
var armoury = UnityEngine.Object.FindAnyObjectByType<Armoury>();
var mouse = UnityEngine.Object.FindAnyObjectByType<MouseRig>();
var view = Camera.main;
var weather = UnityEngine.Object.FindAnyObjectByType<Weather>();
if (runner == null || flock == null || animals == null || armoury == null || mouse == null || view == null || weather == null) return "FAIL: the game is not running";
var hunt = runner.Hunt;
if (hunt.InLevel) return "FAIL: a level is already going";
var guns = new[] { "shotgun", "rifle" };
if (guns.Any(gun => hunt.Upgrades.Special(gun) == null)) return "FAIL: the game did not load the save of the speed test";

var phases = new List<(string name, string look, string gun)> { ("empty sky", runner.Content.Looks[0].id, null) };
if (EveryLook) phases.AddRange(runner.Content.Looks.Select(look => ($"{Ducks} ducks, {look.id}", look.id, (string)null)));
phases.AddRange(guns.Select(gun => ($"shooting, {gun}", phases[phases.Count - 1].look, gun)));

var eyes = new RenderTexture(Width, Height, 32) { antiAliasing = 4 };
view.targetTexture = eyes;
var oldSync = QualitySettings.vSyncCount;
var oldRate = Application.targetFrameRate;
QualitySettings.vSyncCount = 0;
Application.targetFrameRate = -1;
// From here on this script is the hand.
mouse.enabled = false;
var hand = armoury.Hands.First(h => h.isActiveAndEnabled);

var lines = new List<string>();
var times = new[] { "frame", "main", "render", "gpu", "garbage", "shot", "animal shot", "animal appears" }.ToDictionary(name => name, _ => new List<double>(8192));
var garbage = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
// What happened in which frame. How long that frame took is known one frame later.
var happened = new Dictionary<string, int>();
hunt.Events.Subscribe<ShotFired>(_ => happened["shot"] = Time.frameCount);
hunt.Events.Subscribe<CritterKilled>(_ => happened["animal shot"] = Time.frameCount);
hunt.Events.Subscribe<CritterSpawned>(_ => happened["animal appears"] = Time.frameCount);
var kills = 0;
hunt.Events.Subscribe<DuckKilled>(_ => kills++);

var fewestFlying = int.MaxValue;
double seen = 0;
var timing = new FrameTiming[1];
var planes = new Plane[6];
var phase = 0;
var phaseStart = Time.realtimeSinceStartup;
var lastFrame = -1;
Gun gun = null;
var shots = 0;
var nextShot = 0f;
var pulled = false;
// Every frame that would miss 90 fps: when, how long, whether C# was cleaning up its memory, and what happened in it.
var slow = new List<string>();
var cleanups = GC.CollectionCount(0);

string Number(double value) => value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

string Stats(string name, List<double> values)
{
    if (values.Count == 0) return $"\"{name}\": null";
    var sorted = values.OrderBy(v => v).ToList();
    return $"\"{name}\": {{ \"count\": {sorted.Count}, \"average\": {Number(sorted.Average())}, \"p95\": {Number(sorted[(int)(0.95 * (sorted.Count - 1))])}, \"worst\": {Number(sorted[sorted.Count - 1])} }}";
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
    File.WriteAllBytes(Path.ChangeExtension(output, null) + "_" + phases[phase].name.Split(' ').Last() + ".jpg", picture.EncodeToJPG(80));
    UnityEngine.Object.Destroy(picture);
}

void Finish()
{
    RenderPipelineManager.endContextRendering -= onFrame;
    garbage.Dispose();
    QualitySettings.vSyncCount = oldSync;
    Application.targetFrameRate = oldRate;
    if (view != null) view.targetTexture = null;
    File.WriteAllText(output, "[" + string.Join(",\n", lines) + "]");
}

// Nobody can pass it, so it pays nothing. The TV looks the level up, so it borrows the name of a real one.
void StartLevel(int count, int groupSize, float speed)
{
    foreach (var duck in flock.Flying.Select(d => d.Duck).ToArray()) hunt.DuckGotAway(duck);
    if (hunt.InLevel) throw new InvalidOperationException("The last level of the speed test did not end");
    var wave = new WaveDef { duck = "mallard", count = count, passMark = count + 1, groupSize = groupSize, secondsBetweenGroups = 1.5f, duckSpeed = speed };
    hunt.StartLevel(new LevelDef { id = runner.Content.Levels[0].id, name = "Speed test", restSeconds = 1f, waves = new[] { wave } }, 1);
}

void TakeGun(string item)
{
    foreach (var other in armoury.Guns)
        if (other.Holder != null) other.LetGo();
    gun = armoury.Guns.First(g => g.Item == item);
    gun.Take(hand);
    // More animals than usual, to see what each of them costs.
    runner.Content.Wildlife.most = 12;
}

// Points at a duck in view, now and then at an animal, and works the trigger and the pump.
void Shoot()
{
    if (gun.Weapon.Loaded == 0) hunt.Reload(hand.Player, gun.Weapon.Id);
    var ready = false;
    if (Time.time >= nextShot && !gun.Weapon.NeedsPump)
    {
        var duck = flock.Flying.FirstOrDefault(InView);
        var animal = (shots + 1) % ShotsPerAnimal == 0 ? animals.Running.FirstOrDefault() : null;
        ready = duck != null || animal != null;
        if (ready)
        {
            nextShot = Time.time + 1f / gun.Stats.shotsPerSecond;
            // Every other one in the head, for the most blood.
            var target = animal != null ? animal.Middle : shots % 2 == 0 ? duck.Head : duck.transform.position;
            shots++;
            // The muzzle moves along when the hand turns, so this closes in on it.
            var muzzle = gun.transform.Find("Muzzle");
            for (var i = 0; i < 4; i++) hand.transform.rotation = Quaternion.LookRotation(target - muzzle.position);
        }
    }

    pulled = gun.Weapon.NeedsPump && !pulled;
    hand.Feed(true, ready, false, pulled ? 0.09f : 0f, true);
}

bool InView(DuckView duck) => GeometryUtility.TestPlanesAABB(planes, new Bounds(duck.transform.position, Vector3.one * 0.5f));

onFrame = (_, cameras) =>
{
    // The scene view and previews draw too, and the scope is a second camera.
    if (!cameras.Contains(view) || Time.frameCount == lastFrame) return;
    lastFrame = Time.frameCount;
    try
    {
        FrameTimingManager.CaptureFrameTimings();
        GeometryUtility.CalculateFrustumPlanes(view, planes);
        var shooting = gun != null;
        var time = Time.realtimeSinceStartup - phaseStart - (shooting ? ShootSettle : Settle);
        if (shooting && time >= 0f) Shoot();
        if (time < 0f)
        {
            cleanups = GC.CollectionCount(0);
            return;
        }

        if (time < (shooting ? ShootMeasure : Measure))
        {
            var milliseconds = Time.unscaledDeltaTime * 1000.0;
            times["frame"].Add(milliseconds);
            times["garbage"].Add(garbage.LastValue / 1024.0);
            var what = "";
            foreach (var one in happened)
            {
                if (one.Value != Time.frameCount - 1) continue;
                what += ", " + one.Key;
                // A shot at an animal is on the other line, so you can see what the animal costs.
                if (one.Key != "shot" || happened.GetValueOrDefault("animal shot", -1) != one.Value) times[one.Key].Add(milliseconds);
            }

            var cleaned = GC.CollectionCount(0) - cleanups;
            if (milliseconds > 1000.0 / 90.0) slow.Add($"\"{Number(time)} s: {Number(milliseconds)} ms, memory cleanups {cleaned}{what}\"");
            cleanups = GC.CollectionCount(0);
            if (FrameTimingManager.GetLatestTimings(1, timing) > 0)
            {
                times["main"].Add(timing[0].cpuMainThreadFrameTime);
                times["render"].Add(timing[0].cpuRenderThreadFrameTime);
                if (timing[0].gpuFrameTime > 0) times["gpu"].Add(timing[0].gpuFrameTime);
            }

            fewestFlying = Math.Min(fewestFlying, flock.Flying.Count);
            // Not with Count, which would make garbage in every frame and look like the game did it.
            for (var i = 0; i < flock.Flying.Count; i++)
                if (InView(flock.Flying[i])) seen++;
            return;
        }

        var frames = times["frame"].Count;
        lines.Add($"{{ \"name\": \"{phases[phase].name}\", \"fewestFlying\": {fewestFlying}, \"averageInView\": {Number(seen / Math.Max(1, frames))}, \"frames\": {frames}, \"shots\": {shots}, \"kills\": {kills}, "
            + string.Join(", ", times.Select(t => Stats(t.Key, t.Value))) + ", \"slow\": [" + string.Join(", ", slow) + "] }");
        if (phase > 0) SavePicture();
        slow.Clear();
        foreach (var list in times.Values) list.Clear();
        fewestFlying = int.MaxValue;
        seen = 0;
        shots = kills = 0;
        if (++phase == phases.Count)
        {
            Finish();
            return;
        }

        weather.Switch(phases[phase].look);
        if (phases[phase].gun != null)
        {
            StartLevel(Flocks * FlockSize, FlockSize, 1f);
            TakeGun(phases[phase].gun);
        }
        // Slow, so all of them are still there at the end.
        else if (!hunt.InLevel) StartLevel(Ducks, Ducks, 0.15f);

        phaseStart = Time.realtimeSinceStartup;
    }
    catch (Exception e)
    {
        Debug.LogException(e);
        Finish();
    }
};
runner.Content.Wildlife.secondsBetween.min = runner.Content.Wildlife.secondsBetween.max = 0.4f;
RenderPipelineManager.endContextRendering += onFrame;
return "STARTED, frame timing " + (FrameTimingManager.IsFeatureEnabled() ? "on" : "off") + ", " + SystemInfo.graphicsDeviceName;
