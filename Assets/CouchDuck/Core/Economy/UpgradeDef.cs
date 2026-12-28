using System;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Economy
{
    /// <summary>One entry in upgrades.json: something about a gun you can improve step by step. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class UpgradeDef
    {
        /// <summary>In the order the TV shows them.</summary>
        public static readonly string[] Tracks = { "damage", "magazine", "ammo", "handling" };

        /// <summary>An entry in weapons.json. Two guns of the same kind both get better.</summary>
        public string weapon;
        /// <summary>One of Tracks.</summary>
        public string track;
        /// <summary>What the TV says it does. Leave it empty to show the first number of eachStep, now and after buying.</summary>
        public string effect;
        /// <summary>In points, one for each step.</summary>
        public int[] prices;
        /// <summary>What changes with every step, on top of the steps before.</summary>
        public StatChange[] eachStep;
    }
}
