using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;

namespace CouchDuck.Editor.Balance
{
    /// <summary>Spends the points of the bot: half of what it earns goes into upgrades, the cheapest first, and the rest is saved for the next gun.</summary>
    public sealed class BotShopper
    {
        readonly GameContent content;
        int forUpgrades;

        public BotShopper(GameContent content) => this.content = content;

        /// <param name="earned">In the last level.</param>
        /// <param name="bought">Hears about everything it buys: a gun, or "all" once there is nothing left.</param>
        public SaveData Spend(SaveData save, int earned, Action<string> bought)
        {
            forUpgrades += earned / 2;
            var hunt = new Hunt(content, save);
            while (true)
            {
                var gun = content.Shop.Where(item => !hunt.Owns(item.id)).OrderBy(item => item.price).FirstOrDefault();
                if (gun != null && hunt.Buy(gun.id))
                {
                    bought(gun.id);
                    continue;
                }

                var upgrade = Wanted(hunt).OrderBy(hunt.Upgrades.Price).FirstOrDefault();
                if (gun == null && upgrade == null) bought("all");
                if (upgrade == null) break;
                var price = hunt.Upgrades.Price(upgrade);
                // With every gun on the couch there is nothing left to save for.
                if ((gun != null && price > forUpgrades) || !hunt.Upgrade(upgrade.weapon, upgrade.track)) break;
                forUpgrades = Math.Max(0, forUpgrades - price);
            }

            return hunt.Progress.ToSave();
        }

        /// <summary>A save with every gun and every upgrade there is.</summary>
        public static SaveData Everything(GameContent content)
        {
            var hunt = new Hunt(content, new SaveData { points = int.MaxValue / 2 });
            foreach (var item in content.Shop) hunt.Buy(item.id);
            while (Wanted(hunt, content).ToList() is { Count: > 0 } left)
                foreach (var upgrade in left) hunt.Upgrade(upgrade.weapon, upgrade.track);
            return hunt.Progress.ToSave();
        }

        IEnumerable<Core.Economy.UpgradeDef> Wanted(Hunt hunt) => Wanted(hunt, content);

        static IEnumerable<Core.Economy.UpgradeDef> Wanted(Hunt hunt, GameContent content) => content.Upgrades.Where(upgrade =>
            content.Shop.Any(item => item.weapon == upgrade.weapon && hunt.Owns(item.id)) && !hunt.Upgrades.Finished(upgrade) && hunt.Upgrades.Helps(upgrade));
    }
}
