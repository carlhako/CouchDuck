using System;

namespace CouchDuck.Core.Weapons
{
    /// <summary>One entry in specials.json: what a finished gun can do on top of shooting. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class SpecialDef
    {
        public const string Bounce = "bounce", Blast = "blast", Fire = "fire", Freeze = "freeze";
        public static readonly string[] Kinds = { Bounce, Blast, Fire, Freeze };

        /// <summary>An entry in weapons.json.</summary>
        public string weapon;
        /// <summary>What the TV calls it, and what it says it does.</summary>
        public string name;
        public string effect;
        /// <summary>
        /// One of Kinds. bounce and blast: the ducks in reach are hit as if by the same bullet.
        /// fire: they burn, and a duck that burns to death passes it on. freeze: they slow down.
        /// </summary>
        public string kind;
        /// <summary>Metres from the duck that was shot.</summary>
        public float reach;
        /// <summary>The most ducks it reaches, the nearest first. 0 for all of them.</summary>
        public int ducks;
        /// <summary>fire: the time between two hits, and before the first. freeze: how long it lasts.</summary>
        public float seconds;
        /// <summary>freeze: the share of its speed a duck has left, from 0 to 1.</summary>
        public float slowTo;

        /// <summary>It stays on a duck, so one that survives the bullet gets it too.</summary>
        public bool Lasts => kind == Fire || kind == Freeze;
    }
}
