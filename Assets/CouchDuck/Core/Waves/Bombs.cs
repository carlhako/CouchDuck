using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>The eggs that are on their way to a gun: which gun each one is for, and what it does there.</summary>
    sealed class Bombs
    {
        readonly Func<IEnumerable<Weapon>> onCouch;
        readonly EventBus events;
        readonly Dictionary<int, Weapon> falling = new Dictionary<int, Weapon>();

        /// <param name="onCouch">The guns that are in play, also those in a hand.</param>
        public Bombs(Func<IEnumerable<Weapon>> onCouch, EventBus events) => (this.onCouch, this.events) = (onCouch, events);

        /// <summary>Picks a gun for an egg: a clean one that no other egg is after, if there is one.</summary>
        /// <returns>The number of that gun.</returns>
        public int Aim(int egg, Random random)
        {
            var guns = onCouch().ToList();
            var clean = guns.Where(gun => !gun.Jammed && !falling.ContainsValue(gun)).ToList();
            if (clean.Count > 0) guns = clean;
            var gun = guns[random.Next(guns.Count)];
            falling.Add(egg, gun);
            return gun.Id;
        }

        /// <summary>It was shot on the way.</summary>
        public void Forget(int egg) => falling.Remove(egg);

        /// <summary>Nobody shot it, so it lands on the gun.</summary>
        public void Splat(int egg, string type)
        {
            var gun = falling[egg];
            falling.Remove(egg);
            gun.Jam();
            events.Publish(new WeaponSplatted(gun.Id, gun.Type, egg, type));
        }
    }
}
