using System;

namespace CouchDuck.Core.Ducks
{
    /// <summary>
    /// For a boss with feathers too thick for bullets. Part of an entry in ducks.json. It is quiet, takes a deep breath, honks, and starts again.
    /// Only a shot in the head while it honks hurts it, and every shot costs it one health, whatever the gun.
    /// </summary>
    [Serializable]
    public sealed class HonkDef
    {
        /// <summary>How long it is quiet before the breath.</summary>
        public float restSeconds;
        /// <summary>The breath is the warning.</summary>
        public float breathSeconds;
        /// <summary>0 for every other duck.</summary>
        public float honkSeconds;
        /// <summary>After this many hits in one honk it shuts its beak early.</summary>
        public int mostHits;

        /// <summary>From the start of one honk to the start of the next.</summary>
        public float Round => restSeconds + breathSeconds + honkSeconds;
    }
}
