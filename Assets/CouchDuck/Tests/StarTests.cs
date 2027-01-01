using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class StarTests
    {
        static readonly PlayerId Me = PlayerId.First;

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

        static ChallengeDef Task(string kind, int goal, int wave = 0, string weapon = null, string duck = null) =>
            new ChallengeDef { task = "Do it", kind = kind, goal = goal, wave = wave, weapon = weapon, duck = duck };

        static LevelDef Level(ChallengeDef challenge, int aimMark, params WaveDef[] waves)
        {
            var level = TestContent.Level(waves);
            (level.challenge, level.aimMark) = (challenge, aimMark);
            return level;
        }

        /// <summary>Starts a level where all ducks of the wave are up at once.</summary>
        int[] Start(ChallengeDef challenge, string duck = "plain", int count = 3, int passMark = 1, int aimMark = 0, int waves = 1)
        {
            log.Clear();
            hunt.StartLevel(Level(challenge, aimMark, Enumerable.Repeat(TestContent.Wave(duck, count, passMark), waves).ToArray()), 1);
            hunt.Tick(100);
            return Ducks();
        }

        int[] Ducks() => log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();

        void Shoot(int weapon, params int[] ducks)
        {
            hunt.Tick(1);
            hunt.Fire(Me, weapon);
            foreach (var duck in ducks) hunt.HitDuck(Me, weapon, duck);
        }

        void Finish()
        {
            foreach (var duck in Ducks()) hunt.DuckGotAway(duck);
            Assert.That(hunt.InLevel, Is.False);
        }

        bool Has(Star star) => hunt.Progress.Stars.Has("test", star);

        [Test]
        public void The_first_star_is_for_passing_and_old_saves_have_it()
        {
            Load(new SaveData { passedLevels = new[] { "one" } });
            Assert.That(new[] { Star.Passed, Star.Aim, Star.Challenge }.Select(star => hunt.Progress.Stars.Has("one", star)), Is.EqualTo(new[] { true, false, false }));
        }

        [TestCase(50, true)]
        [TestCase(51, false)]
        public void Aim_has_to_reach_the_mark(int mark, bool earned)
        {
            var ducks = Start(null, aimMark: mark);
            Shoot(gun, ducks[0]);
            Shoot(gun);
            Finish();
            Assert.That((Has(Star.Passed), Has(Star.Aim)), Is.EqualTo((true, earned)));
        }

        [Test]
        public void A_failed_level_gives_no_stars()
        {
            var ducks = Start(Task(ChallengeDef.Kills, 1, duck: "plain"), passMark: 2, aimMark: 1);
            Shoot(gun, ducks[0]);
            Finish();
            Assert.That((Has(Star.Aim), Has(Star.Challenge), log.Of<StarEarned>().Count), Is.EqualTo((false, false, 0)));
        }

        [Test]
        public void Each_star_comes_once_right_before_the_level_ends_and_can_take_another_try()
        {
            Shoot(gun, Start(Task(ChallengeDef.Headshots, 1), aimMark: 100)[0]);
            Finish();
            Assert.That(log.Of<StarEarned>().Select(s => (s.Level, s.Star)), Is.EqualTo(new[] { ("test", Star.Aim) }));
            var order = log.Order.ToList();
            Assert.That(order.IndexOf(typeof(StarEarned)), Is.EqualTo(order.IndexOf(typeof(LevelEnded)) - 1));

            var ducks = Start(Task(ChallengeDef.Headshots, 1), aimMark: 100);
            hunt.Fire(Me, gun);
            hunt.HitDuck(Me, gun, ducks[0], head: true);
            Finish();
            Assert.That(log.Of<StarEarned>().Select(s => s.Star), Is.EqualTo(new[] { Star.Challenge }));
        }

        [Test]
        public void Stars_survive_a_save()
        {
            Shoot(gun, Start(Task(ChallengeDef.Headshots, 1), aimMark: 100)[0]);
            Finish();
            Load(hunt.Progress.ToSave());
            Assert.That((Has(Star.Passed), Has(Star.Aim), Has(Star.Challenge)), Is.EqualTo((true, true, false)));
        }

        [TestCase(false, true)]
        [TestCase(true, false)]
        public void One_shot_with_another_gun_is_too_many(bool useCannon, bool earned)
        {
            var ducks = Start(Task(ChallengeDef.OtherGuns, 0, weapon: "gun"));
            // Playing around before the wave would not count, but this does.
            Shoot(useCannon ? cannon : gun, ducks[0]);
            Finish();
            Assert.That(Has(Star.Challenge), Is.EqualTo(earned));
        }

        [TestCase(1, false)]
        [TestCase(2, true)]
        public void A_reload_only_counts_in_its_own_wave(int wave, bool earned)
        {
            var first = Start(Task(ChallengeDef.Reloads, 0, wave: wave), waves: 2);
            Shoot(gun, first[0]);
            Assert.That(hunt.Reload(Me, gun), Is.True);
            foreach (var duck in first) hunt.DuckGotAway(duck);
            Shoot(gun);
            // In the rest nobody counts.
            hunt.Reload(Me, gun);
            hunt.Tick(2);
            hunt.Tick(100);
            Shoot(gun, Ducks()[3]);
            Finish();
            Assert.That(Has(Star.Challenge), Is.EqualTo(earned));
        }

        [Test]
        public void Shots_in_a_row_from_before_the_level_do_not_help()
        {
            var ducks = Start(Task(ChallengeDef.InARow, 3));
            foreach (var duck in ducks.Take(2)) Shoot(gun, duck);
            Finish();
            ducks = Start(Task(ChallengeDef.InARow, 3));
            foreach (var duck in ducks.Take(2)) Shoot(gun, duck);
            Finish();
            Assert.That(Has(Star.Challenge), Is.False);
            ducks = Start(Task(ChallengeDef.InARow, 3));
            foreach (var duck in ducks) Shoot(gun, duck);
            Assert.That(Has(Star.Challenge), Is.True);
        }

        [TestCase(2, true)]
        [TestCase(3, false)]
        public void Ducks_of_one_shot_are_counted_together(int goal, bool earned)
        {
            var ducks = Start(Task(ChallengeDef.OneShot, goal), count: 4);
            Shoot(gun, ducks[0], ducks[1]);
            Shoot(gun, ducks[2]);
            Finish();
            Assert.That(Has(Star.Challenge), Is.EqualTo(earned));
        }

        [Test]
        public void Perfect_waves_and_kinds_of_ducks_count()
        {
            Shoot(gun, Start(Task(ChallengeDef.Perfect, 1)));
            Assert.That(Has(Star.Challenge), Is.True);

            Load(new SaveData());
            Shoot(gun, Start(Task(ChallengeDef.Kills, 3, duck: "bomb"), passMark: 3));
            Assert.That(Has(Star.Challenge), Is.False);
        }

        [TestCase(1, true)]
        [TestCase(0, false)]
        public void Hatched_eggs_have_a_limit(int goal, bool earned)
        {
            hunt.StartLevel(Level(Task(ChallengeDef.Hatched, goal), 0, TestContent.Wave("egg", 2, 1)), 1);
            hunt.Tick(0);
            hunt.Tick(1);
            hunt.HitDuck(Me, gun, Ducks()[1]);
            hunt.Tick(3);
            Assert.That(log.Of<EggHatched>().Count, Is.EqualTo(1));
            Finish();
            Assert.That(Has(Star.Challenge), Is.EqualTo(earned));
        }

        [Test]
        public void Every_level_of_the_game_has_three_stars()
        {
            foreach (var level in TestContent.Real().AllLevels)
                Assert.That(level.Stars, Is.EqualTo(new[] { Star.Passed, Star.Aim, Star.Challenge }), level.id);
        }

        // The words are written by hand, so they can go wrong when somebody changes a number.
        [Test]
        public void The_words_of_a_challenge_match_its_numbers()
        {
            foreach (var level in TestContent.Real().AllLevels)
            {
                var c = level.challenge;
                if (c.goal > 1) Assert.That(c.task, Does.Contain(c.goal.ToString()), level.id);
                if (c.wave > 0) Assert.That(c.task, Does.Contain($"wave {c.wave}"), level.id);
                if (c.weapon is { Length: > 0 }) Assert.That(c.task.ToLowerInvariant(), Does.Contain(c.weapon), level.id);
                if (c.duck is { Length: > 0 }) Assert.That(c.task, Does.Contain(c.duck), level.id);
            }
        }

        [Test]
        public void Mistakes_in_the_file_are_caught()
        {
            string Problem(ChallengeDef challenge)
            {
                var content = TestContent.Make();
                content.Level("one").challenge = challenge;
                return string.Join("\n", ContentRules.Problems(content));
            }

            Assert.That(Problem(Task(ChallengeDef.Kills, 3, duck: "plain")), Is.Empty);
            Assert.That(Problem(Task("banana", 1)), Does.StartWith("level one challenge: kind must be"));
            Assert.That(Problem(Task(ChallengeDef.Kills, 4, duck: "plain")), Does.Contain("nobody can reach"));
            Assert.That(Problem(Task(ChallengeDef.Perfect, 1, wave: 2)), Does.Contain("there is no wave 2"));
            Assert.That(Problem(Task(ChallengeDef.OtherGuns, 0, weapon: "cannon")), Does.Contain("not a gun that everyone has"));
            Assert.That(Problem(Task(ChallengeDef.Reloads, 0, weapon: "gun")), Does.Contain("only work together"));
        }
    }
}
