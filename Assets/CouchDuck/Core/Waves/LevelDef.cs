using System;
using System.Collections.Generic;

namespace CouchDuck.Core.Waves
{
    /// <summary>One entry in levels.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class LevelDef
    {
        public string id;
        /// <summary>What the TV calls it.</summary>
        public string name;
        /// <summary>The time of day and the weather, from looks.json.</summary>
        public string look;
        /// <summary>A breather between waves. The next wave then starts by itself.</summary>
        public float restSeconds;
        public WaveDef[] waves;
    }

    [Serializable]
    public sealed class WaveDef
    {
        public string duck;
        /// <summary>Another kind that flies along. Leave it out for a wave with only one kind.</summary>
        public string guest;
        /// <summary>How often a guest takes the place of the usual duck. 3 makes every third one a guest.</summary>
        public int guestEvery;
        public int count;
        public int passMark;
        /// <summary>How many go up together. 1 is one by one. The last group may be smaller.</summary>
        public int groupSize;
        public float secondsBetweenGroups;
        /// <summary>1 is the duck's own speed, 0.75 is a quarter slower.</summary>
        public float duckSpeed;

        public bool HasGuests => !string.IsNullOrEmpty(guest);
        /// <summary>Every kind of duck in this wave.</summary>
        public IEnumerable<string> Kinds => HasGuests ? new[] { duck, guest } : new[] { duck };

        /// <param name="number">The first duck of the wave is 1.</param>
        public string KindOf(int number) => HasGuests && number % guestEvery == 0 ? guest : duck;
    }
}
