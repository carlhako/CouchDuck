using System.Collections.Generic;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Stats
{
    /// <summary>
    /// Counts shots, hits and kills: in this wave, in this level and ever. Only what happens during a wave counts,
    /// so playing around in between and pressing buttons on the TV does not spoil anybody's numbers.
    /// </summary>
    public sealed class ShotCounter
    {
        readonly EventBus events;
        // The last shot of each player, for as long as it has not reached anything. Bullets need no time, so when the next shot comes it was a miss.
        readonly Dictionary<PlayerId, int> open = new Dictionary<PlayerId, int>();
        readonly Dictionary<PlayerId, int> inARow = new Dictionary<PlayerId, int>();
        // Ducks since the last miss.
        readonly Dictionary<PlayerId, int> streaks = new Dictionary<PlayerId, int>();
        // Ducks killed since the last shot of each player, all by the gun that fired it.
        readonly Dictionary<PlayerId, (int weapon, int ducks)> lastShots = new Dictionary<PlayerId, (int, int)>();
        bool inWave;

        /// <summary>The wave that is going on, or the last one.</summary>
        public ShotStats Wave { get; } = new ShotStats();
        /// <summary>The level that is going on, or the last one.</summary>
        public ShotStats Level { get; } = new ShotStats();
        /// <summary>What the save file keeps. A level that was not passed counts too.</summary>
        public ShotStats Ever { get; }

        internal ShotCounter(ShotStats ever, EventBus events)
        {
            Ever = ever;
            this.events = events;
            events.Subscribe<LevelStarted>(_ => Level.Clear());
            events.Subscribe<WaveStarted>(_ =>
            {
                Wave.Clear();
                inWave = true;
            });
            events.Subscribe<WaveEnded>(_ => inWave = false);
            events.Subscribe<ShotFired>(OnShot);
            events.Subscribe<DuckKilled>(kill =>
            {
                Add(kill.Player, kill.WeaponType, new ShotTally(0, 0, 1, kill.Headshot ? 1 : 0));
                if (lastShots.TryGetValue(kill.Player, out var last) && last.weapon == kill.Weapon) lastShots[kill.Player] = (last.weapon, last.ducks + 1);
                streaks.TryGetValue(kill.Player, out var before);
                streaks[kill.Player] = before + 1;
                events.Publish(new KillStreak(kill.Player, before + 1));
            });
        }

        /// <summary>A bullet or pellet reached something. Not for what a special does afterwards, that says nothing about the aim.</summary>
        internal void Reached(PlayerId player, Weapon weapon)
        {
            // The other pellets of the same shot find it gone.
            if (!open.TryGetValue(player, out var shot) || shot != weapon.Id) return;
            open.Remove(player);
            inARow[player] = InARow(player) + 1;
            Add(player, weapon.Type, new ShotTally(0, 1, 0, 0));
            events.Publish(new ShotLanded(player, weapon.Id, weapon.Type, inARow[player]));
        }

        /// <summary>Also the ducks that a special or an explosion took along.</summary>
        public int KillsOfLastShot(PlayerId player) => lastShots.TryGetValue(player, out var last) ? last.ducks : 0;

        int InARow(PlayerId player) => inARow.TryGetValue(player, out var hits) ? hits : 0;

        void OnShot(ShotFired shot)
        {
            lastShots[shot.Player] = (shot.Weapon, 0);
            if (open.Remove(shot.Player)) inARow[shot.Player] = streaks[shot.Player] = 0;
            if (!inWave) return;
            open[shot.Player] = shot.Weapon;
            Add(shot.Player, shot.WeaponType, new ShotTally(1, 0, 0, 0));
        }

        void Add(PlayerId player, string weapon, ShotTally more)
        {
            Wave.Add(player, weapon, more);
            Level.Add(player, weapon, more);
            Ever.Add(player, weapon, more);
        }
    }
}
