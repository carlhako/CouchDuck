using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Test levels rest for 2 seconds between waves. The gun has 5 rounds a wave, 3 of them loaded.</summary>
    public class LevelTests
    {
        static readonly PlayerId Me = PlayerId.First;

        Hunt hunt;
        EventLog log;
        Weapon gun;

        [SetUp]
        public void SetUp()
        {
            hunt = new Hunt(TestContent.Make(), new SaveData());
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
        }

        /// <summary>Waves of one duck each, so killing it passes and losing it fails.</summary>
        void StartLevel(int waves, int seed = 1) => hunt.StartLevel(
            TestContent.Level(Enumerable.Repeat(TestContent.Wave("plain", 1, 1), waves).ToArray()), seed);

        void PlayWave(bool pass)
        {
            hunt.Tick(0);
            var duck = log.Of<DuckSpawned>().Last().Duck;
            if (pass) hunt.HitDuck(Me, gun.Id, duck);
            else hunt.DuckGotAway(duck);
        }

        void EmptyTheGun()
        {
            while (!gun.Spent)
            {
                hunt.Reload(Me, gun.Id);
                hunt.Fire(Me, gun.Id);
                if (!gun.Spent) hunt.Tick(0.5);
            }
        }

        [Test]
        public void The_first_wave_starts_at_once_and_knows_its_place()
        {
            StartLevel(3);
            Assert.That(log.Of<LevelStarted>().Single().WaveCount, Is.EqualTo(3));
            var wave = log.Of<WaveStarted>().Single();
            Assert.That((wave.Wave, wave.WaveCount), Is.EqualTo((1, 3)));
        }

        [Test]
        public void A_passed_wave_leads_to_the_next_after_a_rest()
        {
            StartLevel(2);
            PlayWave(pass: true);
            Assert.That((hunt.InLevel, hunt.InWave), Is.EqualTo((true, false)));
            hunt.Tick(1.9);
            Assert.That(hunt.InWave, Is.False);
            hunt.Tick(0.2);
            Assert.That(log.Of<WaveStarted>().Last().Wave, Is.EqualTo(2));
        }

        [Test]
        public void Passing_every_wave_passes_the_level()
        {
            StartLevel(2);
            PlayWave(pass: true);
            Assert.That(log.Of<LevelEnded>(), Is.Empty);
            hunt.Tick(2);
            PlayWave(pass: true);
            var end = log.Of<LevelEnded>().Single();
            Assert.That((end.Level, end.Passed), Is.EqualTo(("test", true)));
            Assert.That(hunt.InLevel, Is.False);
        }

        [Test]
        public void A_missed_pass_mark_fails_the_level_and_a_retry_starts_from_wave_one()
        {
            StartLevel(3);
            PlayWave(pass: true);
            hunt.Tick(2);
            PlayWave(pass: false);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
            hunt.Tick(100);
            Assert.That(hunt.InWave, Is.False);

            StartLevel(3);
            Assert.That(log.Of<WaveStarted>().Select(w => w.Wave), Is.EqualTo(new[] { 1, 2, 1 }));
        }

        [Test]
        public void Ammo_comes_back_for_every_wave()
        {
            StartLevel(2);
            hunt.Fire(Me, gun.Id);
            PlayWave(pass: true);
            Assert.That(gun.Loaded, Is.EqualTo(2));
            hunt.Tick(2);
            Assert.That((gun.Loaded, gun.Reserve), Is.EqualTo((3, 2)));
        }

        [Test]
        public void Waves_in_a_level_do_not_repeat_the_same_flights()
        {
            StartLevel(2);
            PlayWave(pass: true);
            hunt.Tick(2);
            PlayWave(pass: true);
            Assert.That(log.Of<DuckSpawned>().Select(d => d.PathSeed).Distinct().Count(), Is.EqualTo(2));
        }

        [Test]
        public void Out_of_ammo_sends_the_ducks_away_and_no_more_come()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 50, 1)), 1);
            EmptyTheGun();
            hunt.Tick(0.01);
            hunt.Tick(100);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            var ducks = log.Of<DuckSpawned>();
            Assert.That(ducks, Has.Count.LessThan(5));

            foreach (var duck in ducks) hunt.DuckGotAway(duck.Duck);
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.DuckCount, end.Passed), Is.EqualTo((0, 50, false)));
        }

        [Test]
        public void The_very_last_bullet_still_counts()
        {
            StartLevel(1);
            EmptyTheGun();
            Assert.That(log.Of<DucksFled>(), Is.Empty);
            hunt.HitDuck(Me, gun.Id, log.Of<DuckSpawned>().Single().Duck);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void Running_dry_with_an_empty_sky_ends_the_wave()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 50, 1)), 1);
            EmptyTheGun();
            foreach (var duck in log.Of<DuckSpawned>()) hunt.DuckGotAway(duck.Duck);
            Assert.That(hunt.InWave, Is.True);
            hunt.Tick(0.01);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
        }

        [Test]
        public void Ducks_stay_while_any_gun_has_a_round_left()
        {
            hunt = new Hunt(TestContent.Make(), new SaveData { ownedItems = new[] { "cannon" } });
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
            hunt.AddWeapon("cannon");
            StartLevel(1);
            EmptyTheGun();
            hunt.Tick(1);
            Assert.That(log.Of<DucksFled>(), Is.Empty);
        }

        [Test]
        public void Rounds_in_a_gun_that_is_not_on_the_couch_do_not_count()
        {
            hunt.AddWeapon("cannon");
            StartLevel(1);
            EmptyTheGun();
            hunt.Tick(1);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
        }
    }
}
