using System;

namespace CouchDuck.Core.Achievements
{
    /// <summary>One entry in achievements.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class AchievementDef
    {
        // These add up, for as long as it takes.
        public const string Kills = "kills", Headshots = "headshots", Critters = "critters", BlownUp = "blownUp", Perfect = "perfect";
        // These are about the best you ever did.
        public const string Accuracy = "accuracy", InARow = "inARow", OneShot = "oneShot";
        // These are about what you have.
        public const string Levels = "levels", Guns = "guns", Specials = "specials";

        public static readonly string[] Kinds = { Kills, Headshots, Critters, BlownUp, Perfect, Accuracy, InARow, OneShot, Levels, Guns, Specials };

        public string id;
        /// <summary>What the TV calls it.</summary>
        public string name;
        /// <summary>What you have to do, in a few words.</summary>
        public string task;
        /// <summary>The tab on the TV it is on.</summary>
        public string group;
        /// <summary>
        /// What it counts, one of Kinds. kills: ducks. headshots. critters: little animals. blownUp: falling ducks shot again. perfect: waves without a duck that got away.
        /// accuracy: percent of the shots that hit, in a level you passed. inARow: shots without a miss. oneShot: ducks killed by a single shot.
        /// levels, guns, specials: how many you passed, own and unlocked.
        /// </summary>
        public string kind;
        /// <summary>Only with this kind of gun, from weapons.json. Only for kills. Leave it out for any gun.</summary>
        public string weapon;
        /// <summary>Only this kind of duck, from ducks.json. Only for kills. Leave it out for any duck.</summary>
        public string duck;
        /// <summary>How much of it you need.</summary>
        public int goal;
    }
}
