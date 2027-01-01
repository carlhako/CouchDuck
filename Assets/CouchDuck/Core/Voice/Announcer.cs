using System;
using System.Collections.Generic;
using CouchDuck.Core.Content;

namespace CouchDuck.Core.Voice
{
    /// <summary>Listens to the game and tells the Speaker which moment of voice.json it is. Lives as long as its Hunt.</summary>
    public sealed class Announcer
    {
        readonly Speaker speaker;
        // Shots in a row that hit nothing, the one that was just fired included.
        readonly Dictionary<PlayerId, int> misses = new Dictionary<PlayerId, int>();
        // The kind of gun each one took last, also if it is back in its slot.
        readonly Dictionary<PlayerId, string> guns = new Dictionary<PlayerId, string>();
        // Those that fled in this level.
        readonly HashSet<string> seen = new HashSet<string>();
        string boss;
        bool inWave;

        /// <param name="secondsOf">How long it takes to say the line with this id.</param>
        public Announcer(GameContent content, EventBus events, Func<string, float> secondsOf, int seed)
        {
            speaker = new Speaker(content.Voice, secondsOf, seed);
            speaker.Happened(MomentDef.Start);
            FollowLevels(events);
            FollowShots(events);
            FollowBosses(events);

            events.Subscribe<ItemBought>(bought => speaker.Happened(MomentDef.Bought, content.Item(bought.Item).weapon));
            events.Subscribe<WeaponTaken>(taken =>
            {
                // Only for another kind, or he would talk every time you rest your hand.
                if (guns.TryGetValue(taken.Player, out var before) && before == taken.WeaponType) return;
                guns[taken.Player] = taken.WeaponType;
                speaker.Happened(MomentDef.Taken, taken.WeaponType);
            });
            events.Subscribe<UpgradeBought>(_ => speaker.Happened(MomentDef.Upgraded));
            events.Subscribe<SpecialUnlocked>(_ => speaker.Happened(MomentDef.Special));
        }

        /// <summary>Call once a frame.</summary>
        /// <returns>The line to say now, or null.</returns>
        public LineDef Tick(double seconds) => speaker.Tick(seconds);

        void FollowLevels(EventBus events)
        {
            events.Subscribe<LevelStarted>(_ =>
            {
                seen.Clear();
                speaker.Forget();
                speaker.Happened(MomentDef.Level);
            });
            events.Subscribe<WaveStarted>(wave =>
            {
                (boss, inWave) = (wave.Boss, true);
                misses.Clear();
            });
            events.Subscribe<WaveEnded>(wave =>
            {
                inWave = false;
                if (!wave.Passed) speaker.Happened(wave.Boss == null ? MomentDef.Fail : MomentDef.BossLost, wave.Boss);
                else if (wave.PerfectBonus > 0) speaker.Happened(MomentDef.Perfect);
                else if (wave.Boss == null) speaker.Happened(MomentDef.Pass);
            });
            events.Subscribe<LevelEnded>(level =>
            {
                if (level.Passed) speaker.Happened(MomentDef.LevelPass);
            });
            events.Subscribe<DucksFled>(_ => speaker.Happened(MomentDef.Empty));
        }

        void FollowShots(EventBus events)
        {
            events.Subscribe<ShotFired>(shot =>
            {
                if (!inWave) return;
                misses.TryGetValue(shot.Player, out var before);
                // Whether this one hits is not known yet, the ones before it did not.
                if (before > 0) speaker.Happened(MomentDef.Misses, before.ToString());
                misses[shot.Player] = before + 1;
            });
            events.Subscribe<ShotLanded>(shot => misses[shot.Player] = 0);
            events.Subscribe<DuckKilled>(kill =>
            {
                if (kill.Bonus) speaker.Happened(MomentDef.Golden);
                if (kill.Headshot) speaker.Happened(MomentDef.Headshot);
            });
            events.Subscribe<KillStreak>(streak => speaker.Happened(MomentDef.Streak, streak.Kills.ToString()));
            events.Subscribe<DuckHit>(hit =>
            {
                if (hit.Clang) speaker.Happened(MomentDef.Clang);
            });
            events.Subscribe<DuckExploded>(_ => speaker.Happened(MomentDef.Explosion));
            events.Subscribe<DuckBlownUp>(_ => speaker.Happened(MomentDef.Overkill));
            events.Subscribe<EggHatched>(_ => speaker.Happened(MomentDef.Hatched));
            events.Subscribe<CritterKilled>(kill => speaker.Happened(MomentDef.Critter, kill.CritterType));
        }

        void FollowBosses(EventBus events)
        {
            events.Subscribe<DuckSpawned>(duck =>
            {
                if (boss != null && duck.DuckType == boss) speaker.Happened(seen.Contains(boss) ? MomentDef.BossBack : MomentDef.BossUp, boss);
            });
            events.Subscribe<DuckHit>(hit =>
            {
                if (boss != null && hit.DuckType == boss && hit.HealthLeft > 0) speaker.Happened(MomentDef.BossHurt, boss);
            });
            events.Subscribe<SwarmBroke>(_ => speaker.Happened(MomentDef.FlockBroke));
            events.Subscribe<BossHonk>(honk =>
            {
                if (honk.Phase == HonkPhase.Breath) speaker.Happened(MomentDef.GooseBreath);
            });
            events.Subscribe<BossDrivenOff>(off =>
            {
                seen.Add(off.DuckType);
                speaker.Happened(MomentDef.BossFlees, off.DuckType);
            });
            events.Subscribe<DuckKilled>(kill =>
            {
                if (boss != null && kill.DuckType == boss) speaker.Happened(MomentDef.BossBeaten, boss);
            });
        }
    }
}
