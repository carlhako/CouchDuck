using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ReloadGestureTests
    {
        const float Frame = 1f / 90f;

        ReloadGesture gesture;

        // Test content dips at -40, is raised at 0 and allows 0.3 seconds.
        [SetUp]
        public void SetUp() => gesture = new ReloadGesture(TestContent.Make().Controls);

        /// <summary>Turns the gun steadily and counts reloads.</summary>
        int Swing(float from, float to, float seconds)
        {
            var reloads = 0;
            for (var t = 0f; t <= seconds; t += Frame)
                if (gesture.Step(Mathf.Lerp(from, to, t / seconds), Frame)) reloads++;
            if (gesture.Step(to, Frame)) reloads++;
            return reloads;
        }

        [Test]
        public void Dip_and_flick_reloads_once()
        {
            Assert.That(Swing(10f, -60f, 0.3f), Is.EqualTo(0));
            Assert.That(Swing(-60f, 40f, 0.2f), Is.EqualTo(1));
            Assert.That(Swing(40f, 30f, 0.2f), Is.EqualTo(0));
        }

        [Test]
        public void Resting_in_the_dip_first_is_fine()
        {
            Swing(-60f, -60f, 3f);
            Assert.That(Swing(-60f, 40f, 0.2f), Is.EqualTo(1));
        }

        [Test]
        public void Raising_the_gun_slowly_is_not_a_reload()
        {
            Swing(10f, -60f, 0.3f);
            Assert.That(Swing(-60f, 40f, 1.5f), Is.EqualTo(0));
        }

        [Test]
        public void Swinging_between_ducks_is_not_a_reload()
        {
            for (var i = 0; i < 5; i++)
            {
                Assert.That(Swing(-10f, 70f, 0.1f), Is.EqualTo(0));
                Assert.That(Swing(70f, -10f, 0.1f), Is.EqualTo(0));
            }
        }

        [TestCase(20f, 0.1f, 0.25f, true, TestName = "Slammed down and brought back up is a flick down")]
        [TestCase(20f, 0.4f, 0.12f, false, TestName = "Lowered and whipped up is a flick up")]
        [TestCase(-15f, 0.07f, 0.25f, true, TestName = "A flick down may start below the horizon")]
        public void The_faster_way_counts(float from, float downSeconds, float upSeconds, bool down)
        {
            Swing(from, -60f, downSeconds);
            Assert.That(Swing(-60f, 30f, upSeconds), Is.EqualTo(1));
            Assert.That(gesture.FlickedDown, Is.EqualTo(down));
        }

        [Test]
        public void A_flick_down_long_before_the_reload_does_not_count()
        {
            Swing(20f, -60f, 0.08f);
            Swing(-60f, -60f, 1f);
            Assert.That(Swing(-60f, 30f, 0.2f), Is.EqualTo(1));
            Assert.That(gesture.FlickedDown, Is.False);
        }

        [Test]
        public void Changing_hands_forgets_the_dip()
        {
            Swing(10f, -60f, 0.3f);
            gesture.Reset();
            Assert.That(gesture.Step(20f, Frame), Is.False);
        }

        [TestCase(0f, 0f)]
        [TestCase(30f, 30f)]
        [TestCase(-45f, -45f)]
        public void Pitch_is_measured_from_the_horizon(float up, float expected)
        {
            var barrel = Quaternion.Euler(-up, 130f, 50f) * Vector3.forward;
            Assert.That(ReloadGesture.PitchOf(barrel), Is.EqualTo(expected).Within(0.01f));
        }

        [TestCase(90)]
        [TestCase(20)]
        public void The_mouse_key_acts_out_a_real_reload(int framesPerSecond)
        {
            var flick = new MouseFlick();
            flick.Start();
            var reloads = 0;
            var pitch = 0f;
            for (var i = 0; i < framesPerSecond; i++)
            {
                pitch = flick.Bend(12f, 1f / framesPerSecond);
                if (gesture.Step(pitch, 1f / framesPerSecond)) reloads++;
            }

            Assert.That(reloads, Is.EqualTo(1));
            Assert.That(pitch, Is.EqualTo(12f));
        }
    }
}
