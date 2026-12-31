using System;
using System.Collections.Generic;
using System.Linq;

namespace CouchDuck.Core.Stats
{
    /// <summary>What came of the shots with one kind of gun, or with all of them.</summary>
    public readonly struct ShotTally
    {
        /// <summary>How often the gun went off. All pellets together are one shot.</summary>
        public readonly int Shots;
        /// <summary>Shots that reached something. Never more than Shots, however many ducks one of them got.</summary>
        public readonly int Hits;
        /// <summary>Ducks, also the ones a special or an explosion took along. So there can be more of them than hits.</summary>
        public readonly int Kills;
        public readonly int Headshots;
        /// <summary>From 0 to 100. Rounded down, so 100 means that not one shot missed.</summary>
        public int Percent => Shots == 0 ? 0 : (int)(100L * Hits / Shots);

        public ShotTally(int shots, int hits, int kills, int headshots) => (Shots, Hits, Kills, Headshots) = (shots, hits, kills, headshots);

        public static ShotTally operator +(ShotTally a, ShotTally b) =>
            new ShotTally(a.Shots + b.Shots, a.Hits + b.Hits, a.Kills + b.Kills, a.Headshots + b.Headshots);
    }

    /// <summary>A tally for every player and every kind of gun. Only Core adds to it, anyone may read it.</summary>
    public sealed class ShotStats
    {
        readonly Dictionary<(PlayerId player, string weapon), ShotTally> tallies = new Dictionary<(PlayerId, string), ShotTally>();

        /// <summary>Everyone who fired or killed something.</summary>
        public IEnumerable<PlayerId> Players => tallies.Keys.Select(key => key.player).Distinct();

        /// <summary>The kinds of guns this player used.</summary>
        public IEnumerable<string> Weapons(PlayerId player) => tallies.Keys.Where(key => key.player == player).Select(key => key.weapon);

        internal ShotStats() { }

        internal ShotStats(SavedShots[] saved)
        {
            foreach (var s in saved ?? Array.Empty<SavedShots>())
                Add(new PlayerId(Math.Max(0, s.seat)), s.weapon ?? "", new ShotTally(Math.Max(0, s.shots), Math.Max(0, s.hits), Math.Max(0, s.kills), Math.Max(0, s.headshots)));
        }

        /// <summary>All zero for a gun this player never fired.</summary>
        public ShotTally Of(PlayerId player, string weapon) => tallies.TryGetValue((player, weapon), out var tally) ? tally : default;

        /// <summary>With every gun.</summary>
        public ShotTally Total(PlayerId player) =>
            tallies.Where(t => t.Key.player == player).Aggregate(default(ShotTally), (sum, t) => sum + t.Value);

        /// <summary>With every gun, everyone together.</summary>
        public ShotTally Total() => tallies.Values.Aggregate(default(ShotTally), (sum, tally) => sum + tally);

        internal void Add(PlayerId player, string weapon, ShotTally more) => tallies[(player, weapon)] = Of(player, weapon) + more;

        internal void Clear() => tallies.Clear();

        internal SavedShots[] ToSave() => tallies.OrderBy(t => t.Key.player.Seat).ThenBy(t => t.Key.weapon, StringComparer.Ordinal)
            .Select(t => new SavedShots
            {
                seat = t.Key.player.Seat, weapon = t.Key.weapon,
                shots = t.Value.Shots, hits = t.Value.Hits, kills = t.Value.Kills, headshots = t.Value.Headshots,
            }).ToArray();
    }

    /// <summary>One gun of one player in the save file. Field names are the JSON names.</summary>
    [Serializable]
    public sealed class SavedShots
    {
        /// <summary>PlayerId.Seat.</summary>
        public int seat;
        public string weapon;
        public int shots;
        public int hits;
        public int kills;
        public int headshots;
    }
}
