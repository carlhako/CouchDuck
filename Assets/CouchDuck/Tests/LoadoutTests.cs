using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>A shop with a free gun and eight cannons for 100 each, so there is one gun more than the couch can hold.</summary>
    public class LoadoutTests
    {
        const string Left = "left armrest", Right = "right armrest", RightHolster = "right middle holster";
        static readonly string[] AllCannons = { "a", "b", "c", "d", "e", "f", "g", "h" };

        Hunt hunt;
        EventLog log;

        void Load(SaveData save)
        {
            var good = TestContent.Make();
            ItemDef Item(string id, string weapon, string slot, int price) =>
                new ItemDef { id = id, name = id, weapon = weapon, slot = slot, price = price };
            var shop = AllCannons.Select(id => Item(id, "cannon", Left, 100)).Prepend(Item("gun", "gun", Right, 0)).ToArray();
            hunt = new Hunt(new GameContent(good.Weapons.ToArray(), good.Ducks.ToArray(), good.Levels.ToArray(),
                good.Scoring, shop, good.Controls, good.Upgrades.ToArray(),
                good.Specials.ToArray(), good.Looks.ToArray()), save);
            log = new EventLog(hunt.Events);
        }

        void LoadOwning(params string[] items) => Load(new SaveData { points = 1000, ownedItems = items });

        /// <summary>In the order of ItemDef.Slots. The ones you leave out must be empty.</summary>
        void AssertCouch(params string[] expected) => Assert.That(ItemDef.Slots.Select(hunt.Progress.Couch.In),
            Is.EqualTo(expected.Concat(Enumerable.Repeat<string>(null, ItemDef.Slots.Length - expected.Length))));

        [Test]
        public void A_new_player_finds_the_free_gun_in_its_slot()
        {
            LoadOwning();
            AssertCouch(null, "gun", null);
        }

        [Test]
        public void An_old_save_without_a_couch_gets_everything_that_fits()
        {
            LoadOwning(AllCannons);
            AssertCouch("a", "gun", "b", "c", "d", "e", "f", "g");
            Assert.That(hunt.Progress.Couch.Has("h"), Is.False);
        }

        [Test]
        public void A_new_gun_takes_its_own_slot_then_any_empty_one_then_pushes_a_gun_off()
        {
            LoadOwning();
            hunt.Buy("a");
            AssertCouch("a", "gun");
            hunt.Buy("b");
            AssertCouch("a", "gun", "b");
            foreach (var cannon in AllCannons.Skip(2)) hunt.Buy(cannon);
            AssertCouch("h", "gun", "b", "c", "d", "e", "f", "g");
            Assert.That(log.Of<CouchChanged>(), Has.Count.EqualTo(AllCannons.Length));
        }

        [Test]
        public void Guns_on_the_couch_swap_places()
        {
            LoadOwning("a");
            Assert.That(hunt.PutOnCouch("a", Right), Is.True);
            AssertCouch("gun", "a", null);
            Assert.That(hunt.PutOnCouch("a", RightHolster), Is.True);
            AssertCouch("gun", null, "a");
            Assert.That(log.Of<CouchChanged>(), Has.Count.EqualTo(2));
        }

        [Test]
        public void A_gun_from_home_sends_the_other_one_home()
        {
            LoadOwning(AllCannons);
            hunt.PutOnCouch("h", Right);
            AssertCouch("a", "h", "b", "c", "d", "e", "f", "g");
            Assert.That(hunt.Progress.Couch.Has("gun"), Is.False);
        }

        [TestCase("a", Left, Description = "already there")]
        [TestCase("b", Left, Description = "not bought")]
        public void Nothing_changes_without_a_reason(string item, string slot)
        {
            LoadOwning("a");
            Assert.That(hunt.PutOnCouch(item, slot), Is.False);
            AssertCouch("a", "gun", null);
            Assert.That(log.Order, Is.Empty);
        }

        [Test]
        public void During_a_level_guns_trade_places_but_none_joins_from_home()
        {
            LoadOwning(AllCannons);
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.That(hunt.PutOnCouch("h", Left), Is.False);
            Assert.That(hunt.PutOnCouch("a", Right), Is.True);
            AssertCouch("gun", "a", "b", "c", "d", "e", "f", "g");
        }

        [Test]
        public void The_couch_survives_a_save()
        {
            LoadOwning("a", "b", "c", "d");
            hunt.PutOnCouch("d", Right);
            hunt.PutOnCouch("b", Left);
            Load(hunt.Progress.ToSave());
            AssertCouch("b", "d", "a", "c", "gun");
        }

        [Test]
        public void A_save_from_the_couch_with_four_slots_keeps_its_places()
        {
            Load(new SaveData { ownedItems = new[] { "a", "b" }, couch = new[] { "a", "", "gun", "b" } });
            AssertCouch("a", null, "gun", "b");
        }

        [Test]
        public void A_strange_couch_in_the_save_is_put_right()
        {
            Load(new SaveData { ownedItems = new[] { "a" }, couch = new[] { "banana", "a", "a", "", "", "", "", "", "gun" } });
            AssertCouch("gun", "a", null);
            Load(new SaveData { couch = new[] { "c", "", null } });
            AssertCouch(null, "gun", null);
        }
    }
}
