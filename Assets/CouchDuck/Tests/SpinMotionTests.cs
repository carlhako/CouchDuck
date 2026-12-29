using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class SpinMotionTests
    {
        static readonly Vector3 Finger = new Vector3(0f, 0.02f, 0.055f);

        [TestCase(false, 360f)]
        [TestCase(true, -360f)]
        public void It_goes_round_exactly_once(bool forward, float turn)
        {
            Assert.That(SpinMotion.Degrees(0f, forward), Is.Zero);
            Assert.That(SpinMotion.Degrees(SpinMotion.Seconds, forward), Is.EqualTo(turn));
            Assert.That(SpinMotion.Degrees(float.PositiveInfinity, forward), Is.EqualTo(turn));
        }

        [Test]
        public void It_never_turns_back()
        {
            for (var i = 1; i <= 36; i++)
                Assert.That(SpinMotion.Degrees(i / 90f, false), Is.GreaterThan(SpinMotion.Degrees((i - 1) / 90f, false)));
        }

        [TestCase(false, 1f)]
        [TestCase(true, -1f)]
        public void The_barrel_first_goes_the_way_of_the_flick(bool forward, float up)
        {
            var pose = SpinMotion.Around(Finger, Pose.identity, SpinMotion.Degrees(0.03f, forward));
            Assert.That(Mathf.Sign((pose.rotation * Vector3.forward).y), Is.EqualTo(up));
        }

        [Test]
        public void The_finger_stays_in_the_trigger_guard([Values(0f, 90f, 200f, 360f)] float degrees)
        {
            var pose = SpinMotion.Around(Finger, Pose.identity, degrees);
            Assert.That(Vector3.Distance(pose.position + pose.rotation * Finger, Finger), Is.LessThan(0.0001f));
        }
    }
}
