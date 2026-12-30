using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>For an egg: what comes out of it if nobody shoots it in time. Part of an entry in ducks.json.</summary>
    [Serializable]
    public sealed class HatchDef
    {
        public string duck;
        /// <summary>How many of them. 0 for everything that is not an egg.</summary>
        public int ducks;
        /// <summary>How long it flies before it hatches.</summary>
        public float seconds;
    }
}
