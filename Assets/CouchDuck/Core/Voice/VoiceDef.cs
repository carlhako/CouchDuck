using System;

namespace CouchDuck.Core.Voice
{
    /// <summary>Everything the hero can say. Field names are the names in voice.json.</summary>
    [Serializable]
    public sealed class VoiceDef
    {
        /// <summary>Seconds a line waits for its turn while he is still speaking. After that the moment is over, and it is not said at all.</summary>
        public float patience;
        public MomentDef[] moments = Array.Empty<MomentDef>();
    }

    /// <summary>Something that happens, and what he may say about it. Each time he picks one of the lines.</summary>
    [Serializable]
    public sealed class MomentDef
    {
        public const string Start = "start", Level = "level", Pass = "pass", Perfect = "perfect", LevelPass = "level_pass", Fail = "fail",
            Headshot = "headshot", Streak = "streak", Misses = "misses", Empty = "empty", Golden = "golden", Clang = "clang", Explosion = "explosion",
            Overkill = "overkill", Hatched = "hatched", Critter = "critter", Bought = "bought", Taken = "taken", Upgraded = "upgraded", Special = "special",
            BossUp = "boss_up", BossBack = "boss_back", BossHurt = "boss_hurt", BossFlees = "boss_flees", BossBeaten = "boss_beaten", BossLost = "boss_lost",
            FlockBroke = "flock_broke", GooseBreath = "goose_breath";

        public static readonly string[] All =
        {
            Start, Level, Pass, Perfect, LevelPass, Fail, Headshot, Streak, Misses, Empty, Golden, Clang, Explosion, Overkill, Hatched, Critter,
            Bought, Taken, Upgraded, Special, BossUp, BossBack, BossHurt, BossFlees, BossBeaten, BossLost, FlockBroke, GooseBreath,
        };

        /// <summary>One of All.</summary>
        public string on;
        /// <summary>
        /// Only for this one. A duck for everything with a boss, an animal for critter, a kind of gun for bought and taken,
        /// and a number for streak (kills without a miss) and misses (in a row). Leave it out for lines that always fit.
        /// </summary>
        public string about;
        /// <summary>How often he says something, from 0 to 1.</summary>
        public float chance;
        /// <summary>If two things happen at once, the one with the higher rank gets said.</summary>
        public int rank;
        /// <summary>Seconds before he speaks, to let another sound go first.</summary>
        public float wait;
        /// <summary>Only if he has been quiet for this many seconds. At 0 it may also wait until he has finished what he is saying.</summary>
        public float rest;
        /// <summary>How it is acted. Only for art/voices.py.</summary>
        public string mood;
        public LineDef[] lines = Array.Empty<LineDef>();
    }

    [Serializable]
    public sealed class LineDef
    {
        /// <summary>Its sound is called voice_id.</summary>
        public string id;
        public string text;
        /// <summary>Only if it is acted differently from the rest of its moment.</summary>
        public string mood;
    }
}
