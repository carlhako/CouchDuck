using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class FeatherFallTests
    {
        static IEnumerable<FeatherFall> Some()
        {
            foreach (var height in new[] { 0f, 0.2f, 3f, 18f })
            foreach (var up in new[] { -7f, 0f, 9f })
            foreach (var phase in new[] { 0f, 0.3f, 0.8f })
                yield return new FeatherFall(new Vector3(2f, height, 20f), new Vector3(3f, up, -2f), 1.2f, phase, phase * 360f);
        }

        [Test]
        public void It_ends_up_flat_on_the_ground_and_stays_there()
        {
            foreach (var fall in Some())
            {
                var landed = fall.At(fall.LandsAfter);
                Assert.That(landed.position.y, Is.EqualTo(FeatherFall.LyingHeight).Within(0.01f));
                Assert.That(Vector3.Angle(landed.rotation * Vector3.up, Vector3.up), Is.LessThan(0.5f));
                Assert.That(fall.At(fall.LandsAfter + 60f), Is.EqualTo(landed));
            }
        }

        [Test]
        public void It_never_goes_through_the_ground_or_jumps()
        {
            foreach (var fall in Some())
            {
                var before = fall.At(0f).position;
                for (var time = 0f; time < fall.LandsAfter + 0.1f; time += 1f / 90f)
                {
                    var now = fall.At(time).position;
                    Assert.That(now.y, Is.GreaterThanOrEqualTo(FeatherFall.LyingHeight - 0.001f));
                    Assert.That(Vector3.Distance(before, now), Is.LessThan(0.2f));
                    before = now;
                }
            }
        }

        [Test]
        public void It_lands_at_the_very_moment_it_gets_to_the_ground()
        {
            var random = new System.Random(1);
            float Between(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
            for (var i = 0; i < 2000; i++)
            {
                var from = new Vector3(0f, Between(0.5f, 25f), 20f);
                var fall = new FeatherFall(from, new Vector3(0f, Between(-15f, 15f), 0f), Between(0.9f, 1.6f), Between(0f, 1f), 0f);
                Assert.That(fall.At(fall.LandsAfter).position.y, Is.EqualTo(FeatherFall.LyingHeight).Within(0.001f), "not too early");
                Assert.That(fall.At(fall.LandsAfter - 0.02f).position.y, Is.GreaterThan(FeatherFall.LyingHeight + 0.005f), "not too late");
            }
        }

        // A duck falls out of the sky, a feather takes its time.
        [Test]
        public void It_floats_down_much_slower_than_a_duck()
        {
            var from = new Vector3(0f, 8f, 20f);
            var duck = new Tumble(from, Quaternion.identity, Vector3.zero, Vector3.up);
            Assert.That(new FeatherFall(from, Vector3.zero, 1.6f, 0f, 0f).LandsAfter, Is.GreaterThan(duck.LandsAfter * 2.5f));
        }

        [Test]
        public void It_rocks_on_the_way_down()
        {
            var fall = new FeatherFall(new Vector3(0f, 10f, 20f), Vector3.zero, 1.2f, 0f, 90f);
            var tilts = Enumerable.Range(20, 40).Select(i => Vector3.Angle(fall.At(i / 10f).rotation * Vector3.up, Vector3.up)).ToArray();
            Assert.That(tilts.Max(), Is.GreaterThan(35f));
            Assert.That(tilts.Min(), Is.LessThan(15f));
        }
    }
}
