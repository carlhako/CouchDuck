using System;
using System.Collections.Generic;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>The ducks that are on fire, who lit them, and when it hurts them next.</summary>
    sealed class Fires
    {
        readonly List<(int duck, PlayerId player, Weapon weapon, double next)> burning = new List<(int, PlayerId, Weapon, double)>();

        /// <summary>False if it already burns.</summary>
        public bool Light(PlayerId player, Weapon weapon, int duck, double now)
        {
            if (burning.Exists(fire => fire.duck == duck)) return false;
            burning.Add((duck, player, weapon, now + weapon.Special.seconds));
            return true;
        }

        public void PutOut(int duck) => burning.RemoveAll(fire => fire.duck == duck);

        /// <param name="hurt">May light other ducks and put this one out.</param>
        public void Tick(double now, Action<PlayerId, Weapon, int> hurt)
        {
            // A copy, because of everything that hurting a duck can set off.
            foreach (var fire in burning.FindAll(fire => fire.next <= now))
            {
                var index = burning.FindIndex(f => f.duck == fire.duck);
                if (index < 0) continue;
                burning[index] = (fire.duck, fire.player, fire.weapon, now + fire.weapon.Special.seconds);
                hurt(fire.player, fire.weapon, fire.duck);
            }
        }
    }
}
