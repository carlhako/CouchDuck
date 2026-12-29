using System;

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
        public int count;
        public int passMark;
        /// <summary>How many go up together. 1 is one by one. The last group may be smaller.</summary>
        public int groupSize;
        public float secondsBetweenGroups;
        /// <summary>1 is the duck's own speed, 0.75 is a quarter slower.</summary>
        public float duckSpeed;
    }
}
