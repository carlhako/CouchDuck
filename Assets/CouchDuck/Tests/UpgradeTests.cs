using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The test gun has a magazine of 3 and 5 rounds. Its magazine grows by 1 per step, for 10 and then 20 points.</summary>
    public class UpgradeTests
    {
        GameContent content;
        Hunt hunt;
        Weapon gun;
        EventLog log;

        [SetUp]
        public void SetUp() => content = TestContent.Make();

        void Load(int points, params SavedUpgrade[] upgrades) => Load(new SaveData { points = points, upgrades = upgrades });

        void Load(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
        }

        static SavedUpgrade Saved(string weapon, string track, int steps) => new SavedUpgrade { weapon = weapon, track = track, steps = steps };

        /// <summary>Puts a duck with 3 health in the first level.</summary>
        void AddToughDuck() => content.Levels[0].waves[0].duck = "tough";

        [Test]
        public void An_upgrade_costs_points_and_improves_the_gun_at_once()
        {
            Load(15);
            hunt.Fire(PlayerId.First, gun.Id);
            Assert.That(hunt.Upgrade("gun", "magazine"), Is.True);
            Assert.That((gun.Magazine, gun.Loaded, gun.Reserve), Is.EqualTo((4, 4, 1)));
            Assert.That(log.Of<UpgradeBought>().Single().WeaponType, Is.EqualTo("gun"));
            Assert.That(log.Of<UpgradeBought>().Single().Track, Is.EqualTo("magazine"));
            Assert.That(log.Of<PointsChanged>().Single().Total, Is.EqualTo(5));
        }

        [Test]
        public void Steps_get_their_own_price_and_then_run_out()
        {
            Load(100);
            Assert.That(new[] { 1, 2, 3 }.Select(_ => hunt.Upgrade("gun", "magazine")), Is.EqualTo(new[] { true, true, false }));
            Assert.That((gun.Magazine, hunt.Progress.Points), Is.EqualTo((5, 70)));
        }

        [Test]
        public void Too_expensive_changes_nothing()
        {
            Load(9);
            Assert.That(hunt.Upgrade("gun", "magazine"), Is.False);
            Assert.That((gun.Magazine, hunt.Progress.Points), Is.EqualTo((3, 9)));
            Assert.That(log.Order, Is.Empty);
        }

        [Test]
        public void Only_guns_you_own_can_be_upgraded()
        {
            Load(120);
            Assert.That(hunt.Upgrade("cannon", "ammo"), Is.False);
            hunt.Buy("cannon");
            Assert.That(hunt.Upgrade("cannon", "ammo"), Is.True);
        }

        [Test]
        public void Nothing_is_upgraded_during_a_level()
        {
            Load(100);
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.That(hunt.Upgrade("gun", "magazine"), Is.False);
        }

        [Test]
        public void Two_guns_of_a_kind_both_get_better_and_others_do_not()
        {
            Load(100);
            var second = hunt.AddWeapon("gun");
            var cannon = hunt.AddWeapon("cannon");
            hunt.Upgrade("gun", "magazine");
            Assert.That((gun.Magazine, second.Magazine, cannon.Magazine), Is.EqualTo((4, 4, 1)));
            Assert.That(content.Weapon("gun").magazine, Is.EqualTo(3), "the content itself must stay as it was");
        }

        [Test]
        public void Upgrades_survive_a_save()
        {
            Load(100);
            hunt.Upgrade("gun", "magazine");
            Load(hunt.Progress.ToSave());
            Assert.That((gun.Magazine, hunt.Progress.Points), Is.EqualTo((4, 90)));
        }

        [Test]
        public void A_strange_save_is_put_right()
        {
            Load(0, Saved("gun", "magazine", 99), Saved("banana", "ammo", 1), Saved("gun", null, 1), Saved("cannon", "ammo", -4));
            Assert.That((gun.Magazine, hunt.AddWeapon("cannon").Reserve), Is.EqualTo((5, 0)));
        }

        [Test]
        public void Damage_is_only_sold_while_a_duck_needs_it()
        {
            Load(100);
            Assert.That(hunt.Upgrade("gun", "damage"), Is.False);
            Assert.That(hunt.Progress.Points, Is.EqualTo(100));

            AddToughDuck();
            Load(100);
            Assert.That(hunt.Upgrade("gun", "damage"), Is.True);
            Assert.That(gun.Damage, Is.EqualTo(2));
        }

        [Test]
        public void More_damage_kills_a_tough_duck_with_fewer_bullets()
        {
            AddToughDuck();
            Load(0, Saved("gun", "damage", 2));
            hunt.StartLevel(content.Level("one"), 1);
            hunt.Tick(1);
            hunt.HitDuck(PlayerId.First, gun.Id, log.Of<DuckSpawned>().First().Duck);
            Assert.That(log.Of<DuckKilled>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void Mistakes_in_an_upgrade_are_caught()
        {
            var magazine = content.Upgrade("gun", "magazine");
            magazine.eachStep[0].stat = "magazin";
            magazine.prices[1] = 0;
            content.Upgrade("cannon", "ammo").weapon = "canon";
            Assert.That(ContentRules.Problems(content), Is.EquivalentTo(new[]
            {
                "upgrade gun magazine: 'magazin' is not a number that can be upgraded",
                "upgrade gun magazine: every price must be above 0",
                "upgrade canon ammo: there is no weapon called 'canon'",
            }));
        }

        [Test]
        public void An_upgrade_that_would_break_the_gun_is_caught()
        {
            content.Upgrade("gun", "magazine").eachStep[0].add = 2f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "upgraded weapon gun: ammoPerWave must fill at least one magazine" }));
        }
    }
}
