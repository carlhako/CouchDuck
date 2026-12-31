using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class AchievementTests
    {
        static readonly PlayerId Me = PlayerId.First;

        Hunt hunt;
        EventLog log;
        int gun, cannon;

        static GameContent With(params AchievementDef[] achievements)
        {
            var plain = TestContent.Make();
            return new GameContent(plain.Weapons.ToArray(), plain.Ducks.ToArray(), plain.Levels.ToArray(), plain.Scoring, plain.Shop.ToArray(),
                plain.Controls, plain.Upgrades.ToArray(), plain.Specials.ToArray(), plain.Looks.ToArray(), null, achievements);
        }

        static AchievementDef Goal(string kind, int goal, string weapon = null, string duck = null) =>
            new AchievementDef { id = "it", name = "It", task = "Do it", group = "All", kind = kind, goal = goal, weapon = weapon, duck = duck };

        void Load(AchievementDef achievement, SaveData save = null)
        {
            hunt = new Hunt(With(achievement), save ?? new SaveData());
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

        void Shoot(int weapon, params int[] ducks)
        {
            hunt.Tick(1);
            hunt.Fire(Me, weapon);
            foreach (var duck in ducks) hunt.HitDuck(Me, weapon, duck);
        }

        int Progress => hunt.Progress.Achievements.Progress("it");
        int Earned => log.Of<AchievementEarned>().Count;

        [Test]
        public void It_comes_once_when_the_goal_is_reached()
        {
            Load(Goal(AchievementDef.Kills, 2));
            var ducks = AllUp(4, 1);
            Shoot(gun, ducks[0]);
            Assert.That((Progress, Earned), Is.EqualTo((1, 0)));
            Shoot(gun, ducks[1], ducks[2]);
            Assert.That((Progress, Earned, hunt.Progress.Achievements.Has("it")), Is.EqualTo((3, 1, true)));
        }

        [Test]
        public void Only_the_right_gun_counts()
        {
            Load(Goal(AchievementDef.Kills, 5, weapon: "cannon"));
            var ducks = AllUp(3, 1);
            Shoot(gun, ducks[0]);
            Shoot(cannon, ducks[1]);
            Assert.That(Progress, Is.EqualTo(1));
        }

        [Test]
        public void Only_the_right_duck_counts()
        {
            Load(Goal(AchievementDef.Kills, 5, duck: "bomb"));
            Shoot(gun, AllUp(1, 1)[0]);
            Shoot(gun, AllUp(1, 1, "bomb")[0]);
            Assert.That(Progress, Is.EqualTo(1));
        }

        [Test]
        public void Ducks_killed_by_one_shot_are_not_added_to_those_of_the_next()
        {
            Load(Goal(AchievementDef.OneShot, 3));
            var ducks = AllUp(6, 1);
            Shoot(gun, ducks[0], ducks[1]);
            Shoot(gun, ducks[2]);
            Assert.That((Progress, Earned), Is.EqualTo((2, 0)));
            Shoot(gun, ducks[3], ducks[4], ducks[5]);
            Assert.That((Progress, Earned), Is.EqualTo((3, 1)));
        }

        [Test]
        public void Shots_in_a_row_remember_the_best()
        {
            Load(Goal(AchievementDef.InARow, 5));
            var ducks = AllUp(4, 1);
            Shoot(gun, ducks[0]);
            Shoot(gun, ducks[1]);
            Shoot(gun);
            Shoot(cannon, ducks[2]);
            Assert.That(Progress, Is.EqualTo(2));
        }

        [TestCase(1, true)]
        [TestCase(2, false)]
        public void Accuracy_only_counts_in_a_passed_level(int passMark, bool counts)
        {
            Load(Goal(AchievementDef.Accuracy, 50));
            var ducks = AllUp(2, passMark);
            Shoot(gun);
            Shoot(gun, ducks[0]);
            Assert.That(Progress, Is.EqualTo(0));
            hunt.DuckGotAway(ducks[1]);
            Assert.That((Progress, Earned), Is.EqualTo(counts ? (50, 1) : (0, 0)));
        }

        [Test]
        public void Headshots_perfect_waves_and_falling_ducks_count()
        {
            Load(Goal(AchievementDef.Headshots, 1));
            hunt.HitDuck(Me, gun, AllUp(1, 1)[0], head: true);
            Assert.That(Earned, Is.EqualTo(1));

            Load(Goal(AchievementDef.Perfect, 1));
            var duck = AllUp(1, 1)[0];
            hunt.HitDuck(Me, gun, duck);
            Assert.That(Earned, Is.EqualTo(1));

            Load(Goal(AchievementDef.BlownUp, 1));
            duck = AllUp(1, 1)[0];
            hunt.HitDuck(Me, gun, duck);
            Assert.That(Earned, Is.EqualTo(0));
            hunt.HitFallingDuck(Me, gun, duck);
            Assert.That(Earned, Is.EqualTo(1));
        }

        [Test]
        public void What_you_buy_and_unlock_counts()
        {
            Load(Goal(AchievementDef.Guns, 2), new SaveData { points = 100 });
            Assert.That(Progress, Is.EqualTo(1));
            hunt.Buy("cannon");
            Assert.That(Earned, Is.EqualTo(1));

            Load(Goal(AchievementDef.Specials, 1), new SaveData { points = 30 });
            hunt.Upgrade("gun", "magazine");
            Assert.That(Earned, Is.EqualTo(0));
            hunt.Upgrade("gun", "magazine");
            Assert.That(Earned, Is.EqualTo(1));
        }

        [Test]
        public void An_old_save_gets_what_it_already_earned()
        {
            Load(Goal(AchievementDef.Levels, 2), new SaveData { passedLevels = new[] { "one", "two", "gone" } });
            Assert.That((Progress, hunt.Progress.Achievements.Has("it")), Is.EqualTo((2, true)));
        }

        [Test]
        public void It_survives_a_save_and_a_higher_goal()
        {
            Load(Goal(AchievementDef.Kills, 1));
            Shoot(gun, AllUp(2, 1)[0]);
            Load(Goal(AchievementDef.Kills, 10), hunt.Progress.ToSave());
            Assert.That((Progress, hunt.Progress.Achievements.Has("it")), Is.EqualTo((1, true)));
        }

        [Test]
        public void Mistakes_in_the_file_are_caught()
        {
            Assert.That(ContentRules.Problems(With(Goal(AchievementDef.Kills, 5, "gun", "plain"))), Is.Empty);
            Assert.That(ContentRules.Problems(With(Goal("banana", 1))).Single(), Does.StartWith("achievement it: kind must be"));
            Assert.That(ContentRules.Problems(With(Goal(AchievementDef.Levels, 4))).Single(), Does.Contain("nobody can reach"));
            Assert.That(ContentRules.Problems(With(Goal(AchievementDef.Kills, 1, "gnu"))).Single(), Does.Contain("no weapon called 'gnu'"));
            Assert.That(ContentRules.Problems(With(Goal(AchievementDef.Perfect, 1, duck: "plain"))).Single(), Does.Contain("only work with kills"));
        }

        // These say "every" on the TV, so they have to grow along with the game.
        [Test]
        public void Every_means_every()
        {
            var real = TestContent.Real();
            Assert.That(real.Achievement("couch-potato").goal, Is.EqualTo(real.Levels.Count));
            Assert.That(real.Achievement("full-couch").goal, Is.EqualTo(real.Shop.Count));
            Assert.That(real.Achievement("show-off").goal, Is.EqualTo(real.Specials.Count));
            Assert.That(real.Achievements.Where(a => !string.IsNullOrEmpty(a.weapon)).Select(a => a.weapon), Is.EquivalentTo(real.Weapons.Select(w => w.id)));
        }
    }
}
