using System;
using System.Linq;

namespace CouchDuck.Core.Ducks
{
    /// <summary>
    /// For a boss that is hundreds of small birds moving as one shape. Part of an entry in ducks.json, where health is how many of them it has to lose.
    /// Leaders hold it together. Without one of them it breaks apart for a while, and then a shot into the crowd takes a lot of birds.
    /// </summary>
    [Serializable]
    public sealed class SwarmDef
    {
        /// <summary>How many it starts with. 0 for every other duck.</summary>
        public int birds;
        /// <summary>The kind of duck that leads it, and how many of them there are at a time.</summary>
        public string leader;
        public int leaders;
        /// <summary>How long it stays apart, unless it loses breakLoss birds sooner. That is the most one break can cost it, whatever the gun.</summary>
        public float breakSeconds;
        public int breakLoss;
        /// <summary>How many birds a bullet takes while it is apart, and how many a single pellet. While it is together every shot takes just one.</summary>
        public int bulletLoss;
        public int pelletLoss;
        /// <summary>How long it stays one shape before it turns into the next.</summary>
        public float shapeSeconds;
        /// <summary>From side to side with all of its birds, in metres. It gets smaller as it loses them.</summary>
        public float width;
        public SwarmShapeDef[] shapes;

        /// <summary>The fewest rounds that beat it: one for a leader, and then bullets until the flock closes up again.</summary>
        public int RoundsToLose(int health) => (health + breakLoss - 1) / breakLoss * (1 + (breakLoss + bulletLoss - 1) / bulletLoss);
    }

    /// <summary>A picture made of letters, seen from the couch. Letters are twice as high as they are wide, so it looks right in the file.</summary>
    [Serializable]
    public sealed class SwarmShapeDef
    {
        /// <summary>Birds fly here, and a leader there. Everything else is sky.</summary>
        public const char Bird = '#', Leader = '@';

        public string name;
        /// <summary>Has a front, which goes where the flock goes. Draw it looking to the right.</summary>
        public bool looksAhead;
        /// <summary>From top to bottom, all as long.</summary>
        public string[] rows;

        public int Count(char letter) => rows.Sum(row => row.Count(c => c == letter));
    }
}
