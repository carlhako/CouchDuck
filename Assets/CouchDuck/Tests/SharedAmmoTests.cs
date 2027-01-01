using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Two guns of a kind. Each holds 3 rounds and brings 5, so there are 10 in all.</summary>
    public class SharedAmmoTests
    {
        static readonly PlayerId Me = PlayerId.First;
        // Enough to fill the couch, together with the two guns, and one more.
        static readonly string[] Cannons = Enumerable.Range(1, ItemDef.Slots.Length - 1).Select(i => $"cannon {i}").ToArray();

        Hunt hunt;
        Weapon gun;
        Weapon twin;
        EventLog log;

        [SetUp]
        public void SetUp() => Load("twin");

        void Load(params string[] owned)
        {
            hunt = new Hunt(WithTwin(), new SaveData { ownedItems = owned, points = 1000 });
            gun = hunt.AddWeapon("gun");
            twin = hunt.AddWeapon("twin");
            log = new EventLog(hunt.Events);
        }

        static GameContent WithTwin()
        {
            var c = TestContent.Make();
            var shop = c.Shop.Append(new ItemDef { id = "twin", name = "Twin", weapon = "gun", slot = "right armrest", price = 50 })
                .Concat(Cannons.Select(id => new ItemDef { id = id, name = id, weapon = "cannon", slot = "left armrest", price = 50 }));
            return new GameContent(c.Weapons.ToArray(), c.Ducks.ToArray(), c.Levels.ToArray(), c.Scoring, shop.ToArray(), c.Controls,
                c.Upgrades.ToArray(), c.Specials.ToArray(), c.Looks.ToArray());
        }

        void StartWave() => hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 50, 1)), 1);

        /// <returns>How many shots went off until there was nothing left to load.</returns>
        int ShootEverything(Weapon with)
        {
            var shots = 0;
            do
            {
                hunt.Tick(1);
                while (hunt.Fire(Me, with.Id))
                {
                    shots++;
                    hunt.Tick(1);
                }
            } while (hunt.Reload(Me, with.Id));
            return shots;
        }

        [Test]
        public void One_gun_can_shoot_the_rounds_of_both()
        {
            StartWave();
            hunt.PickUp(Me, gun.Id);
            Assert.That((gun.Loaded, gun.Reserve), Is.EqualTo((3, 7)));
            Assert.That(ShootEverything(gun), Is.EqualTo(10));
            Assert.That((gun.Reserve, twin.Loaded, twin.Reserve), Is.EqualTo((0, 0, 0)));
        }

        [Test]
        public void The_spare_rounds_go_before_those_in_the_other_gun()
        {
            StartWave();
            hunt.PickUp(Me, gun.Id);
            for (var i = 0; i < 3; i++)
            {
                hunt.Tick(1);
                hunt.Fire(Me, gun.Id);
            }

            hunt.Reload(Me, gun.Id);
            Assert.That((gun.Loaded, gun.Reserve, twin.Loaded), Is.EqualTo((3, 4, 3)));
        }

        [Test]
        public void With_a_gun_in_each_hand_neither_empties_the_other()
        {
            StartWave();
            hunt.PickUp(Me, gun.Id);
            hunt.PickUp(Me, twin.Id);
            Assert.That((gun.Reserve, twin.Reserve), Is.EqualTo((4, 4)));
            Assert.That(ShootEverything(gun), Is.EqualTo(7));
            Assert.That((twin.Loaded, twin.Reserve), Is.EqualTo((3, 0)));
            Assert.That(ShootEverything(twin), Is.EqualTo(3));
        }

        [Test]
        public void A_gun_you_put_down_shares_what_is_left_in_it()
        {
            StartWave();
            hunt.PickUp(Me, gun.Id);
            hunt.PickUp(Me, twin.Id);
            hunt.PutAway(twin.Id);
            Assert.That(gun.Reserve, Is.EqualTo(7));
        }

        [Test]
        public void The_ducks_only_flee_when_the_rounds_of_both_are_gone()
        {
            StartWave();
            hunt.PickUp(Me, gun.Id);
            hunt.PickUp(Me, twin.Id);
            ShootEverything(gun);
            Assert.That(log.Of<DucksFled>(), Is.Empty);
            ShootEverything(twin);
            hunt.Tick(0.1);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_gun_that_is_not_yours_brings_no_ammo_until_you_buy_it()
        {
            Load();
            Assert.That(gun.Reserve, Is.EqualTo(2));
            Assert.That(hunt.Buy("twin"), Is.True);
            Assert.That(gun.Reserve, Is.EqualTo(7));
        }

        [Test]
        public void A_gun_that_leaves_the_couch_takes_its_ammo_along()
        {
            // One gun more than there are slots, so the last one waits at home.
            Load(Cannons.Prepend("twin").ToArray());
            var last = Cannons.Last();
            Assert.That((hunt.Progress.Couch.Has("twin"), hunt.Progress.Couch.Has(last), gun.Reserve), Is.EqualTo((true, false, 7)));
            hunt.PutOnCouch(last, hunt.Progress.Couch.SlotOf("twin"));
            Assert.That((hunt.Progress.Couch.Has("twin"), gun.Reserve), Is.EqualTo((false, 2)));
        }

        [Test]
        public void An_upgrade_counts_for_the_rounds_of_both()
        {
            hunt.Upgrade("gun", "magazine");
            Assert.That((gun.Loaded, gun.Reserve), Is.EqualTo((4, 6)));
        }

        [Test]
        public void Other_kinds_of_guns_keep_their_own_ammo()
        {
            Load("twin", "cannon");
            var cannon = hunt.AddWeapon("cannon");
            Assert.That((cannon.Loaded, cannon.Reserve, gun.Reserve), Is.EqualTo((1, 0, 7)));
        }

        [Test]
        public void Together_they_may_not_hold_more_than_the_counter_can_show()
        {
            var content = WithTwin();
            content.Weapon("gun").ammoPerWave = 52;
            Assert.That(ContentRules.Problems(content), Has.Some.EqualTo("weapon gun: magazine and spare rounds must each stay below 100, the counter has two digits"));
        }
    }
}
