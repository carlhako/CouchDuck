using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Plain test ducks pay 10. Combos last 2 seconds and stop at 3. A perfect wave pays 50.</summary>
    public class ScoreTests
    {
        static readonly PlayerId Me = PlayerId.First;
        static readonly PlayerId You = new PlayerId(1);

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

        /// <summary>One wave, with every duck already in the air.</summary>
        int[] AllUp(int count, int passMark, string duck = "plain")
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave(duck, count, passMark)), 1);
            hunt.Tick(100);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        [Test]
        public void Quick_kills_build_a_combo_up_to_the_limit()
        {
            foreach (var duck in AllUp(5, 1))
            {
                hunt.HitDuck(Me, gun, duck);
                hunt.Tick(1.9);
            }

            Assert.That(log.Of<DuckKilled>().Select(k => k.Combo), Is.EqualTo(new[] { 1, 2, 3, 3, 3 }));
            Assert.That(log.Of<DuckKilled>().Select(k => k.Points), Is.EqualTo(new[] { 10, 20, 30, 30, 30 }));
        }

        [Test]
        public void Waiting_too_long_drops_the_combo()
        {
            var ducks = AllUp(4, 1);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.HitDuck(Me, gun, ducks[1]);
            hunt.Tick(2.1);
            hunt.HitDuck(Me, gun, ducks[2]);
            Assert.That(log.Of<DuckKilled>().Select(k => k.Combo), Is.EqualTo(new[] { 1, 2, 1 }));
        }

        [Test]
        public void Only_a_kill_builds_the_combo()
        {
            var duck = AllUp(1, 1, "tough")[0];
            for (var i = 0; i < 3; i++) hunt.HitDuck(Me, gun, duck);
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Combo, kill.Points), Is.EqualTo((1, 30)));
        }

        [Test]
        public void Each_player_has_their_own_combo_but_the_points_are_shared()
        {
            var ducks = AllUp(4, 3);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.HitDuck(You, gun, ducks[1]);
            hunt.HitDuck(Me, gun, ducks[2]);
            hunt.DuckGotAway(ducks[3]);
            Assert.That(log.Of<DuckKilled>().Select(k => k.Combo), Is.EqualTo(new[] { 1, 1, 2 }));
            Assert.That(log.Of<LevelEnded>().Single().Points, Is.EqualTo(40));
        }

        [Test]
        public void Hitting_every_duck_pays_a_bonus()
        {
            foreach (var duck in AllUp(2, 1)) hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Of<WaveEnded>().Single().PerfectBonus, Is.EqualTo(50));
            Assert.That(hunt.Progress.Points, Is.EqualTo(10 + 20 + 50));
        }

        [Test]
        public void One_missed_duck_is_not_perfect()
        {
            var ducks = AllUp(2, 1);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.DuckGotAway(ducks[1]);
            Assert.That(log.Of<WaveEnded>().Single().PerfectBonus, Is.EqualTo(0));
            Assert.That(hunt.Progress.Points, Is.EqualTo(10));
        }

        [Test]
        public void A_passed_level_adds_to_the_bank_and_is_remembered()
        {
            Load(new SaveData { points = 1000 });
            hunt.HitDuck(Me, gun, AllUp(1, 1)[0]);
            Assert.That(log.Of<PointsChanged>().Single().Total, Is.EqualTo(1060));
            Assert.That(hunt.Progress.HasPassed("test"), Is.True);
        }

        [Test]
        public void A_failed_level_pays_nothing()
        {
            Load(new SaveData { points = 1000 });
            var ducks = AllUp(3, 3);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.HitDuck(Me, gun, ducks[1]);
            hunt.DuckGotAway(ducks[2]);

            var end = log.Of<LevelEnded>().Single();
            Assert.That((end.Passed, end.Points), Is.EqualTo((false, 30)));
            Assert.That(hunt.Progress.Points, Is.EqualTo(1000));
            Assert.That(hunt.Progress.HasPassed("test"), Is.False);
            Assert.That(log.Of<PointsChanged>(), Is.Empty);
        }

        [Test]
        public void Points_from_a_failed_try_do_not_carry_into_the_next()
        {
            var ducks = AllUp(2, 2);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.DuckGotAway(ducks[1]);
            log.Clear();
            foreach (var duck in AllUp(2, 2)) hunt.HitDuck(Me, gun, duck);
            Assert.That(hunt.Progress.Points, Is.EqualTo(10 + 20 + 50));
        }

        [Test]
        public void Points_grow_over_every_wave_of_the_level()
        {
            var wave = TestContent.Wave("plain", 1, 1);
            hunt.StartLevel(TestContent.Level(wave, wave), 1);
            for (var i = 0; i < 2; i++)
            {
                hunt.Tick(0);
                hunt.HitDuck(Me, gun, log.Of<DuckSpawned>().Last().Duck);
                Assert.That(hunt.Progress.Points, Is.EqualTo(i * 130));
                hunt.Tick(2);
            }
        }

        [Test]
        public void Progress_survives_a_save()
        {
            Load(new SaveData { points = 70, passedLevels = new[] { "b", "a" } });
            Load(hunt.Progress.ToSave());
            Assert.That(hunt.Progress.Points, Is.EqualTo(70));
            Assert.That(hunt.Progress.HasPassed("a") && hunt.Progress.HasPassed("b"), Is.True);
            Assert.That(hunt.Progress.HasPassed("c"), Is.False);
        }
    }
}
