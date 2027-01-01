using System;
using System.Linq;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class TumbleTests
    {
        static readonly Vector3 Spin = new Vector3(400f, 60f, -100f);

        /// <summary>Shoots every real duck at many points along many flights, at the speed of the fastest wave.</summary>
        static void EveryDrop(Action<Tumble, Vector3> check)
        {
            var content = TestContent.Real();
            var fastest = content.AllLevels.SelectMany(l => l.waves.SelectMany(w => w.Kinds.Append(l.bonusDuck), (w, kind) => (kind, w.duckSpeed)))
                .Where(w => !string.IsNullOrEmpty(w.kind))
                .GroupBy(w => w.kind).Select(g => (g.Key, g.Max(w => w.duckSpeed)));
            foreach (var (kind, duckSpeed) in fastest)
            {
                var flight = content.Duck(kind).flight;
                for (var seed = 0; seed < 300; seed++)
                {
                    var path = new FlightPath(flight, seed);
                    for (var i = 0; i <= 20; i++)
                    {
                        var shot = path.At(path.Length * i / 20f);
                        check(new Tumble(shot.position, shot.rotation, shot.forward * flight.speed * duckSpeed, Spin), shot.position);
                    }
                }
            }
        }

        [Test]
        public void It_starts_exactly_where_the_duck_was_shot() => EveryDrop((fall, shotAt) =>
            Assert.That(Vector3.Distance(fall.At(0f).position, shotAt), Is.LessThan(0.001f)));

        [Test]
        public void A_dropped_duck_never_lands_on_the_player_or_out_of_sight() => EveryDrop((fall, _) =>
        {
            for (var t = 0f; t < fall.LandsAfter + 1f; t += 0.1f)
            {
                var fromSeat = Vector3.ProjectOnPlane(fall.At(t).position, Vector3.up);
                Assert.That(fromSeat.magnitude, Is.GreaterThan(4f));
                Assert.That(Vector3.Angle(Vector3.forward, fromSeat), Is.LessThan(85f));
            }
        });

        [Test]
        public void It_is_down_within_a_few_seconds() => EveryDrop((fall, _) =>
            Assert.That(fall.LandsAfter, Is.InRange(0.3f, 4f)));

        [Test]
        public void It_bounces_once_and_ends_up_on_its_back()
        {
            var fall = new Tumble(new Vector3(0f, 8f, 15f), Quaternion.Euler(-20f, 70f, 0f), new Vector3(9f, 1f, 0f), Spin);
            Assert.That(fall.At(fall.LandsAfter).position.y, Is.EqualTo(Tumble.LyingHeight).Within(0.01f));
            Assert.That(fall.At(fall.LandsAfter + 0.2f).position.y, Is.GreaterThan(Tumble.LyingHeight + 0.1f));

            var lying = fall.At(fall.LandsAfter + 1f);
            Assert.That(lying.position.y, Is.EqualTo(Tumble.LyingHeight).Within(0.01f));
            Assert.That(Vector3.Angle(lying.up, Vector3.down), Is.LessThan(1f));
            Assert.That(fall.At(fall.LandsAfter + 2f), Is.EqualTo(lying));
        }
    }
}
