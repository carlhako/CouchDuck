using System;

namespace CouchDuck.Core.Weapons
{
    enum TriggerResult { Fired, Empty, NotPumped, Jammed, Ignored }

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
        /// <summary>What it can still load. Guns of the same kind share this.</summary>
        public int Reserve => Pile.LeftFor(this);
        /// <summary>Someone holds it, so its magazine is not for its twins.</summary>
        public bool InHand { get; internal set; }
        /// <summary>Fired, and it will not fire again until it is pumped. Reloading does not help.</summary>
        public bool NeedsPump { get; private set; }
        /// <summary>Full of egg. It does not fire or reload until somebody shakes it clean. It still has its rounds, so it is not spent.</summary>
        public bool Jammed { get; private set; }
        /// <summary>A thief has it. It is no use to anybody, not even to its twins.</summary>
        public bool Away { get; internal set; }
        /// <summary>Not a single round left for this wave.</summary>
        public bool Spent => Loaded == 0 && Reserve == 0;

        internal AmmoPile Pile { get; }
        internal int FullLoad => Math.Min(Stats.magazine, Stats.ammoPerWave);

        internal Weapon(int id, string item, WeaponDef stats, SpecialDef special, AmmoPile pile)
        {
            Id = id;
            Item = item;
            Pile = pile;
            pile.Add(this);
            Upgrade(stats, special);
        }

        /// <param name="held">The trigger was already down. Only an automatic gun cares, and it clicks just once when it runs dry.</param>
        internal TriggerResult PullTrigger(double now, bool held)
        {
            if (Away || now + Slack < nextShotAt || (held && !Stats.automatic)) return TriggerResult.Ignored;
            if (Loaded == 0 || NeedsPump || Jammed)
            {
                if (held && clicked) return TriggerResult.Ignored;
                clicked = true;
                if (Jammed) return TriggerResult.Jammed;
                return Loaded == 0 ? TriggerResult.Empty : TriggerResult.NotPumped;
            }

            clicked = false;
            Loaded--;
            NeedsPump = Stats.pump;
            nextShotAt = now + 1.0 / Stats.shotsPerSecond;
            return TriggerResult.Fired;
        }

        internal void Jam() => Jammed = true;

        /// <summary>False if there was no need to.</summary>
        internal bool Clean()
        {
            var needed = Jammed;
            Jammed = false;
            return needed;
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
            var moved = Pile.Take(this, Stats.magazine - Loaded);
            Loaded += moved;
            return moved > 0;
        }

        /// <returns>How many rounds came out, at most as many as you want.</returns>
        internal int Unload(int wanted)
        {
            var moved = Math.Min(wanted, Loaded);
            Loaded -= moved;
            return moved;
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
            Loaded = FullLoad;
            NeedsPump = false;
            Pile.Refill();
        }
    }
}
