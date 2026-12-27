using System;

namespace CouchDuck.Core.Waves
{
    /// <summary>One entry in levels.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class LevelDef
    {
        public string id;
        public WaveDef[] waves;
    }

    [Serializable]
    public sealed class WaveDef
    {
        public string duck;
        public int count;
        public int passMark;
        public float secondsBetweenDucks;
    }
}
