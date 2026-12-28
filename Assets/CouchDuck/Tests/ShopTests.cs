using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The test shop has a free gun and a cannon for 100.</summary>
    public class ShopTests
    {
        Hunt hunt;
        EventLog log;

        void Load(int points, params string[] passed)
        {
            hunt = new Hunt(TestContent.Make(), new SaveData { points = points, passedLevels = passed });
            log = new EventLog(hunt.Events);
        }

        [Test]
        public void Free_items_are_yours_from_the_start()
        {
            Load(0);
            Assert.That((hunt.Owns("gun"), hunt.Owns("cannon")), Is.EqualTo((true, false)));
        }

        [Test]
        public void Buying_takes_the_points_and_says_so()
        {
            Load(130);
            Assert.That(hunt.Buy("cannon"), Is.True);
            Assert.That(hunt.Owns("cannon"), Is.True);
            Assert.That(log.Of<ItemBought>().Single().Item, Is.EqualTo("cannon"));
            Assert.That(log.Of<PointsChanged>().Single().Total, Is.EqualTo(30));
        }

        [TestCase(99, "cannon")]
        [TestCase(500, "gun")]
        public void Too_expensive_or_already_owned_changes_nothing(int points, string item)
        {
            Load(points);
            Assert.That(hunt.Buy(item), Is.False);
            Assert.That(hunt.Progress.Points, Is.EqualTo(points));
            Assert.That(log.Order, Is.Empty);
        }

        [Test]
        public void Nothing_is_paid_for_twice()
        {
            Load(500);
            hunt.Buy("cannon");
            Assert.That(hunt.Buy("cannon"), Is.False);
            Assert.That(hunt.Progress.Points, Is.EqualTo(400));
        }

        [Test]
        public void The_shop_is_closed_during_a_level()
        {
            Load(500);
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.That(hunt.Buy("cannon"), Is.False);
        }

        [Test]
        public void What_you_bought_survives_a_save()
        {
            Load(100);
            hunt.Buy("cannon");
            hunt = new Hunt(TestContent.Make(), hunt.Progress.ToSave());
            Assert.That(hunt.Owns("cannon"), Is.True);
        }

        [Test]
        public void Passing_a_level_opens_only_the_next_one()
        {
            Load(0);
            Assert.That(new[] { "one", "two", "three" }.Select(hunt.IsOpen), Is.EqualTo(new[] { true, false, false }));
            Load(0, "one");
            Assert.That(new[] { "one", "two", "three" }.Select(hunt.IsOpen), Is.EqualTo(new[] { true, true, false }));
        }

        [Test]
        public void Shop_mistakes_are_caught()
        {
            var content = TestContent.Make();
            var cannon = content.Item("cannon");
            cannon.weapon = "canon";
            cannon.slot = "ceiling";
            content.Item("gun").price = 5;
            Assert.That(ContentRules.Problems(content), Is.SupersetOf(new[]
            {
                "shop: nothing is free, so a new player has no gun",
                "shop cannon: there is no weapon called 'canon'",
                "shop cannon: there is no slot called 'ceiling'",
            }));
        }
    }
}
