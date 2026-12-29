using System;
using System.Collections.Generic;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Critters
{
    /// <summary>Sends little animals out on the land, one after the other. It does not care about waves or levels.</summary>
    sealed class Wildlife
    {
        readonly WildlifeDef def;
        readonly EventBus events;
        readonly Random random;
        readonly Dictionary<int, CritterDef> running = new Dictionary<int, CritterDef>();
        double untilNext;
        int soFar;

        public Wildlife(WildlifeDef def, int seed, EventBus events)
        {
            this.def = def;
            this.events = events;
            random = new Random(seed);
            untilNext = Pick(def.secondsBetween);
        }

        public void Tick(double seconds)
        {
            // The clock waits while it is full, so shooting one does not make the next one pop up at once.
            if (def.critters.Length == 0 || running.Count >= def.most) return;
            untilNext -= seconds;
            if (untilNext > 0) return;
            untilNext = Pick(def.secondsBetween);
            var critter = def.critters[random.Next(def.critters.Length)];
            var id = soFar++;
            running.Add(id, critter);
            events.Publish(new CritterSpawned(id, critter.id, random.Next()));
        }

        /// <summary>Shot, or back in its hole. Null if it was gone already.</summary>
        public CritterDef Remove(int id)
        {
            if (running.TryGetValue(id, out var critter)) running.Remove(id);
            return critter;
        }

        double Pick(RangeDef range) => range.min + (range.max - range.min) * random.NextDouble();
    }
}
