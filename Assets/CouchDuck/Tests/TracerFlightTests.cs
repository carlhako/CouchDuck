using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class TracerFlightTests
    {
        const float Frame = 1f / 90f;
        const float Lasts = 0.13f;

        [Test]
        public void You_see_it_leave_the_barrel()
        {
            var (back, front, bright) = TracerFlight.At(0f, Lasts, 25f);
            Assert.That(back, Is.Zero);
            Assert.That(front, Is.GreaterThan(1f));
            Assert.That(bright, Is.EqualTo(1f));
        }

        // The duck is hit at once. Any later and the bullet seems to come after the bang.
        [Test]
        public void It_reaches_a_duck_within_five_pictures() =>
            Assert.That(TracerFlight.At(4 * Frame, Lasts, 25f).front, Is.EqualTo(25f));

        // From behind the gun most of the line you see is in the first few metres.
        [Test]
        public void Its_back_is_still_near_the_barrel_by_then() =>
            Assert.That(TracerFlight.At(4 * Frame, Lasts, 25f).back, Is.LessThan(2f));

        [Test]
        public void It_never_flies_past_what_it_hit_and_then_it_is_gone()
        {
            foreach (var distance in new[] { 0.5f, 3f, 25f, 150f })
            {
                for (var time = 0f; time < 1f; time += Frame)
                {
                    var (back, front, _) = TracerFlight.At(time, Lasts, distance);
                    Assert.That(front, Is.LessThanOrEqualTo(distance));
                    Assert.That(back, Is.LessThanOrEqualTo(front));
                }

                var end = TracerFlight.At(Lasts, Lasts, distance);
                Assert.That(end.back, Is.EqualTo(end.front));
                Assert.That(end.bright, Is.Zero);
            }
        }
    }
}
