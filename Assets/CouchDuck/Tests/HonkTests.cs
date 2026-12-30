using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>
    /// A boss that only gets hurt while it honks. Here it is the granny: 5 health, quiet for 4 seconds, a breath of 1, a honk of 2,
    /// and 2 hits in one honk at most. The gun has 5 rounds a wave.
    /// </summary>
    public class HonkTests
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
            Begin(new SaveData());
        }

        void Begin(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        /// <param name="secondsBetween">Without a number the others take their time, so they stay out of the test.</param>
        static WaveDef GrannyWave(string others = "plain", float secondsBetween = 1000f)
        {
            var wave = TestContent.Wave(others, 1, 0);
            (wave.boss, wave.secondsBetweenGroups) = ("granny", secondsBetween);
            return wave;
        }

        int Start(params WaveDef[] waves)
        {
            hunt.StartLevel(TestContent.Level(waves.Length > 0 ? waves : new[] { GrannyWave() }), 1);
            hunt.Tick(0);
            return Granny;
        }

        int Granny => Last("granny");
        int Last(string type) => log.Of<DuckSpawned>().Last(d => d.DuckType == type).Duck;
        int[] Hits => log.Of<DuckHit>().Where(h => h.DuckType == "granny").Select(h => h.HealthLeft).ToArray();

        void WaitForHonk()
        {
            var before = log.Of<BossHonk>().Count(h => h.Phase == HonkPhase.Honk);
            for (var i = 0; i < 200 && log.Of<BossHonk>().Count(h => h.Phase == HonkPhase.Honk) == before; i++) hunt.Tick(0.1);
        }

        /// <summary>Each time with another shot.</summary>
        void ShootBeak(int times)
        {
            for (var i = 0; i < times; i++)
            {
                hunt.HitDuck(Me, gun, Granny, head: true);
                hunt.Tick(0.01);
            }
        }

        [Test]
        public void It_is_quiet_takes_a_breath_and_honks_again_and_again()
        {
            var granny = Start();
            for (var i = 0; i < 125; i++) hunt.Tick(0.1);
            Assert.That(log.Of<BossHonk>().Select(h => (h.Duck, h.Phase, h.Seconds)), Is.EqualTo(new[]
            {
                (granny, HonkPhase.Breath, 1f), (granny, HonkPhase.Honk, 2f), (granny, HonkPhase.Quiet, 4f), (granny, HonkPhase.Breath, 1f), (granny, HonkPhase.Honk, 2f),
            }));
        }

        [Test]
        public void Shots_get_stuck_in_its_feathers_except_in_the_open_beak()
        {
            var granny = Start();
            Assert.That(hunt.HitDuck(Me, gun, granny, head: true), Is.True, "the bullet did reach it");
            hunt.Tick(4.1);
            hunt.HitDuck(Me, gun, granny, head: true);
            WaitForHonk();
            hunt.HitDuck(Me, gun, granny);
            Assert.That(Hits, Is.Empty);
            Assert.That(log.Of<ShotBounced>(), Has.Count.EqualTo(3));

            ShootBeak(1);
            var hit = log.Of<DuckHit>().Single();
            Assert.That((hit.HealthLeft, hit.Head, hit.Clang), Is.EqualTo((4, false, false)));
        }

        [Test]
        public void Every_shot_costs_it_one_whatever_the_gun()
        {
            var granny = Start();
            var cannon = hunt.AddWeapon("cannon").Id;
            WaitForHonk();
            for (var pellet = 0; pellet < 8; pellet++) hunt.HitDuck(Me, cannon, granny, head: true);
            Assert.That(Hits, Is.EqualTo(new[] { 4 }));
        }

        [Test]
        public void After_enough_hits_it_shuts_its_beak_early()
        {
            Start();
            WaitForHonk();
            ShootBeak(4);
            Assert.That(Hits, Is.EqualTo(new[] { 4, 3 }));
            Assert.That(log.Of<BossHonk>().Last().Phase, Is.EqualTo(HonkPhase.Quiet));

            WaitForHonk();
            ShootBeak(2);
            Assert.That(Hits, Is.EqualTo(new[] { 4, 3, 2, 1 }));
        }

        [Test]
        public void It_goes_down_in_one_piece_whatever_the_gun_and_nobody_shoots_it_again()
        {
            var granny = Start();
            var cannon = hunt.AddWeapon("cannon").Id;
            for (var i = 0; i < 3; i++)
            {
                WaitForHonk();
                hunt.HitDuck(Me, cannon, granny, head: true);
                hunt.Tick(0.01);
                hunt.HitDuck(Me, cannon, granny, head: true);
            }

            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Points, kill.Burst, kill.Headshot, kill.Counts), Is.EqualTo((300, false, false, true)));
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
            Assert.That(hunt.HitFallingDuck(Me, cannon, granny), Is.False);
        }

        [Test]
        public void The_first_time_it_only_flees()
        {
            Start(GrannyWave(), GrannyWave());
            for (var i = 0; i < 3; i++)
            {
                WaitForHonk();
                ShootBeak(2);
            }

            Assert.That(log.Of<BossDrivenOff>().Single().DuckType, Is.EqualTo("granny"));
            Assert.That(log.Of<DuckKilled>(), Is.Empty);
        }

        [Test]
        public void Specials_do_nothing_to_it_but_go_off_in_the_open_beak()
        {
            Begin(new SaveData { points = 1000 });
            foreach (var track in new[] { "magazine", "magazine", "damage", "damage" }) hunt.Upgrade("gun", track);
            Assert.That(hunt.Upgrades.Special("gun") != null);
            var granny = Start();
            Assert.That(hunt.SpecialReached(Me, gun, granny), Is.False);
            hunt.HitDuck(Me, gun, granny, head: true);
            Assert.That(log.Of<SpecialWentOff>(), Is.Empty);
            WaitForHonk();
            hunt.HitDuck(Me, gun, granny, head: true);
            hunt.HitDuck(Me, gun, granny, head: true);
            Assert.That(log.Of<SpecialWentOff>(), Has.Count.EqualTo(1), "once for all pellets of a shot");
        }

        [Test]
        public void An_egg_that_explodes_next_to_it_hurts_also_while_it_is_quiet()
        {
            var granny = Start(GrannyWave("egg", 1f));
            hunt.Tick(1);
            hunt.HitDuck(Me, gun, Last("egg"), head: true);
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Burst, kill.Headshot, kill.Counts), Is.EqualTo((true, false, false)), "an egg has no head");
            Assert.That(hunt.BlastReached(log.Of<DuckExploded>().Single(), granny), Is.True);
            hunt.Tick(0.3);
            Assert.That(Hits, Is.EqualTo(new[] { 3 }));
        }

        [Test]
        public void Ducks_hatch_from_an_egg_that_nobody_shot()
        {
            Start(GrannyWave("egg", 1f));
            hunt.Tick(1);
            var egg = Last("egg");
            hunt.Tick(2.9);
            Assert.That(log.Of<EggHatched>(), Is.Empty);
            hunt.Tick(0.2);
            Assert.That(log.Of<EggHatched>().Single().Duck, Is.EqualTo(egg));
            Assert.That(log.Of<DuckSpawned>().Skip(2).Select(d => (d.DuckType, d.From)), Is.EqualTo(Enumerable.Repeat(("plain", egg), 3)));
            Assert.That(hunt.HitDuck(Me, gun, egg), Is.False, "the egg is gone");
            hunt.HitDuck(Me, gun, Last("plain"));
            Assert.That(log.Of<DuckKilled>().Single().Counts, Is.False);
        }

        [Test]
        public void Nothing_hatches_any_more_once_the_boss_is_gone()
        {
            var granny = Start(GrannyWave("egg", 1f));
            hunt.Tick(1);
            hunt.DuckGotAway(granny);
            hunt.Tick(10);
            Assert.That(log.Of<EggHatched>(), Is.Empty);
        }

        [Test]
        public void An_egg_in_an_ordinary_wave_is_missed_when_it_hatches_and_the_wave_waits_for_its_ducks()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("egg", 1, 1)), 1);
            hunt.Tick(0);
            hunt.Tick(3);
            Assert.That(log.Of<WaveEnded>(), Is.Empty);
            foreach (var duck in log.Of<DuckSpawned>().Skip(1)) hunt.HitDuck(Me, gun, duck.Duck);
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.DuckCount, end.PerfectBonus, end.Passed), Is.EqualTo((0, 1, 0, false)));
        }

        [Test]
        public void Mistakes_with_a_honk_or_an_egg_are_caught()
        {
            content.Levels[0].waves[0] = GrannyWave();
            Assert.That(ContentRules.Problems(content), Is.Empty);
            // Both guns together have six rounds, and more damage does not help.
            content.Duck("granny").health = 7;
            content.Duck("granny").honk.mostHits = 0;
            content.Duck("egg").hatch.duck = "egg";
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck granny: mostHits must be above 0, or nothing hurts it",
                "duck egg: there is no duck called 'egg' that can hatch from it",
                "level one wave 1: too little ammo to reach the pass mark",
            }));
        }
    }
}
