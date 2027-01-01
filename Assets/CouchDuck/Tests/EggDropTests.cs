using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>Everything the real bomber can drop, at a gun in every slot and in a hand.</summary>
    public class EggDropTests
    {
        // Held up to aim, straight ahead and to both sides.
        static readonly Vector3[] InHand = { new Vector3(0f, 1.1f, 0.55f), new Vector3(-0.3f, 1f, 0.5f), new Vector3(0.35f, 0.95f, 0.45f) };

        static IEnumerable<Vector3> Guns()
        {
            var couch = new GameObject("Test couch").transform;
            try
            {
                return ItemDef.Slots.Select(name => CouchBuilder.Slot(name, couch).TransformPoint(0f, 0.06f, 0.2f)).Concat(InHand).ToArray();
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(couch.gameObject);
            }
        }

        static void Everywhere(Action<EggDrop, Vector3, Vector3, float> check)
        {
            var content = TestContent.Real();
            var bomber = content.Ducks.Single(duck => duck.Drops);
            foreach (var gun in Guns())
                for (var seed = 0; seed < 60; seed++)
                    for (var egg = 0; egg < bomber.drop.most; egg++)
                    {
                        var seconds = bomber.drop.firstSeconds + egg * bomber.drop.everySeconds;
                        var from = new FlightPath(bomber.flight, seed).At(seconds * bomber.flight.speed * (1f + seed % 4 * 0.1f)).position;
                        var drop = new EggDrop(from, () => gun);
                        for (var i = 0; i <= 40; i++) check(drop, gun, drop.At(drop.Length * i / 40f).position, drop.SizeAt(drop.Length * i / 40f));
                    }
        }

        [Test]
        public void It_ends_at_the_gun_wherever_that_has_gone()
        {
            var gun = new Vector3(0.4f, 0.8f, 0.3f);
            var drop = new EggDrop(new Vector3(5f, 9f, 18f), () => gun);
            Assert.That(Vector3.Distance(drop.At(0f).position, new Vector3(5f, 9f, 18f)), Is.LessThan(0.001f));
            gun = new Vector3(-0.2f, 1.2f, 0.5f);
            Assert.That(Vector3.Distance(drop.At(drop.Length).position, gun), Is.LessThan(0.001f));
        }

        [Test]
        public void It_comes_from_the_front_and_keeps_clear_of_the_ground_the_tv_and_your_face() => Everywhere((drop, gun, at, size) =>
        {
            // A gun in a holster hangs lower than that.
            Assert.That(at.y, Is.GreaterThan(Mathf.Min(0.5f, gun.y - 0.01f)));
            var fromEye = at - SceneBuilder.EyePoint;
            Assert.That(fromEye.magnitude, Is.GreaterThan(0.4f));
            // At the end it may go to a gun beside you.
            if (fromEye.magnitude > 2f) Assert.That(Mathf.Abs(Mathf.Atan2(fromEye.x, fromEye.z)) * Mathf.Rad2Deg, Is.LessThan(80f));
            if (Mathf.Abs(at.x) < 1f && at.z > 2f && at.z < 2.8f) Assert.That(at.y, Is.GreaterThan(1.25f));
        });

        // An egg is 60 centimetres long in the sky.
        [Test]
        public void It_never_hides_the_view() => Everywhere((drop, gun, at, size) =>
        {
            var degrees = 2f * Mathf.Atan(0.3f * size / Vector3.Distance(at, SceneBuilder.EyePoint)) * Mathf.Rad2Deg;
            Assert.That(degrees, Is.LessThan(30f));
        });

        [Test]
        public void You_have_time_to_shoot_it()
        {
            var content = TestContent.Real();
            var egg = content.Ducks.Single(duck => duck.splats);
            var fastest = content.Nightmares.SelectMany(level => level.waves).Where(wave => wave.Kinds.Any(kind => content.Duck(kind).Drops)).Max(wave => wave.duckSpeed);
            Everywhere((drop, gun, at, size) => Assert.That(drop.Length / (egg.flight.speed * fastest), Is.InRange(1.5f, 6f)));
        }
    }
}
