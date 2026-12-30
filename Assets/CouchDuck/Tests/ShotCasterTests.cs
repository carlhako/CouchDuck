using System.Collections.Generic;
using CouchDuck.Game.Ducks;
using CouchDuck.Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class ShotCasterTests
    {
        // Far away from whatever scene happens to be open in the editor.
        static readonly Vector3 Here = new Vector3(0f, 5000f, 0f);
        const float Help = 0.2f;
        const float Range = 100f;

        readonly List<GameObject> made = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var thing in made) Object.DestroyImmediate(thing);
            made.Clear();
        }

        /// <summary>A one metre ball.</summary>
        GameObject Ball(float x, float z)
        {
            var ball = new GameObject("Test ball") { hideFlags = HideFlags.HideAndDontSave };
            ball.AddComponent<SphereCollider>();
            ball.transform.position = Here + new Vector3(x, 0f, z);
            made.Add(ball);
            return ball;
        }

        DuckTarget Duck(float x, float z) => Ball(x, z).AddComponent<DuckTarget>();

        static DuckTarget Shoot(out Vector3 end)
        {
            var duck = ShotCaster.Cast(new Ray(Here, Vector3.forward), Help, Range, out end);
            end -= Here;
            return duck;
        }

        [Test]
        public void Hits_the_nearest_duck()
        {
            Duck(0f, 30f);
            var near = Duck(0f, 10f);
            Assert.That(Shoot(out var end), Is.EqualTo(near));
            Assert.That(end.z, Is.EqualTo(9.5f).Within(0.01f));
        }

        [Test]
        public void A_near_miss_counts_but_a_wide_one_does_not()
        {
            var duck = Duck(0.6f, 20f);
            Assert.That(Shoot(out _), Is.EqualTo(duck));
            duck.transform.position += Vector3.right * 0.2f;
            Assert.That(Shoot(out var end), Is.Null);
            Assert.That(end.z, Is.EqualTo(Range).Within(0.01f));
        }

        [Test]
        public void Nothing_is_hit_through_a_wall()
        {
            Ball(0f, 10f);
            Duck(0f, 20f);
            Duck(0.6f, 30f);
            Assert.That(Shoot(out var end), Is.Null);
            Assert.That(end.z, Is.EqualTo(9.5f).Within(0.01f));
        }

        [Test]
        public void A_falling_duck_can_be_hit_also_by_a_near_miss()
        {
            var duck = Duck(0f, 20f);
            duck.Falling = true;
            Assert.That(Shoot(out var end), Is.EqualTo(duck));
            Assert.That(end.z, Is.EqualTo(19.5f).Within(0.01f));
            duck.transform.position += Vector3.right * 0.6f;
            Assert.That(Shoot(out _), Is.EqualTo(duck));
        }

        [TestCase(0f)]
        [TestCase(0.6f)]
        public void A_falling_duck_never_catches_a_bullet_for_a_living_one(float besides)
        {
            Duck(0f, 10f).Falling = true;
            var living = Duck(besides, 30f);
            Assert.That(Shoot(out _), Is.EqualTo(living));
        }

        [Test]
        public void A_falling_duck_behind_a_wall_is_safe()
        {
            Ball(0f, 10f);
            Duck(0f, 20f).Falling = true;
            Assert.That(Shoot(out var end), Is.Null);
            Assert.That(end.z, Is.EqualTo(9.5f).Within(0.01f));
        }

        /// <summary>Two birds right behind each other, in the middle of a big ball that has to be hit first.</summary>
        DuckTarget CrowdOfTwo(float z)
        {
            var def = new Core.Ducks.SwarmShapeDef { name = "dot", rows = new[] { "#" } };
            var crowd = new Crowd(new[] { new CrowdShape(def, 2, 0.01f) }, 2, 0);
            crowd.Arrive(new Crowd.Course { Middle = Here + Vector3.forward * z, Size = 1f });
            var duck = Duck(0f, z);
            duck.GetComponent<SphereCollider>().radius = 5f;
            duck.Crowd = crowd;
            return duck;
        }

        [Test]
        public void In_a_crowd_a_bullet_hits_a_bird_and_not_the_air_between_them()
        {
            var crowd = CrowdOfTwo(20f);
            Assert.That(Shoot(out var end), Is.EqualTo(crowd));
            Assert.That(end.z, Is.EqualTo(20f).Within(0.1f));
            Assert.That(ShotCaster.Cast(new Ray(Here, new Vector3(0.1f, 0f, 1f)), Help, Range, out _), Is.Null, "inside the ball, but past the birds");
        }

        [TestCase(10f)]
        [TestCase(40f)]
        public void Any_other_duck_goes_before_a_crowd(float z)
        {
            CrowdOfTwo(20f);
            var duck = Duck(0f, z);
            Assert.That(Shoot(out _), Is.EqualTo(duck));
        }

        [Test]
        public void A_piercing_bullet_gets_the_ducks_and_the_crowd()
        {
            var crowd = CrowdOfTwo(20f);
            var duck = Duck(0f, 30f);
            Assert.That(ShootThrough(out _), Is.EqualTo(new[] { duck, crowd }));
        }

        static List<DuckTarget> ShootThrough(out Vector3 end)
        {
            var ducks = new List<DuckTarget>();
            ShotCaster.CastThrough(new Ray(Here, Vector3.forward), Help, Range, ducks, out end);
            end -= Here;
            return ducks;
        }

        [Test]
        public void A_piercing_bullet_hits_every_duck_in_line_nearest_first()
        {
            var far = Duck(0.6f, 30f);
            var near = Duck(0f, 10f);
            var middle = Duck(-0.3f, 20f);
            Duck(3f, 15f);
            Assert.That(ShootThrough(out var end), Is.EqualTo(new[] { near, middle, far }));
            Assert.That(end.z, Is.EqualTo(Range).Within(0.01f));
        }

        [Test]
        public void A_piercing_bullet_still_stops_at_a_wall()
        {
            var near = Duck(0f, 10f);
            Ball(0f, 20f);
            Duck(0f, 30f);
            Duck(0.6f, 30f);
            Assert.That(ShootThrough(out var end), Is.EqualTo(new[] { near }));
            Assert.That(end.z, Is.EqualTo(19.5f).Within(0.01f));
        }
    }
}
