using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The rare duck that comes on top of a wave. Here it is called prize, has 1 health and pays 100.</summary>
    public class BonusDuckTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        Hunt hunt;
        EventLog log;
        int gun;

        [SetUp]
        public void SetUp()
        {
            hunt = new Hunt(TestContent.Make(), new SaveData());
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        static LevelDef Level(float chance, params WaveDef[] waves)
        {
            var level = TestContent.Level(waves);
            (level.bonusDuck, level.bonusChance) = ("prize", chance);
            return level;
        }

        /// <summary>One wave with everything in the air.</summary>
        void AllUp(int count, int passMark)
        {
            hunt.StartLevel(Level(1f, TestContent.Wave("plain", count, passMark)), 1);
            for (var i = 0; i < count; i++) hunt.Tick(1);
        }

        IEnumerable<int> Up(string kind) => log.Of<DuckSpawned>().Where(d => d.DuckType == kind).Select(d => d.Duck);

        /// <summary>Lets everything fly away, wave after wave, and says in which waves the prize came along.</summary>
        int[] WavesWithPrize(LevelDef level, int seed)
        {
            hunt = new Hunt(TestContent.Make(), new SaveData());
            hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
            var found = new List<int>();
            var wave = 0;
            hunt.Events.Subscribe<WaveStarted>(started => wave = started.Wave);
            hunt.Events.Subscribe<DuckSpawned>(duck => { if (duck.DuckType == "prize") found.Add(wave); });
            hunt.StartLevel(level, seed);
            while (hunt.InLevel)
            {
                hunt.Tick(1);
                foreach (var duck in log.Of<DuckSpawned>().Select(d => d.Duck).ToArray())
                    if (!hunt.HitDuck(Me, 0, duck)) hunt.DuckGotAway(duck);
            }

            return found.ToArray();
        }

        [Test]
        public void It_comes_on_top_of_the_others()
        {
            AllUp(3, 2);
            Assert.That((Up("plain").Count(), Up("prize").Count()), Is.EqualTo((3, 1)));
            Assert.That(log.Of<WaveStarted>().Single().DuckCount, Is.EqualTo(3));
        }

        [Test]
        public void It_pays_but_does_not_help_you_pass()
        {
            AllUp(3, 1);
            hunt.HitDuck(Me, gun, Up("prize").Single());
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Points, kill.Bonus), Is.EqualTo((100, true)));
            foreach (var duck in Up("plain").ToArray()) hunt.DuckGotAway(duck);
            Assert.That(log.Of<WaveEnded>().Single().Killed, Is.EqualTo(0));
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
        }

        [Test]
        public void Missing_it_does_not_spoil_a_perfect_wave()
        {
            AllUp(3, 1);
            foreach (var duck in Up("plain").ToArray()) hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Of<WaveEnded>(), Is.Empty, "it is still in the air");
            hunt.DuckGotAway(Up("prize").Single());
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.DuckCount, end.PerfectBonus), Is.EqualTo((3, 3, 50)));
            Assert.That(log.Of<DuckKilled>().Select(k => k.Bonus), Has.All.False);
        }

        [Test]
        public void Hitting_it_does_not_make_up_for_a_miss()
        {
            AllUp(3, 1);
            hunt.HitDuck(Me, gun, Up("prize").Single());
            foreach (var duck in Up("plain").Take(2).ToArray()) hunt.HitDuck(Me, gun, duck);
            hunt.DuckGotAway(Up("plain").Last());
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.PerfectBonus), Is.EqualTo((2, 0)));
        }

        [Test]
        public void It_never_comes_after_the_last_group()
        {
            for (var seed = 0; seed < 50; seed++)
            {
                SetUp();
                hunt.StartLevel(Level(1f, TestContent.Wave("plain", 5, 1)), seed);
                // The last of the five goes up after 4 seconds.
                for (var i = 0; i <= 8; i++) hunt.Tick(i == 0 ? 0 : 0.5);
                Assert.That(Up("prize").Count(), Is.EqualTo(1), $"seed {seed}");
            }
        }

        [Test]
        public void It_stays_away_once_the_others_flee()
        {
            hunt.StartLevel(Level(1f, TestContent.Wave("plain", 1000, 1)), 1);
            hunt.Tick(0);
            for (var shot = 0; shot < 5; shot++)
            {
                hunt.Reload(Me, gun);
                hunt.Fire(Me, gun);
                hunt.Tick(0.5);
            }

            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            hunt.Tick(2000);
            Assert.That(Up("prize"), Is.Empty);
        }

        [Test]
        public void It_comes_in_one_wave_at_most_and_in_any_of_them()
        {
            var wave = TestContent.Wave("plain", 1, 1);
            var found = Enumerable.Range(0, 60).Select(seed => WavesWithPrize(Level(1f, wave, wave, wave), seed)).ToArray();
            Assert.That(found.Select(waves => waves.Length), Has.All.EqualTo(1));
            Assert.That(found.Select(waves => waves[0]).Distinct(), Is.EquivalentTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void It_comes_as_often_as_its_chance_says()
        {
            var wave = TestContent.Wave("plain", 1, 1);
            var seeds = new System.Random(5);
            var times = Enumerable.Range(0, 1000).Count(_ => WavesWithPrize(Level(0.3f, wave), seeds.Next()).Length > 0);
            Assert.That(times, Is.InRange(250, 350));
        }

        [Test]
        public void Without_one_nothing_extra_comes() =>
            Assert.That(WavesWithPrize(TestContent.Level(TestContent.Wave("plain", 3, 1)), 1), Is.Empty);

        [Test]
        public void Mistakes_with_it_are_caught()
        {
            var content = TestContent.Make();
            (content.Levels[0].bonusDuck, content.Levels[0].bonusChance) = ("prise", 0.5f);
            content.Levels[1].bonusDuck = "prize";
            (content.Levels[2].bonusDuck, content.Levels[2].bonusChance) = ("prize", 30f);
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "level one: there is no duck called 'prise'", "level two: bonusDuck and bonusChance only work together",
                "level three: bonusChance must be from 0 to 1",
            }));
        }
    }
}
