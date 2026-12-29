using System;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Critters
{
    /// <summary>critters.json: the little animals on the land. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class WildlifeDef
    {
        /// <summary>No more than this many run around at the same time.</summary>
        public int most;
        /// <summary>The time until the next one comes out, as long as there is room for it.</summary>
        public RangeDef secondsBetween = new RangeDef();
        /// <summary>How far to the side they go. 0 is straight ahead.</summary>
        public float sideDegrees;
        /// <summary>Metres from the couch.</summary>
        public RangeDef distance = new RangeDef();
        public CritterDef[] critters = Array.Empty<CritterDef>();
    }

    /// <summary>One kind of animal. Any hit kills it.</summary>
    [Serializable]
    public sealed class CritterDef
    {
        public string id;
        /// <summary>Times the size of the model.</summary>
        public float size;
        /// <summary>Goes straight to the bank. Nothing multiplies it.</summary>
        public int points;
        /// <summary>Metres per second while it runs.</summary>
        public float speed;
        public float hopMetres;
        public float hopHeight;
        /// <summary>How many times it runs somewhere else before it leaves.</summary>
        public RangeDef runs;
        public RangeDef runMetres;
        /// <summary>How long it sits still after each run.</summary>
        public RangeDef restSeconds;
    }
}
