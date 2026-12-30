using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Economy
{
    /// <summary>How far each gun has been improved, and what that makes of it. Only Hunt buys, anyone may read it.</summary>
    public sealed class Upgrades
    {
        readonly GameContent content;
        readonly Progress progress;
        readonly int toughestDuck;

        internal Upgrades(GameContent content, Progress progress)
        {
            this.content = content;
            this.progress = progress;
            var ducks = content.Levels.SelectMany(l => l.waves).SelectMany(w => w.Kinds).Distinct();
            toughestDuck = ducks.Select(d => content.Duck(d).health).DefaultIfEmpty(0).Max();
        }

        /// <summary>What can be improved about this gun, in the order of UpgradeDef.Tracks.</summary>
        public IEnumerable<UpgradeDef> For(string weapon) =>
            content.Upgrades.Where(u => u.weapon == weapon).OrderBy(u => Array.IndexOf(UpgradeDef.Tracks, u.track));

        /// <summary>Bought so far. A save from a game with more steps does not count for more than there are now.</summary>
        public int Steps(UpgradeDef upgrade) => Math.Min(progress.UpgradeSteps(upgrade.weapon, upgrade.track), upgrade.prices.Length);

        public bool Finished(UpgradeDef upgrade) => Steps(upgrade) == upgrade.prices.Length;

        /// <summary>For the next step. Only ask if it is not finished.</summary>
        public int Price(UpgradeDef upgrade) => upgrade.prices[Steps(upgrade)];

        /// <summary>False for more damage when every duck in the levels already dies from one bullet. Nobody should pay for nothing.</summary>
        public bool Helps(UpgradeDef upgrade) =>
            upgrade.eachStep.Any(change => change.stat != "damage") || Stats(upgrade.weapon).damage < toughestDuck;

        /// <summary>Everything that helps is bought. That is what unlocks the special.</summary>
        public bool NothingLeft(string weapon) => For(weapon).Any() && For(weapon).All(u => Finished(u) || !Helps(u));

        /// <summary>The special of this gun if you unlocked it, else null.</summary>
        public SpecialDef Special(string weapon) => progress.HasSpecial(weapon) ? content.Special(weapon) : null;

        /// <summary>The numbers of this gun with everything you bought for it.</summary>
        public WeaponDef Stats(string weapon) => Stats(weapon, null);

        /// <summary>The numbers of the gun if you bought one more step of this.</summary>
        public WeaponDef StatsAfter(UpgradeDef next) => Stats(next.weapon, next);

        WeaponDef Stats(string weapon, UpgradeDef next)
        {
            var stats = content.Weapon(weapon).Copy();
            foreach (var upgrade in For(weapon))
                foreach (var change in upgrade.eachStep)
                    change.Apply(stats, Steps(upgrade) + (upgrade == next ? 1 : 0));
            return stats;
        }
    }
}
