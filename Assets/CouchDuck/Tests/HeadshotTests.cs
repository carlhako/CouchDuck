using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using CouchDuck.Game.Ducks;
using NUnit.Framework;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>The gun drops ducks and does 1 damage. Plain ducks have 1 health and pay 10, tough ones 3 and 30, and ones with a helmet 2 and 30. A headshot pays 5 extra.</summary>
    public class HeadshotTests
    {
        static readonly PlayerId Me = PlayerId.First;

        Hunt hunt;
        EventLog log;
        int gun;

        [SetUp]
        public void SetUp() => Load(new SaveData());

        void Load(SaveData save)
        {
            hunt = new Hunt(TestContent.Make(), save);
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        int[] AllUp(string duck, int count, int passMark)
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave(duck, count, passMark)), 1);
            hunt.Tick(100);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        [Test]
        public void A_headshot_bursts_the_duck_with_any_gun()
        {
            var ducks = AllUp("plain", 3, 1);
            hunt.HitDuck(Me, gun, ducks[0], true);
            hunt.HitDuck(Me, gun, ducks[1]);
            Assert.That(log.Of<DuckKilled>().Select(k => (k.Headshot, k.Burst)), Is.EqualTo(new[] { (true, true), (false, false) }));
        }

        [Test]
        public void A_headshot_pays_extra_and_the_combo_multiplies_that_too()
        {
            var ducks = AllUp("plain", 3, 1);
            hunt.HitDuck(Me, gun, ducks[0], true);
            hunt.HitDuck(Me, gun, ducks[1], true);
            Assert.That(log.Of<DuckKilled>().Select(k => k.Points), Is.EqualTo(new[] { 15, 30 }));
        }

        [Test]
        public void Only_the_hit_that_kills_it_decides()
        {
            var ducks = AllUp("tough", 2, 1);
            foreach (var head in new[] { true, true, false }) hunt.HitDuck(Me, gun, ducks[0], head);
            Assert.That(log.Of<DuckHit>().Select(h => h.Head), Is.EqualTo(new[] { true, true, false }));
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Headshot, kill.Burst, kill.Points), Is.EqualTo((false, false, 30)));
        }

        [Test]
        public void A_headshot_counts_as_one_hit_for_the_pass_mark()
        {
            var ducks = AllUp("plain", 3, 2);
            hunt.HitDuck(Me, gun, ducks[0], true);
            foreach (var duck in ducks.Skip(1)) hunt.DuckGotAway(duck);
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.Passed), Is.EqualTo((1, false)));
        }

        [Test]
        public void A_special_that_spreads_is_never_a_headshot()
        {
            Load(new SaveData { specials = new[] { "gun" } });
            var ducks = AllUp("plain", 3, 1);
            hunt.HitDuck(Me, gun, ducks[0], true);
            Assert.That(hunt.SpecialReached(Me, gun, ducks[1]), Is.True);
            Assert.That(log.Of<DuckKilled>().Select(k => k.Headshot), Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void A_shot_on_a_hard_head_clangs_and_is_an_ordinary_hit()
        {
            var ducks = AllUp("helmet", 2, 1);
            foreach (var head in new[] { true, false }) hunt.HitDuck(Me, gun, ducks[0], head);
            foreach (var head in new[] { false, true }) hunt.HitDuck(Me, gun, ducks[1], head);
            Assert.That(log.Of<DuckHit>().Select(h => (h.HealthLeft, h.Head, h.Clang)),
                Is.EqualTo(new[] { (1, false, true), (0, false, false), (1, false, false), (0, false, true) }));
            // The second one pays double for the combo, and nothing extra for the head.
            Assert.That(log.Of<DuckKilled>().Select(k => (k.Headshot, k.Burst, k.Points)), Is.EqualTo(new[] { (false, false, 30), (false, false, 60) }));
        }

        [Test]
        public void Any_other_head_never_clangs()
        {
            hunt.HitDuck(Me, gun, AllUp("tough", 1, 1)[0], true);
            var hit = log.Of<DuckHit>().Single();
            Assert.That((hit.Head, hit.Clang), Is.EqualTo((true, false)));
        }

        // The head is 20 metres away, half a metre in front of the middle of the duck and a bit higher.
        [TestCase(0f, 0f, 1f, true)]
        [TestCase(0.14f, 0f, 1f, true)]
        [TestCase(0.17f, 0f, 1f, false)]
        [TestCase(0f, -0.17f, 1f, false)]
        [TestCase(0.09f, 0f, 0.5f, true)]
        [TestCase(0.14f, 0f, 0.5f, false)]
        public void Only_a_shot_through_the_head_is_a_headshot(float besides, float above, float size, bool expected)
        {
            var made = new GameObject("Test duck", typeof(SphereCollider)) { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var duck = made.AddComponent<DuckTarget>();
                duck.Configure(new Vector3(0f, 0.2f, 0.5f), 0.1f);
                // Flying from left to right.
                made.transform.SetPositionAndRotation(new Vector3(3f, 8f, 20f), Quaternion.Euler(0f, 90f, 0f));
                made.transform.localScale = Vector3.one * size;
                Assert.That(Vector3.Distance(duck.Head, new Vector3(3f + 0.5f * size, 8f + 0.2f * size, 20f)), Is.LessThan(0.001f));

                var aim = new Ray(duck.Head + new Vector3(besides, above, -20f), Vector3.forward);
                Assert.That(duck.IsHeadshot(aim, 0.05f), Is.EqualTo(expected));
            }
            finally
            {
                Object.DestroyImmediate(made);
            }
        }
    }
}
