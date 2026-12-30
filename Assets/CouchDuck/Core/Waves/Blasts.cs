using System;
using System.Collections.Generic;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>Explosions of ducks on their way to other ducks: who gets hit, when, how hard, and who gets the points for it.</summary>
    sealed class Blasts
    {
        readonly List<(int duck, PlayerId player, Weapon weapon, int damage, double at)> coming = new List<(int, PlayerId, Weapon, int, double)>();

        public void Add(PlayerId player, Weapon weapon, int duck, int damage, double at) => coming.Add((duck, player, weapon, damage, at));

        /// <param name="hurt">May set off more of them. Those come later, also when they take no time at all.</param>
        public void Tick(double now, Action<PlayerId, Weapon, int, int> hurt)
        {
            var due = coming.FindAll(blast => blast.at <= now);
            coming.RemoveAll(blast => blast.at <= now);
            foreach (var blast in due) hurt(blast.player, blast.weapon, blast.duck, blast.damage);
        }
    }
}
