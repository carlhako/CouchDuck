using System;

namespace CouchDuck.Core.Weapons
{
    enum TriggerResult { Fired, Empty, NotPumped, Ignored }

    /// <summary>One gun on the couch and the rounds it has left. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Weapon
    {
        // Frame times add up with tiny errors. Without slack a shot due exactly now can be refused.
        const double Slack = 1e-6;

        double nextShotAt = double.NegativeInfinity;
        bool clicked;

        public int Id { get; }
        /// <summary>Its entry in shop.json.</summary>
        public string Item { get; }
        /// <summary>Its numbers, with everything you bought for it.</summary>
        public WeaponDef Stats { get; private set; }
        /// <summary>What it does on top of shooting, or null if it is not unlocked.</summary>
        public SpecialDef Special { get; private set; }
        public string Type => Stats.id;
        public int Damage => Stats.damage;
        public int Magazine => Stats.magazine;
        /// <summary>Kills blow the duck up. Otherwise it drops out of the sky.</summary>
        public bool Bursts => Stats.kill == "burst";
        public int Loaded { get; private set; }
        public int Reserve { get; private set; }
        /// <summary>Fired, and it will not fire again until it is pumped. Reloading does not help.</summary>
        public bool NeedsPump { get; private set; }
        /// <summary>Not a single round left for this wave.</summary>
        public bool Spent => Loaded == 0 && Reserve == 0;

        internal Weapon(int id, string item, WeaponDef stats, SpecialDef special)
        {
            Id = id;
            Item = item;
            Upgrade(stats, special);
        }

        /// <param name="held">The trigger was already down. Only an automatic gun cares, and it clicks just once when it runs dry.</param>
        internal TriggerResult PullTrigger(double now, bool held)
        {
            if (now + Slack < nextShotAt || (held && !Stats.automatic)) return TriggerResult.Ignored;
            if (Loaded == 0 || NeedsPump)
            {
                if (held && clicked) return TriggerResult.Ignored;
                clicked = true;
                return Loaded == 0 ? TriggerResult.Empty : TriggerResult.NotPumped;
            }

            clicked = false;
            Loaded--;
            NeedsPump = Stats.pump;
            nextShotAt = now + 1.0 / Stats.shotsPerSecond;
            return TriggerResult.Fired;
        }

        /// <summary>False if there was no need to.</summary>
        internal bool Pump()
        {
            var needed = NeedsPump;
            NeedsPump = false;
            return needed;
        }

        /// <summary>Tops up the magazine. Rounds still in it are kept, so reloading early costs nothing.</summary>
        internal bool Reload()
        {
            var moved = Math.Min(Stats.magazine - Loaded, Reserve);
            if (moved == 0) return false;
            Loaded += moved;
            Reserve -= moved;
            return true;
        }

        /// <summary>Better numbers from now on, and a full magazine to try them with.</summary>
        internal void Upgrade(WeaponDef stats, SpecialDef special)
        {
            Stats = stats;
            Special = special;
            Refill();
        }

        internal void Refill()
        {
            Loaded = Math.Min(Stats.magazine, Stats.ammoPerWave);
            Reserve = Stats.ammoPerWave - Loaded;
            NeedsPump = false;
        }
    }
}
