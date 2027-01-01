using System;
using System.Collections.Generic;

namespace CouchDuck.Core.Weapons
{
    /// <summary>
    /// The rounds that all guns of one kind share. Next to the spare ones, a gun may also use what is loaded in a twin that nobody holds,
    /// so you never have to swap guns to go on shooting. Guns that stayed at home bring nothing.
    /// </summary>
    sealed class AmmoPile
    {
        readonly List<Weapon> guns = new List<Weapon>();
        readonly Func<Weapon, bool> onCouch;
        int spare;

        public AmmoPile(Func<Weapon, bool> onCouch) => this.onCouch = onCouch;

        public void Add(Weapon gun) => guns.Add(gun);

        /// <summary>Every gun on the couch puts in what does not fit in its own magazine.</summary>
        public void Refill()
        {
            spare = 0;
            foreach (var gun in guns)
                if (onCouch(gun)) spare += gun.Stats.ammoPerWave - gun.FullLoad;
        }

        // Asked every frame by the ammo counters, so no LINQ here.
        public int LeftFor(Weapon gun)
        {
            var left = spare;
            foreach (var twin in guns)
                if (Lends(twin, gun)) left += twin.Loaded;
            return left;
        }

        /// <returns>How many rounds there were, at most as many as you want.</returns>
        public int Take(Weapon gun, int wanted)
        {
            var taken = Math.Min(wanted, spare);
            spare -= taken;
            foreach (var twin in guns)
                if (Lends(twin, gun)) taken += twin.Unload(wanted - taken);
            return taken;
        }

        bool Lends(Weapon twin, Weapon gun) => twin != gun && !twin.InHand && !twin.Away && onCouch(twin);
    }
}
