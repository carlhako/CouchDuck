using System;

namespace CouchDuck.Core.Economy
{
    /// <summary>One entry in shop.json: a gun you can own. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class ItemDef
    {
        /// <summary>The places on the couch. The save file relies on this order.</summary>
        public static readonly string[] Slots = { "left armrest", "right armrest", "right holster", "left holster" };

        public string id;
        /// <summary>What the TV calls it.</summary>
        public string name;
        /// <summary>Which entry in weapons.json you get.</summary>
        public string weapon;
        /// <summary>Where it goes when you get it, one of Slots. The player can move it later.</summary>
        public string slot;
        /// <summary>In points. Everyone owns the free ones from the start.</summary>
        public int price;
    }
}
