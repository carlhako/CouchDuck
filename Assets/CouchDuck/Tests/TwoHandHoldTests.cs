using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class TwoHandHoldTests
    {
        static readonly Vector3 Foregrip = new Vector3(0f, 0.04f, 0.35f);
        static readonly Vector3 Grip = new Vector3(0.2f, 1f, 0.3f);

        [TestCase(0f, 0f, 0f)]
        [TestCase(-30f, 50f, 0f)]
        [TestCase(10f, -20f, 25f)]
        public void The_foregrip_points_at_the_second_hand_wherever_the_first_one_aims(float pitch, float yaw, float roll)
        {
            var support = Grip + new Vector3(-0.1f, 0.12f, 0.4f);
            var turned = TwoHandHold.Rotation(new Pose(Grip, Quaternion.Euler(pitch, yaw, roll)), support, Foregrip);
            Assert.That(Vector3.Angle(turned * Foregrip, support - Grip), Is.LessThan(0.1f));
        }

        [TestCase(0f)]
        [TestCase(40f)]
        public void Hands_that_already_fit_the_gun_change_nothing(float roll)
        {
            var hand = Quaternion.Euler(-20f, 15f, roll);
            var turned = TwoHandHold.Rotation(new Pose(Grip, hand), Grip + hand * Foregrip, Foregrip);
            Assert.That(Quaternion.Angle(turned, hand), Is.LessThan(0.1f));
        }

        [Test]
        public void Hands_on_top_of_each_other_leave_the_aim_to_the_first()
        {
            var hand = Quaternion.Euler(-20f, 15f, 5f);
            var turned = TwoHandHold.Rotation(new Pose(Grip, hand), Grip + Vector3.down * 0.03f, Foregrip);
            Assert.That(Quaternion.Angle(turned, hand), Is.LessThan(0.1f));
        }
    }
}
