using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Ducks that explode, and waves with two kinds of ducks. The bomb has 1 health, and its blast does 3 damage after 0.2 seconds.</summary>
    public class BlastTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        GameContent content;
        Hunt hunt;
        EventLog log;
        int gun;

        [SetUp]
        public void SetUp()
        {
            content = TestContent.Make();
            hunt = new Hunt(content, new SaveData());
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        static WaveDef Mixed(string duck, string guest, int every, int count, int passMark = 1)
        {
            var wave = TestContent.Wave(duck, count, passMark);
            (wave.guest, wave.guestEvery) = (guest, every);
            return wave;
        }

        /// <summary>Starts the wave and lets every duck into the air.</summary>
        int[] AllUp(WaveDef wave)
        {
            hunt.StartLevel(TestContent.Level(wave), 1);
            for (var i = 0; i < wave.count; i++) hunt.Tick(1);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        /// <summary>Stands in for the game: every explosion reaches these ducks.</summary>
        void Reach(params int[] ducks) => hunt.Events.Subscribe<DuckExploded>(blast =>
        {
            foreach (var duck in ducks) hunt.BlastReached(blast, duck);
        });

        int[] Killed => log.Of<DuckKilled>().Select(k => k.Duck).ToArray();

        [Test]
        public void Every_so_many_ducks_is_a_guest()
        {
            AllUp(Mixed("plain", "bomb", 3, 7));
            Assert.That(log.Of<DuckSpawned>().Select(d => d.DuckType), Is.EqualTo(new[] { "plain", "plain", "bomb", "plain", "plain", "bomb", "plain" }));
        }

        [Test]
        public void Every_duck_keeps_its_own_health_and_points()
        {
            var ducks = AllUp(Mixed("tough", "plain", 2, 2));
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.HitDuck(Me, gun, ducks[1]);
            Assert.That(log.Of<DuckHit>().Select(h => h.HealthLeft), Is.EqualTo(new[] { 2, 0 }));
            Assert.That(log.Of<DuckKilled>().Single().Points, Is.EqualTo(10));
        }

        [Test]
        public void A_guest_can_be_the_tough_duck_that_makes_damage_worth_buying()
        {
            content.Levels[0].waves[0] = Mixed("plain", "tough", 2, 3);
            Assert.That(new Hunt(content, new SaveData()).Upgrades.Helps(content.Upgrade("gun", "damage")), Is.True);
        }

        [Test]
        public void The_blast_takes_a_moment_and_then_takes_tough_ducks_along()
        {
            var ducks = AllUp(Mixed("tough", "bomb", 3, 3, 3));
            Reach(ducks[0], ducks[1]);
            hunt.HitDuck(Me, gun, ducks[2]);
            var blast = log.Of<DuckExploded>().Single();
            Assert.That((blast.Player, blast.Duck, blast.DuckType, blast.Reach), Is.EqualTo((Me, ducks[2], "bomb", 5f)));
            hunt.Tick(0.1);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[2] }));
            hunt.Tick(0.11);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[2], ducks[0], ducks[1] }));
            // The gun drops its ducks, but nothing that was in an explosion stays in one piece.
            Assert.That(log.Of<DuckKilled>().Select(k => (k.Player, k.Combo, k.Burst, k.Headshot)),
                Is.EqualTo(new[] { (Me, 1, true, false), (Me, 2, true, false), (Me, 3, true, false) }));
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void One_explosion_sets_off_the_next()
        {
            var ducks = AllUp(TestContent.Wave("bomb", 3, 1));
            hunt.Events.Subscribe<DuckExploded>(blast => hunt.BlastReached(blast, blast.Duck + 1));
            hunt.HitDuck(Me, gun, ducks[0]);
            for (var step = 1; step <= 3; step++)
            {
                Assert.That(Killed, Is.EqualTo(ducks.Take(step)));
                hunt.Tick(0.21);
            }

            Assert.That(log.Of<LevelEnded>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_blast_is_too_late_for_a_duck_that_is_gone()
        {
            var ducks = AllUp(Mixed("plain", "bomb", 4, 4));
            Reach(ducks);
            hunt.HitDuck(Me, gun, ducks[3]);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.DuckGotAway(ducks[1]);
            hunt.Tick(0.3);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[3], ducks[0], ducks[2] }));
            Assert.That(log.Of<WaveEnded>().Single().Killed, Is.EqualTo(3));
        }

        [Test]
        public void Any_other_duck_does_not_explode()
        {
            hunt.HitDuck(Me, gun, AllUp(TestContent.Wave("plain", 1, 1))[0]);
            Assert.That(log.Of<DuckExploded>(), Is.Empty);
        }

        [Test]
        public void Mistakes_in_an_explosion_are_caught()
        {
            content.Duck("plain").blastReach = 5f;
            content.Duck("bomb").blastSeconds = 3f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck plain: a duck that explodes needs both blastReach and blastDamage", "duck bomb: blastSeconds must be from 0 to 1",
            }));
        }

        [Test]
        public void Mistakes_with_guests_are_caught()
        {
            content.Levels[0].waves[0] = Mixed("plain", "bmob", 2, 3);
            content.Levels[1].waves[0] = Mixed("plain", "bomb", 0, 3);
            content.Levels[2].waves[0] = Mixed("plain", null, 2, 3);
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "level one wave 1: there is no duck called 'bmob'",
                "level two wave 1: guest and guestEvery only work together", "level three wave 1: guest and guestEvery only work together",
            }));
        }
    }
}
