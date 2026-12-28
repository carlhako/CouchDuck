using System.Collections.Generic;
using CouchDuck.Game.Rig;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class PumpGestureTests
    {
        PumpGesture gesture;

        // Test content wants 6 cm back and 4 cm forward.
        [SetUp]
        public void SetUp() => gesture = new PumpGesture(TestContent.Make().Controls);

        /// <summary>Moves the second hand steadily, from and to so many metres from the first.</summary>
        List<PumpStep> Move(float from, float to)
        {
            var steps = new List<PumpStep>();
            for (var i = 0; i <= 20; i++)
            {
                var step = gesture.Step(Mathf.Lerp(from, to, i / 20f));
                if (step != PumpStep.None) steps.Add(step);
            }

            return steps;
        }

        [TestCase(0.34f)]
        [TestCase(0.2f, Description = "arms closer together than the gun is long")]
        public void Back_and_forth_pumps_once(float start)
        {
            Assert.That(Move(start, start - 0.08f), Is.EqualTo(new[] { PumpStep.Back }));
            Assert.That(Move(start - 0.08f, start), Is.EqualTo(new[] { PumpStep.Forward }));
        }

        [Test]
        public void Unsteady_hands_do_not_pump()
        {
            for (var i = 0; i < 5; i++)
            {
                Assert.That(Move(0.34f, 0.3f), Is.Empty);
                Assert.That(Move(0.3f, 0.34f), Is.Empty);
            }
        }

        [Test]
        public void The_pump_follows_the_hand()
        {
            Move(0.34f, 0.31f);
            Assert.That(gesture.Travel, Is.EqualTo(0.03f).Within(0.001f));
            Move(0.31f, 0.26f);
            Assert.That(gesture.Travel, Is.EqualTo(0.08f).Within(0.001f));
        }

        [Test]
        public void Starting_over_forgets_the_pull()
        {
            Move(0.34f, 0.26f);
            gesture.Reset();
            Assert.That(gesture.Travel, Is.Zero);
            Assert.That(Move(0.26f, 0.34f), Is.Empty);
        }

        [TestCase(90)]
        [TestCase(20)]
        public void The_mouse_button_acts_out_a_real_pump(int framesPerSecond)
        {
            var mouse = new MousePump();
            Assert.That(mouse.Step(0f), Is.Zero.Within(0.0001f));
            gesture.Step(0f);
            mouse.Start();
            var pumps = 0;
            for (var i = 0; i < framesPerSecond; i++)
                if (gesture.Step(-mouse.Step(1f / framesPerSecond)) == PumpStep.Forward) pumps++;
            Assert.That(pumps, Is.EqualTo(1));
        }
    }
}
