using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>One entry in ducks.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class DuckDef
    {
        public string id;
        public int health;
        /// <summary>What it pays before the combo.</summary>
        public int points;
        /// <summary>It wears something hard. A shot in the head clangs and is an ordinary hit, never a headshot.</summary>
        public bool hardHead;
        /// <summary>It explodes when it dies, and hits every duck within this many metres. 0 for a duck that does not explode.</summary>
        public float blastReach;
        /// <summary>What the explosion does to each of them.</summary>
        public int blastDamage;
        /// <summary>How long the explosion takes to get to them, so a row of these goes off one after the other.</summary>
        public float blastSeconds;
        /// <summary>
        /// A machine and not a bird. A shot only hurts it on one of its targets, the rest bounces off.
        /// It never bleeds, there are no headshots, and it comes down in one piece whatever the gun.
        /// </summary>
        public bool airship;
        public FlightDef flight;
        /// <summary>Leave it out for a duck that is a single bird.</summary>
        public SwarmDef swarm;
        /// <summary>Only for a boss that has to be shot while it honks.</summary>
        public HonkDef honk;
        /// <summary>Only for an egg.</summary>
        public HatchDef hatch;
        /// <summary>Only for a duck that drops eggs at the guns on the couch.</summary>
        public DropDef drop;
        /// <summary>
        /// Only for what such a duck drops. It flies at a gun, and jams it if nobody shoots it on the way. It never counts for the pass mark,
        /// and of its flight only the speeds matter.
        /// </summary>
        public bool splats;
        /// <summary>Flies to a gun on the couch and carries it off. Shoot it and the gun comes back.</summary>
        public bool steals;

        public bool Explodes => blastReach > 0;
        public bool IsSwarm => swarm != null && swarm.birds > 0;
        public bool Honks => honk != null && honk.honkSeconds > 0;
        public bool IsEgg => hatch != null && hatch.ducks > 0;
        public bool Drops => drop != null && drop.most > 0;
        /// <summary>All of it is head, or nothing is. So there are no headshots.</summary>
        public bool HasNoHead => IsEgg || splats;
        /// <summary>No gun can tear it apart, so it always falls down in one piece.</summary>
        public bool StaysWhole => airship || Honks;
        public bool Bleeds => !airship && !HasNoHead;
    }
}
