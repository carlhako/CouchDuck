using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>A shop with a free gun and four cannons for 100 each, so there is one gun more than the couch can hold.</summary>
    public class LoadoutTests
    {
        const string Left = "left armrest", Right = "right armrest", RightHolster = "right holster";

        Hunt hunt;
        EventLog log;

        void Load(SaveData save)
        {
            var good = TestContent.Make();
            ItemDef Item(string id, string weapon, string slot, int price) =>
                new ItemDef { id = id, name = id, weapon = weapon, slot = slot, price = price };
            var shop = new[]
            {
                Item("gun", "gun", Right, 0), Item("a", "cannon", Left, 100),
                Item("b", "cannon", Left, 100), Item("c", "cannon", Left, 100),
                Item("d", "cannon", Left, 100),
            };
            hunt = new Hunt(new GameContent(good.Weapons.ToArray(), good.Ducks.ToArray(), good.Levels.ToArray(),
                good.Scoring, shop, good.Controls), save);
            log = new EventLog(hunt.Events);
        }

        void LoadOwning(params string[] items) => Load(new SaveData { points = 1000, ownedItems = items });

        /// <summary>Both armrests, then both holsters. The right holster fills first.</summary>
        void AssertCouch(string left, string right, string rightHolster = null, string leftHolster = null) =>
            Assert.That(ItemDef.Slots.Select(hunt.Progress.Couch.In), Is.EqualTo(new[] { left, right, rightHolster, leftHolster }));

        [Test]
        public void A_new_player_finds_the_free_gun_in_its_slot()
        {
            LoadOwning();
            AssertCouch(null, "gun", null);
        }

        [Test]
        public void An_old_save_without_a_couch_gets_everything_that_fits()
        {
            LoadOwning("a", "b", "c", "d");
            AssertCouch("a", "gun", "b", "c");
            Assert.That(hunt.Progress.Couch.Has("d"), Is.False);
        }

        [Test]
        public void A_new_gun_takes_its_own_slot_then_any_empty_one_then_pushes_a_gun_off()
        {
            LoadOwning();
            hunt.Buy("a");
            AssertCouch("a", "gun", null);
            hunt.Buy("b");
            AssertCouch("a", "gun", "b");
            hunt.Buy("c");
            AssertCouch("a", "gun", "b", "c");
            hunt.Buy("d");
            AssertCouch("d", "gun", "b", "c");
            Assert.That(log.Of<CouchChanged>(), Has.Count.EqualTo(4));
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
            LoadOwning("a", "b", "c", "d");
            hunt.PutOnCouch("d", Right);
            AssertCouch("a", "d", "b", "c");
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
        public void The_couch_stays_as_it_is_during_a_level()
        {
            LoadOwning("a");
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.That(hunt.PutOnCouch("a", RightHolster), Is.False);
        }

        [Test]
        public void The_couch_survives_a_save()
        {
            LoadOwning("a", "b", "c", "d");
            hunt.PutOnCouch("d", Right);
            hunt.PutOnCouch("b", Left);
            Load(hunt.Progress.ToSave());
            AssertCouch("b", "d", "a", "c");
        }

        [Test]
        public void A_gun_saved_on_the_old_side_table_is_now_in_the_right_holster()
        {
            Load(new SaveData { ownedItems = new[] { "a" }, couch = new[] { "a", "", "gun" } });
            AssertCouch("a", null, "gun");
        }

        [Test]
        public void A_strange_couch_in_the_save_is_put_right()
        {
            Load(new SaveData { ownedItems = new[] { "a" }, couch = new[] { "banana", "a", "a", "", "gun" } });
            AssertCouch("gun", "a", null);
            Load(new SaveData { couch = new[] { "c", "", null } });
            AssertCouch(null, "gun", null);
        }
    }
}
