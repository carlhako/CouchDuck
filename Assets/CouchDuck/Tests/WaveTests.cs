using System;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class WaveTests
    {
        static readonly PlayerId Me = PlayerId.First;

        Hunt hunt;
        EventLog log;
        int gun;
        int cannon;

        [SetUp]
        public void SetUp()
        {
            hunt = new Hunt(TestContent.Make(), new SaveData());
            gun = hunt.AddWeapon("gun").Id;
            cannon = hunt.AddWeapon("cannon").Id;
            log = new EventLog(hunt.Events);
        }

        /// <summary>Starts a wave and lets every duck into the air.</summary>
        int[] AllUp(string duck, int count, int passMark, int seed = 1)
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave(duck, count, passMark)), seed);
            for (var i = 0; i < count; i++) hunt.Tick(1);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        [Test]
        public void Ducks_go_up_one_at_a_time()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 3, 2)), 1);
            Assert.That(log.Of<DuckSpawned>(), Is.Empty);
            hunt.Tick(0.01);
            Assert.That(log.Of<DuckSpawned>(), Has.Count.EqualTo(1));
            hunt.Tick(0.9);
            Assert.That(log.Of<DuckSpawned>(), Has.Count.EqualTo(1));
            hunt.Tick(0.1);
            Assert.That(log.Of<DuckSpawned>(), Has.Count.EqualTo(2));
            hunt.Tick(100);
            Assert.That(log.Of<DuckSpawned>().Select(d => d.Duck).Distinct().Count(), Is.EqualTo(3));
        }

        [Test]
        public void Ducks_can_come_in_groups_and_the_last_may_be_smaller()
        {
            var wave = TestContent.Wave("plain", 5, 1);
            wave.groupSize = 2;
            hunt.StartLevel(TestContent.Level(wave), 1);
            foreach (var expected in new[] { 2, 4, 5, 5 })
            {
                hunt.Tick(0.01);
                Assert.That(log.Of<DuckSpawned>(), Has.Count.EqualTo(expected));
                hunt.Tick(1);
            }

            Assert.That(log.Of<DuckSpawned>().Select(d => d.PathSeed).Distinct().Count(), Is.EqualTo(5));
        }

        [Test]
        public void The_same_seed_gives_the_same_flights()
        {
            int[] Flights(int seed)
            {
                SetUp();
                AllUp("plain", 5, 1, seed);
                return log.Of<DuckSpawned>().Select(d => d.PathSeed).ToArray();
            }

            Assert.That(Flights(7), Is.EqualTo(Flights(7)));
            Assert.That(Flights(7), Is.Not.EqualTo(Flights(8)));
        }

        // Test ducks fly at 10 metres per second.
        [TestCase(1f, 10f)]
        [TestCase(0.75f, 7.5f)]
        public void A_wave_can_slow_its_ducks_down(float duckSpeed, float expected)
        {
            var wave = TestContent.Wave("plain", 1, 1);
            wave.duckSpeed = duckSpeed;
            hunt.StartLevel(TestContent.Level(wave), 1);
            hunt.Tick(0);
            Assert.That(log.Of<DuckSpawned>().Single().Speed, Is.EqualTo(expected).Within(0.001f));
        }

        [Test]
        public void A_tough_duck_takes_several_hits()
        {
            var duck = AllUp("tough", 1, 1)[0];
            hunt.HitDuck(Me, gun, duck);
            hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Of<DuckKilled>(), Is.Empty);
            hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Of<DuckHit>().Select(h => h.HealthLeft), Is.EqualTo(new[] { 2, 1, 0 }));
            Assert.That(log.Of<DuckKilled>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_big_gun_kills_a_tough_duck_at_once()
        {
            var duck = AllUp("tough", 1, 1)[0];
            hunt.HitDuck(new PlayerId(1), cannon, duck);
            Assert.That(log.Of<DuckHit>()[0].HealthLeft, Is.EqualTo(0));
            var kill = log.Of<DuckKilled>()[0];
            Assert.That((kill.Player, kill.Weapon, kill.Duck, kill.DuckType),
                Is.EqualTo((new PlayerId(1), cannon, duck, "tough")));
        }

        [Test]
        public void The_gun_that_kills_it_decides_whether_a_duck_drops_or_bursts()
        {
            var ducks = AllUp("tough", 2, 1);
            for (var i = 0; i < 3; i++) hunt.HitDuck(Me, gun, ducks[0]);
            hunt.HitDuck(Me, gun, ducks[1]);
            hunt.HitDuck(Me, cannon, ducks[1]);
            Assert.That(log.Of<DuckKilled>().Select(k => k.Burst), Is.EqualTo(new[] { false, true }));
        }

        [Test]
        public void A_dropped_duck_can_be_blown_up_once_and_that_pays_nothing()
        {
            var ducks = AllUp("plain", 3, 1);
            Assert.That(hunt.HitFallingDuck(Me, gun, ducks[0]), Is.False, "still flying");
            hunt.HitDuck(Me, gun, ducks[0]);
            Assert.That(hunt.HitFallingDuck(Me, gun, ducks[0]), Is.True);
            Assert.That(hunt.HitFallingDuck(Me, gun, ducks[0]), Is.False, "blown up already");
            Assert.That(log.Of<DuckBlownUp>().Select(b => (b.Duck, b.DuckType)), Is.EqualTo(new[] { (ducks[0], "plain") }));
            Assert.That(log.Of<DuckKilled>(), Has.Count.EqualTo(1));

            foreach (var duck in ducks.Skip(1)) hunt.DuckGotAway(duck);
            Assert.That(log.Of<WaveEnded>().Single().Killed, Is.EqualTo(1));
            Assert.That(log.Of<LevelEnded>().Single().Points, Is.EqualTo(10));
        }

        [Test]
        public void A_duck_that_landed_or_burst_cannot_be_blown_up()
        {
            var ducks = AllUp("plain", 3, 1);
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.DuckLanded(ducks[0]);
            hunt.HitDuck(Me, cannon, ducks[1]);
            foreach (var duck in ducks) Assert.That(hunt.HitFallingDuck(Me, gun, duck), Is.False);
        }

        [Test]
        public void The_last_duck_can_still_be_blown_up_when_the_level_is_over()
        {
            var duck = AllUp("plain", 1, 1)[0];
            hunt.HitDuck(Me, gun, duck);
            Assert.That(hunt.InLevel, Is.False);
            Assert.That(hunt.HitFallingDuck(Me, gun, duck), Is.True);
        }

        [Test]
        public void A_duck_only_leaves_once()
        {
            var ducks = AllUp("plain", 3, 1);
            Assert.That(hunt.HitDuck(Me, gun, ducks[0]), Is.True);
            Assert.That(hunt.HitDuck(Me, gun, ducks[0]), Is.False);
            Assert.That(hunt.DuckGotAway(ducks[0]), Is.False);
            Assert.That(hunt.DuckGotAway(ducks[1]), Is.True);
            Assert.That(hunt.HitDuck(Me, gun, ducks[1]), Is.False);
            Assert.That(log.Of<DuckKilled>(), Has.Count.EqualTo(1));
            Assert.That(log.Of<DuckEscaped>(), Has.Count.EqualTo(1));
            Assert.That(hunt.InWave, Is.True);
        }

        [TestCase(2, true)]
        [TestCase(1, false)]
        public void The_pass_mark_decides_the_wave(int kills, bool passed)
        {
            var ducks = AllUp("plain", 3, 2);
            foreach (var duck in ducks.Take(kills)) hunt.HitDuck(Me, gun, duck);
            foreach (var duck in ducks.Skip(kills)) hunt.DuckGotAway(duck);

            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.DuckCount, end.Passed), Is.EqualTo((kills, 3, passed)));
            Assert.That(hunt.InWave, Is.False);
        }

        [Test]
        public void An_empty_sky_does_not_end_the_wave_while_ducks_are_still_to_come()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 2, 1)), 1);
            hunt.Tick(0);
            hunt.HitDuck(Me, gun, log.Of<DuckSpawned>()[0].Duck);
            Assert.That(hunt.InWave, Is.True);
        }

        [Test]
        public void Events_arrive_in_the_order_things_happened()
        {
            var duck = AllUp("plain", 1, 1)[0];
            hunt.Fire(Me, gun);
            hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Order, Is.EqualTo(new[]
            {
                typeof(LevelStarted), typeof(WaveStarted), typeof(DuckSpawned), typeof(ShotFired),
                typeof(DuckHit), typeof(KillStreak), typeof(DuckKilled), typeof(ShotLanded), typeof(WaveEnded), typeof(LevelEnded), typeof(PointsChanged),
            }));
        }

        [Test]
        public void The_next_level_can_start_as_soon_as_one_ends()
        {
            var next = TestContent.Wave("plain", 1, 1);
            void Restart(LevelEnded _)
            {
                hunt.Events.Unsubscribe<LevelEnded>(Restart);
                hunt.StartLevel(TestContent.Level(next), 2);
            }

            hunt.Events.Subscribe<LevelEnded>(Restart);
            var first = AllUp("plain", 1, 1)[0];
            hunt.HitDuck(Me, gun, first);
            Assert.That(hunt.InWave, Is.True);
            hunt.Tick(0);
            Assert.That(log.Of<DuckSpawned>().Last().Duck, Is.Not.EqualTo(first));
        }

        [Test]
        public void Two_levels_cannot_run_at_once()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.Throws<InvalidOperationException>(() => hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1));
        }
    }
}
