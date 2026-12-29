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
            TestContent.Real().Ducks.Select(d => d.flight).ToArray();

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
        public void Speed_is_steady_and_the_duck_faces_where_it_goes()
        {
            var path = new FlightPath(RealFlights[0], 5);
            for (var metres = 1f; metres < path.Length - 1f; metres += 1f)
            {
                var here = path.At(metres);
                var step = path.At(metres + 0.5f).position - path.At(metres - 0.5f).position;
                Assert.That(step.magnitude, Is.EqualTo(1f).Within(0.05f));
                Assert.That(Vector3.Angle(step, here.rotation * Vector3.forward), Is.LessThan(5f));
            }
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
