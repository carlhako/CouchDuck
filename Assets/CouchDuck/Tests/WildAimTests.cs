using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class WildAimTests
    {
        const float Frame = 1f / 90f;
        const float Wildest = 6f;

        /// <summary>Ten shots a second. Returns how far the gun ends up from where the hand points.</summary>
        static float Burst(WildAim aim, int shots, Vector2 push)
        {
            var angle = 0f;
            for (var i = 0; i < shots; i++)
            {
                aim.Shoot(push);
                angle = Wait(aim, 0.1f);
            }

            return angle;
        }

        static float Wait(WildAim aim, float seconds)
        {
            var turn = Quaternion.identity;
            for (var t = 0f; t < seconds; t += Frame) turn = aim.Step(Frame);
            return Quaternion.Angle(turn, Quaternion.identity);
        }

        [Test]
        public void The_first_shot_goes_where_you_aim() =>
            Assert.That(Wait(new WildAim(Wildest), 1f), Is.LessThan(0.05f));

        [Test]
        public void A_long_burst_is_wilder_than_a_short_one_but_has_a_limit()
        {
            var single = Burst(new WildAim(Wildest), 1, Vector2.up);
            var burst = Burst(new WildAim(Wildest), 30, Vector2.up);
            Assert.That(burst, Is.GreaterThan(2f * single));
            Assert.That(burst, Is.InRange(Wildest * 0.6f, Wildest));
        }

        [Test]
        public void It_climbs_up_and_not_down()
        {
            var aim = new WildAim(Wildest);
            aim.Shoot(Vector2.up);
            Assert.That((aim.Step(0.05f) * Vector3.forward).y, Is.GreaterThan(0f));
            for (var i = 0; i < 100; i++) Assert.That(WildAim.RandomPush().y, Is.GreaterThanOrEqualTo(0f));
        }

        [Test]
        public void It_calms_down_when_you_stop()
        {
            var aim = new WildAim(Wildest);
            Burst(aim, 30, Vector2.up);
            Assert.That(Wait(aim, 1.2f), Is.LessThan(0.1f));
        }

        [Test]
        public void A_second_hand_stops_it_at_once()
        {
            var aim = new WildAim(Wildest);
            Burst(aim, 30, Vector2.up);
            aim.Steady();
            Assert.That(Wait(aim, Frame), Is.LessThan(0.05f));
        }

        [Test]
        public void A_gun_without_it_never_moves() =>
            Assert.That(Burst(new WildAim(0f), 30, Vector2.up), Is.LessThan(0.05f));
    }
}
