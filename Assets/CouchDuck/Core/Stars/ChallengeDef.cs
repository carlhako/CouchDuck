using System;
using System.Linq;

namespace CouchDuck.Core.Stars
{
    /// <summary>What the third star of a level asks for, in levels.json. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class ChallengeDef
    {
        // You need at least the goal.
        public const string Perfect = "perfect", InARow = "inARow", Headshots = "headshots", OneShot = "oneShot", Kills = "kills";
        // At most the goal is fine.
        public const string Reloads = "reloads", Hatched = "hatched", OtherGuns = "otherGuns";

        static readonly string[] Limits = { Reloads, Hatched, OtherGuns };
        public static readonly string[] Kinds = new[] { Perfect, InARow, Headshots, OneShot, Kills }.Concat(Limits).ToArray();

        /// <summary>What you have to do, in a few words for the TV.</summary>
        public string task;
        /// <summary>
        /// What it counts, one of Kinds. perfect: waves without a duck that got away. inARow: shots without a miss. headshots: ducks.
        /// oneShot: ducks killed by a single shot. kills: ducks of one kind. reloads. hatched: eggs nobody shot in time. otherGuns: shots with any gun but this one.
        /// </summary>
        public string kind;
        public int goal;
        /// <summary>Only for otherGuns: the kind of gun you may use, from weapons.json.</summary>
        public string weapon;
        /// <summary>Only for kills: the kind of duck, from ducks.json.</summary>
        public string duck;
        /// <summary>Only look at this wave. The first is 1. Leave it out for the whole level.</summary>
        public int wave;

        /// <summary>The goal is the most you may have, not the least.</summary>
        public bool IsLimit => Limits.Contains(kind);
        public bool Met(int count) => IsLimit ? count <= goal : count >= goal;
    }
}
