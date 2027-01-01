using System;
using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Editor;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>The real thief, on its way to a gun in every slot and off again.</summary>
    public class SwoopTests
    {
        const float DuckLength = 1.2f;

        static void Everywhere(Action<Vector3, float> check)
        {
            var flight = TestContent.Real().Ducks.Single(duck => duck.steals).flight;
            var couch = new GameObject("Test couch").transform;
            var guns = ItemDef.Slots.Select(name => CouchBuilder.Slot(name, couch)).Select(slot => Swoop.Above(slot.position, slot.TransformPoint(0f, 0.06f, 0.15f))).ToArray();
            UnityEngine.Object.DestroyImmediate(couch.gameObject);
            foreach (var gun in guns)
                for (var seed = 0; seed < 40; seed++)
                {
                    var way = Ways(gun, seed);
                    foreach (var route in new IRoute[] { way.swoop, way.getaway })
                        for (var i = 0; i <= 200; i++) check(route.At(route.Length * i / 200f).position, route.SizeAt(route.Length * i / 200f));
                }

            (Swoop swoop, Getaway getaway) Ways(Vector3 gun, int seed)
            {
                var swoop = new Swoop(new FlightPath(flight, seed).At(0f).position, () => gun);
                return (swoop, new Getaway(flight, seed, swoop.At(swoop.Length), swoop.SizeAt(swoop.Length)));
            }
        }

        static (Swoop swoop, Getaway getaway) One(Vector3 gun)
        {
            var flight = TestContent.Real().Ducks.Single(duck => duck.steals).flight;
            var swoop = new Swoop(new FlightPath(flight, 3).At(0f).position, () => gun);
            return (swoop, new Getaway(flight, 3, swoop.At(swoop.Length), swoop.SizeAt(swoop.Length)));
        }

        [Test]
        public void Its_claws_end_up_on_the_gun()
        {
            var gun = new Vector3(-0.35f, 0.85f, 0.4f);
            var (swoop, _) = One(gun);
            var claws = swoop.At(swoop.Length).position + Vector3.down * (Swoop.ClawsBelow * swoop.SizeAt(swoop.Length));
            Assert.That(Vector3.Distance(claws, gun), Is.LessThan(0.01f));
        }

        [Test]
        public void It_never_jumps_or_changes_its_size_all_at_once()
        {
            var (swoop, getaway) = One(new Vector3(0.45f, 0.65f, 0.3f));
            Assert.That(Vector3.Distance(getaway.At(0f).position, swoop.At(swoop.Length).position), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(getaway.At(0f).rotation, swoop.At(swoop.Length).rotation), Is.LessThan(1f));
            const float step = 0.1f;
            foreach (var route in new IRoute[] { swoop, getaway })
                for (var metres = step; metres <= route.Length; metres += step)
                {
                    Assert.That(Vector3.Distance(route.At(metres).position, route.At(metres - step).position), Is.LessThan(step * 1.3f));
                    Assert.That(Quaternion.Angle(route.At(metres).rotation, route.At(metres - step).rotation), Is.LessThan(12f));
                    Assert.That(Mathf.Abs(route.SizeAt(metres) - route.SizeAt(metres - step)), Is.LessThan(0.03f));
                }
        }

        [Test]
        public void It_holds_on_to_the_upper_end_of_a_gun_and_stays_over_the_couch()
        {
            Assert.That(Swoop.Above(new Vector3(0.4f, 0.8f, 0.2f), new Vector3(0.4f, 0.95f, 0.4f)), Is.EqualTo(new Vector3(0.4f, 0.95f, 0.4f)));
            Assert.That(Swoop.Above(new Vector3(0.5f, 0.6f, 0.2f), new Vector3(0.5f, 0.4f, 0.3f)), Is.EqualTo(new Vector3(0.5f, 0.88f, 0.2f)));
        }

        [Test]
        public void It_slows_down_to_grab_the_gun()
        {
            var (swoop, _) = One(new Vector3(0.45f, 0.65f, 0.3f));
            Assert.That(Vector3.Distance(swoop.At(swoop.Length).position, swoop.At(swoop.Length - 0.5f).position), Is.LessThan(0.1f));
        }

        [Test]
        public void It_comes_from_the_front_and_keeps_clear_of_the_ground_the_tv_and_your_face() => Everywhere((at, size) =>
        {
            // Over the couch, and not in it.
            Assert.That(at.y, Is.GreaterThan(0.9f));
            var fromEye = at - SceneBuilder.EyePoint;
            Assert.That(fromEye.magnitude, Is.GreaterThan(0.45f));
            // At the end it goes to a gun beside you.
            if (fromEye.magnitude > 2f) Assert.That(Mathf.Abs(Mathf.Atan2(fromEye.x, fromEye.z)) * Mathf.Rad2Deg, Is.LessThan(80f));
            if (Mathf.Abs(at.x) < 1f && at.z > 2f && at.z < 2.8f) Assert.That(at.y, Is.GreaterThan(1.25f));
        });

        [Test]
        public void It_never_hides_the_view() => Everywhere((at, size) =>
        {
            var fromEye = at - SceneBuilder.EyePoint;
            var degrees = 2f * Mathf.Atan(DuckLength / 2f * size / fromEye.magnitude) * Mathf.Rad2Deg;
            // Only beside you, down at the guns, it may look big. Not where you look to shoot ducks.
            var aside = Vector3.Angle(Vector3.forward, fromEye);
            Assert.That(degrees, Is.LessThan(aside > 35f ? 60f : 32f));
        });

        [Test]
        public void You_have_time_to_save_the_gun()
        {
            var content = TestContent.Real();
            var thief = content.Ducks.Single(duck => duck.steals);
            var fastest = content.Nightmares.SelectMany(level => level.waves).Where(wave => wave.Kinds.Contains(thief.id)).Max(wave => wave.duckSpeed);
            var (swoop, getaway) = One(new Vector3(0.45f, 0.65f, 0.3f));
            Assert.That(swoop.Length / (thief.flight.speed * fastest), Is.InRange(2.5f, 7f));
            Assert.That(getaway.Length / (thief.flight.speed * fastest), Is.InRange(5f, 12f));
        }
    }
}
