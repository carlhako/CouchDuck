using System;

namespace CouchDuck.Core.Weapons
{
    enum TriggerResult { Fired, Empty, NotPumped, TooSoon }

    /// <summary>One gun on the couch and the rounds it has left. Only Hunt changes it, anyone may read it.</summary>
    public sealed class Weapon
    {
        // Frame times add up with tiny errors. Without slack a shot due exactly now can be refused.
        const double Slack = 1e-6;

        readonly WeaponDef def;
        double nextShotAt = double.NegativeInfinity;

        public int Id { get; }
        /// <summary>Its entry in shop.json.</summary>
        public string Item { get; }
        public string Type => def.id;
        public int Damage => def.damage;
        public int Magazine => def.magazine;
        /// <summary>Kills blow the duck up. Otherwise it drops out of the sky.</summary>
        public bool Bursts => def.kill == "burst";
        public int Loaded { get; private set; }
        public int Reserve { get; private set; }
        /// <summary>Fired, and it will not fire again until it is pumped. Reloading does not help.</summary>
        public bool NeedsPump { get; private set; }
        /// <summary>Not a single round left for this wave.</summary>
        public bool Spent => Loaded == 0 && Reserve == 0;

        internal Weapon(int id, string item, WeaponDef def)
        {
            Id = id;
            Item = item;
            this.def = def;
            Refill();
        }

        internal TriggerResult PullTrigger(double now)
        {
            if (now + Slack < nextShotAt) return TriggerResult.TooSoon;
            if (Loaded == 0) return TriggerResult.Empty;
            if (NeedsPump) return TriggerResult.NotPumped;
            Loaded--;
            NeedsPump = def.pump;
            nextShotAt = now + 1.0 / def.shotsPerSecond;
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
            var moved = Math.Min(def.magazine - Loaded, Reserve);
            if (moved == 0) return false;
            Loaded += moved;
            Reserve -= moved;
            return true;
        }

        internal void Refill()
        {
            Loaded = Math.Min(def.magazine, def.ammoPerWave);
            Reserve = def.ammoPerWave - Loaded;
            NeedsPump = false;
        }
    }
}
