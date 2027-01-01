using System.Collections.Generic;
using System.IO;
using System.Linq;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.World;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class LakeTests
    {
        static readonly Vector3 Spin = new Vector3(400f, 60f, -100f);

        TestLake made;
        Lake Lake => made.Lake;

        [SetUp]
        public void SetUp() => made = TestLake.Real();

        [TearDown]
        public void TearDown() => made.Dispose();

        /// <summary>Every real duck, shot at many points along many flights.</summary>
        IEnumerable<Tumble> Drops()
        {
            foreach (var duck in TestContent.Real().Ducks.Where(d => !d.splats))
                for (var seed = 0; seed < 60; seed++)
                {
                    var path = new FlightPath(duck.flight, seed);
                    for (var i = 1; i < 20; i++)
                    {
                        var shot = path.At(path.Length * i / 20f);
                        yield return Tumble.Onto(Lake, shot.position, shot.rotation, shot.forward * duck.flight.speed, Spin);
                    }
                }
        }

        // The couch, the TV and the empty shells are all placed as if the ground was at height 0.
        [Test]
        public void The_couch_and_the_tv_stand_on_flat_ground()
        {
            for (var x = -2.5f; x <= 2.5f; x += 0.25f)
            for (var z = -1.5f; z <= 2.9f; z += 0.2f)
            {
                var ground = Lake.At(new Vector3(x, 0f, z));
                Assert.That(ground.Water, Is.False, $"{x}, {z}");
                Assert.That(ground.Height, Is.EqualTo(0f).Within(0.01f), $"{x}, {z}");
            }
        }

        [Test]
        public void The_water_you_see_is_as_high_as_the_game_thinks()
        {
            var water = TestLake.Part("Water").bounds;
            Assert.That(water.center.y, Is.EqualTo(Lake.WaterHeight).Within(0.001f));
            Assert.That(water.size.y, Is.LessThan(0.001f));
        }

        [Test]
        public void The_shader_has_the_same_numbers_for_the_rings()
        {
            var shader = File.ReadAllText("Assets/CouchDuck/Shaders/Water.shader");
            Assert.That(shader, Does.Contain($"#define RINGS {Ripples.Most}\n").Or.Contain($"#define RINGS {Ripples.Most}\r\n"));
            Assert.That(shader, Does.Contain($"#define RING_SECONDS {Ripples.Seconds:0}.0"));
        }

        // Otherwise there is a gap between the water and the beach.
        [Test]
        public void The_water_reaches_the_beach_all_the_way_around()
        {
            var mesh = TestLake.Part("Water");
            var corners = mesh.triangles;
            var sides = Enumerable.Range(0, corners.Length).Select(i => (from: corners[i], to: corners[i % 3 == 2 ? i - 2 : i + 1])).ToHashSet();
            // A side that only one triangle has is on the edge.
            var edge = sides.Where(side => !sides.Contains((side.to, side.from))).Select(side => mesh.vertices[side.from]).ToArray();
            Assert.That(edge, Has.Length.GreaterThan(50));
            foreach (var point in edge) Assert.That(Lake.At(point).Height, Is.GreaterThan(Lake.WaterHeight + 0.05f), $"{point}");
        }

        [Test]
        public void Most_ducks_fall_in_the_water()
        {
            var drops = Drops().ToArray();
            Assert.That(drops.Count(fall => fall.InWater) / (float)drops.Length, Is.GreaterThan(0.8f));
        }

        [Test]
        public void A_duck_ends_up_on_what_you_see_there()
        {
            foreach (var fall in Drops())
            {
                var lying = fall.At(fall.SettlesAfter).position;
                var ground = Lake.At(lying);
                // At the very edge of the water it may lie half in it.
                Assert.That(lying.y - ground.Height, Is.InRange(0f, Tumble.LyingHeight + 0.1f), $"{lying}, water {fall.InWater}");
            }
        }

        [Test]
        public void A_duck_goes_under_comes_up_and_floats_on_its_back()
        {
            var fall = Tumble.Onto(Lake, new Vector3(0f, 8f, 20f), Quaternion.Euler(-20f, 70f, 0f), new Vector3(9f, 1f, 0f), Spin);
            Assert.That(fall.InWater, Is.True);
            Assert.That(fall.At(fall.LandsAfter + 0.3f).position.y, Is.LessThan(Lake.WaterHeight - 0.2f));
            for (var time = fall.SettlesAfter; time < 200f; time += 0.7f)
            {
                var floating = fall.At(time);
                Assert.That(floating.position.y, Is.EqualTo(Lake.WaterHeight + 0.06f).Within(0.04f));
                Assert.That(Vector3.Angle(floating.rotation * Vector3.up, Vector3.down), Is.LessThan(10f));
            }
        }

        [Test]
        public void A_duck_never_jumps_when_it_falls_in()
        {
            foreach (var fall in Drops().Where((_, i) => i % 40 == 0))
            {
                var before = fall.At(0f).position;
                for (var time = 0f; time < fall.SettlesAfter + 1f; time += 1f / 90f)
                {
                    var now = fall.At(time).position;
                    Assert.That(Vector3.Distance(before, now), Is.LessThan(0.35f));
                    before = now;
                }
            }
        }

        [Test]
        public void A_feather_ends_up_on_what_you_see_there()
        {
            var random = new System.Random(1);
            float Between(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
            for (var i = 0; i < 400; i++)
            {
                var from = new Vector3(Between(-30f, 30f), Between(1f, 15f), Between(3f, 50f));
                var way = new Vector3(Between(-9f, 9f), Between(-7f, 10f), Between(-9f, 9f));
                var fall = FeatherFall.Onto(Lake, from, way, Between(0.9f, 1.6f), Between(0f, 1f), Between(0f, 360f));
                var lying = fall.At(fall.LandsAfter).position;
                Assert.That(lying.y - Lake.At(lying).Height, Is.InRange(-0.02f, FeatherFall.LyingHeight + 0.1f), $"{lying}");
            }
        }

        [Test]
        public void A_feather_lies_on_top_of_the_water()
        {
            var fall = FeatherFall.Onto(Lake, new Vector3(0f, 6f, 20f), new Vector3(3f, 2f, 1f), 1.2f, 0.3f, 80f);
            Assert.That(fall.At(fall.LandsAfter).position.y, Is.EqualTo(Lake.WaterHeight + FeatherFall.LyingHeight).Within(0.005f));
        }
    }
}
