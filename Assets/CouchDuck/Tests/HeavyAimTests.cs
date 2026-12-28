using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class HeavyAimTests
    {
        const float Frame = 1f / 90f;
        const float Sway = 3f;

        /// <summary>The farthest the gun strays in this time.</summary>
        static float Farthest(HeavyAim aim, float seconds)
        {
            var farthest = 0f;
            for (var t = 0f; t < seconds; t += Frame)
                farthest = Mathf.Max(farthest, Quaternion.Angle(aim.Step(Frame), Quaternion.identity));
            return farthest;
        }

        [Test]
        public void It_drifts_in_one_hand_but_has_a_limit() =>
            Assert.That(Farthest(new HeavyAim(Sway), 20f), Is.InRange(Sway * 0.4f, Sway + 0.05f));

        [Test]
        public void It_drifts_smoothly()
        {
            var aim = new HeavyAim(Sway);
            var last = aim.Step(Frame);
            for (var i = 0; i < 900; i++)
            {
                var next = aim.Step(Frame);
                Assert.That(Quaternion.Angle(last, next), Is.LessThan(0.2f));
                last = next;
            }
        }

        [Test]
        public void A_second_hand_holds_it_still()
        {
            var aim = new HeavyAim(Sway);
            Farthest(aim, 5f);
            aim.Steady();
            Assert.That(Farthest(aim, Frame), Is.LessThan(0.1f));
        }

        [Test]
        public void A_light_gun_never_drifts() => Assert.That(Farthest(new HeavyAim(0f), 5f), Is.LessThan(0.05f));
    }
}