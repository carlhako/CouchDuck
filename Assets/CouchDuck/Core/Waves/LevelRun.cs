using System;
using CouchDuck.Core.Economy;

namespace CouchDuck.Core.Waves
{
    /// <summary>One attempt at a level: which wave is next, the breather before it, and the points so far.</summary>
    sealed class LevelRun
    {
        readonly LevelDef def;
        readonly Random seeds;
        // The wave the bonus duck comes along in. 0 if it stays away this time.
        readonly int bonusWave;
        double restLeft;

        public string Id => def.id;
        public LevelScore Score { get; }
        public int WaveCount => def.waves.Length;
        /// <summary>The first wave is 1. 0 before any wave has started.</summary>
        public int WaveNumber { get; private set; }
        public bool OnLastWave => WaveNumber == WaveCount;
        /// <summary>The kind of the bonus duck in this wave, or null.</summary>
        public string Bonus => WaveNumber > 0 && WaveNumber == bonusWave ? def.bonusDuck : null;

        /// <summary>The boss of this wave comes again in a later one, so it cannot go down yet.</summary>
        public bool BossReturns => WaveNumber > 0 && def.waves[WaveNumber - 1].HasBoss
            && Array.FindIndex(def.waves, WaveNumber, wave => wave.boss == def.waves[WaveNumber - 1].boss) >= 0;

        public LevelRun(LevelDef def, ScoringDef scoring, int seed)
        {
            this.def = def;
            Score = new LevelScore(scoring);
            seeds = new Random(seed);
            if (def.HasBonus && seeds.NextDouble() < def.bonusChance) bonusWave = seeds.Next(WaveCount) + 1;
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
