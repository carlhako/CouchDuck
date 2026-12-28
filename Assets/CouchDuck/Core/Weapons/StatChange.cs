using System;
using System.Collections.Generic;

namespace CouchDuck.Core.Weapons
{
    /// <summary>
    /// Makes one number of a gun bigger or smaller. Everything that improves a gun goes through this.
    /// Changes only add, so it never matters which one comes first. Field names are the JSON names.
    /// </summary>
    [Serializable]
    public sealed class StatChange
    {
        // Pellets are missing on purpose: the scene has one tracer for each, made in advance.
        static readonly Dictionary<string, (Func<WeaponDef, float> get, Action<WeaponDef, float> set)> Stats =
            new Dictionary<string, (Func<WeaponDef, float>, Action<WeaponDef, float>)>
            {
                ["damage"] = (w => w.damage, (w, value) => w.damage = Whole(value)),
                ["magazine"] = (w => w.magazine, (w, value) => w.magazine = Whole(value)),
                ["ammoPerWave"] = (w => w.ammoPerWave, (w, value) => w.ammoPerWave = Whole(value)),
                ["shotsPerSecond"] = (w => w.shotsPerSecond, (w, value) => w.shotsPerSecond = value),
                ["spreadDegrees"] = (w => w.spreadDegrees, (w, value) => w.spreadDegrees = value),
                ["wildDegrees"] = (w => w.wildDegrees, (w, value) => w.wildDegrees = value),
                ["swayDegrees"] = (w => w.swayDegrees, (w, value) => w.swayDegrees = value),
                ["aimHelpExtra"] = (w => w.aimHelpExtra, (w, value) => w.aimHelpExtra = value),
            };

        /// <summary>The name of a field in weapons.json.</summary>
        public string stat;
        /// <summary>Below 0 to make it smaller.</summary>
        public float add;

        public static bool Knows(string stat) => stat != null && Stats.ContainsKey(stat);

        public float Read(WeaponDef weapon) => Stats[stat].get(weapon);

        /// <summary>Writes in the weapon you pass, so pass a copy.</summary>
        internal void Apply(WeaponDef weapon, int times) => Stats[stat].set(weapon, Read(weapon) + add * times);

        static int Whole(float value) => (int)Math.Round(value);
    }
}
