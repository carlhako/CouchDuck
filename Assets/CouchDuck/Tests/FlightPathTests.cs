using System;
using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class FlightPathTests
    {
        static readonly FlightDef[] RealFlights =
            TestContent.Real().Ducks.Where(d => !d.splats).Select(d => d.flight).ToArray();

        /// <summary>Runs the check at many points along many flights of every real duck.</summary>
        static void Everywhere(Action<Vector3> check)
        {
            foreach (var flight in RealFlights)
                for (var seed = 0; seed < 300; seed++)
                {
                    var path = new FlightPath(flight, seed);
                    for (var i = 0; i <= 40; i++) check(path.At(path.Length * i / 40f).position);
                }
        }

        [Test]
        public void Ducks_stay_in_the_front_arc_and_never_overhead() => Everywhere(position =>
        {
            var fromEye = position - SceneBuilder.EyePoint;
            Assert.That(Mathf.Abs(Mathf.Atan2(fromEye.x, fromEye.z)) * Mathf.Rad2Deg, Is.LessThan(80f));
            Assert.That(Vector3.Angle(fromEye, Vector3.ProjectOnPlane(fromEye, Vector3.up)), Is.LessThan(55f));
        });

        [Test]
        public void Ducks_keep_clear_of_the_player_and_the_ground() => Everywhere(position =>
        {
            Assert.That(position.y, Is.GreaterThan(1f));
            Assert.That(Vector3.Distance(position, SceneBuilder.EyePoint), Is.GreaterThan(6f));
        });

        [Test]
        public void Ducks_that_come_out_of_a_boss_start_there_and_keep_to_the_same_rules()
        {
            var content = TestContent.Real();
            foreach (var wave in content.AllLevels.SelectMany(l => l.waves).Where(w => w.HasBoss))
                foreach (var flight in wave.Kinds.Where(kind => kind != wave.boss).Select(kind => content.Duck(kind).flight))
                    for (var seed = 0; seed < 200; seed++)
                    {
                        var boss = new FlightPath(content.Duck(wave.boss).flight, seed);
                        var hatch = boss.At(boss.Length * (seed % 20) / 20f).position + Vector3.down * 3.2f;
                        var path = new FlightPath(flight, seed, hatch);
                        Assert.That(Vector3.Distance(path.At(0f).position, hatch), Is.LessThan(2.5f));
                        for (var i = 0; i <= 40; i++)
                        {
                            var fromEye = path.At(path.Length * i / 40f).position - SceneBuilder.EyePoint;
                            Assert.That(Mathf.Abs(Mathf.Atan2(fromEye.x, fromEye.z)) * Mathf.Rad2Deg, Is.LessThan(80f));
                            Assert.That(Vector3.Angle(fromEye, Vector3.ProjectOnPlane(fromEye, Vector3.up)), Is.LessThan(55f));
                            Assert.That(fromEye.y + SceneBuilder.EyePoint.y, Is.GreaterThan(1f));
                            Assert.That(fromEye.magnitude, Is.GreaterThan(6f));
                        }
                    }
        }

        [Test]
        public void Speed_is_steady_and_the_duck_faces_where_it_goes()
        {
            foreach (var path in RealFlights.Select(flight => new FlightPath(flight, 5)))
                for (var metres = 1f; metres < path.Length - 1f; metres += 1f)
                {
                    var here = path.At(metres);
                    var step = path.At(metres + 0.5f).position - path.At(metres - 0.5f).position;
                    Assert.That(step.magnitude, Is.EqualTo(1f).Within(0.05f));
                    Assert.That(Vector3.Angle(step, here.rotation * Vector3.forward), Is.LessThan(5f));
                }
        }

        [Test]
        public void A_zigzag_swerves_to_both_sides_of_the_straight_flight_and_leans_into_the_turns()
        {
            var flight = TestContent.Flight();
            var straight = new FlightPath(flight, 5);
            (flight.zigzagWidth, flight.zigzagHeight, flight.zigzagLength) = (2f, 1f, 15f);
            var zigzag = new FlightPath(flight, 5);
            Assert.That(zigzag.Length, Is.GreaterThan(straight.Length * 1.05f));

            var offs = new System.Collections.Generic.List<float>();
            for (var metres = 0f; metres < zigzag.Length; metres += 0.25f)
            {
                var here = zigzag.At(metres);
                var course = Enumerable.Range(0, 400).Select(i => straight.At(straight.Length * i / 399f))
                    .OrderBy(pose => Vector3.Distance(pose.position, here.position)).First();
                var off = here.position - course.position;
                Assert.That(off.magnitude, Is.LessThan(2.4f));
                var right = Vector3.Dot(off, course.rotation * Vector3.right);
                offs.Add(right);
                // Far out on the right it turns back to the left, so its right wing is up.
                if (Mathf.Abs(right) > 1.5f) Assert.That((here.rotation * Vector3.right).y * right, Is.GreaterThan(0f));
            }

            Assert.That((offs.Min(), offs.Max()), Is.EqualTo((-2f, 2f)).Using<(float, float)>((a, b) =>
                Mathf.Abs(a.Item1 - b.Item1) < 0.25f && Mathf.Abs(a.Item2 - b.Item2) < 0.25f ? 0 : 1));
            var crossings = offs.Zip(offs.Skip(1), (a, b) => a * b < 0f).Count(crossed => crossed);
            Assert.That(crossings, Is.EqualTo(straight.Length / 7.5f).Within(2f));
        }

        [Test]
        public void Ducks_have_their_real_size_until_the_last_stretch_and_then_shrink_away_slowly()
        {
            foreach (var flight in RealFlights)
            {
                var path = new FlightPath(flight, 5);
                Assert.That(path.SizeAt(0f), Is.LessThan(0.02f));
                Assert.That(path.SizeAt(path.Length / 2f), Is.EqualTo(1f));
                Assert.That(path.SizeAt(path.Length - flight.shrinkDistance - 0.1f), Is.EqualTo(1f));
                Assert.That(path.SizeAt(path.Length - flight.shrinkDistance / 2f), Is.EqualTo(0.5f).Within(0.01f));
                Assert.That(path.SizeAt(path.Length), Is.InRange(0.001f, 0.02f));
            }
        }

        [Test]
        public void The_seed_decides_the_flight()
        {
            Vector3 Middle(int seed) => new FlightPath(RealFlights[0], seed).At(20f).position;
            Assert.That(Middle(3), Is.EqualTo(Middle(3)));
            Assert.That(Middle(3), Is.Not.EqualTo(Middle(4)));
        }

        [Test]
        public void Ducks_come_from_both_sides()
        {
            var starts = Enumerable.Range(0, 50).Select(seed => new FlightPath(RealFlights[0], seed).At(0f).position.x);
            Assert.That(starts.Count(x => x < 0f), Is.InRange(10, 40));
        }
    }
}
