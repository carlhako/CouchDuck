using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stats;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The test gun has 3 rounds in the magazine, fires twice per second and does 1 damage.</summary>
    public class ShotStatsTests
    {
        static readonly PlayerId Me = PlayerId.First;
        static readonly PlayerId You = new PlayerId(1);

        Hunt hunt;
        EventLog log;
        int gun, cannon;

        [SetUp]
        public void SetUp() => Load(new SaveData());

        void Load(SaveData save)
        {
            hunt = new Hunt(TestContent.Make(), save);
            gun = hunt.AddWeapon("gun").Id;
            cannon = hunt.AddWeapon("cannon").Id;
            log = new EventLog(hunt.Events);
        }

        int[] AllUp(int count, int passMark, string duck = "plain")
        {
            log.Clear();
            hunt.StartLevel(TestContent.Level(TestContent.Wave(duck, count, passMark)), 1);
            hunt.Tick(100);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        void Shoot(PlayerId player, int weapon, params int[] ducks)
        {
            hunt.Tick(1);
            Assert.That(hunt.Fire(player, weapon), Is.True);
            foreach (var duck in ducks) hunt.HitDuck(player, weapon, duck);
        }

        static (int, int, int, int) Numbers(ShotTally t) => (t.Shots, t.Hits, t.Kills, t.Headshots);

        [Test]
        public void Hits_and_misses_are_counted_for_each_gun()
        {
            var ducks = AllUp(4, 4);
            Shoot(Me, gun, ducks[0]);
            Shoot(Me, gun);
            Shoot(Me, gun, ducks[1]);
            Shoot(Me, cannon);
            var stats = hunt.Progress.Shots;
            Assert.That(Numbers(stats.Of(Me, "gun")), Is.EqualTo((3, 2, 2, 0)));
            Assert.That(Numbers(stats.Of(Me, "cannon")), Is.EqualTo((1, 0, 0, 0)));
            Assert.That((stats.Of(Me, "gun").Percent, stats.Total(Me).Percent), Is.EqualTo((66, 50)));
        }

        [Test]
        public void One_shot_is_one_hit_however_many_ducks_it_gets()
        {
            var ducks = AllUp(4, 4);
            Shoot(Me, gun, ducks[0], ducks[1], ducks[2]);
            Assert.That(Numbers(hunt.Shots.Wave.Total(Me)), Is.EqualTo((1, 1, 3, 0)));
            Assert.That(log.Of<ShotLanded>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_headshot_counts_only_when_it_kills()
        {
            var ducks = AllUp(3, 3, "tough");
            hunt.Tick(1);
            hunt.Fire(Me, gun);
            hunt.HitDuck(Me, gun, ducks[0], head: true);
            Assert.That(Numbers(hunt.Shots.Wave.Total(Me)), Is.EqualTo((1, 1, 0, 0)));
            hunt.Tick(1);
            hunt.Fire(Me, cannon);
            hunt.HitDuck(Me, cannon, ducks[1], head: true);
            Assert.That(Numbers(hunt.Shots.Wave.Of(Me, "cannon")), Is.EqualTo((1, 1, 1, 1)));
        }

        [Test]
        public void Shots_outside_a_wave_do_not_count()
        {
            Assert.That(hunt.Fire(Me, gun), Is.True);
            Assert.That(hunt.Progress.Shots.Total(), Is.EqualTo(default(ShotTally)));
        }

        [Test]
        public void The_shot_that_ends_the_level_is_in_the_numbers_already()
        {
            var seen = default(ShotTally);
            hunt.Events.Subscribe<LevelEnded>(_ => seen = hunt.Shots.Level.Total());
            var duck = AllUp(1, 1)[0];
            Shoot(Me, gun);
            Shoot(Me, gun, duck);
            Assert.That(Numbers(seen), Is.EqualTo((2, 1, 1, 0)));
        }

        [Test]
        public void A_new_wave_and_a_new_level_start_at_zero_but_the_stats_go_on()
        {
            var wave = TestContent.Wave("plain", 1, 1);
            hunt.StartLevel(TestContent.Level(wave, wave), 1);
            hunt.Tick(0);
            Shoot(Me, gun, log.Of<DuckSpawned>().Last().Duck);
            hunt.Tick(2);
            hunt.Tick(0);
            Assert.That((hunt.Shots.Wave.Total().Shots, hunt.Shots.Level.Total().Shots), Is.EqualTo((0, 1)));
            Shoot(Me, gun, log.Of<DuckSpawned>().Last().Duck);
            Assert.That((hunt.Shots.Wave.Total().Shots, hunt.Shots.Level.Total().Shots), Is.EqualTo((1, 2)));

            AllUp(1, 1);
            Assert.That((hunt.Shots.Level.Total().Shots, hunt.Progress.Shots.Total().Shots), Is.EqualTo((0, 2)));
        }

        [Test]
        public void A_miss_starts_the_row_again()
        {
            var ducks = AllUp(5, 5);
            Shoot(Me, gun, ducks[0]);
            Shoot(Me, gun, ducks[1]);
            Shoot(Me, gun);
            hunt.Reload(Me, gun);
            Shoot(Me, gun, ducks[2]);
            Assert.That(log.Of<ShotLanded>().Select(s => s.InARow), Is.EqualTo(new[] { 1, 2, 1 }));
        }

        [Test]
        public void Players_do_not_share_their_numbers()
        {
            var ducks = AllUp(3, 3);
            Shoot(Me, gun);
            Shoot(You, cannon, ducks[0]);
            Assert.That((hunt.Shots.Wave.Total(Me).Percent, hunt.Shots.Wave.Total(You).Percent), Is.EqualTo((0, 100)));
            Assert.That(hunt.Shots.Wave.Total().Percent, Is.EqualTo(50));
        }

        [Test]
        public void Bouncing_off_a_boss_is_still_a_hit()
        {
            var ship = AllUp(1, 1, "zeppelin")[0];
            Shoot(Me, gun, ship);
            Assert.That(log.Of<ShotBounced>(), Has.Count.EqualTo(1));
            Assert.That(Numbers(hunt.Shots.Wave.Total(Me)), Is.EqualTo((1, 1, 0, 0)));
        }

        [Test]
        public void The_stats_survive_a_save_also_after_a_failed_level()
        {
            var ducks = AllUp(2, 2);
            Shoot(Me, gun, ducks[0]);
            Shoot(You, cannon);
            hunt.DuckGotAway(ducks[1]);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
            Load(hunt.Progress.ToSave());
            Assert.That(Numbers(hunt.Progress.Shots.Of(Me, "gun")), Is.EqualTo((1, 1, 1, 0)));
            Assert.That(Numbers(hunt.Progress.Shots.Of(You, "cannon")), Is.EqualTo((1, 0, 0, 0)));
        }
    }
}
