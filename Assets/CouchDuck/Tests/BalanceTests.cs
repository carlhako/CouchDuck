using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Editor.Balance;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The bot behind tools/balance.ps1. How hard a level should be is not tested here, only that the bot can be trusted.</summary>
    public class BalanceTests
    {
        GameContent content;
        Dictionary<string, BotShape> shapes;
        SaveData everything;

        [OneTimeSetUp]
        public void Load()
        {
            (content, shapes) = BotShapes.FromScene();
            everything = BotShopper.Everything(content);
        }

        BotResult Play(string level, SaveData save, int seed, BotSkill skill = null) => new BotGame(content, shapes, skill ?? new BotSkill()).Play(content.Level(level), save, seed);

        [Test]
        public void It_knows_every_duck() => Assert.That(shapes.Keys, Is.EquivalentTo(content.Ducks.Select(duck => duck.id)));

        [Test]
        public void The_same_seed_gives_the_same_game()
        {
            BotResult one = Play("sunset-5", everything, 7), two = Play("sunset-5", everything, 7);
            Assert.That((two.Passed, two.Points, two.Seconds), Is.EqualTo((one.Passed, one.Points, one.Seconds)));
            Assert.That(two.Killed, Is.EqualTo(one.Killed));
        }

        [Test]
        public void It_never_gets_stuck_and_finds_out_how_to_beat_every_boss()
        {
            foreach (var level in content.Levels)
            {
                var results = Enumerable.Range(1, 3).Select(seed => Play(level.id, everything, seed)).ToList();
                Assert.That(results.Any(result => result.Stuck), Is.False, level.id);
                Assert.That(results.Any(result => result.Passed), level.id);
            }
        }

        // Losing is part of these, so it gets more tries.
        [Test]
        public void Every_nightmare_can_be_passed_with_finished_guns()
        {
            foreach (var level in content.Nightmares)
                Assert.That(Enumerable.Range(1, 20).Any(seed => Play(level.id, everything, seed).Passed), level.id);
        }

        [Test]
        public void Worse_aim_means_fewer_ducks()
        {
            int Ducks(BotSkill skill) => Enumerable.Range(1, 6).Sum(seed => Play("dawn-1", new SaveData(), seed, skill).Killed.Sum());
            Assert.That(Ducks(new BotSkill { WobbleDegrees = 6f }), Is.LessThan(Ducks(new BotSkill()) * 0.7f));
        }

        [Test]
        public void Everything_is_everything()
        {
            Assert.That(everything.ownedItems, Is.EquivalentTo(content.Shop.Where(item => item.price > 0).Select(item => item.id)));
            Assert.That(everything.specials, Is.EquivalentTo(content.Specials.Select(special => special.weapon)));
        }

        [Test]
        public void It_buys_what_it_can_afford_and_saves_half_for_the_next_gun()
        {
            var bought = new List<string>();
            var shopper = new BotShopper(content);
            var price = content.Item("second-pistol").price;
            var save = shopper.Spend(new SaveData { points = price + 1000 }, 1000, bought.Add);
            Assert.That(bought, Is.EqualTo(new[] { "second-pistol" }));
            Assert.That(save.points, Is.InRange(500, 999));
            Assert.That(save.upgrades, Is.Not.Empty);
        }
    }
}
