using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The crook of the test content has two health. Unless a test says otherwise the gun is in a hand, so it is after the cannon.</summary>
    public class ThiefTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        GameContent content;
        Hunt hunt;
        Weapon gun, cannon;
        EventLog log;

        [SetUp]
        public void SetUp()
        {
            content = TestContent.Make();
            Load(new SaveData { ownedItems = new[] { "cannon" } });
        }

        void Load(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun");
            cannon = hunt.AddWeapon("cannon");
            log = new EventLog(hunt.Events);
            hunt.PickUp(Me, gun.Id);
        }

        DuckSpawned[] Start(int crooks = 1)
        {
            var wave = TestContent.Wave("crook", crooks, 1);
            wave.groupSize = crooks;
            hunt.StartLevel(TestContent.Level(wave, TestContent.Wave("plain", 1, 1)), 1);
            hunt.Tick(0.1);
            return log.Of<DuckSpawned>().ToArray();
        }

        /// <summary>A wave with one crook that has just taken the cannon.</summary>
        /// <returns>The number of the crook.</returns>
        int Robbed()
        {
            var crook = Start().Single().Duck;
            hunt.DuckGotAway(crook);
            Assert.That(cannon.Away, Is.True);
            return crook;
        }

        void Kill(int duck)
        {
            for (var i = 0; i < 2; i++) hunt.HitDuck(Me, gun.Id, duck);
        }

        [Test]
        public void It_goes_for_a_gun_that_nobody_holds()
        {
            for (var i = 0; i < 20; i++)
            {
                Load(new SaveData { ownedItems = new[] { "cannon" } });
                Assert.That(Start().Single().Target, Is.EqualTo(cannon.Id));
            }
        }

        [Test]
        public void It_takes_the_gun_and_is_still_there_to_be_shot()
        {
            var crook = Robbed();
            var theft = log.Of<WeaponStolen>().Single();
            Assert.That((theft.Weapon, theft.WeaponType, theft.Duck, theft.DuckType), Is.EqualTo((cannon.Id, "cannon", crook, "crook")));
            Assert.That(log.Of<DuckEscaped>(), Is.Empty);
            Assert.That(log.Of<WaveEnded>(), Is.Empty);
            Assert.That(hunt.HitDuck(Me, gun.Id, crook), Is.True);
        }

        [Test]
        public void A_stolen_gun_is_no_use_to_anybody()
        {
            Robbed();
            Assert.That(hunt.Fire(Me, cannon.Id), Is.False);
            Assert.That(hunt.Reload(Me, cannon.Id), Is.False);
            Assert.That(log.Of<DryFired>(), Is.Empty);
        }

        [Test]
        public void Shoot_it_and_the_gun_is_back_with_its_rounds()
        {
            var crook = Robbed();
            Kill(crook);
            var back = log.Of<WeaponReturned>().Single();
            Assert.That((back.Weapon, back.Duck, cannon.Away, cannon.Loaded), Is.EqualTo((cannon.Id, crook, false, 1)));
            Assert.That(log.Of<DuckKilled>().Single().Counts, Is.True);
            Assert.That(log.Of<WaveEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void Shot_on_the_way_in_it_takes_nothing()
        {
            var crook = Start().Single().Duck;
            Kill(crook);
            Assert.That(hunt.DuckGotAway(crook), Is.False);
            Assert.That((log.Of<WeaponStolen>().Count, log.Of<WeaponReturned>().Count, cannon.Away), Is.EqualTo((0, 0, false)));
        }

        [Test]
        public void If_it_gets_away_the_gun_is_gone_until_the_wave_is_over()
        {
            var crooks = Start(crooks: 2);
            var thief = crooks.Single(crook => crook.Target == cannon.Id).Duck;
            var other = crooks.Single(crook => crook.Target != cannon.Id).Duck;
            hunt.DuckGotAway(thief);
            hunt.DuckGotAway(thief);
            Assert.That(log.Of<DuckEscaped>().Single().Duck, Is.EqualTo(thief));
            Assert.That((cannon.Away, log.Of<WeaponReturned>().Count), Is.EqualTo((true, 0)));

            Kill(other);
            Assert.That(log.Of<WaveEnded>(), Has.Count.EqualTo(1));
            Assert.That((cannon.Away, log.Of<WeaponReturned>().Single().Duck), Is.EqualTo((false, -1)));
        }

        [Test]
        public void Two_are_never_after_the_same_gun()
        {
            Assert.That(Start(crooks: 2).Select(crook => crook.Target), Is.EquivalentTo(new[] { cannon.Id, -1 }));
        }

        [Test]
        public void Take_the_gun_first_and_it_leaves_with_nothing()
        {
            var crook = Start().Single().Duck;
            hunt.PickUp(Me, cannon.Id);
            hunt.DuckGotAway(crook);
            var failed = log.Of<TheftFailed>().Single();
            Assert.That((failed.Weapon, failed.Duck, cannon.Away), Is.EqualTo((cannon.Id, crook, false)));
            Assert.That(log.Of<DuckEscaped>(), Is.Empty);
            hunt.PutAway(cannon.Id);
            hunt.DuckGotAway(crook);
            Assert.That((log.Of<DuckEscaped>().Count, log.Of<WeaponStolen>().Count), Is.EqualTo((1, 0)));
        }

        [Test]
        public void It_never_takes_the_only_gun()
        {
            Load(new SaveData());
            hunt.PutAway(gun.Id);
            Assert.That(Start().Single().Target, Is.EqualTo(-1));
        }

        [Test]
        public void It_never_takes_the_last_gun_with_rounds_in_it()
        {
            hunt.PutAway(gun.Id);
            hunt.PickUp(Me, cannon.Id);
            var crook = Start().Single();
            Assert.That(crook.Target, Is.EqualTo(gun.Id));
            hunt.Fire(Me, cannon.Id);
            hunt.DuckGotAway(crook.Duck);
            Assert.That((cannon.Spent, gun.Away, log.Of<TheftFailed>().Count), Is.EqualTo((true, false, 1)));
        }

        [Test]
        public void An_empty_gun_is_not_worth_it()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("crook", 2, 1)), 1);
            hunt.Fire(Me, cannon.Id);
            hunt.Tick(0.1);
            Assert.That(log.Of<DuckSpawned>().Single().Target, Is.EqualTo(-1));
        }

        [Test]
        public void A_twin_cannot_load_what_is_in_a_stolen_gun()
        {
            content = Twins();
            hunt = new Hunt(content, new SaveData { ownedItems = new[] { "twin" } });
            gun = hunt.AddWeapon("gun");
            var twin = hunt.AddWeapon("twin");
            log = new EventLog(hunt.Events);
            hunt.PickUp(Me, gun.Id);
            var crook = Start().Single();
            // Two spare ones from each gun, and the three in the twin.
            Assert.That((crook.Target, gun.Reserve), Is.EqualTo((twin.Id, 7)));
            hunt.DuckGotAway(crook.Duck);
            Assert.That(gun.Reserve, Is.EqualTo(4));
            Kill(crook.Duck);
            Assert.That(gun.Reserve, Is.EqualTo(7));
        }

        static GameContent Twins()
        {
            var made = TestContent.Make();
            var shop = made.Shop.Append(new Core.Economy.ItemDef { id = "twin", name = "Twin", weapon = "gun", slot = "right armrest", price = 50 }).ToArray();
            return new GameContent(made.Weapons.ToArray(), made.Ducks.ToArray(), made.Levels.ToArray(), made.Scoring, shop,
                made.Controls, made.Upgrades.ToArray(), made.Specials.ToArray(), made.Looks.ToArray());
        }

        [Test]
        public void The_ducks_flee_when_only_a_stolen_gun_has_rounds_left()
        {
            Robbed();
            while (!gun.Spent)
            {
                hunt.Fire(Me, gun.Id);
                hunt.Reload(Me, gun.Id);
                hunt.Tick(0.6);
            }

            hunt.Tick(0.1);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void Once_the_ducks_flee_it_stops_for_nothing()
        {
            hunt.PutAway(gun.Id);
            var crook = Start().Single().Duck;
            while (!gun.Spent)
            {
                hunt.Fire(Me, gun.Id);
                hunt.Reload(Me, gun.Id);
                hunt.Tick(0.6);
            }

            hunt.Fire(Me, cannon.Id);
            hunt.Tick(0.1);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            hunt.DuckGotAway(crook);
            Assert.That((log.Of<DuckEscaped>().Count, log.Of<WeaponStolen>().Count, log.Of<TheftFailed>().Count), Is.EqualTo((1, 0, 0)));
        }

        [Test]
        public void Mistakes_with_a_thief_are_caught()
        {
            Assert.That(ContentRules.Problems(content), Is.Empty);
            content.Duck("zeppelin").steals = true;
            content.Duck("stinker").steals = true;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck zeppelin: with steals it cannot be an egg or a boss",
                "duck stinker: with splats it cannot be anything else",
            }));
        }
    }
}
