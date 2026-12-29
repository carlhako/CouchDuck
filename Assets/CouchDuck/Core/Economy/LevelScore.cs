using System;
using System.Collections.Generic;

namespace CouchDuck.Core.Economy
{
    /// <summary>The points from one attempt at a level. Everyone fills the same pot, but each player has their own combo.</summary>
    sealed class LevelScore
    {
        readonly ScoringDef def;
        readonly Dictionary<PlayerId, (int combo, double at)> lastKills = new Dictionary<PlayerId, (int, double)>();

        public int Points { get; private set; }

        public LevelScore(ScoringDef def) => this.def = def;

        /// <returns>What the duck paid, headshot bonus and combo included.</returns>
        public int Kill(PlayerId player, int duckPoints, bool headshot, double now, out int combo)
        {
            if (headshot) duckPoints += def.headshotBonus;
            combo = lastKills.TryGetValue(player, out var last) && now - last.at <= def.comboSeconds
                ? Math.Min(last.combo + 1, def.comboMax)
                : 1;
            lastKills[player] = (combo, now);
            Points += duckPoints * combo;
            return duckPoints * combo;
        }

        public int Perfect()
        {
            Points += def.perfectBonus;
            return def.perfectBonus;
        }
    }
}
