using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The rules for the little animals: when they come out and what they pay.</summary>
    public class WildlifeTests
    {
        GameContent content;
        Hunt hunt;
        EventLog log;
        int gun, cannon;

        [SetUp]
        public void SetUp() => Start(1);

        void Start(int seed)
        {
            var plain = TestContent.Make();
            content = new GameContent(plain.Weapons.ToArray(), plain.Ducks.ToArray(), plain.Levels.ToArray(), plain.Scoring, plain.Shop.ToArray(),
                plain.Controls, plain.Upgrades.ToArray(), plain.Specials.ToArray(), plain.Looks.ToArray(), Animals());
            hunt = new Hunt(content, new SaveData(), seed);
            log = new EventLog(hunt.Events);
            gun = hunt.AddWeapon("gun").Id;
            cannon = hunt.AddWeapon("cannon").Id;
        }

        static WildlifeDef Animals() => new WildlifeDef
        {
            most = 2, secondsBetween = Range(1f, 1.5f), sideDegrees = 90f, distance = Range(4f, 15f),
            critters = new[] { Animal("mouse"), Animal("mole") },
        };

        static CritterDef Animal(string id) => new CritterDef
            { id = id, size = 1f, points = 10, speed = 3f, hopMetres = 1f, hopHeight = 0.2f, runs = Range(2f, 4f), runMetres = Range(1f, 3f), restSeconds = Range(0f, 1f) };

        static RangeDef Range(float min, float max) => new RangeDef { min = min, max = max };

        void Wait(double seconds)
        {
            for (var i = 0; i < seconds * 10; i++) hunt.Tick(0.1);
        }

        int First()
        {
            Wait(2.1);
            return log.Of<CritterSpawned>()[0].Critter;
        }

        [Test]
        public void They_come_out_without_a_level_but_never_too_many()
        {
            Wait(60);
            Assert.That(hunt.InLevel, Is.False);
            Assert.That(log.Of<CritterSpawned>(), Has.Count.EqualTo(2));
        }

        [Test]
        public void They_come_out_during_a_wave_and_in_the_rest_after_it()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1), TestContent.Wave("plain", 1, 1)), 1);
            var first = First();
            Assert.That(hunt.InWave, Is.True);
            hunt.HitDuck(PlayerId.First, gun, log.Of<DuckSpawned>()[0].Duck);
            Assert.That(hunt.InWave, Is.False);
            hunt.CritterLeft(first);
            var before = log.Of<CritterSpawned>().Count;
            Wait(1.9);
            Assert.That(hunt.InWave, Is.False);
            Assert.That(log.Of<CritterSpawned>().Count, Is.GreaterThan(before));
        }

        [Test]
        public void One_that_leaves_makes_room_for_another()
        {
            var first = First();
            Wait(10);
            Assert.That(hunt.CritterLeft(first), Is.True);
            Assert.That(hunt.CritterLeft(first), Is.False);
            Wait(2.1);
            Assert.That(log.Of<CritterSpawned>(), Has.Count.EqualTo(3));
            Assert.That(log.Of<CritterSpawned>().Select(c => c.Critter), Is.Unique);
        }

        [Test]
        public void A_shot_one_pays_at_once_and_only_once()
        {
            var first = First();
            Assert.That(hunt.HitCritter(PlayerId.First, gun, first), Is.True);
            Assert.That(hunt.HitCritter(PlayerId.First, gun, first), Is.False);
            var killed = log.Of<CritterKilled>().Single();
            Assert.That((killed.Points, killed.Burst), Is.EqualTo((10, false)));
            Assert.That(hunt.Progress.Points, Is.EqualTo(10));
            Assert.That(log.Of<PointsChanged>().Single().Total, Is.EqualTo(10));
        }

        [Test]
        public void A_strong_gun_blows_it_up()
        {
            hunt.HitCritter(PlayerId.First, cannon, First());
            Assert.That(log.Of<CritterKilled>().Single().Burst, Is.True);
        }

        [Test]
        public void Its_points_stay_yours_when_the_level_fails_and_it_does_not_count_as_a_duck()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            hunt.HitCritter(PlayerId.First, gun, First());
            Assert.That(hunt.InWave, Is.True);
            hunt.DuckGotAway(log.Of<DuckSpawned>()[0].Duck);
            var ended = log.Of<LevelEnded>().Single();
            Assert.That((ended.Passed, ended.Points), Is.EqualTo((false, 0)));
            Assert.That(log.Of<WaveEnded>().Single().Killed, Is.EqualTo(0));
            Assert.That(hunt.Progress.Points, Is.EqualTo(10));
        }

        [Test]
        public void The_same_seed_brings_the_same_animals()
        {
            Wait(10);
            var once = log.Of<CritterSpawned>();
            Start(1);
            Wait(10);
            Assert.That(log.Of<CritterSpawned>(), Is.EqualTo(once));
        }

        [Test]
        public void Good_animals_pass_and_bad_ones_are_caught()
        {
            Assert.That(ContentRules.Problems(content), Is.Empty);
            content.Critter("mole").speed = 0f;
            content.Wildlife.sideDegrees = 180f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
                { "critters: sideDegrees must be from 0 to 100", "critter mole: speed must be above 0" }));
        }
    }
}
