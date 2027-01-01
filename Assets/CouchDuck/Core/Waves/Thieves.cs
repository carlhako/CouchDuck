using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>Which gun every thief is after, and who got one. A gun in a hand is safe, and so is the last one that can still shoot.</summary>
    sealed class Thieves
    {
        readonly Func<IEnumerable<Weapon>> onCouch;
        readonly EventBus events;
        readonly Dictionary<int, Weapon> after = new Dictionary<int, Weapon>();
        // Also of thieves that got away, until the wave is over.
        readonly Dictionary<int, Weapon> loot = new Dictionary<int, Weapon>();

        /// <param name="onCouch">The guns that are in play, also those in a hand.</param>
        public Thieves(Func<IEnumerable<Weapon>> onCouch, EventBus events) => (this.onCouch, this.events) = (onCouch, events);

        /// <summary>Picks a gun that is worth it and that no other thief is after.</summary>
        /// <returns>The number of that gun, or -1 if there is none. Then it only flies past.</returns>
        public int Aim(int duck, Random random)
        {
            var guns = onCouch().Where(gun => !gun.Spent && !after.ContainsValue(gun) && CanTake(gun)).ToList();
            if (guns.Count == 0) return -1;
            var gun = guns[random.Next(guns.Count)];
            after.Add(duck, gun);
            return gun.Id;
        }

        /// <summary>It is at the gun. False if it is not on its way to one.</summary>
        public bool Arrive(int duck, string type)
        {
            if (!after.TryGetValue(duck, out var gun)) return false;
            after.Remove(duck);
            if (!CanTake(gun))
            {
                events.Publish(new TheftFailed(gun.Id, gun.Type, duck, type));
                return true;
            }

            gun.Away = true;
            loot.Add(duck, gun);
            events.Publish(new WeaponStolen(gun.Id, gun.Type, duck, type));
            return true;
        }

        /// <summary>It got away. What it has with it stays gone.</summary>
        public void Forget(int duck) => after.Remove(duck);

        /// <summary>It was shot.</summary>
        public void Kill(int duck)
        {
            after.Remove(duck);
            if (!loot.TryGetValue(duck, out var gun)) return;
            loot.Remove(duck);
            GiveBack(gun, duck);
        }

        /// <summary>The wave is over, so every gun is back.</summary>
        public void EndWave()
        {
            after.Clear();
            var guns = loot.Values.ToList();
            loot.Clear();
            foreach (var gun in guns) GiveBack(gun, -1);
        }

        void GiveBack(Weapon gun, int duck)
        {
            gun.Away = false;
            events.Publish(new WeaponReturned(gun.Id, gun.Type, duck));
        }

        bool CanTake(Weapon gun)
        {
            if (gun.InHand || gun.Away) return false;
            // Tried out, because its twin may live on the rounds in it.
            gun.Away = true;
            var enough = onCouch().Any(other => !other.Away && !other.Spent);
            gun.Away = false;
            return enough;
        }
    }
}
