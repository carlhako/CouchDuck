using System.Collections.Generic;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Critters;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CouchDuck.Tests
{
    /// <summary>The little animals in the game scene: where they run, and how you hit them.</summary>
    public class CritterTests
    {
        const int Seeds = 150;
        // Far away from whatever scene happens to be open in the editor.
        static readonly Vector3 Here = new Vector3(0f, 6000f, 0f);

        readonly List<GameObject> made = new List<GameObject>();
        Scene scene;
        CritterPack pack;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            pack = scene.GetRootGameObjects().Select(o => o.GetComponentInChildren<CritterPack>(true)).Single(p => p != null);
        }

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.ClosePreviewScene(scene);

        [TearDown]
        public void TearDown()
        {
            foreach (var thing in made) Object.DestroyImmediate(thing);
            made.Clear();
        }

        [Test]
        public void Every_animal_in_the_content_can_be_seen_shot_and_heard()
        {
            Assert.That(pack.Templates.Select(t => t.Type), Is.EquivalentTo(TestContent.Real().Wildlife.critters.Select(c => c.id)));
            foreach (var critter in pack.Templates)
            {
                Assert.That(critter.gameObject.activeSelf, Is.False, critter.Type);
                Assert.That(critter.GetComponent<CritterTarget>(), Is.Not.Null, critter.Type);
                Assert.That(critter.GetComponent<Collider>(), Is.Not.Null, critter.Type);
                Assert.That(critter.Legs, Has.All.Not.Null, critter.Type);
            }

            Assert.That(pack.GetComponent<CritterSounds>().Clips, Has.All.Not.Null);
        }

        [Test]
        public void They_run_around_on_dry_land_where_you_can_see_them()
        {
            using var lake = TestLake.Real();
            var ground = new CritterGround(lake.Lake, pack.Obstacles);
            var wildlife = TestContent.Real().Wildlife;
            foreach (var critter in wildlife.critters)
            {
                var ran = 0f;
                for (var seed = 0; seed < Seeds; seed++)
                {
                    var path = new CritterPath(critter, wildlife, seed, ground);
                    var before = path.At(0f).Position;
                    for (var time = 0f; time < path.Length; time += 0.1f)
                    {
                        var place = path.At(time).Position;
                        ran += new Vector2(place.x - before.x, place.z - before.z).magnitude;
                        before = place;
                        var flat = new Vector3(place.x, 0f, place.z);
                        var name = $"{critter.id} {seed} at {place}";
                        Assert.That(lake.Lake.At(place).Water, Is.False, name);
                        // Between two places it can cut a corner.
                        Assert.That(flat.magnitude, Is.InRange(2f, wildlife.distance.max + 0.1f), name);
                        Assert.That(Vector3.Angle(Vector3.forward, flat), Is.LessThan(wildlife.sideDegrees + 15f), name);
                    }
                }

                Assert.That(ran / Seeds, Is.GreaterThan(8f), $"metres that a {critter.id} runs");
            }
        }

        // The owner found that most of them came out too close. That was at 7.4 metres on average.
        [Test]
        public void They_do_not_crowd_around_the_couch()
        {
            using var lake = TestLake.Real();
            var ground = new CritterGround(lake.Lake, pack.Obstacles);
            var wildlife = TestContent.Real().Wildlife;
            var starts = Enumerable.Range(0, Seeds).Select(seed => new CritterPath(wildlife.critters[0], wildlife, seed, ground).At(0f).Position)
                .Select(place => new Vector2(place.x, place.z).magnitude).ToArray();
            Assert.That(starts.Min(), Is.GreaterThanOrEqualTo(wildlife.distance.min - 0.01f));
            Assert.That(starts.Average(), Is.GreaterThan(12f));
        }

        [Test]
        public void It_starts_and_ends_under_the_ground_and_never_jumps_to_another_place()
        {
            using var lake = TestLake.Real();
            var ground = new CritterGround(lake.Lake, pack.Obstacles);
            var wildlife = TestContent.Real().Wildlife;
            foreach (var critter in wildlife.critters)
                for (var seed = 0; seed < 20; seed++)
                {
                    var path = new CritterPath(critter, wildlife, seed, ground);
                    foreach (var time in new[] { 0f, path.Length })
                    {
                        var place = path.At(time).Position;
                        Assert.That(place.y, Is.LessThan(ground.Height(place) - 0.9f), $"{critter.id} {seed} at {time}");
                    }

                    const float Step = 0.01f;
                    for (var time = Step; time < path.Length; time += Step)
                        Assert.That(Vector3.Distance(path.At(time).Position, path.At(time - Step).Position), Is.LessThan(0.15f), $"{critter.id} {seed} at {time}");
                }
        }

        GameObject Ball(float x, float z)
        {
            var ball = new GameObject("Test ball") { hideFlags = HideFlags.HideAndDontSave };
            ball.AddComponent<SphereCollider>();
            ball.transform.position = Here + new Vector3(x, 0f, z);
            made.Add(ball);
            return ball;
        }

        static readonly Ray Aim = new Ray(Here, Vector3.forward);

        [TestCase(0f)]
        [TestCase(0.6f)]
        public void A_shot_hits_it_also_with_a_near_miss_but_not_through_a_wall(float besides)
        {
            var critter = Ball(besides, 20f).AddComponent<CritterTarget>();
            Assert.That(ShotCaster.CastAtCritter(Aim, 0.2f, 100f, out _), Is.EqualTo(critter));
            Ball(0f, 10f);
            Assert.That(ShotCaster.CastAtCritter(Aim, 0.2f, 100f, out var end), Is.Null);
            Assert.That((end - Here).z, Is.EqualTo(9.5f).Within(0.01f));
        }

        [Test]
        public void It_never_stops_a_bullet_for_a_duck()
        {
            Ball(0f, 10f).AddComponent<CritterTarget>();
            var duck = Ball(0f, 30f).AddComponent<DuckTarget>();
            Assert.That(ShotCaster.Cast(Aim, 0.2f, 100f, out _), Is.EqualTo(duck));
            var ducks = new List<DuckTarget>();
            ShotCaster.CastThrough(Aim, 0.2f, 100f, ducks, out _);
            Assert.That(ducks, Is.EqualTo(new[] { duck }));
        }
    }
}
