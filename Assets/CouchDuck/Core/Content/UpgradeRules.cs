using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds upgrades that make no sense, or that would turn a good gun into a broken one.</summary>
    static class UpgradeRules
    {
        public static void Check(GameContent content, ContentRules.Check need)
        {
            foreach (var twice in content.Upgrades.GroupBy(u => (u.weapon, u.track)).Where(g => g.Count() > 1))
                need(false, $"upgrades: {twice.Key.weapon} {twice.Key.track} is listed twice");

            var good = content.Upgrades.Where(u => CheckOne(content, u, need)).ToList();
            foreach (var weapon in content.Weapons) CheckResults(weapon, ContentRules.GunsLike(content, weapon), good.Where(u => u.weapon == weapon.id).ToList(), need);
        }

        static bool CheckOne(GameContent content, UpgradeDef upgrade, ContentRules.Check need)
        {
            var fine = true;
            void Need(bool ok, string problem)
            {
                fine &= ok;
                need(ok, $"upgrade {upgrade.weapon} {upgrade.track}: {problem}");
            }

            Need(content.Weapons.Any(w => w.id == upgrade.weapon), $"there is no weapon called '{upgrade.weapon}'");
            Need(UpgradeDef.Tracks.Contains(upgrade.track), "track must be " + string.Join(" or ", UpgradeDef.Tracks));
            Need(upgrade.prices != null && upgrade.prices.Length > 0, "has no prices");
            Need(upgrade.prices == null || upgrade.prices.All(p => p > 0), "every price must be above 0");
            Need(upgrade.eachStep != null && upgrade.eachStep.Length > 0, "eachStep changes nothing");
            foreach (var change in upgrade.eachStep ?? new StatChange[0])
            {
                Need(StatChange.Knows(change.stat), $"'{change.stat}' is not a number that can be upgraded");
                Need(change.add != 0, $"{change.stat} must add something");
            }

            return fine;
        }

        // Every mix of finished and untouched tracks. If the gun is fine in all of those, it is fine anywhere in between.
        static void CheckResults(WeaponDef weapon, int guns, List<UpgradeDef> upgrades, ContentRules.Check need)
        {
            // A gun that is wrong by itself already got its own line.
            var fine = true;
            ContentRules.CheckWeapon(weapon, "", guns, (ok, _) => fine &= ok);
            if (!fine) return;

            var problems = new HashSet<string>();
            for (var mix = 1; mix < 1 << upgrades.Count; mix++)
            {
                var stats = weapon.Copy();
                for (var i = 0; i < upgrades.Count; i++)
                    if ((mix & 1 << i) != 0)
                        foreach (var change in upgrades[i].eachStep) change.Apply(stats, upgrades[i].prices.Length);
                ContentRules.CheckWeapon(stats, $"upgraded weapon {weapon.id}", guns, (ok, problem) => { if (!ok) problems.Add(problem); });
            }

            foreach (var problem in problems) need(false, problem);
        }
    }
}
