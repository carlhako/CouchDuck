using System;
using System.Collections.Generic;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Waves
{
    /// <summary>
    /// Sends ducks up on time and ends once every one of them is dead or gone.
    /// Once they flee, the ones still to come stay away.
    /// </summary>
    sealed class Wave
    {
        readonly WaveDef def;
        readonly DuckDef duckDef;
        readonly EventBus events;
        readonly Func<int> nextDuckId;
        readonly Random random;
        readonly Dictionary<int, Duck> flying = new Dictionary<int, Duck>();
        double elapsed;
        int spawned;
        int killed;
        bool fled;

        public bool Over => (fled || spawned == def.count) && flying.Count == 0;

        public Wave(WaveDef def, DuckDef duckDef, int seed, EventBus events, Func<int> nextDuckId)
        {
            this.def = def;
            this.duckDef = duckDef;
            this.events = events;
            this.nextDuckId = nextDuckId;
            random = new Random(seed);
        }

        /// <summary>The first duck goes up on the first tick.</summary>
        public void Tick(double seconds)
        {
            elapsed += seconds;
            while (!fled && spawned < def.count && spawned * (double)def.secondsBetweenDucks <= elapsed)
            {
                var duck = new Duck(nextDuckId(), duckDef);
                flying.Add(duck.Id, duck);
                spawned++;
                events.Publish(new DuckSpawned(duck.Id, duck.Type, random.Next(), duckDef.flight.speed * def.duckSpeed));
            }
        }

        public void Flee()
        {
            if (fled) return;
            fled = true;
            events.Publish(new DucksFled());
        }

        public bool Hit(PlayerId player, Weapon weapon, int duckId)
        {
            if (!flying.TryGetValue(duckId, out var duck)) return false;
            duck.Hurt(weapon.Damage);
            // Leave the air before anyone is told, so a listener cannot hit the same duck again.
            if (duck.Dead)
            {
                flying.Remove(duckId);
                killed++;
            }

            events.Publish(new DuckHit(player, weapon.Id, duckId, duck.Type, duck.Health));
            if (duck.Dead) events.Publish(new DuckKilled(player, weapon.Id, duckId, duck.Type));
            return true;
        }

        public bool Escape(int duckId)
        {
            if (!flying.TryGetValue(duckId, out var duck)) return false;
            flying.Remove(duckId);
            events.Publish(new DuckEscaped(duckId, duck.Type));
            return true;
        }

        public WaveEnded Result() => new WaveEnded(killed, def.count, def.passMark);
    }
}
