using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Stars;

namespace CouchDuck.Core.Waves
{
    /// <summary>One entry in levels.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class LevelDef
    {
        public string id;
        /// <summary>Only for a nightmare level: the ordinary level it is the harder version of. It has the same look.</summary>
        public string nightmareOf;
        /// <summary>What the TV calls it.</summary>
        public string name;
        /// <summary>The time of day and the weather, from looks.json. Levels that look the same are one chapter.</summary>
        public string look;
        /// <summary>A breather between waves. The next wave then starts by itself.</summary>
        public float restSeconds;
        /// <summary>A rare duck that comes on top of the others, in one wave at most. It pays, but nobody has to hit it. Leave it out for none.</summary>
        public string bonusDuck;
        /// <summary>How often it shows up. 0.25 is once in every four times you play the level.</summary>
        public float bonusChance;
        /// <summary>The second star: how many percent of all shots in the level have to hit. Leave it out for a level without that star.</summary>
        public int aimMark;
        /// <summary>The third star. Leave it out for a level without that star.</summary>
        public ChallengeDef challenge;
        public WaveDef[] waves;

        /// <summary>Unity's JSON reader makes an empty one if there is none in the file.</summary>
        public bool HasChallenge => !string.IsNullOrEmpty(challenge?.kind);
        /// <summary>The stars you can get here, in the order the TV shows them.</summary>
        public IEnumerable<Star> Stars
        {
            get
            {
                yield return Star.Passed;
                if (aimMark > 0) yield return Star.Aim;
                if (HasChallenge) yield return Star.Challenge;
            }
        }

        public bool IsNightmare => !string.IsNullOrEmpty(nightmareOf);
        public bool HasBoss => waves.Any(w => w.HasBoss);
        public bool HasBonus => !string.IsNullOrEmpty(bonusDuck);
        /// <summary>Every kind of duck you can meet in this level.</summary>
        public IEnumerable<string> Kinds => waves.SelectMany(w => w.Kinds).Concat(HasBonus ? new[] { bonusDuck } : new string[0]).Distinct();
    }

    [Serializable]
    public sealed class WaveDef
    {
        public string duck;
        /// <summary>
        /// A single duck that has to go down, or the wave is lost. Leave it out for an ordinary wave. The others then come out of it while it is up,
        /// and pay but do not count, so leave out passMark. If the same boss comes again later in the level, it only gets driven off.
        /// </summary>
        public string boss;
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

        public bool HasBoss => !string.IsNullOrEmpty(boss);
        public bool HasGuests => !string.IsNullOrEmpty(guest);
        /// <summary>Every kind of duck in this wave.</summary>
        public IEnumerable<string> Kinds => new[] { boss, duck, guest }.Where(kind => !string.IsNullOrEmpty(kind));

        /// <param name="number">The first duck of the wave is 1.</param>
        public string KindOf(int number) => HasGuests && number % guestEvery == 0 ? guest : duck;
    }
}
