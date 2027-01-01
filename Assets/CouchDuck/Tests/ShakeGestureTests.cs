using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ShakeGestureTests
    {
        const float Frame = 1f / 90f;

        ShakeGesture shake;

        // Test content wants 4 strokes of at least 1 metre per second, and no longer than 0.5 seconds from one to the next.
        [SetUp]
        public void SetUp() => shake = new ShakeGesture(TestContent.Make().Controls);

        /// <summary>Swings the end of the barrel back and forth.</summary>
        /// <returns>After how many seconds it was clean, or -1.</returns>
        float Swing(Vector3 reach, float perSecond, float seconds)
        {
            for (var t = 0f; t < seconds; t += Frame)
                if (shake.Step(reach * Mathf.Sin(t * perSecond * 2f * Mathf.PI), Frame)) return t;
            return -1f;
        }

        [TestCase(0.1f, 0f, 0f, TestName = "From side to side")]
        [TestCase(0f, 0.1f, 0f, TestName = "Up and down")]
        [TestCase(0.05f, 0.05f, 0.08f, TestName = "Any other way")]
        public void A_good_shake_cleans_within_a_second(float x, float y, float z) =>
            Assert.That(Swing(new Vector3(x, y, z), 3f, 2f), Is.InRange(0.3f, 1f));

        [Test]
        public void Holding_it_or_waving_it_slowly_does_nothing()
        {
            Assert.That(Swing(new Vector3(0.003f, 0.002f, 0f), 8f, 3f), Is.EqualTo(-1f));
            Assert.That(Swing(new Vector3(0.2f, 0f, 0f), 0.5f, 8f), Is.EqualTo(-1f));
            Assert.That(shake.Done, Is.Zero);
        }

        [Test]
        public void Aiming_from_one_duck_to_the_next_does_nothing()
        {
            for (var i = 0; i < 10; i++)
            {
                var (from, to) = i % 2 == 0 ? (Vector3.left, Vector3.right) : (Vector3.right, Vector3.left);
                for (var t = 0f; t <= 1f; t += Frame) Assert.That(shake.Step(Vector3.Lerp(from, to, t / 0.25f) * 0.3f, Frame), Is.False);
            }
        }

        [Test]
        public void It_shows_how_far_it_is_and_starts_again_after_a_pause()
        {
            Swing(new Vector3(0.1f, 0f, 0f), 3f, 0.3f);
            Assert.That(shake.Done, Is.InRange(0.25f, 0.75f));
            for (var t = 0f; t < 0.6f; t += Frame) shake.Step(Vector3.zero, Frame);
            Assert.That(shake.Done, Is.Zero);
        }

        // The mouse has no hand to shake, so the reload key does it: twice, and quickly.
        [TestCase(90)]
        [TestCase(30)]
        public void Pressing_reload_twice_with_the_mouse_shakes_even_the_shortest_gun(int framesPerSecond)
        {
            shake = new ShakeGesture(TestContent.Real().Controls);
            var flick = new MouseFlick();
            var clean = false;
            for (var i = 0; i < framesPerSecond; i++)
            {
                if (i == 0 || i == framesPerSecond * 45 / 100) flick.Start();
                var tip = Quaternion.Euler(-flick.Bend(12f, 1f / framesPerSecond), 0f, 0f) * new Vector3(0f, 0.069f, 0.15f);
                clean |= shake.Step(tip, 1f / framesPerSecond);
            }

            Assert.That(clean, Is.True);
        }
    }
}
