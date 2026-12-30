using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>
    /// How a duck crosses the sky: in from one side, past the couch, out the other side.
    /// Each flight picks its own numbers from these ranges. Metres and degrees, seen from the couch.
    /// </summary>
    [Serializable]
    public sealed class FlightDef
    {
        /// <summary>Metres per second.</summary>
        public float speed;
        /// <summary>Metres per second once every gun is empty, so nobody sits waiting for the sky to clear.</summary>
        public float fleeSpeed;
        /// <summary>How far to the side it appears and leaves. 0 is straight ahead.</summary>
        public RangeDef sideDegrees;
        public RangeDef startDistance;
        public RangeDef startHeight;
        /// <summary>The point it bends towards on the way. It turns before getting there, so it stays further out.</summary>
        public RangeDef bendDegrees;
        public RangeDef bendDistance;
        public RangeDef bendHeight;
        public RangeDef endDistance;
        public RangeDef endHeight;
        /// <summary>Over how many metres it grows to its real size at the start. Leave it out for the usual 5. A big one needs more, or it pops up.</summary>
        public float growDistance;
        /// <summary>Over how many metres it shrinks away at the end. A longer stretch gives more time for a last shot.</summary>
        public float shrinkDistance;
        /// <summary>How far it swerves off its course to each side, and up and down at the same time. Leave these out for a duck that flies straight.</summary>
        public float zigzagWidth;
        public float zigzagHeight;
        /// <summary>How many metres of its course one swerve out and back takes, to both sides.</summary>
        public float zigzagLength;
    }

    [Serializable]
    public sealed class RangeDef
    {
        public float min;
        public float max;
    }
}
