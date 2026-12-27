using System;

namespace CouchDuck.Core.Waves
{
    /// <summary>One attempt at a level: which wave is next, and the breather before it.</summary>
    sealed class LevelRun
    {
        readonly LevelDef def;
        readonly Random seeds;
        double restLeft;

        public string Id => def.id;
        public int WaveCount => def.waves.Length;
        /// <summary>The first wave is 1. 0 before any wave has started.</summary>
        public int WaveNumber { get; private set; }
        public bool OnLastWave => WaveNumber == WaveCount;

        public LevelRun(LevelDef def, int seed)
        {
            this.def = def;
            seeds = new Random(seed);
        }

        public WaveDef NextWave(out int seed)
        {
            seed = seeds.Next();
            return def.waves[WaveNumber++];
        }

        public void StartRest() => restLeft = def.restSeconds;

        /// <summary>True once the rest is over.</summary>
        public bool Rest(double seconds)
        {
            restLeft -= seconds;
            return restLeft <= 0;
        }
    }
}
