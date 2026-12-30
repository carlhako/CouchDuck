using System;
using System.Collections.Generic;

namespace CouchDuck.Core.Ducks
{
    /// <summary>
    /// The ducks that were dropped and have not landed yet. Also when the wave or the level is already over.
    /// A boss that stays whole is not one of them, no bullet can tear that apart.
    /// </summary>
    sealed class FallingDucks
    {
        readonly EventBus events;
        readonly Dictionary<int, string> types = new Dictionary<int, string>();

        public FallingDucks(EventBus events, Func<string, DuckDef> kinds)
        {
            this.events = events;
            events.Subscribe<DuckKilled>(killed =>
            {
                if (!killed.Burst && !kinds(killed.DuckType).StaysWhole) types.Add(killed.Duck, killed.DuckType);
            });
        }

        /// <summary>One hit is enough, whatever the gun.</summary>
        public bool Shoot(PlayerId player, int weapon, int duck)
        {
            if (!types.TryGetValue(duck, out var type)) return false;
            types.Remove(duck);
            events.Publish(new DuckBlownUp(player, weapon, duck, type));
            return true;
        }

        public void Land(int duck) => types.Remove(duck);
    }
}
