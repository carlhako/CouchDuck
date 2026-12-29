using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class SpinMotionTests
    {
        static readonly Vector3 Finger = new Vector3(0f, 0.02f, 0.055f);

        [Test]
        public void It_goes_round_exactly_once()
        {
            Assert.That(SpinMotion.Degrees(0f), Is.Zero);
            Assert.That(SpinMotion.Degrees(SpinMotion.Seconds), Is.EqualTo(360f));
            Assert.That(SpinMotion.Degrees(float.PositiveInfinity), Is.EqualTo(360f));
        }

        [Test]
        public void It_never_turns_back()
        {
            for (var i = 1; i <= 36; i++)
                Assert.That(SpinMotion.Degrees(i / 90f), Is.GreaterThan(SpinMotion.Degrees((i - 1) / 90f)));
        }

        [Test]
        public void The_barrel_goes_up_first() =>
            Assert.That((SpinMotion.Around(Finger, Pose.identity, 30f).rotation * Vector3.forward).y, Is.GreaterThan(0f));

        [Test]
        public void The_finger_stays_in_the_trigger_guard([Values(0f, 90f, 200f, 360f)] float degrees)
        {
            var pose = SpinMotion.Around(Finger, Pose.identity, degrees);
            Assert.That(Vector3.Distance(pose.position + pose.rotation * Finger, Finger), Is.LessThan(0.0001f));
        }
    }
}
