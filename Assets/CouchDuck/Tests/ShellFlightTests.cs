using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ShellFlightTests
    {
        const float LyingHeight = 0.01f;
        static readonly Vector3 Start = new Vector3(0.2f, 1.1f, 0.4f);
        static readonly ShellFlight Flight = new ShellFlight(Start, Quaternion.Euler(-10f, 20f, 0f), new Vector3(1.6f, 1.5f, -0.2f), new Vector3(500f, 900f, 0f), LyingHeight);

        [Test]
        public void It_starts_in_the_opening_and_goes_up_first()
        {
            Assert.That(Vector3.Distance(Flight.At(0f).position, Start), Is.LessThan(0.0001f));
            Assert.That(Flight.At(0.1f).position.y, Is.GreaterThan(Start.y));
        }

        [Test]
        public void It_never_goes_through_the_ground()
        {
            for (var t = 0f; t < 3f; t += 0.01f)
                Assert.That(Flight.At(t).position.y, Is.GreaterThanOrEqualTo(LyingHeight - 0.0001f));
        }

        [Test]
        public void It_bounces_once_and_ends_up_on_its_side()
        {
            Assert.That(Flight.LandsAfter, Is.InRange(0.4f, 1f));
            Assert.That(Flight.At(Flight.LandsAfter + 0.1f).position.y, Is.GreaterThan(LyingHeight + 0.03f));
            var lying = Flight.At(Flight.LandsAfter + 1f);
            Assert.That(lying.position.y, Is.EqualTo(LyingHeight).Within(0.001f));
            Assert.That(lying.forward.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(Flight.At(Flight.LandsAfter + 2f), Is.EqualTo(lying));
        }

        [Test]
        public void A_gun_held_under_the_ground_does_not_break_it()
        {
            var under = new ShellFlight(new Vector3(0f, -0.2f, 0f), Quaternion.identity, Vector3.down, Vector3.right, LyingHeight);
            Assert.That(under.LandsAfter, Is.Zero);
            Assert.That(under.At(1f).position.y, Is.EqualTo(LyingHeight).Within(0.001f));
        }
    }
}
