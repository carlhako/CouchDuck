using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Stats;
using CouchDuck.Core.Waves;

namespace CouchDuck.Core.Stars
{
    /// <summary>Watches a level and hands out its stars at the end. Knows how to count every kind in ChallengeDef, and nothing about a single level.</summary>
    sealed class StarJudge
    {
        // Shots that landed since the level began. What was hit before that does not help.
        readonly Dictionary<PlayerId, int> landed = new Dictionary<PlayerId, int>();
        LevelDef level;
        // 0 between waves, where nothing counts.
        int wave;
        int count;

        /// <param name="shots">Has to listen before this does.</param>
        public StarJudge(StarBook book, ShotCounter shots, EventBus events)
        {
            events.Subscribe<WaveStarted>(started => wave = started.Wave);
            events.Subscribe<WaveEnded>(ended =>
            {
                if (ended.PerfectBonus > 0) Add(ChallengeDef.Perfect);
                wave = 0;
            });
            events.Subscribe<ShotFired>(shot =>
            {
                if (shot.WeaponType != level?.challenge?.weapon) Add(ChallengeDef.OtherGuns);
            });
            events.Subscribe<ShotLanded>(shot =>
            {
                landed.TryGetValue(shot.Player, out var before);
                landed[shot.Player] = before + 1;
                Best(ChallengeDef.InARow, Math.Min(shot.InARow, before + 1));
            });
            events.Subscribe<DuckKilled>(kill =>
            {
                Best(ChallengeDef.OneShot, shots.KillsOfLastShot(kill.Player));
                if (kill.Headshot) Add(ChallengeDef.Headshots);
                if (kill.DuckType == level?.challenge?.duck) Add(ChallengeDef.Kills);
            });
            events.Subscribe<WeaponReloaded>(_ => Add(ChallengeDef.Reloads));
            events.Subscribe<EggHatched>(_ => Add(ChallengeDef.Hatched));
            events.Subscribe<LevelEnded>(ended =>
            {
                if (!ended.Passed) return;
                foreach (var star in level.Stars.Where(star => Deserves(star, shots)).ToList())
                    if (book.Earn(ended.Level, star)) events.Publish(new StarEarned(ended.Level, star));
            });
        }

        public void Begin(LevelDef def)
        {
            (level, wave, count) = (def, 0, 0);
            landed.Clear();
        }

        // Passing is a star too, but the save file knows that already.
        bool Deserves(Star star, ShotCounter shots) => star switch
        {
            Star.Aim => shots.Level.Total().Percent >= level.aimMark,
            Star.Challenge => level.challenge.Met(count),
            _ => false,
        };

        bool Counts(string kind) => wave > 0 && level.challenge?.kind == kind && (level.challenge.wave == 0 || level.challenge.wave == wave);

        void Add(string kind) => count += Counts(kind) ? 1 : 0;

        void Best(string kind, int value) => count = Counts(kind) ? Math.Max(count, value) : count;
    }
}
