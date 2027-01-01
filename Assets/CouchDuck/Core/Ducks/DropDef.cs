using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>For a duck that drops eggs at the guns on the couch. Part of an entry in ducks.json.</summary>
    [Serializable]
    public sealed class DropDef
    {
        /// <summary>What it drops. A duck with splats.</summary>
        public string duck;
        /// <summary>The most it has with it. 0 for every duck that drops nothing.</summary>
        public int most;
        /// <summary>How long it flies before the first one falls, and how long until each one after that.</summary>
        public float firstSeconds;
        public float everySeconds;
    }
}
